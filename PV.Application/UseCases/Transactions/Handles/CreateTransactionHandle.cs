using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Polly;
using PV.Application.DTOs;
using PV.Application.Options;
using PV.Application.UseCases.Transactions.Commands;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Serilog;
using System.Text.Json;

namespace PV.Application.UseCases.Transactions.Handles;

public class CreateTransactionHandle : IRequestHandler<CreateTransactionCommand, TransactionResponseDto>
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger _logger;
    private readonly TransactionProcessingOptions _options;

    public CreateTransactionHandle(IUnitOfWork uow, ILogger logger, IOptions<TransactionProcessingOptions> options)
    {
        _uow = uow;
        _logger = logger;
        _options = options.Value;
    }

    public async Task<TransactionResponseDto> Handle(CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        _logger.Information("[TRANSACTION] Iniciando processamento - ReferenceId: {ReferenceId}, Operação: {Operation}, AccountId: {AccountId}, Valor: {Amount} {Currency}",
            command.ReferenceId, command.Operation, command.AccountId, command.Amount, command.Currency);

        var existingTransaction = await _uow.Transactions.GetByReferenceIdAsync(command.ReferenceId, cancellationToken);

        if (existingTransaction != null)
        {
            _logger.Warning("[IDEMPOTÊNCIA] Transação duplicada detectada - ReferenceId: {ReferenceId}, Status: {Status}, TransactionId: {TransactionId}",
                command.ReferenceId, existingTransaction.Status, existingTransaction.Id);

            var existingAccount = await _uow.Accounts.GetByIdAsync(existingTransaction.AccountId, cancellationToken);
            return TransactionResponseDto.FromTransaction(existingTransaction, existingAccount);
        }

        return await ProcessTransactionWithRetry(command, cancellationToken);
    }

    private async Task<TransactionResponseDto> ProcessTransactionWithRetry(CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        var policy = Policy
            .Handle<DbUpdateConcurrencyException>()
            .WaitAndRetryAsync(
                _options.MaxRetries,
                attempt => TimeSpan.FromMilliseconds(_options.BaseBackoffMs * Math.Pow(2, attempt - 1)),
                (exception, timeSpan, attempt, context) =>
                {
                    _logger.Warning("[RETRY] Tentativa {Attempt}/{MaxRetries} - Aguardando {Delay}ms. Erro: {Error}",
                        attempt, _options.MaxRetries, timeSpan.TotalMilliseconds, exception.Message);
                });

        return await policy.ExecuteAsync(ct => ProcessTransaction(command, ct), cancellationToken);
    }

    private async Task<TransactionResponseDto> ProcessTransaction(CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        await _uow.BeginTransactionAsync(cancellationToken);

        try
        {
            var account = await GetAccountAsync(command.AccountId, cancellationToken);
            var money = Money.Create(command.Amount, Currency.FromCode(command.Currency));
            var transactionType = ParseTransactionType(command.Operation);

            var transaction = await ExecuteTransactionOperation(account, command, money, transactionType, cancellationToken);

            await SaveTransactionAsync(transaction, account, command.Metadata, cancellationToken);
            await _uow.CommitAsync(cancellationToken);

            _logger.Information("[TRANSACTION] Processada com sucesso: TransactionId: {TransactionId}, Status: {Status}, AccountId: {AccountId}",
                transaction.Id, transaction.Status, account.Id);

            return TransactionResponseDto.FromTransaction(transaction, account);
        }
        catch (Exception ex)
        {
            await _uow.RollbackAsync(cancellationToken);
            _logger.Error(ex, "[TRANSACTION] Erro ao processar transação - ReferenceId: {ReferenceId}, AccountId: {AccountId}", command.ReferenceId, command.AccountId);
            throw;
        }
    }

    private async Task<Account> GetAccountAsync(Guid accountId, CancellationToken cancellationToken)
    {
        var account = await _uow.Accounts.GetByIdAsync(accountId, cancellationToken);
        if (account == null)
        {
            _logger.Error("[ACCOUNT] Conta não encontrada - AccountId: {AccountId}", accountId);
            throw new DomainException($"Conta não encontrada: {accountId}");
        }
        return account;
    }

    private async Task<Transaction> ExecuteTransactionOperation(
        Account account,
        CreateTransactionCommand command,
        Money money,
        TransactionTypeEnum type,
        CancellationToken cancellationToken)
    {
        var transaction = Transaction.Create(command.ReferenceId, account.Id, (int)type, money);

        try
        {
            switch (type)
            {
                case TransactionTypeEnum.Credit:
                    account.Credit(money);
                    break;

                case TransactionTypeEnum.Debit:
                    account.Debit(money);
                    break;

                case TransactionTypeEnum.Reserve:
                    account.Reserve(money);
                    break;

                case TransactionTypeEnum.Capture:
                    account.Capture(money);
                    break;

                case TransactionTypeEnum.Reversal:
                    await ExecuteReversalAsync(account, command, cancellationToken);
                    break;

                case TransactionTypeEnum.Transfer:
                    await ExecuteTransferAsync(account, command, money, cancellationToken);
                    break;

                default:
                    _logger.Error("[TRANSACTION] Tipo de transação não suportado: {Type}", type);
                    throw new DomainException($"Tipo de transação não suportado: {type}");
            }

            transaction.MarkAsSuccess();
        }
        catch (DomainException ex)
        {
            transaction.MarkAsFailed(ex.Message);
            transaction.Retrys++;
            _logger.Warning("[TRANSACTION] Falha: {Message} - ReferenceId: {ReferenceId}, AccountId: {AccountId}", ex.Message, command.ReferenceId, command.AccountId);
        }

        return transaction;
    }

    private async Task ExecuteReversalAsync(Account account, CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        var originalReference = GetMetadataValue(command.Metadata, "original_reference",
            "O campo 'original_reference' é obrigatório para reversal");

        var originalTransaction = await _uow.Transactions.GetByReferenceIdAsync(originalReference, cancellationToken);
        if (originalTransaction == null)
        {
            _logger.Error("[REVERSAL] Transação original não encontrada - ReferenceId: {OriginalReference}", originalReference);
            throw new DomainException($"Transação original não encontrada: {originalReference}");
        }

        if (originalTransaction.Status != TransactionStatus.Success)
        {
            _logger.Warning("[REVERSAL] Não é possível reverter transação com status: {Status}", originalTransaction.Status);
            throw new DomainException($"Não é possível reverter transação com status: {originalTransaction.Status}");
        }

        var originalType = (TransactionTypeEnum)originalTransaction.TransactionTypeId;

        switch (originalType)
        {
            case TransactionTypeEnum.Credit:
                account.Debit(originalTransaction.Amount);
                break;

            case TransactionTypeEnum.Debit:
                account.Credit(originalTransaction.Amount);
                break;

            default:
                _logger.Error("[REVERSAL] Tipo de transação não pode ser revertido: {Type}", originalType);
                throw new DomainException($"Tipo de transação não pode ser revertido: {originalType}");
        }

        originalTransaction.MarkAsReversed();
        _uow.Transactions.Update(originalTransaction);
    }

    private async Task ExecuteTransferAsync(
        Account sourceAccount,
        CreateTransactionCommand command,
        Money money,
        CancellationToken cancellationToken)
    {
        var destinationAccountId = GetMetadataValueAsGuid(command.Metadata, "destination_account_id",
            "O campo 'destination_account_id' é obrigatório para transfer");

        if (destinationAccountId == sourceAccount.Id)
        {
            _logger.Warning("[TRANSFER] Não é possível transferir para a mesma conta - AccountId: {AccountId}", sourceAccount.Id);
            throw new DomainException("Não é possível transferir para a mesma conta");
        }

        var destinationAccount = await _uow.Accounts.GetByIdAsync(destinationAccountId, cancellationToken);
        if (destinationAccount == null)
        {
            _logger.Error("[TRANSFER] Conta de destino não encontrada - DestinationAccountId: {DestinationAccountId}", destinationAccountId);
            throw new DomainException($"Conta de destino não encontrada: {destinationAccountId}");
        }

        ValidateSameCurrency(sourceAccount, destinationAccount);

        sourceAccount.Debit(money);
        destinationAccount.Credit(money);

        _uow.Accounts.Update(destinationAccount);

        _logger.Information("[TRANSFER] Transferência realizada: {Amount} de {SourceId} para {DestinationId}",
            money, sourceAccount.Id, destinationAccount.Id);
    }

    private async Task SaveTransactionAsync(
        Transaction transaction,
        Account account,
        Dictionary<string, string>? metadata,
        CancellationToken cancellationToken)
    {
        await _uow.Transactions.AddAsync(transaction, cancellationToken);
        _uow.Accounts.Update(account);

        var eventType = transaction.Status == TransactionStatus.Success ? "completed" : "failed";
        var eventData = metadata != null ? JsonSerializer.Serialize(metadata) : null;
        var transactionEvent = TransactionEvent.Create(transaction.Id, eventType, eventData);

        await _uow.TransactionEvents.AddAsync(transactionEvent, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.Information("[EVENT] Evento de transação registrado - TransactionId: {TransactionId}, EventType: {EventType}", transaction.Id, eventType);
    }

    private static TransactionTypeEnum ParseTransactionType(string operation)
    {
        return operation.ToLowerInvariant() switch
        {
            "credit" => TransactionTypeEnum.Credit,
            "debit" => TransactionTypeEnum.Debit,
            "reserve" => TransactionTypeEnum.Reserve,
            "capture" => TransactionTypeEnum.Capture,
            "reversal" => TransactionTypeEnum.Reversal,
            "transfer" => TransactionTypeEnum.Transfer,
            _ => throw new DomainException($"Operação inválida: {operation}")
        };
    }

    private static void ValidateSameCurrency(Account source, Account destination)
    {
        if (!source.Balance.Currency.Equals(destination.Balance.Currency))
        {
            throw new DomainException(
                $"Moedas diferentes: {source.Balance.Currency.Code} ? {destination.Balance.Currency.Code}");
        }
    }

    private static string GetMetadataValue(Dictionary<string, string>? metadata, string key, string errorMessage)
    {
        if (metadata == null || !metadata.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(errorMessage);
        }
        return value;
    }

    private static Guid GetMetadataValueAsGuid(Dictionary<string, string>? metadata, string key, string errorMessage)
    {
        var value = GetMetadataValue(metadata, key, errorMessage);
        if (!Guid.TryParse(value, out var guid))
        {
            throw new DomainException($"Valor inválido para {key}: {value}");
        }
        return guid;
    }
}
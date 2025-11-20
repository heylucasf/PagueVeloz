using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Transactions.Commands;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;

namespace PV.Application.UseCases.Transactions;

public class CreateTransactionUseCase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CreateTransactionUseCase> _logger;
    private const int MaxRetries = 3;
    private const int BaseBackoffMs = 200;

    public CreateTransactionUseCase(IUnitOfWork uow, ILogger<CreateTransactionUseCase> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<TransactionResultUseCase> ExecuteAsync(CreateTransactionCommand command, CancellationToken ct)
    {
        var existingTransaction = await _uow.Transactions.GetByReferenceIdAsync(command.ReferenceId, ct);
        if (existingTransaction != null)
        {
            _logger.LogInformation("Transação duplicada detectada: {ReferenceId}", command.ReferenceId);
            var existingAccount = await _uow.Accounts.GetByIdAsync(existingTransaction.AccountId, ct);
            return TransactionResultUseCase.FromTransaction(existingTransaction, existingAccount);
        }

        return await ProcessTransactionWithRetry(command, ct);
    }

    private async Task<TransactionResultUseCase> ProcessTransactionWithRetry(CreateTransactionCommand command, CancellationToken ct)
    {
        for (int attempt = 1; attempt <= MaxRetries; attempt++)
        {
            try
            {
                return await ProcessTransaction(command, ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (attempt >= MaxRetries)
                {
                    _logger.LogError("Falha de concorrência após {Attempts} tentativas", MaxRetries);
                    throw new DomainException("Erro de concorrência. Por favor, tente novamente.");
                }

                var delay = BaseBackoffMs * (int)Math.Pow(2, attempt - 1);
                _logger.LogWarning("Tentativa {Attempt}/{MaxRetries} - Aguardando {Delay}ms", attempt, MaxRetries, delay);
                await Task.Delay(delay, ct);
            }
        }

        throw new DomainException("Erro inesperado ao processar transação");
    }

    private async Task<TransactionResultUseCase> ProcessTransaction(CreateTransactionCommand command, CancellationToken ct)
    {
        await _uow.BeginTransactionAsync(ct);

        try
        {
            var account = await GetAccountAsync(command.AccountId, ct);
            var money = Money.Create(command.Amount, Currency.FromCode(command.Currency));
            var transactionType = ParseTransactionType(command.Operation);

            var transaction = await ExecuteTransactionOperation(account, command, money, transactionType, ct);

            await SaveTransactionAsync(transaction, account, command.Metadata, ct);
            await _uow.CommitAsync(ct);

            _logger.LogInformation("Transação processada com sucesso: {TransactionId} - {Status}",
                transaction.Id, transaction.Status);

            return TransactionResultUseCase.FromTransaction(transaction, account);
        }
        catch (Exception)
        {
            await _uow.RollbackAsync(ct);
            throw;
        }
    }

    private async Task<Account> GetAccountAsync(Guid accountId, CancellationToken ct)
    {
        var account = await _uow.Accounts.GetByIdAsync(accountId, ct);
        if (account == null)
        {
            throw new DomainException($"Conta não encontrada: {accountId}");
        }
        return account;
    }

    private async Task<Transaction> ExecuteTransactionOperation(
        Account account,
        CreateTransactionCommand command,
        Money money,
        TransactionTypeEnum type,
        CancellationToken ct)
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
                    await ExecuteReversalAsync(account, command, ct);
                    break;

                case TransactionTypeEnum.Transfer:
                    await ExecuteTransferAsync(account, command, money, ct);
                    break;

                default:
                    throw new DomainException($"Tipo de transação não suportado: {type}");
            }

            transaction.MarkAsSuccess();
        }
        catch (DomainException ex)
        {
            transaction.MarkAsFailed(ex.Message);
            _logger.LogWarning("Transação falhou: {Message}", ex.Message);
        }

        return transaction;
    }

    private async Task ExecuteReversalAsync(Account account, CreateTransactionCommand command, CancellationToken ct)
    {
        var originalReference = GetMetadataValue(command.Metadata, "original_reference",
            "O campo 'original_reference' é obrigatório para reversal");

        var originalTransaction = await _uow.Transactions.GetByReferenceIdAsync(originalReference, ct);
        if (originalTransaction == null)
        {
            throw new DomainException($"Transação original não encontrada: {originalReference}");
        }

        if (originalTransaction.Status != TransactionStatus.Success)
        {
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
                throw new DomainException($"Tipo de transação não pode ser revertido: {originalType}");
        }

        originalTransaction.MarkAsReversed();
        _uow.Transactions.Update(originalTransaction);
    }

    private async Task ExecuteTransferAsync(
        Account sourceAccount,
        CreateTransactionCommand command,
        Money money,
        CancellationToken ct)
    {
        var destinationAccountId = GetMetadataValueAsGuid(command.Metadata, "destination_account_id",
            "O campo 'destination_account_id' é obrigatório para transfer");

        if (destinationAccountId == sourceAccount.Id)
        {
            throw new DomainException("Não é possível transferir para a mesma conta");
        }

        var destinationAccount = await _uow.Accounts.GetByIdAsync(destinationAccountId, ct);
        if (destinationAccount == null)
        {
            throw new DomainException($"Conta de destino não encontrada: {destinationAccountId}");
        }

        ValidateSameCurrency(sourceAccount, destinationAccount);

        sourceAccount.Debit(money);
        destinationAccount.Credit(money);

        _uow.Accounts.Update(destinationAccount);

        _logger.LogInformation("Transferência realizada: {Amount} de {SourceId} para {DestinationId}",
            money, sourceAccount.Id, destinationAccount.Id);
    }

    private async Task SaveTransactionAsync(
        Transaction transaction,
        Account account,
        Dictionary<string, string>? metadata,
        CancellationToken ct)
    {
        await _uow.Transactions.AddAsync(transaction, ct);
        _uow.Accounts.Update(account);

        var eventType = transaction.Status == TransactionStatus.Success ? "completed" : "failed";
        var eventData = metadata != null ? JsonSerializer.Serialize(metadata) : null;
        var transactionEvent = TransactionEvent.Create(transaction.Id, eventType, eventData);

        await _uow.TransactionEvents.AddAsync(transactionEvent, ct);
        await _uow.SaveChangesAsync(ct);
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
                $"Moedas diferentes: {source.Balance.Currency.Code} → {destination.Balance.Currency.Code}");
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
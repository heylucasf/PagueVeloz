using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Accounts.Commands;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;

namespace PV.Application.UseCases.Accounts;

public class CreateAccountUseCase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CreateAccountUseCase> _logger;

    public CreateAccountUseCase(IUnitOfWork uow, ILogger<CreateAccountUseCase> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<AccountResult> ExecuteAsync(CreateAccountCommand command, CancellationToken cancellationToken)
    {
        var client = await _uow.Clients.GetByIdAsync(command.ClientId, cancellationToken);
        if (client == null)
        {
            throw new DomainException($"Cliente não encontrado: {command.ClientId}");
        }

        var currency = Currency.FromCode(command.Currency);
        var initialBalance = Money.Create(command.InitialBalance, currency);
        var creditLimit = Money.Create(command.CreditLimit, currency);

        var account = Account.Create(command.ClientId, initialBalance, creditLimit);

        await _uow.Accounts.AddAsync(account, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Conta criada: {AccountId} para Cliente: {ClientId}", 
            account.Id, command.ClientId);

        return AccountResult.FromAccount(account);
    }
}

public record AccountResult
{
    public Guid Id { get; init; }
    public Guid ClientId { get; init; }
    public decimal Balance { get; init; }
    public decimal ReservedBalance { get; init; }
    public decimal CreditLimit { get; init; }
    public decimal AvailableBalance { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }

    public static AccountResult FromAccount(Account account)
    {
        return new AccountResult
        {
            Id = account.Id,
            ClientId = account.ClientId,
            Balance = account.Balance.Amount,
            ReservedBalance = account.ReservedBalance.Amount,
            CreditLimit = account.CreditLimit.Amount,
            AvailableBalance = account.GetAvailableBalance().Amount,
            Currency = account.Balance.Currency.Code,
            Status = account.Status.ToString().ToLowerInvariant(),
            CreatedAt = account.CreatedAt
        };
    }
}
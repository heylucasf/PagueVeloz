using MediatR;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Commands;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Serilog;

namespace PV.Application.UseCases.Accounts.Handles;

public class CreateAccountHandle : IRequestHandler<CreateAccountCommand, AccountResponseDto>
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger _logger;

    public CreateAccountHandle(IUnitOfWork uow, ILogger logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<AccountResponseDto> Handle(CreateAccountCommand command, CancellationToken cancellationToken)
    {
        var currency = Currency.FromCode(command.Currency);
        var initialBalance = Money.Create(command.InitialBalance, currency);
        var creditLimit = Money.Create(command.CreditLimit, currency);

        var account = Account.Create(command.ClientId, initialBalance, creditLimit);

        await _uow.Accounts.AddAsync(account, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.Information("[ACCOUNT] Conta criada: {AccountId} para Cliente: {ClientId}", account.Id, command.ClientId);

        return AccountResponseDto.FromAccount(account);
    }
}
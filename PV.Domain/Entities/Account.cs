using PV.Domain.Enums;
using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;
using System.Xml.Linq;

namespace PV.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; }
    public Guid ClientId { get; private set; }
    public Money Balance { get; private set; }
    public Money ReservedBalance { get; private set; }
    public Money CreditLimit { get; private set; }
    public AccountStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public byte[]? RowVersion { get; private set; }
    public Client? Client { get; private set; }
    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

    private Account() { }

    private Account(Guid clientId, Money initialBalance, Money creditLimit)
    {
        Id = Guid.NewGuid();
        ClientId = clientId;
        Balance = initialBalance;
        ReservedBalance = Money.Zero(initialBalance.Currency);
        CreditLimit = creditLimit;
        Status = AccountStatus.Active;
        CreatedAt = DateTime.UtcNow;
    }

    public static Account Create(Guid clientId, Money initialBalance, Money creditLimit)
    {
        if (clientId == Guid.Empty)
            throw new DomainException("ClientId não pode ser vazio");

        if (initialBalance.Amount < 0)
            throw new DomainException("Saldo inicial não pode ser negativo");

        if (creditLimit.Amount < 0)
            throw new DomainException("Limite de crédito não pode ser negativo");

        return new Account(clientId, initialBalance, creditLimit);
    }

    public void Update(AccountStatus newStatus)
    {
        if (Status == newStatus)
            throw new DomainException($"Conta já está com o status '{newStatus}'.");

        Status = newStatus;
    }

    public void Delete()
    {
        if (IsDeleted)
            throw new DomainException("Conta já está deletada");
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    public void Restore()
    {
        if (!IsDeleted)
            throw new DomainException("Conta não está deletada");
        IsDeleted = false;
        DeletedAt = null;
    }

    public void Credit(Money amount)
    {
        ValidateActiveStatus();
        ValidatePositiveAmount(amount);
        Balance = Balance.Add(amount);
    }

    public void Debit(Money amount)
    {
        ValidateActiveStatus();
        ValidatePositiveAmount(amount);

        var availableBalance = Balance.Add(CreditLimit);
        if (!availableBalance.IsGreaterThanOrEqual(amount))
            throw new InsufficientBalanceException($"Saldo disponível: {availableBalance}, valor solicitado: {amount}");

        Balance = Balance.Subtract(amount);
    }

    public void Reserve(Money amount)
    {
        ValidateActiveStatus();
        ValidatePositiveAmount(amount);

        if (!Balance.IsGreaterThanOrEqual(amount))
            throw new InsufficientBalanceException($"Saldo insuficiente para reserva. Disponível: {Balance}, solicitado: {amount}");

        Balance = Balance.Subtract(amount);
        ReservedBalance = ReservedBalance.Add(amount);
    }

    public void Capture(Money amount)
    {
        ValidateActiveStatus();
        ValidatePositiveAmount(amount);

        if (!ReservedBalance.IsGreaterThanOrEqual(amount))
            throw new InsufficientBalanceException($"Saldo reservado insuficiente. Disponível: {ReservedBalance}, solicitado: {amount}");

        ReservedBalance = ReservedBalance.Subtract(amount);
    }

    public void ReleaseReserve(Money amount)
    {
        ValidateActiveStatus();
        ValidatePositiveAmount(amount);

        if (!ReservedBalance.IsGreaterThanOrEqual(amount))
            throw new DomainException($"Valor a liberar ({amount}) maior que saldo reservado ({ReservedBalance})");

        ReservedBalance = ReservedBalance.Subtract(amount);
        Balance = Balance.Add(amount);
    }

    public void Activate()
    {
        if (Status == AccountStatus.Active)
            throw new DomainException("Conta já está ativa");
        Status = AccountStatus.Active;
    }

    public void Deactivate()
    {
        if (Status == AccountStatus.Inactive)
            throw new DomainException("Conta já está inativa");
        Status = AccountStatus.Inactive;
    }

    public void Block()
    {
        if (Status == AccountStatus.Blocked)
            throw new DomainException("Conta já está bloqueada");
        Status = AccountStatus.Blocked;
    }

    public void Close()
    {
        if (Balance.Amount > 0 || ReservedBalance.Amount > 0)
            throw new DomainException("Não é possível fechar conta com saldo ou reserva");
        Status = AccountStatus.Closed;
    }

    public Money GetAvailableBalance() => Balance.Subtract(ReservedBalance);

    private void ValidateActiveStatus()
    {
        if (Status != AccountStatus.Active)
            throw new AccountInactiveException($"Conta está {Status}");
    }

    private void ValidatePositiveAmount(Money amount)
    {
        if (amount.Amount <= 0)
            throw new DomainException("Valor deve ser maior que zero");
    }
}
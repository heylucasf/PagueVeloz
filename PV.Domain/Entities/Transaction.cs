using PV.Domain.Enums;
using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;

namespace PV.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public string ReferenceId { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }
    public int TransactionTypeId { get; private set; }
    public Money Amount { get; private set; } = null!;
    public TransactionStatus Status { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public int Retrys { get; set; }
    public Account Account { get; private set; } = null!;
    public TransactionType TransactionType { get; private set; } = null!;
    public ICollection<TransactionEvent> TransactionEvents { get; private set; } = new List<TransactionEvent>();

    private Transaction() { }

    private Transaction(string referenceId, Guid accountId, int transactionTypeId, Money amount)
    {
        Id = Guid.NewGuid();
        ReferenceId = referenceId;
        AccountId = accountId;
        TransactionTypeId = transactionTypeId;
        Amount = amount;
        Status = TransactionStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public static Transaction Create(string referenceId, Guid accountId, int transactionTypeId, Money amount)
    {
        if (string.IsNullOrWhiteSpace(referenceId))
            throw new DomainException("ReferenceId é obrigatório");

        if (accountId == Guid.Empty)
            throw new DomainException("AccountId não pode ser vazio");

        if (amount.Amount <= 0)
            throw new DomainException("Valor deve ser maior que zero");

        return new Transaction(referenceId, accountId, transactionTypeId, amount);
    }

    public void MarkAsSuccess()
    {
        if (Status != TransactionStatus.Pending)
            throw new DomainException($"Transação já está {Status}");
        Status = TransactionStatus.Success;
    }

    public void MarkAsFailed(string errorMessage)
    {
        if (Status != TransactionStatus.Pending)
            throw new DomainException($"Transação já está {Status}");
        Status = TransactionStatus.Failed;
        ErrorMessage = errorMessage;
    }

    public void MarkAsReversed()
    {
        if (Status == TransactionStatus.Reversed)
            throw new DomainException("Transação já está revertida");
        Status = TransactionStatus.Reversed;
    }
}
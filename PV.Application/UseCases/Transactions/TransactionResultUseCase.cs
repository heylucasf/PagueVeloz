using PV.Domain.Entities;

namespace PV.Application.UseCases.Transactions;

public record TransactionResultUseCase
{
    public Guid TransactionId { get; init; }
    public string ReferenceId { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public decimal Balance { get; init; }
    public decimal ReservedBalance { get; init; }
    public decimal AvailableBalance { get; init; }
    public string Currency { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
    public string? ErrorMessage { get; init; }

    public static TransactionResultUseCase FromTransaction(Transaction transaction, Account? account)
    {
        return new TransactionResultUseCase
        {
            TransactionId = transaction.Id,
            ReferenceId = transaction.ReferenceId,
            Status = transaction.Status.ToString().ToLowerInvariant(),
            Balance = account?.Balance.Amount ?? 0,
            ReservedBalance = account?.ReservedBalance.Amount ?? 0,
            AvailableBalance = account?.GetAvailableBalance().Amount ?? 0,
            Currency = account?.Balance.Currency.Code ?? string.Empty,
            Timestamp = transaction.CreatedAt,
            ErrorMessage = transaction.ErrorMessage
        };
    }
}
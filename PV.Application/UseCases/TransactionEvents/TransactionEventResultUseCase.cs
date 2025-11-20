using PV.Domain.Entities;

namespace PV.Application.UseCases.TransactionEvents;

public record TransactionEventResultUseCase
{
    public Guid Id { get; init; }
    public Guid TransactionId { get; init; }
    public string EventType { get; init; } = string.Empty;
    public string? EventData { get; init; }
    public DateTime CreatedAt { get; init; }

    public static TransactionEventResultUseCase FromTransactionEvent(TransactionEvent transactionEvent)
    {
        return new TransactionEventResultUseCase
        {
            Id = transactionEvent.Id,
            TransactionId = transactionEvent.TransactionId,
            EventType = transactionEvent.EventType,
            EventData = transactionEvent.EventData,
            CreatedAt = transactionEvent.CreatedAt
        };
    }
}
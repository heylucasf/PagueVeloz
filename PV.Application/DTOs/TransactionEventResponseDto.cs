using PV.Domain.Entities;

namespace PV.Application.DTOs;

public record TransactionEventResponseDto
{
    public Guid Id { get; init; }
    public Guid TransactionId { get; init; }
    public string EventType { get; init; } = string.Empty;
    public string? EventData { get; init; }
    public DateTime CreatedAt { get; init; }

    public static TransactionEventResponseDto FromTransactionEvent(TransactionEvent transactionEvent)
    {
        return new TransactionEventResponseDto
        {
            Id = transactionEvent.Id,
            TransactionId = transactionEvent.TransactionId,
            EventType = transactionEvent.EventType,
            EventData = transactionEvent.EventData,
            CreatedAt = transactionEvent.CreatedAt
        };
    }
}
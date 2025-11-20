using PV.Domain.Exceptions;

namespace PV.Domain.Entities;

public class TransactionEvent
{
    public Guid Id { get; private set; }
    public Guid TransactionId { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string? EventData { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Transaction Transaction { get; private set; } = null!;
    private TransactionEvent() { }

    private TransactionEvent(Guid transactionId, string eventType, string? eventData)
    {
        Id = Guid.NewGuid();
        TransactionId = transactionId;
        EventType = eventType;
        EventData = eventData;
        CreatedAt = DateTime.UtcNow;
    }

    public static TransactionEvent Create(Guid transactionId, string eventType, string? eventData = null)
    {
        if (transactionId == Guid.Empty)
            throw new DomainException("TransactionId não pode ser vazio");

        if (string.IsNullOrWhiteSpace(eventType))
            throw new DomainException("EventType é obrigatório");

        return new TransactionEvent(transactionId, eventType, eventData);
    }
}
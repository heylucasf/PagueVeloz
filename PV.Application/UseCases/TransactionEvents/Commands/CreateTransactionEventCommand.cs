namespace PV.Application.UseCases.TransactionEvents.Commands;

public record CreateTransactionEventCommand
{
    public Guid TransactionId { get; init; }
    public string EventType { get; init; } = string.Empty;
    public string? EventData { get; init; }
}
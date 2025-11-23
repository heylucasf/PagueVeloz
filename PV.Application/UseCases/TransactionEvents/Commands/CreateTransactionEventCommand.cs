using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.TransactionEvents.Commands;

public record CreateTransactionEventCommand : IRequest<TransactionEventResponseDto>
{
    public Guid TransactionId { get; init; }
    public string EventType { get; init; } = string.Empty;
    public string? EventData { get; init; }
}
using Microsoft.Extensions.Logging;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.TransactionEvents;

public class GetTransactionEventsByTransactionIdUseCase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<GetTransactionEventsByTransactionIdUseCase> _logger;

    public GetTransactionEventsByTransactionIdUseCase(IUnitOfWork uow, ILogger<GetTransactionEventsByTransactionIdUseCase> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<IEnumerable<TransactionEventResultUseCase>> ExecuteAsync(Guid transactionId, CancellationToken ct)
    {
        var events = await _uow.TransactionEvents.GetByTransactionIdAsync(transactionId, ct);
        
        _logger.LogInformation("Buscando eventos da transação: {TransactionId} - {Count} eventos encontrados", 
            transactionId, events.Count());

        return events.Select(TransactionEventResultUseCase.FromTransactionEvent);
    }
}
using PV.Domain.Entities;

namespace PV.Domain.Interfaces;

public interface ITransactionEventsRepository
{
    Task<TransactionEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<TransactionEvent>> GetByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken);
    Task AddAsync(TransactionEvent transactionEvent, CancellationToken cancellationToken);
    void Remove(TransactionEvent transactionEvent);
}

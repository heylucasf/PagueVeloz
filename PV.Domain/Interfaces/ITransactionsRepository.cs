using PV.Domain.Entities;

namespace PV.Domain.Interfaces;

public interface ITransactionsRepository
{
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Transaction?> GetByReferenceIdAsync(string referenceId, CancellationToken cancellationToken);
    Task<IEnumerable<Transaction>> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken);
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken);
    void Update(Transaction transaction);
    void Remove(Transaction transaction);
}
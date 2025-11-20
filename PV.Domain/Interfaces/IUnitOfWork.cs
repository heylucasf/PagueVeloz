namespace PV.Domain.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IClientsRepository Clients { get; }
    IAccountsRepository Accounts { get; }
    ITransactionsRepository Transactions { get; }
    ITransactionEventsRepository TransactionEvents { get; }
    
    Task BeginTransactionAsync(CancellationToken ct);
    Task CommitAsync(CancellationToken ct);
    Task RollbackAsync(CancellationToken ct);
    Task<int> SaveChangesAsync(CancellationToken ct);
}
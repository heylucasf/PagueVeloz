namespace PV.Domain.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IClientsRepository Clients { get; }
    IAccountsRepository Accounts { get; }
    ITransactionsRepository Transactions { get; }
    ITransactionEventsRepository TransactionEvents { get; }
    
    Task BeginTransactionAsync(CancellationToken cancellationToken);
    Task CommitAsync(CancellationToken cancellationToken);
    Task RollbackAsync(CancellationToken cancellationToken);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
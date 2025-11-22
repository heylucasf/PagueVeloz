using Microsoft.EntityFrameworkCore.Storage;
using PV.Domain.Interfaces;
using PV.Infrastructure.Data;

namespace PV.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(
        AppDbContext context,
        IClientsRepository clients,
        IAccountsRepository accounts,
        ITransactionsRepository transactions,
        ITransactionEventsRepository transactionEvents)
    {
        _context = context;
        Clients = clients;
        Accounts = accounts;
        Transactions = transactions;
        TransactionEvents = transactionEvents;
    }

    public IClientsRepository Clients { get; }
    public IAccountsRepository Accounts { get; }
    public ITransactionsRepository Transactions { get; }
    public ITransactionEventsRepository TransactionEvents { get; }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitAsync(CancellationToken cancellationToken)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
        }
        await _context.DisposeAsync();
    }
}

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

    public async Task BeginTransactionAsync(CancellationToken ct)
    {
        _transaction = await _context.Database.BeginTransactionAsync(ct);
    }

    public async Task CommitAsync(CancellationToken ct)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync(CancellationToken ct)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct)
    {
        return await _context.SaveChangesAsync(ct);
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

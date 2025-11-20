using Microsoft.EntityFrameworkCore;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Infrastructure.Data;

namespace PV.Infrastructure.Repositories;

public class TransactionsRepository : ITransactionsRepository
{
    private readonly AppDbContext _context;

    public TransactionsRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(Transaction entity, CancellationToken cancellationToken)
    {
        await _context.Transactions.AddAsync(entity, cancellationToken);
    }

    public async Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Transaction?> GetByReferenceIdAsync(string referenceId, CancellationToken cancellationToken)
    {
        return await _context.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.ReferenceId == referenceId, cancellationToken);
    }

    public async Task<IEnumerable<Transaction>> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken)
    {
        return await _context.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public void Update(Transaction entity)
    {
        _context.Transactions.Update(entity);
    }

    public void Remove(Transaction entity)
    {
        _context.Transactions.Remove(entity);
    }
}

using Microsoft.EntityFrameworkCore;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Infrastructure.Data;

namespace PV.Infrastructure.Repositories;

public class AccountsRepository : IAccountsRepository
{
    private readonly AppDbContext _context;

    public AccountsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Account entity, CancellationToken cancellationToken)
    {
        await _context.Accounts.AddAsync(entity, cancellationToken);
    }

    public async Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Account?> GetByIdWithTransactionsAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Accounts
            .AsNoTracking()
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Account>> GetByClientIdAsync(Guid clientId, CancellationToken cancellationToken)
    {
        return await _context.Accounts
            .AsNoTracking()
            .Where(a => a.ClientId == clientId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Account>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Accounts.AsNoTracking().ToListAsync(cancellationToken);
    }

    public void Remove(Account entity)
    {
        _context.Accounts.Remove(entity);
    }

    public void Update(Account entity)
    {
        _context.Accounts.Update(entity);
    }
}

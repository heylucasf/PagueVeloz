using Microsoft.EntityFrameworkCore;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Infrastructure.Data;

namespace PV.Infrastructure.Repositories;

public class TransactionEventsRepository : ITransactionEventsRepository
{
    private readonly AppDbContext _context;

    public TransactionEventsRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(TransactionEvent entity, CancellationToken cancellationToken)
    {
        await _context.TransactionEvents.AddAsync(entity, cancellationToken);
    }

    public async Task<TransactionEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.TransactionEvents.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<TransactionEvent>> GetByTransactionIdAsync(Guid transactionId, CancellationToken cancellationToken)
    {
        return await _context.TransactionEvents
            .AsNoTracking()
            .Where(e => e.TransactionId == transactionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<TransactionEvent>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.TransactionEvents.AsNoTracking().ToListAsync(cancellationToken);
    }

    public void Remove(TransactionEvent entity)
    {
        _context.TransactionEvents.Remove(entity);
    }

    public void Update(TransactionEvent entity)
    {
        _context.TransactionEvents.Update(entity);
    }
}
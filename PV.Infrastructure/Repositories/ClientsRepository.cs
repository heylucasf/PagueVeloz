using Microsoft.EntityFrameworkCore;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Infrastructure.Data;

namespace PV.Infrastructure.Repositories;

public class ClientsRepository : IClientsRepository
{
    private readonly AppDbContext _context;

    public ClientsRepository(AppDbContext context) 
    {  
        _context = context; 
    }

    public async Task AddAsync(Client entity, CancellationToken cancellationToken)
    {
        await _context.Clients.AddAsync(entity, cancellationToken);
    }

    public async Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Client?> GetByIdForUpdateDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Client?> GetByDocumentAsync(string document, CancellationToken cancellationToken)
    {
        return await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Document.Value == document, cancellationToken);
    }

    public async Task<IEnumerable<Client>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Clients.AsNoTracking().ToListAsync(cancellationToken);
    }

    public void Update(Client entity)
    {
        _context.Clients.Update(entity);
    }
}
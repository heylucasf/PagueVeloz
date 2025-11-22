using PV.Domain.Entities;

namespace PV.Domain.Interfaces;

public interface IClientsRepository
{
    Task<IEnumerable<Client>> GetAllAsync(CancellationToken cancellationToken);
    Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Client?> GetByIdForUpdateDeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<Client?> GetByDocumentAsync(string document, CancellationToken cancellationToken);
    Task AddAsync(Client client, CancellationToken cancellationToken);
    void Update(Client client);
    //void Remove(Client client);
}
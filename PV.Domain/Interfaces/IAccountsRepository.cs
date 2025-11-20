using PV.Domain.Entities;

namespace PV.Domain.Interfaces
{
    public interface IAccountsRepository
    {
        Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IEnumerable<Account>> GetByClientIdAsync(Guid clientId, CancellationToken cancellationToken);
        Task AddAsync(Account account, CancellationToken cancellationToken);
        void Update(Account account);
        void Remove(Account account);
    }
}

using Microsoft.Extensions.Logging;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts
{
    public class RestoreAccountUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RestoreAccountUseCase> _logger;

        public RestoreAccountUseCase(IUnitOfWork unitOfWork, ILogger<RestoreAccountUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            var account = await _unitOfWork.Accounts.GetByIdForUpdateDeleteAsync(id, cancellationToken);
            if (account == null)
                throw new KeyNotFoundException("Conta não encontrada");

            account.Restore();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

using Microsoft.Extensions.Logging;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts
{
    public class DeleteAccountUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteAccountUseCase> _logger;
        public DeleteAccountUseCase(IUnitOfWork unitOfWork, ILogger<DeleteAccountUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            var accountToDelete = await _unitOfWork.Accounts.GetByIdForUpdateDeleteAsync(id, cancellationToken);
            if (accountToDelete == null)
                throw new KeyNotFoundException($"Conta não encontrada: {id}");

            accountToDelete.Delete();
            _unitOfWork.Accounts.Update(accountToDelete);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Conta deletada: {AccountId}", accountToDelete.Id);
        }
    }
}

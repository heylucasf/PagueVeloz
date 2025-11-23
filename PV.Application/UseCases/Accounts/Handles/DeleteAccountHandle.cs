using MediatR;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class DeleteAccountHandle : IRequestHandler<DeleteAccountQuery, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;
        public DeleteAccountHandle(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<Unit> Handle(DeleteAccountQuery request, CancellationToken cancellationToken)
        {
            var accountToDelete = await _unitOfWork.Accounts.GetByIdForUpdateDeleteAsync(request.AccountId, cancellationToken);
            if (accountToDelete == null)
                throw new KeyNotFoundException($"Conta não encontrada: {request.AccountId}");

            accountToDelete.Delete();
            _unitOfWork.Accounts.Update(accountToDelete);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.Information("[ACCOUNT] Conta deletada - Id: {AccountId}", accountToDelete.Id);
            return Unit.Value;
        }
    }
}

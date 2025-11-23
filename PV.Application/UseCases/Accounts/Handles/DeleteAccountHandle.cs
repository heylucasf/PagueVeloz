using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Accounts.Queries;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class DeleteAccountHandle : IRequestHandler<DeleteAccountQuery, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteAccountHandle> _logger;
        public DeleteAccountHandle(IUnitOfWork unitOfWork, ILogger<DeleteAccountHandle> logger)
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
            return Unit.Value;
        }
    }
}

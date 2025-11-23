using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class RestoreAccountHandle : IRequestHandler<RestoreAccountQuery, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RestoreAccountHandle> _logger;

        public RestoreAccountHandle(IUnitOfWork unitOfWork, ILogger<RestoreAccountHandle> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Unit> Handle(RestoreAccountQuery request, CancellationToken cancellationToken)
        {
            var account = await _unitOfWork.Accounts.GetByIdForUpdateDeleteAsync(request.AccountId, cancellationToken);
            if (account == null)
                throw new KeyNotFoundException("Conta não encontrada");

            account.Restore();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}

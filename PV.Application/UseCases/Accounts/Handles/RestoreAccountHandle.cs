using MediatR;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class RestoreAccountHandle : IRequestHandler<RestoreAccountQuery, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public RestoreAccountHandle(IUnitOfWork unitOfWork, ILogger logger)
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
            _logger.Information("[ACCOUNT] Conta restaurada - Id: {AccountId}", account.Id);
            return Unit.Value;
        }
    }
}

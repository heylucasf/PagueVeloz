using Microsoft.Extensions.Logging;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts
{
    public class GetAccountByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAccountByIdUseCase> _logger;

        public GetAccountByIdUseCase(IUnitOfWork unitOfWork, ILogger<GetAccountByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<AccountResult?> ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            if (id == Guid.Empty) return null;

            var account = await _unitOfWork.Accounts.GetByIdAsync(id, cancellationToken);

            if (account == null) return null;
            
            return AccountResult.FromAccount(account);
        }
    }
}

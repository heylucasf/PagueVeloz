using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Clients;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts
{
    public class GetAllAccountsByClientIdUseCase
    {
        readonly IUnitOfWork _unitOfWork;
        readonly ILogger logger;
        public GetAllAccountsByClientIdUseCase(IUnitOfWork unitOfWork, ILogger<GetAllAccountsByClientIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            this.logger = logger;
        }

        public async Task<List<AccountResult>> ExecuteAsync(Guid clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("Iniciando busca por todas as contas do cliente com ID: {ClientId}", clientId);
            var accounts = await _unitOfWork.Accounts.GetByClientIdAsync(clientId, cancellationToken);
            logger.LogInformation("Busca concluída. Número de contas encontradas: {Count}", accounts.Count());
            return accounts.Select(AccountResult.FromAccount).ToList();
        }
    }
}

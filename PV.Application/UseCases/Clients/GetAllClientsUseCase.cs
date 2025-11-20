using Microsoft.Extensions.Logging;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients
{
    public class GetAllClientsUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllClientsUseCase> _logger;

        public GetAllClientsUseCase(IUnitOfWork unitOfWork, ILogger<GetAllClientsUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<ClientResult>> ExecuteAsync(CancellationToken cancellationToken)
        {
            var clients = await _unitOfWork.Clients.GetAllAsync(cancellationToken);
            return clients.Select(ClientResult.FromClient);
        }
    }
}

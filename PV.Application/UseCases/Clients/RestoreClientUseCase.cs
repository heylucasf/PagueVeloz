using Microsoft.Extensions.Logging;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients
{
    public class RestoreClientUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RestoreClientUseCase> _logger;

        public RestoreClientUseCase(IUnitOfWork unitOfWork, ILogger<RestoreClientUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            var client = await _unitOfWork.Clients.GetByIdForUpdateDeleteAsync(id, cancellationToken);
            if (client == null)
                throw new KeyNotFoundException("Cliente não encontrado");

            client.Restore();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

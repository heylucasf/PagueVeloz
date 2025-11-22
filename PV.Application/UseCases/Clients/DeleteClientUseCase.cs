using Microsoft.Extensions.Logging;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients
{
    public class DeleteClientUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteClientUseCase> _logger;

        public DeleteClientUseCase(IUnitOfWork unitOfWork, ILogger<DeleteClientUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task ExecuteAsync(Guid id, CancellationToken cancellationToken)
        {
            var client = await _unitOfWork.Clients.GetByIdForUpdateDeleteAsync(id, cancellationToken);
            if (client == null)
                throw new KeyNotFoundException($"Cliente não encontrado: {id}");

            client.Delete();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

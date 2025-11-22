using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Clients.Commands;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients
{
    public class UpdateClientUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateClientUseCase> _logger;

        public UpdateClientUseCase(IUnitOfWork unitOfWork, ILogger<UpdateClientUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task ExecuteAsync(Guid id, UpdateClientCommand command, CancellationToken cancellationToken)
        {
            var clientToUpdate = await _unitOfWork.Clients.GetByIdForUpdateDeleteAsync(id, cancellationToken);
            if (clientToUpdate == null)
                throw new KeyNotFoundException($"Cliente não encontrado: {id}");

            clientToUpdate.Update(command.Name, command.Document);

            _unitOfWork.Clients.Update(clientToUpdate);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Cliente atualizado: {ClientId}", clientToUpdate.Id);
        }
    }
}

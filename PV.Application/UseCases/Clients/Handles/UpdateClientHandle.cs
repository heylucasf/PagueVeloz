using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.DTOs;
using PV.Application.UseCases.Clients.Commands;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients.Handles
{
    public class UpdateClientHandle : IRequestHandler<UpdateClientCommand, ClientResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateClientHandle> _logger;

        public UpdateClientHandle(IUnitOfWork unitOfWork, ILogger<UpdateClientHandle> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ClientResponseDto> Handle(UpdateClientCommand command, CancellationToken cancellationToken)
        {
            var clientToUpdate = await _unitOfWork.Clients.GetByIdForUpdateDeleteAsync(command.Id, cancellationToken);
            if (clientToUpdate == null)
                throw new KeyNotFoundException($"Cliente não encontrado: {command.Id}");

            clientToUpdate.Update(command.Name, command.Document);

            _unitOfWork.Clients.Update(clientToUpdate);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Cliente atualizado: {ClientId}", clientToUpdate.Id);

            return ClientResponseDto.FromClient(clientToUpdate);
        }
    }
}

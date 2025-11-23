using MediatR;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Clients.Handles
{
    public class RestoreClientHandle : IRequestHandler<RestoreClientQuery, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public RestoreClientHandle(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Unit> Handle(RestoreClientQuery request, CancellationToken cancellationToken)
        {
            var client = await _unitOfWork.Clients.GetByIdForUpdateDeleteAsync(request.Id, cancellationToken);
            if (client == null)
                throw new KeyNotFoundException("Cliente não encontrado");

            client.Restore();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.Information("[CLIENTE] Cliente restaurado com sucesso. {Client}", client.Id);

            return Unit.Value;
        }
    }
}

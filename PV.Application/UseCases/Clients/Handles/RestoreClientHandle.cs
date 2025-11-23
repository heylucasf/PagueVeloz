using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients.Handles
{
    public class RestoreClientHandle : IRequestHandler<RestoreClientQuery, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RestoreClientHandle> _logger;

        public RestoreClientHandle(IUnitOfWork unitOfWork, ILogger<RestoreClientHandle> logger)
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

            return Unit.Value;
        }
    }
}

using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients.Handles
{
    public class DeleteClientHandle : IRequestHandler<DeleteClientQuery, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteClientHandle> _logger;

        public DeleteClientHandle(IUnitOfWork unitOfWork, ILogger<DeleteClientHandle> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Unit> Handle(DeleteClientQuery request, CancellationToken cancellationToken)
        {
            var client = await _unitOfWork.Clients.GetByIdForUpdateDeleteAsync(request.Id, cancellationToken);
            if (client == null)
                throw new KeyNotFoundException($"Cliente não encontrado: {request.Id}");

            client.Delete();

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}

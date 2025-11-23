using MediatR;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Clients.Handles
{
    public class DeleteClientHandle : IRequestHandler<DeleteClientQuery, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public DeleteClientHandle(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Unit> Handle(DeleteClientQuery request, CancellationToken cancellationToken)
        {
            var client = await _unitOfWork.Clients.GetByIdForUpdateDeleteAsync(request.Id, cancellationToken);
            if (client == null)
            {
                Log.Warning("[CLIENT] Tentativa de exclus�o para cliente n�o encontrado - Id: {ClientId}", request.Id);
                throw new KeyNotFoundException($"Cliente n�o encontrado: {request.Id}");
            }

            client.Delete();
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            Log.Information("[CLIENT] Cliente exclu�do com sucesso - Id: {ClientId}", request.Id);
            return Unit.Value;
        }
    }
}

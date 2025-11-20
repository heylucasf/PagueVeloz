using Microsoft.Extensions.Logging;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients
{
    public class GetClientByDocumentUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetClientByDocumentUseCase> _logger;

        public GetClientByDocumentUseCase(IUnitOfWork unitOfWork, ILogger<GetClientByDocumentUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ClientResult?> ExecuteAsync(string document, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(document)) return null;

            var client = await _unitOfWork.Clients.GetByDocumentAsync(document, cancellationToken);
            if (client == null) return null;
            
            return ClientResult.FromClient(client);
        }
    }
}

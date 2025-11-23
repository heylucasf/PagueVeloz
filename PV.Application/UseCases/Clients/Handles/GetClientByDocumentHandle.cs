using MediatR;
using PV.Application.DTOs;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Clients.Handles
{
    public class GetClientByDocumentHandle : IRequestHandler<GetClientByDocumentQuery, ClientResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public GetClientByDocumentHandle(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ClientResponseDto?> Handle(GetClientByDocumentQuery document, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(document.Document))
            {
                Log.Warning("[CLIENT] Documento vazio recebido na consulta.");
                return null;
            }

            var client = await _unitOfWork.Clients.GetByDocumentAsync(document.Document, cancellationToken);
            if (client == null)
            {
                Log.Information("[CLIENT] Cliente n�o encontrado - Document: {Document}", document.Document);
                return null;
            }

            Log.Information("[CLIENT] Cliente encontrado - Id: {ClientId}, Document: {Document}", client.Id, document.Document);
            return ClientResponseDto.FromClient(client);
        }
    }
}

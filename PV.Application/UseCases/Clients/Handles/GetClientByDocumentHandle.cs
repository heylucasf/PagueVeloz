using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.DTOs;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Clients.Handles
{
    public class GetClientByDocumentHandle : IRequestHandler<GetClientByDocumentQuery, ClientResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetClientByDocumentHandle> _logger;

        public GetClientByDocumentHandle(IUnitOfWork unitOfWork, ILogger<GetClientByDocumentHandle> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ClientResponseDto?> Handle(GetClientByDocumentQuery document, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(document.Document)) return null;

            var client = await _unitOfWork.Clients.GetByDocumentAsync(document.Document, cancellationToken);
            if (client == null) return null;
            
            return ClientResponseDto.FromClient(client);
        }
    }
}

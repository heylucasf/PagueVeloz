using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Clients.Queries
{
    public class GetClientByDocumentQuery : IRequest<ClientResponseDto>
    {
        public string Document { get; }

        public GetClientByDocumentQuery(string document)
        {
            Document = document;
        }
    }
}

using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Clients.Queries
{
    public class GetAllClientsQuery : IRequest<IEnumerable<ClientResponseDto>>
    {
    }
}

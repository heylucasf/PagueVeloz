using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Accounts.Queries
{
    public class GetAllAccountsByClientIdQuery : IRequest<List<AccountResponseDto>>
    {
        public Guid ClientId { get; }
        public GetAllAccountsByClientIdQuery(Guid clientId)
        {
            ClientId = clientId;
        }
    }
}

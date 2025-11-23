using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Accounts.Queries
{
    public class GetAccountByIdQuery : IRequest<AccountResponseDto>
    {
        public Guid Id { get; }
        public GetAccountByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}

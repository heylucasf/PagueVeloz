using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Transactions.Queries
{
    public class GetTransactionByIdQuery : IRequest<TransactionResponseDto>
    {
        public Guid Id { get; }
        public GetTransactionByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}

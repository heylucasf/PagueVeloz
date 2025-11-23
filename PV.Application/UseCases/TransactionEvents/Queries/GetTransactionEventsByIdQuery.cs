using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.TransactionEvents.Queries
{
    public class GetTransactionEventsByIdQuery : IRequest<IEnumerable<TransactionEventResponseDto>>
    {
        public Guid TransactionId { get; }

        public GetTransactionEventsByIdQuery(Guid transactionId)
        {
            TransactionId = transactionId;
        }
    }
}

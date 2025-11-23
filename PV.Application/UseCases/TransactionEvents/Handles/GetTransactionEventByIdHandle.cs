using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.DTOs;
using PV.Application.UseCases.TransactionEvents.Queries;
using PV.Domain.Entities;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.TransactionEvents.Handles
{
    public class GetTransactionEventByIdHandle : IRequestHandler<GetTransactionEventsByIdQuery, IEnumerable<TransactionEventResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetTransactionEventByIdHandle> _logger;

        public GetTransactionEventByIdHandle(IUnitOfWork unitOfWork, ILogger<GetTransactionEventByIdHandle> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<TransactionEventResponseDto>?> Handle(GetTransactionEventsByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.TransactionId == Guid.Empty) return null;

            var transaction = await _unitOfWork.TransactionEvents.GetByTransactionIdAsync(request.TransactionId, cancellationToken);
            
            if(transaction == null) return null;

            return transaction.Select(TransactionEventResponseDto.FromTransactionEvent);

        }
    }
}

using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.DTOs;
using PV.Application.UseCases.Transactions.Queries;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Transactions.Handles
{
    public class GetTransactionByIdHandle : IRequestHandler<GetTransactionByIdQuery, TransactionResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetTransactionByIdHandle> _logger;
        public GetTransactionByIdHandle(IUnitOfWork unitOfWork, ILogger<GetTransactionByIdHandle> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<TransactionResponseDto> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.Id == Guid.Empty) return null;
            var transaction = await _unitOfWork.Transactions.GetByIdAsync(request.Id, cancellationToken);
            if (transaction == null) return null;

            var account = await _unitOfWork.Accounts.GetByIdAsync(transaction.AccountId, cancellationToken);
            return TransactionResponseDto.FromTransaction(transaction, account);
        }
    }
}
        

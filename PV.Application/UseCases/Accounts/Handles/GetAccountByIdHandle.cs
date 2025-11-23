using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class GetAccountByIdHandle : IRequestHandler<GetAccountByIdQuery, AccountResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAccountByIdHandle> _logger;

        public GetAccountByIdHandle(IUnitOfWork unitOfWork, ILogger<GetAccountByIdHandle> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<AccountResponseDto?> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.Id == Guid.Empty) return null;

            var account = await _unitOfWork.Accounts.GetByIdAsync(request.Id, cancellationToken);

            if (account == null) return null;
            
            return AccountResponseDto.FromAccount(account);
        }
    }
}

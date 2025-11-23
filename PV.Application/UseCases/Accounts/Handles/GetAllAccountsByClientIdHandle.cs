using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class GetAllAccountsByClientIdHandle : IRequestHandler<GetAllAccountsByClientIdQuery, List<AccountResponseDto>>
    {
        readonly IUnitOfWork _unitOfWork;
        readonly ILogger logger;
        public GetAllAccountsByClientIdHandle(IUnitOfWork unitOfWork, ILogger<GetAllAccountsByClientIdHandle> logger)
        {
            _unitOfWork = unitOfWork;
            this.logger = logger;
        }

        public async Task<List<AccountResponseDto>> Handle(GetAllAccountsByClientIdQuery request, CancellationToken cancellationToken)
        {
            var accounts = await _unitOfWork.Accounts.GetByClientIdAsync(request.ClientId, cancellationToken);
            return accounts.Select(AccountResponseDto.FromAccount).ToList();
        }
    }
}

using MediatR;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class GetAllAccountsByClientIdHandle : IRequestHandler<GetAllAccountsByClientIdQuery, List<AccountResponseDto>>
    {
        readonly IUnitOfWork _unitOfWork;
        readonly ILogger _logger;
        public GetAllAccountsByClientIdHandle(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<AccountResponseDto>> Handle(GetAllAccountsByClientIdQuery request, CancellationToken cancellationToken)
        {
            var accounts = await _unitOfWork.Accounts.GetByClientIdAsync(request.ClientId, cancellationToken);
            return accounts.Select(AccountResponseDto.FromAccount).ToList();
        }
    }
}

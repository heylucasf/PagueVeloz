using MediatR;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class GetAccountByIdHandle : IRequestHandler<GetAccountByIdQuery, AccountResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAccountByIdHandle(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AccountResponseDto?> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
        {
            if (request.Id == Guid.Empty)
            {
                Log.Warning("[ACCOUNT] Id vazio recebido na consulta.");
                return null;
            }

            var account = await _unitOfWork.Accounts.GetByIdAsync(request.Id, cancellationToken);

            if (account == null)
            {
                Log.Information("[ACCOUNT] Conta não encontrada - Id: {AccountId}", request.Id);
                return null;
            }

            Log.Information("[ACCOUNT] Conta encontrada - Id: {AccountId}", account.Id);
            return AccountResponseDto.FromAccount(account);
        }
    }
}

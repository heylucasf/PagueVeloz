using MediatR;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Commands;
using PV.Domain.Enums;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;
using Serilog;

namespace PV.Application.UseCases.Accounts.Handles
{
    public class UpdateAccountHandle : IRequestHandler<UpdateAccountCommand, AccountResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public UpdateAccountHandle(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<AccountResponseDto> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var existingAccount = await _unitOfWork.Accounts.GetByIdAsync(request.Id, cancellationToken);
            if (existingAccount == null)
                throw new KeyNotFoundException($"Conta não encontrada.");

            if(!Enum.TryParse<AccountStatus>(request.Status, out var newStatus))
                throw new DomainException($"Status inválido: {request.Status}");

            existingAccount.Update(newStatus);

            _unitOfWork.Accounts.Update(existingAccount);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.Information("[ACCOUNT] Conta atualizada - Id: {AccountId}", existingAccount.Id);

            return AccountResponseDto.FromAccount(existingAccount);
        }
    }
}

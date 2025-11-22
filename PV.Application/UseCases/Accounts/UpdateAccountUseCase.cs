using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Accounts.Commands;
using PV.Domain.Enums;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.Accounts
{
    public class UpdateAccountUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateAccountUseCase> _logger;

        public UpdateAccountUseCase(IUnitOfWork unitOfWork, ILogger<UpdateAccountUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task ExecuteAsync(Guid id, UpdateAccountCommand command, CancellationToken cancellationToken)
        {
            var existingAccount = await _unitOfWork.Accounts.GetByIdAsync(id, cancellationToken);
            if (existingAccount == null)
                throw new KeyNotFoundException($"Conta não encontrada.");

            if(!Enum.TryParse<AccountStatus>(command.Status, out var newStatus))
                throw new DomainException($"Status inválido: {command.Status}");

            existingAccount.Update(newStatus);

            _unitOfWork.Accounts.Update(existingAccount);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

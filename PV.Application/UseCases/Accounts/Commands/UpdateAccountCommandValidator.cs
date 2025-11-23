using FluentValidation;
using PV.Domain.Enums;

namespace PV.Application.UseCases.Accounts.Commands
{
    public class UpdateAccountCommandValidator : AbstractValidator<UpdateAccountCommand>
    {
        public UpdateAccountCommandValidator()
        {
            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status é obrigatório")
                .Must(status => Enum.TryParse<AccountStatus>(status, true, out _))
                .WithMessage("Status inválido. Valores permitidos: Active, Inactive, Blocked, Closed");
        }
    }
}

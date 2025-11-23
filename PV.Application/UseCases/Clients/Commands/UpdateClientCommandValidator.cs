using FluentValidation;

namespace PV.Application.UseCases.Clients.Commands
{
    public class UpdateClientCommandValidator : AbstractValidator<UpdateClientCommand>
    {
        public UpdateClientCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200).MinimumLength(3);
            RuleFor(x => x.Document).NotEmpty().MaximumLength(50).MinimumLength(11);
        }
    }
}

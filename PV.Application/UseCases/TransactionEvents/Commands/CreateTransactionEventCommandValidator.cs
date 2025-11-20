using FluentValidation;

namespace PV.Application.UseCases.TransactionEvents.Commands;

public class CreateTransactionEventCommandValidator : AbstractValidator<CreateTransactionEventCommand>
{
    public CreateTransactionEventCommandValidator()
    {
        RuleFor(x => x.TransactionId)
            .NotEmpty().WithMessage("TransactionId é obrigatório");

        RuleFor(x => x.EventType)
            .NotEmpty().WithMessage("EventType é obrigatório")
            .MaximumLength(50).WithMessage("EventType deve ter no máximo 50 caracteres");
    }
}
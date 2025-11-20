using FluentValidation;

namespace PV.Application.UseCases.Transactions.Commands;

public class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionCommandValidator()
    {
        RuleFor(x => x.ReferenceId)
            .NotEmpty().WithMessage("ReferenceId é obrigatório")
            .MaximumLength(50).WithMessage("ReferenceId deve ter no máximo 50 caracteres");

        RuleFor(x => x.AccountId)
            .NotEmpty().WithMessage("AccountId é obrigatório");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Valor deve ser maior que zero");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency é obrigatória")
            .Must(c => new[] { "BRL", "USD", "EUR" }.Contains(c.ToUpperInvariant()))
            .WithMessage("Moeda inválida. Valores aceitos: BRL, USD, EUR");

        RuleFor(x => x.Operation)
            .NotEmpty().WithMessage("Operation é obrigatória")
            .Must(o => new[] { "credit", "debit", "reserve", "capture", "reversal", "transfer" }
                .Contains(o.ToLowerInvariant()))
            .WithMessage("Operação inválida");
    }
}
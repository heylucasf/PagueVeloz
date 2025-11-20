using FluentValidation;

namespace PV.Application.UseCases.Accounts.Commands;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty().WithMessage("ClientId é obrigatório");

        RuleFor(x => x.InitialBalance)
            .GreaterThanOrEqualTo(0).WithMessage("Saldo inicial não pode ser negativo");

        RuleFor(x => x.CreditLimit)
            .GreaterThanOrEqualTo(0).WithMessage("Limite de crédito não pode ser negativo");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Moeda é obrigatória")
            .Must(c => new[] { "BRL", "USD", "EUR" }.Contains(c.ToUpperInvariant()))
            .WithMessage("Moeda inválida. Valores aceitos: BRL, USD, EUR");
    }
}
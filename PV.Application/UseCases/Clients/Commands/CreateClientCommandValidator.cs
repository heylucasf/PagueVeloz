using FluentValidation;

namespace PV.Application.UseCases.Clients.Commands;

public class CreateClientCommandValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MinimumLength(3).WithMessage("Nome deve ter pelo menos 3 caracteres")
            .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres");

        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("Documento é obrigatório")
            .Must(ValidDocument).WithMessage("Documento inválido (deve ser CPF ou CNPJ)")
            .MinimumLength(11);
    }

    private bool ValidDocument(string document)
    {
        if (string.IsNullOrWhiteSpace(document)) return false;
        var cleaned = document.Replace(".", "").Replace("-", "").Replace("/", "");
        return cleaned.Length == 11 || cleaned.Length == 14;
    }
}
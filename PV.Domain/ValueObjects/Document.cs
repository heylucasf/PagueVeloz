namespace PV.Domain.ValueObjects;

public sealed record Document
{
    public string Value { get; }
    public DocumentType Type { get; }

    private Document(string value, DocumentType type)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Documento não pode ser vazio", nameof(value));

        var cleaned = value.Replace(".", "").Replace("-", "").Replace("/", "");

        if (type == DocumentType.CPF && cleaned.Length != 11)
            throw new ArgumentException("CPF deve ter 11 dígitos", nameof(value));

        if (type == DocumentType.CNPJ && cleaned.Length != 14)
            throw new ArgumentException("CNPJ deve ter 14 dígitos", nameof(value));

        Value = cleaned;
        Type = type;
    }

    public static Document CreateCPF(string value) => new(value, DocumentType.CPF);
    public static Document CreateCNPJ(string value) => new(value, DocumentType.CNPJ);

    public static Document Create(string value)
    {
        var cleaned = value.Replace(".", "").Replace("-", "").Replace("/", "");
        return cleaned.Length switch
        {
            11 => CreateCPF(value),
            14 => CreateCNPJ(value),
            _ => throw new ArgumentException("Documento inválido. Deve ser CPF (11 dígitos) ou CNPJ (14 dígitos)")
        };
    }

    public override string ToString() => Value;
}

public enum DocumentType
{
    CPF,
    CNPJ
}
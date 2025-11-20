namespace PV.Domain.ValueObjects;

public sealed record Currency
{
    public string Code { get; }

    private Currency(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Código da moeda não pode ser vazio", nameof(code));

        if (code.Length != 3)
            throw new ArgumentException("Código da moeda deve ter 3 caracteres", nameof(code));

        Code = code.ToUpperInvariant();
    }

    public static Currency BRL => new("BRL");
    public static Currency USD => new("USD");
    public static Currency EUR => new("EUR");

    public static Currency FromCode(string code)
    {
        var upperCode = code?.ToUpperInvariant();
        return upperCode switch
        {
            "BRL" => BRL,
            "USD" => USD,
            "EUR" => EUR,
            _ => throw new ArgumentException($"Moeda não suportada: {code}", nameof(code))
        };
    }

    public override string ToString() => Code;
}
namespace PV.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public Currency Currency { get; }

    private Money(decimal amount, Currency currency)
    {
        if (amount < 0)
            throw new ArgumentException("O valor não pode ser negativo", nameof(amount));

        Amount = amount;
        Currency = currency ?? throw new ArgumentNullException(nameof(currency));
    }

    public static Money Create(decimal amount, Currency currency) => new(amount, currency);
    public static Money Zero(Currency currency) => new(0, currency);

    public Money Add(Money other)
    {
        ValidateSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        ValidateSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    public bool IsGreaterThan(Money other)
    {
        ValidateSameCurrency(other);
        return Amount > other.Amount;
    }

    public bool IsGreaterThanOrEqual(Money other)
    {
        ValidateSameCurrency(other);
        return Amount >= other.Amount;
    }

    private void ValidateSameCurrency(Money other)
    {
        if (!Currency.Equals(other.Currency))
            throw new InvalidOperationException($"Não é possível operar com moedas diferentes: {Currency.Code} e {other.Currency.Code}");
    }

    public override string ToString() => $"{Amount:N2} {Currency.Code}";
}
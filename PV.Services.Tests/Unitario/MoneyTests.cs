using FluentAssertions;
using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class MoneyTests
{
    [Fact]
    public void Create_ShouldReturnMoney_WhenAmountIsPositive()
    {
        var amount = 100m;
        var currency = Currency.BRL;
        var money = Money.Create(amount, currency);
        money.Amount.Should().Be(amount);
        money.Currency.Should().Be(currency);
    }

    [Fact]
    public void Add_ShouldReturnSum_WhenCurrenciesMatch()
    {
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);
        var result = m1.Add(m2);
        result.Amount.Should().Be(150);
    }

    [Fact]
    public void Add_ShouldThrowException_WhenCurrenciesMismatch()
    {
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.USD);
        var action = () => m1.Add(m2);
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Subtract_ShouldReturnDifference_WhenCurrenciesMatch()
    {
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);
        var result = m1.Subtract(m2);
        result.Amount.Should().Be(50);
    }

    [Fact]
    public void Subtract_ShouldThrowException_WhenCurrenciesMismatch()
    {
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.EUR);
        var action = () => m1.Subtract(m2);
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Zero_ShouldReturnZeroAmount()
    {
        var zero = Money.Zero(Currency.BRL);
        zero.Amount.Should().Be(0);
        zero.Currency.Should().Be(Currency.BRL);
    }

    [Fact]
    public void IsGreaterThan_ShouldReturnTrue_WhenAmountIsLarger()
    {
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);
        var result = m1.IsGreaterThan(m2);
        result.Should().BeTrue();
    }

    [Fact]
    public void IsGreaterThan_ShouldReturnFalse_WhenAmountIsSmaller()
    {
        var m1 = Money.Create(30, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);
        var result = m1.IsGreaterThan(m2);
        result.Should().BeFalse();
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenMoneyIsEqual()
    {
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(100, Currency.BRL);
        m1.Equals(m2).Should().BeTrue();
        (m1 == m2).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenAmountDiffers()
    {
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);
        m1.Equals(m2).Should().BeFalse();
        (m1 != m2).Should().BeTrue();
    }
}

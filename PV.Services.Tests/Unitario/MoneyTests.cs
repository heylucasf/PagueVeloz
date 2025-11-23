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
        // Arrange
        var amount = 100m;
        var currency = Currency.BRL;

        // Act
        var money = Money.Create(amount, currency);

        // Assert
        money.Amount.Should().Be(amount);
        money.Currency.Should().Be(currency);
    }

    [Fact]
    public void Add_ShouldReturnSum_WhenCurrenciesMatch()
    {
        // Arrange
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);

        // Act
        var result = m1.Add(m2);

        // Assert
        result.Amount.Should().Be(150);
    }

    [Fact]
    public void Add_ShouldThrowException_WhenCurrenciesMismatch()
    {
        // Arrange
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.USD);

        // Act
        var action = () => m1.Add(m2);

        // Assert
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Subtract_ShouldReturnDifference_WhenCurrenciesMatch()
    {
        // Arrange
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);

        // Act
        var result = m1.Subtract(m2);

        // Assert
        result.Amount.Should().Be(50);
    }

    [Fact]
    public void Subtract_ShouldThrowException_WhenCurrenciesMismatch()
    {
        // Arrange
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.EUR);

        // Act
        var action = () => m1.Subtract(m2);

        // Assert
        action.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Zero_ShouldReturnZeroAmount()
    {
        // Act
        var zero = Money.Zero(Currency.BRL);

        // Assert
        zero.Amount.Should().Be(0);
        zero.Currency.Should().Be(Currency.BRL);
    }

    [Fact]
    public void IsGreaterThan_ShouldReturnTrue_WhenAmountIsLarger()
    {
        // Arrange
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);

        // Act
        var result = m1.IsGreaterThan(m2);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsGreaterThan_ShouldReturnFalse_WhenAmountIsSmaller()
    {
        // Arrange
        var m1 = Money.Create(30, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);

        // Act
        var result = m1.IsGreaterThan(m2);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenMoneyIsEqual()
    {
        // Arrange
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(100, Currency.BRL);

        // Act & Assert
        m1.Equals(m2).Should().BeTrue();
        (m1 == m2).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenAmountDiffers()
    {
        // Arrange
        var m1 = Money.Create(100, Currency.BRL);
        var m2 = Money.Create(50, Currency.BRL);

        // Act & Assert
        m1.Equals(m2).Should().BeFalse();
        (m1 != m2).Should().BeTrue();
    }
}

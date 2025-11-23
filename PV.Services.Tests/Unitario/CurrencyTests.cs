using FluentAssertions;
using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class CurrencyTests
{
    [Fact]
    public void Create_ShouldReturnCurrency_WhenCodeIsValid()
    {
        var currency = Currency.FromCode("BRL");
        currency.Should().NotBeNull();
        currency.Code.Should().Be("BRL");
    }

    [Fact]
    public void Create_ShouldThrowException_WhenCodeIsInvalid()
    {
        Assert.Throws<ArgumentException>(() => Currency.FromCode("XYZ"));
        Assert.Throws<ArgumentException>(() => Currency.FromCode(""));
        Assert.Throws<ArgumentException>(() => Currency.FromCode(null!));
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenCodesAreSame()
    {
        var currency1 = Currency.FromCode("BRL");
        var currency2 = Currency.FromCode("BRL");
        currency1.Equals(currency2).Should().BeTrue();
        (currency1 == currency2).Should().BeTrue();
    }

    [Fact]
    public void Equals_ShouldReturnFalse_WhenCodesAreDifferent()
    {
        var currency1 = Currency.FromCode("BRL");
        var currency2 = Currency.FromCode("USD");
        currency1.Equals(currency2).Should().BeFalse();
        (currency1 != currency2).Should().BeTrue();
    }

    [Fact]
    public void ToString_ShouldReturnCode()
    {
        var currency = Currency.FromCode("BRL");
        currency.ToString().Should().Be("BRL");
    }
}

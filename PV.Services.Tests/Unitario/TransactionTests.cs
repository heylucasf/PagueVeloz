using FluentAssertions;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class TransactionTests
{
    [Fact]
    public void Create_ShouldReturnTransaction_WhenValidData()
    {
        var referenceId = "REF123";
        var accountId = Guid.NewGuid();
        var transactionTypeId = 1;
        var amount = Money.Create(100, Currency.BRL);
        var transaction = Transaction.Create(referenceId, accountId, transactionTypeId, amount);
        transaction.Should().NotBeNull();
        transaction.ReferenceId.Should().Be(referenceId);
        transaction.AccountId.Should().Be(accountId);
        transaction.TransactionTypeId.Should().Be(transactionTypeId);
        transaction.Amount.Should().Be(amount);
        transaction.Status.Should().Be(TransactionStatus.Pending);
    }

    [Fact]
    public void MarkAsSuccess_ShouldChangeStatus_WhenPending()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.MarkAsSuccess();
        transaction.Status.Should().Be(TransactionStatus.Success);
    }

    [Fact]
    public void MarkAsFailed_ShouldChangeStatus_WhenPending()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.MarkAsFailed("Error occurred");
        transaction.Status.Should().Be(TransactionStatus.Failed);
        transaction.ErrorMessage.Should().Be("Error occurred");
    }

    [Fact]
    public void MarkAsReversed_ShouldChangeStatus()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.MarkAsReversed();
        transaction.Status.Should().Be(TransactionStatus.Reversed);
    }

    [Fact]
    public void Create_ShouldInitializeRetrysToZero()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.Retrys.Should().Be(0);
    }

    [Fact]
    public void Retrys_ShouldIncrement()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.Retrys++;
        transaction.Retrys.Should().Be(1);
    }

    [Fact]
    public void MarkAsFailed_ShouldStoreErrorMessage()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        var errorMessage = "Insufficient funds";
        transaction.MarkAsFailed(errorMessage);
        transaction.ErrorMessage.Should().Be(errorMessage);
        transaction.Status.Should().Be(TransactionStatus.Failed);
    }

    [Fact]
    public void Create_ShouldSetCreatedAt()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
    [Fact]
    public void MarkAsSuccess_ShouldThrowException_WhenAlreadyFinalized()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.MarkAsFailed("Initial failure");
        var action = () => transaction.MarkAsSuccess();
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void MarkAsFailed_ShouldThrowException_WhenAlreadyFinalized()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.MarkAsSuccess();
        var action = () => transaction.MarkAsFailed("New failure");
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void MarkAsReversed_ShouldThrowException_WhenAlreadyReversed()
    {
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        transaction.MarkAsReversed();
        var action = () => transaction.MarkAsReversed();
        action.Should().Throw<DomainException>();
    }
}

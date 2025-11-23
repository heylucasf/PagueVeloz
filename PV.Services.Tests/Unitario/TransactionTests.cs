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
        // Arrange
        var referenceId = "REF123";
        var accountId = Guid.NewGuid();
        var transactionTypeId = 1;
        var amount = Money.Create(100, Currency.BRL);

        // Act
        var transaction = Transaction.Create(referenceId, accountId, transactionTypeId, amount);

        // Assert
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
        // Arrange
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));

        // Act
        transaction.MarkAsSuccess();

        // Assert
        transaction.Status.Should().Be(TransactionStatus.Success);
    }

    [Fact]
    public void MarkAsFailed_ShouldChangeStatus_WhenPending()
    {
        // Arrange
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));

        // Act
        transaction.MarkAsFailed("Error occurred");

        // Assert
        transaction.Status.Should().Be(TransactionStatus.Failed);
        transaction.ErrorMessage.Should().Be("Error occurred");
    }

    [Fact]
    public void MarkAsReversed_ShouldChangeStatus()
    {
        // Arrange
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));

        // Act
        transaction.MarkAsReversed();

        // Assert
        transaction.Status.Should().Be(TransactionStatus.Reversed);
    }

    [Fact]
    public void Create_ShouldInitializeRetrysToZero()
    {
        // Act
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));

        // Assert
        transaction.Retrys.Should().Be(0);
    }

    [Fact]
    public void Retrys_ShouldIncrement()
    {
        // Arrange
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));

        // Act
        transaction.Retrys++;

        // Assert
        transaction.Retrys.Should().Be(1);
    }

    [Fact]
    public void MarkAsFailed_ShouldStoreErrorMessage()
    {
        // Arrange
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        var errorMessage = "Insufficient funds";

        // Act
        transaction.MarkAsFailed(errorMessage);

        // Assert
        transaction.ErrorMessage.Should().Be(errorMessage);
        transaction.Status.Should().Be(TransactionStatus.Failed);
    }

    [Fact]
    public void Create_ShouldSetCreatedAt()
    {
        // Act
        var transaction = Transaction.Create("REF123", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));

        // Assert
        transaction.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
}

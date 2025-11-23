using FluentAssertions;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class AccountTests
{
    [Fact]
    public void Create_ShouldReturnAccount_WhenValidData()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var initialBalance = Money.Create(100, Currency.BRL);
        var creditLimit = Money.Create(500, Currency.BRL);

        // Act
        var account = Account.Create(clientId, initialBalance, creditLimit);

        // Assert
        account.Should().NotBeNull();
        account.ClientId.Should().Be(clientId);
        account.Balance.Should().Be(initialBalance);
        account.CreditLimit.Should().Be(creditLimit);
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Active);
    }

    [Fact]
    public void Credit_ShouldIncreaseBalance_WhenAccountIsActive()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(100, Currency.BRL);

        // Act
        account.Credit(amount);

        // Assert
        account.Balance.Amount.Should().Be(100);
    }

    [Fact]
    public void Debit_ShouldDecreaseBalance_WhenBalanceIsSufficient()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(50, Currency.BRL);

        // Act
        account.Debit(amount);

        // Assert
        account.Balance.Amount.Should().Be(50);
    }

    [Fact]
    public void Debit_ShouldThrowException_WhenBalanceIsInsufficient()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(150, Currency.BRL);

        // Act
        var action = () => account.Debit(amount);

        // Assert
        action.Should().Throw<InsufficientBalanceException>();
    }

    [Fact]
    public void Reserve_ShouldMoveBalanceToReserved_WhenBalanceIsSufficient()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(50, Currency.BRL);

        // Act
        account.Reserve(amount);

        // Assert
        account.Balance.Amount.Should().Be(50);
        account.ReservedBalance.Amount.Should().Be(50);
    }

    [Fact]
    public void Capture_ShouldDecreaseReservedBalance()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(50, Currency.BRL);
        account.Reserve(amount);

        // Act
        account.Capture(amount);

        // Assert
        account.ReservedBalance.Amount.Should().Be(0);
        account.Balance.Amount.Should().Be(50); // Balance was already reduced during Reserve
    }

    [Fact]
    public void Block_ShouldChangeStatusToBlocked()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));

        // Act
        account.Block();

        // Assert
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Blocked);
    }

    [Fact]
    public void Activate_ShouldChangeStatusToActive_WhenDeactivated()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Deactivate();

        // Act
        account.Activate();

        // Assert
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Active);
    }

    [Fact]
    public void Deactivate_ShouldChangeStatusToInactive()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));

        // Act
        account.Deactivate();

        // Assert
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Inactive);
    }

    [Fact]
    public void Close_ShouldChangeStatusToClosed()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));

        // Act
        account.Close();

        // Assert
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Closed);
    }

    [Fact]
    public void Delete_ShouldMarkAccountAsDeleted()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));

        // Act
        account.Delete();

        // Assert
        account.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void Restore_ShouldMarkAccountAsNotDeleted()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Delete();

        // Act
        account.Restore();

        // Assert
        account.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void GetAvailableBalance_ShouldReturnBalanceMinusReserved()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));

        // Act
        var availableBalance = account.GetAvailableBalance();

        // Assert
        availableBalance.Amount.Should().Be(100); // Just balance (no reserved)
    }

    [Fact]
    public void GetAvailableBalance_ShouldSubtractReservedBalance()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        account.Reserve(Money.Create(50, Currency.BRL));

        // Act
        var availableBalance = account.GetAvailableBalance();

        // Assert
        availableBalance.Amount.Should().Be(0); // (100 - 50) - 50 reserved = 0
    }

    [Fact]
    public void Reserve_ShouldThrowException_WhenBalanceInsufficient()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(50, Currency.BRL), Money.Zero(Currency.BRL));

        // Act
        var action = () => account.Reserve(Money.Create(100, Currency.BRL));

        // Assert
        action.Should().Throw<InsufficientBalanceException>();
    }

    [Fact]
    public void Capture_ShouldThrowException_WhenReservedBalanceInsufficient()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));

        // Act
        var action = () => account.Capture(Money.Create(50, Currency.BRL)); // No reserve done

        // Assert
        action.Should().Throw<InsufficientBalanceException>();
    }

    [Fact]
    public void Credit_ShouldThrowException_WhenAccountIsBlocked()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Block();

        // Act
        var action = () => account.Credit(Money.Create(100, Currency.BRL));

        // Assert
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void Debit_ShouldThrowException_WhenAccountIsBlocked()
    {
        // Arrange
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        account.Block();

        // Act
        var action = () => account.Debit(Money.Create(50, Currency.BRL));

        // Assert
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_ShouldInitializeStatusAsActive()
    {
        // Act
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));

        // Assert
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Active);
        account.IsDeleted.Should().BeFalse();
    }
}

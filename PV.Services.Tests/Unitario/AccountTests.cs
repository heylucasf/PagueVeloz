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
        var clientId = Guid.NewGuid();
        var initialBalance = Money.Create(100, Currency.BRL);
        var creditLimit = Money.Create(500, Currency.BRL);
        var account = Account.Create(clientId, initialBalance, creditLimit);
        account.Should().NotBeNull();
        account.ClientId.Should().Be(clientId);
        account.Balance.Should().Be(initialBalance);
        account.CreditLimit.Should().Be(creditLimit);
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Active);
    }

    [Fact]
    public void Credit_ShouldIncreaseBalance_WhenAccountIsActive()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(100, Currency.BRL);
        account.Credit(amount);
        account.Balance.Amount.Should().Be(100);
    }

    [Fact]
    public void Debit_ShouldDecreaseBalance_WhenBalanceIsSufficient()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(50, Currency.BRL);
        account.Debit(amount);
        account.Balance.Amount.Should().Be(50);
    }

    [Fact]
    public void Debit_ShouldThrowException_WhenBalanceIsInsufficient()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(150, Currency.BRL);
        var action = () => account.Debit(amount);
        action.Should().Throw<InsufficientBalanceException>();
    }

    [Fact]
    public void Reserve_ShouldMoveBalanceToReserved_WhenBalanceIsSufficient()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(50, Currency.BRL);
        account.Reserve(amount);
        account.Balance.Amount.Should().Be(50);
        account.ReservedBalance.Amount.Should().Be(50);
    }

    [Fact]
    public void Capture_ShouldDecreaseReservedBalance()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var amount = Money.Create(50, Currency.BRL);
        account.Reserve(amount);
        account.Capture(amount);
        account.ReservedBalance.Amount.Should().Be(0);
        account.Balance.Amount.Should().Be(50); 
    }

    [Fact]
    public void Block_ShouldChangeStatusToBlocked()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Block();
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Blocked);
    }

    [Fact]
    public void Activate_ShouldChangeStatusToActive_WhenDeactivated()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Deactivate();
        account.Activate();
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Active);
    }

    [Fact]
    public void Deactivate_ShouldChangeStatusToInactive()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Deactivate();
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Inactive);
    }

    [Fact]
    public void Close_ShouldChangeStatusToClosed()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Close();
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Closed);
    }

    [Fact]
    public void Delete_ShouldMarkAccountAsDeleted()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Delete();
        account.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void Restore_ShouldMarkAccountAsNotDeleted()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Delete();
        account.Restore();
        account.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void GetAvailableBalance_ShouldReturnBalanceMinusReserved()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var availableBalance = account.GetAvailableBalance();
        availableBalance.Amount.Should().Be(100); 
    }

    [Fact]
    public void GetAvailableBalance_ShouldSubtractReservedBalance()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        account.Reserve(Money.Create(50, Currency.BRL));
        var availableBalance = account.GetAvailableBalance();
        availableBalance.Amount.Should().Be(0); 
    }

    [Fact]
    public void Reserve_ShouldThrowException_WhenBalanceInsufficient()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(50, Currency.BRL), Money.Zero(Currency.BRL));
        var action = () => account.Reserve(Money.Create(100, Currency.BRL));
        action.Should().Throw<InsufficientBalanceException>();
    }

    [Fact]
    public void Capture_ShouldThrowException_WhenReservedBalanceInsufficient()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var action = () => account.Capture(Money.Create(50, Currency.BRL)); 
        action.Should().Throw<InsufficientBalanceException>();
    }

    [Fact]
    public void Credit_ShouldThrowException_WhenAccountIsBlocked()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Block();
        var action = () => account.Credit(Money.Create(100, Currency.BRL));
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void Debit_ShouldThrowException_WhenAccountIsBlocked()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        account.Block();
        var action = () => account.Debit(Money.Create(50, Currency.BRL));
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_ShouldInitializeStatusAsActive()
    {
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        account.Status.Should().Be(PV.Domain.Enums.AccountStatus.Active);
        account.IsDeleted.Should().BeFalse();
    }
}

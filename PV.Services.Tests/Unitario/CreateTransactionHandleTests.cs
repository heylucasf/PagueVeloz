using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using PV.Application.DTOs;
using PV.Application.Options;
using PV.Application.UseCases.Transactions.Commands;
using PV.Application.UseCases.Transactions.Handles;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class CreateTransactionHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger<CreateTransactionHandle>> _loggerMock;
    private readonly IOptions<TransactionProcessingOptions> _options;
    private readonly CreateTransactionHandle _handler;

    public CreateTransactionHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<CreateTransactionHandle>>();
        _options = Options.Create(new TransactionProcessingOptions
        {
            MaxRetries = 3,
            BaseBackoffMs = 100
        });
        _handler = new CreateTransactionHandle(_uowMock.Object, _loggerMock.Object, _options);
    }

    [Fact]
    public async Task Handle_ShouldCreditAccount_WhenOperationIsCredit()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var client = Client.Create("Test Client", Document.CreateCPF("12345678901"));
        typeof(Client).GetProperty("Id")!.SetValue(client, clientId);

        var account = Account.Create(clientId, Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-001",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "credit"
        };

        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync(command.ReferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        _uowMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.TransactionEvents.AddAsync(It.IsAny<TransactionEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _uowMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        result.Balance.Should().Be(150); // 100 + 50

        _uowMock.Verify(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldDebitAccount_WhenOperationIsDebit()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var client = Client.Create("Test Client", Document.CreateCPF("12345678901"));
        typeof(Client).GetProperty("Id")!.SetValue(client, clientId);

        var account = Account.Create(clientId, Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-002",
            AccountId = accountId,
            Amount = 30,
            Currency = "BRL",
            Operation = "debit"
        };

        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync(command.ReferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        _uowMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.TransactionEvents.AddAsync(It.IsAny<TransactionEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _uowMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        result.Balance.Should().Be(70); // 100 - 30

        _uowMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnExistingTransaction_WhenDuplicateReferenceId()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var existingTransaction = Transaction.Create("REF-DUP", accountId, 1, Money.Create(50, Currency.BRL));
        
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-DUP",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "credit"
        };

        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync(command.ReferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTransaction);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        
        // Should not create new transaction
        _uowMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _uowMock.Verify(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReserveAmount_WhenOperationIsReserve()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(100, Currency.BRL), Money.Create(200, Currency.BRL));
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-RESERVE",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "reserve"
        };

        SetupMocks(accountId, account);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        result.ReservedBalance.Should().Be(50);
    }

    [Fact]
    public async Task Handle_ShouldCaptureReservedAmount_WhenOperationIsCapture()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(100, Currency.BRL), Money.Create(200, Currency.BRL));
        account.Reserve(Money.Create(50, Currency.BRL)); // Reserve first
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-CAPTURE",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "capture"
        };

        SetupMocks(accountId, account);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenAccountNotFound()
    {
        // Arrange
        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-NOTFOUND",
            AccountId = Guid.NewGuid(),
            Amount = 50,
            Currency = "BRL",
            Operation = "credit"
        };

        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync(command.ReferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(command.AccountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);

        _uowMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act & Assert
        await Assert.ThrowsAsync<Domain.Exceptions.DomainException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _uowMock.Verify(u => u.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldHandleTransferOperation()
    {
        // Arrange
        var sourceClientId = Guid.NewGuid();
        var sourceAccount = Account.Create(sourceClientId, Money.Create(200, Currency.BRL), Money.Create(100, Currency.BRL));
        var sourceAccountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(sourceAccount, sourceAccountId);

        var destClientId = Guid.NewGuid();
        var destAccount = Account.Create(destClientId, Money.Create(50, Currency.BRL), Money.Zero(Currency.BRL));
        var destAccountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(destAccount, destAccountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-TRANSFER",
            AccountId = sourceAccountId,
            Amount = 100,
            Currency = "BRL",
            Operation = "transfer",
            Metadata = new Dictionary<string, string>
            {
                { "destination_account_id", destAccountId.ToString() }
            }
        };

        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync(command.ReferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(sourceAccountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(sourceAccount);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(destAccountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(destAccount);

        _uowMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.TransactionEvents.AddAsync(It.IsAny<TransactionEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _uowMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        
        _uowMock.Verify(u => u.Accounts.Update(destAccount), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldHandleReversalOperation()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL));
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        // Original transaction that will be reversed
        var originalTransaction = Transaction.Create("REF-ORIGINAL", accountId, (int)TransactionTypeEnum.Debit, Money.Create(50, Currency.BRL));
        originalTransaction.MarkAsSuccess();

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-REVERSAL",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "reversal",
            Metadata = new Dictionary<string, string>
            {
                { "original_reference", "REF-ORIGINAL" }
            }
        };

        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync(command.ReferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync("REF-ORIGINAL", It.IsAny<CancellationToken>()))
            .ReturnsAsync(originalTransaction);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        _uowMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.TransactionEvents.AddAsync(It.IsAny<TransactionEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _uowMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        
        _uowMock.Verify(u => u.Transactions.Update(originalTransaction), Times.Once);
    }

    private void SetupMocks(Guid accountId, Account account)
    {
        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        _uowMock.Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.TransactionEvents.AddAsync(It.IsAny<TransactionEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _uowMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task Handle_ShouldMarkAsFailed_WhenInsufficientFunds()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(10, Currency.BRL), Money.Zero(Currency.BRL)); // Only 10
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-INSUFFICIENT",
            AccountId = accountId,
            Amount = 100, // Trying to debit 100
            Currency = "BRL",
            Operation = "debit"
        };

        SetupMocks(accountId, account);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("failed"); // Transaction should be marked as failed
        result.ErrorMessage.Should().NotBeNullOrEmpty();
    }
}

using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Microsoft.Extensions.Options;
using Moq;
using PV.Application.Options;
using PV.Application.UseCases.Transactions.Commands;
using PV.Application.UseCases.Transactions.Handles;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;

namespace PV.Services.Tests.Unitario;

public class CreateTransactionHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly IOptions<TransactionProcessingOptions> _options;
    private readonly CreateTransactionHandle _handler;

    public CreateTransactionHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger>();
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
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        result.Balance.Should().Be(150); 

        _uowMock.Verify(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldDebitAccount_WhenOperationIsDebit()
    {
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
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        result.Balance.Should().Be(70); 

        _uowMock.Verify(u => u.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldReturnExistingTransaction_WhenDuplicateReferenceId()
    {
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
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        _uowMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _uowMock.Verify(u => u.Transactions.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldReserveAmount_WhenOperationIsReserve()
    {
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
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        result.ReservedBalance.Should().Be(50);
    }

    [Fact]
    public async Task Handle_ShouldCaptureReservedAmount_WhenOperationIsCapture()
    {
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(100, Currency.BRL), Money.Create(200, Currency.BRL));
        account.Reserve(Money.Create(50, Currency.BRL)); 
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
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenAccountNotFound()
    {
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
        await Assert.ThrowsAsync<Domain.Exceptions.DomainException>(() => 
            _handler.Handle(command, CancellationToken.None));

        _uowMock.Verify(u => u.RollbackAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldHandleTransferOperation()
    {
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
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        
        _uowMock.Verify(u => u.Accounts.Update(destAccount), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldHandleReversalOperation()
    {
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL));
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);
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
        var result = await _handler.Handle(command, CancellationToken.None);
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
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(10, Currency.BRL), Money.Zero(Currency.BRL)); 
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-INSUFFICIENT",
            AccountId = accountId,
            Amount = 100, 
            Currency = "BRL",
            Operation = "debit"
        };

        SetupMocks(accountId, account);
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        result.Status.Should().Be("failed"); 
        result.ErrorMessage.Should().NotBeNullOrEmpty();
    }
    [Fact]
    public async Task Handle_ShouldThrowException_WhenReversingNonSuccessTransaction()
    {
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL));
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var originalTransaction = Transaction.Create("REF-ORIGINAL", accountId, (int)TransactionTypeEnum.Debit, Money.Create(50, Currency.BRL));

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-REVERSAL-FAIL",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "reversal",
            Metadata = new Dictionary<string, string> { { "original_reference", "REF-ORIGINAL" } }
        };

        SetupMocks(accountId, account);
        _uowMock.Setup(u => u.Transactions.GetByReferenceIdAsync("REF-ORIGINAL", It.IsAny<CancellationToken>()))
            .ReturnsAsync(originalTransaction);
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Status.Should().Be("failed");
        result.ErrorMessage.Should().Contain("status");
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenTransferToSameAccount()
    {
        var accountId = Guid.NewGuid();
        var account = Account.Create(Guid.NewGuid(), Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL));
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-TRANSFER-SAME",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "transfer",
            Metadata = new Dictionary<string, string> { { "destination_account_id", accountId.ToString() } }
        };

        SetupMocks(accountId, account);
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Status.Should().Be("failed");
        result.ErrorMessage.Should().Contain("mesma conta");
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenDestinationAccountNotFound()
    {
        var accountId = Guid.NewGuid();
        var account = Account.Create(Guid.NewGuid(), Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL));
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);
        var destId = Guid.NewGuid();

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-TRANSFER-404",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "transfer",
            Metadata = new Dictionary<string, string> { { "destination_account_id", destId.ToString() } }
        };

        SetupMocks(accountId, account);
        _uowMock.Setup(u => u.Accounts.GetByIdAsync(destId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Status.Should().Be("failed");
        result.ErrorMessage.Should().Contain("não encontrada");
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenTransferWithDifferentCurrencies()
    {
        var accountId = Guid.NewGuid();
        var account = Account.Create(Guid.NewGuid(), Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL));
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var destId = Guid.NewGuid();
        var destAccount = Account.Create(Guid.NewGuid(), Money.Create(0, Currency.USD), Money.Zero(Currency.USD));
        typeof(Account).GetProperty("Id")!.SetValue(destAccount, destId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-TRANSFER-DIFF",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "transfer",
            Metadata = new Dictionary<string, string> { { "destination_account_id", destId.ToString() } }
        };

        SetupMocks(accountId, account);
        _uowMock.Setup(u => u.Accounts.GetByIdAsync(destId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(destAccount);
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Status.Should().Be("failed");
        result.ErrorMessage.Should().Contain("Moedas diferentes");
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenMetadataMissing()
    {
        var accountId = Guid.NewGuid();
        var account = Account.Create(Guid.NewGuid(), Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL));
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-NO-META",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "transfer",
            Metadata = null 
        };

        SetupMocks(accountId, account);
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Status.Should().Be("failed");
        result.ErrorMessage.Should().Contain("obrigatório");
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenInvalidOperation()
    {
        var accountId = Guid.NewGuid();
        var account = Account.Create(Guid.NewGuid(), Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL));
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-INVALID-OP",
            AccountId = accountId,
            Amount = 50,
            Currency = "BRL",
            Operation = "invalid_op"
        };

        SetupMocks(accountId, account);
        var action = () => _handler.Handle(command, CancellationToken.None);
        await action.Should().ThrowAsync<DomainException>()
            .WithMessage("*Operação inválida*");
    }

    [Fact]
    public async Task Handle_ShouldRetryWithBackoff_OnDbUpdateConcurrencyException()
    {
        var clientId = Guid.NewGuid();
        var account = Account.Create(clientId, Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL));
        var accountId = Guid.NewGuid();
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new CreateTransactionCommand
        {
            ReferenceId = "REF-RETRY",
            AccountId = accountId,
            Amount = 10,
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

        _uowMock.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        int saveAttempts = 0;
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(async () =>
            {
                saveAttempts++;
                if (saveAttempts < 3)
                    throw new DbUpdateConcurrencyException();
                return 1;
            });

        var sw = System.Diagnostics.Stopwatch.StartNew();
        var result = await _handler.Handle(command, CancellationToken.None);
        sw.Stop();

        result.Should().NotBeNull();
        result.Status.Should().Be("success");
        saveAttempts.Should().Be(3);

        Assert.True(sw.ElapsedMilliseconds >= _options.Value.BaseBackoffMs + _options.Value.BaseBackoffMs * 2);
    }
}

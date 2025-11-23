using FluentAssertions;
using Serilog;
using Moq;
using PV.Application.DTOs;
using PV.Application.UseCases.Transactions.Handles;
using PV.Application.UseCases.Transactions.Queries;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class GetTransactionByIdHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly GetTransactionByIdHandle _handler;

    public GetTransactionByIdHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger>();
        _handler = new GetTransactionByIdHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnTransaction_WhenFound()
    {
        var accountId = Guid.NewGuid();
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var transactionId = Guid.NewGuid();
        var transaction = Transaction.Create("REF-001", accountId, 1, Money.Create(100, Currency.BRL));
        typeof(Transaction).GetProperty("Id")!.SetValue(transaction, transactionId);

        var query = new GetTransactionByIdQuery(transactionId);

        _uowMock.Setup(u => u.Transactions.GetByIdAsync(transactionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().NotBeNull();
        result.TransactionId.Should().Be(transactionId);
        result.ReferenceId.Should().Be("REF-001");
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenTransactionNotFound()
    {
        var query = new GetTransactionByIdQuery(Guid.NewGuid());

        _uowMock.Setup(u => u.Transactions.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenIdIsEmpty()
    {
        var query = new GetTransactionByIdQuery(Guid.Empty);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().BeNull();
    }
}

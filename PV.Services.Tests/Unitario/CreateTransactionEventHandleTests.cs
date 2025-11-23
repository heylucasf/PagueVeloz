using FluentAssertions;
using Serilog;
using Moq;
using PV.Application.DTOs;
using PV.Application.UseCases.TransactionEvents.Commands;
using PV.Application.UseCases.TransactionEvents.Handles;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class CreateTransactionEventHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly CreateTransactionEventHandle _handler;

    public CreateTransactionEventHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger>();
        _handler = new CreateTransactionEventHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateEvent_WhenTransactionExists()
    {
        var transactionId = Guid.NewGuid();
        var transaction = Transaction.Create("REF-001", Guid.NewGuid(), 1, Money.Create(100, Currency.BRL));
        
        var command = new CreateTransactionEventCommand
        {
            TransactionId = transactionId,
            EventType = "CustomEvent",
            EventData = "Some data"
        };

        _uowMock.Setup(u => u.Transactions.GetByIdAsync(transactionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(transaction);

        _uowMock.Setup(u => u.TransactionEvents.AddAsync(It.IsAny<TransactionEvent>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        result.EventType.Should().Be("CustomEvent");
        result.EventData.Should().Be("Some data");

        _uowMock.Verify(u => u.TransactionEvents.AddAsync(It.IsAny<TransactionEvent>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenTransactionNotFound()
    {
        var command = new CreateTransactionEventCommand
        {
            TransactionId = Guid.NewGuid(),
            EventType = "CustomEvent",
            EventData = "Some data"
        };

        _uowMock.Setup(u => u.Transactions.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);
        await Assert.ThrowsAsync<DomainException>(() => 
            _handler.Handle(command, CancellationToken.None));
    }
}

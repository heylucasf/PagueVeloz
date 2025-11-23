using FluentAssertions;
using Serilog;
using Moq;
using PV.Application.DTOs;
using PV.Application.UseCases.TransactionEvents.Handles;
using PV.Application.UseCases.TransactionEvents.Queries;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class GetTransactionEventByIdHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly GetTransactionEventByIdHandle _handler;

    public GetTransactionEventByIdHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger>();
        _handler = new GetTransactionEventByIdHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnEvents_WhenFound()
    {
        var transactionId = Guid.NewGuid();
        var events = new List<TransactionEvent>
        {
            TransactionEvent.Create(transactionId, "Created", "Data1"),
            TransactionEvent.Create(transactionId, "Updated", "Data2")
        };

        var query = new GetTransactionEventsByIdQuery(transactionId);

        _uowMock.Setup(u => u.TransactionEvents.GetByTransactionIdAsync(transactionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(events);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenEventsNotFound()
    {
        var query = new GetTransactionEventsByIdQuery(Guid.NewGuid());

        _uowMock.Setup(u => u.TransactionEvents.GetByTransactionIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<TransactionEvent>)null!);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().BeNull();
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenIdIsEmpty()
    {
        var query = new GetTransactionEventsByIdQuery(Guid.Empty);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().BeNull();
    }
}

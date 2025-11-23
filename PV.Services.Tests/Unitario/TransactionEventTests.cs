using FluentAssertions;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class TransactionEventTests
{
    [Fact]
    public void Create_ShouldReturnTransactionEvent_WhenValidData()
    {
        var transactionId = Guid.NewGuid();
        var eventType = "Created";
        var eventData = "Transaction created successfully";
        var transactionEvent = TransactionEvent.Create(transactionId, eventType, eventData);
        transactionEvent.Should().NotBeNull();
        transactionEvent.TransactionId.Should().Be(transactionId);
        transactionEvent.EventType.Should().Be(eventType);
        transactionEvent.EventData.Should().Be(eventData);
    }

    [Fact]
    public void Create_ShouldAcceptNullEventData()
    {
        var transactionId = Guid.NewGuid();
        var eventType = "Completed";
        var transactionEvent = TransactionEvent.Create(transactionId, eventType, null);
        transactionEvent.EventData.Should().BeNull();
    }

    [Fact]
    public void Create_ShouldSetCreatedAt()
    {
        var transactionId = Guid.NewGuid();
        var transactionEvent = TransactionEvent.Create(transactionId, "Created", "data");
        transactionEvent.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_ShouldSetEventType()
    {
        var transactionId = Guid.NewGuid();
        var eventType = "Failed";
        var transactionEvent = TransactionEvent.Create(transactionId, eventType, "Error data");
        transactionEvent.EventType.Should().Be(eventType);
    }
    [Fact]
    public void Create_ShouldThrowException_WhenEventTypeIsInvalid()
    {
        var transactionId = Guid.NewGuid();
        Assert.Throws<DomainException>(() => TransactionEvent.Create(transactionId, "", "data"));
        Assert.Throws<DomainException>(() => TransactionEvent.Create(transactionId, null!, "data"));
    }

    [Fact]
    public void Create_ShouldThrowException_WhenTransactionIdIsEmpty()
    {
        var eventType = "Created";
        Assert.Throws<DomainException>(() => TransactionEvent.Create(Guid.Empty, eventType, "data"));
    }
}

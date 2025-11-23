using FluentAssertions;
using PV.Domain.Entities;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class TransactionEventTests
{
    [Fact]
    public void Create_ShouldReturnTransactionEvent_WhenValidData()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var eventType = "Created";
        var eventData = "Transaction created successfully";

        // Act
        var transactionEvent = TransactionEvent.Create(transactionId, eventType, eventData);

        // Assert
        transactionEvent.Should().NotBeNull();
        transactionEvent.TransactionId.Should().Be(transactionId);
        transactionEvent.EventType.Should().Be(eventType);
        transactionEvent.EventData.Should().Be(eventData);
    }

    [Fact]
    public void Create_ShouldAcceptNullEventData()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var eventType = "Completed";

        // Act
        var transactionEvent = TransactionEvent.Create(transactionId, eventType, null);

        // Assert
        transactionEvent.EventData.Should().BeNull();
    }

    [Fact]
    public void Create_ShouldSetCreatedAt()
    {
        // Arrange
        var transactionId = Guid.NewGuid();

        // Act
        var transactionEvent = TransactionEvent.Create(transactionId, "Created", "data");

        // Assert
        transactionEvent.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_ShouldSetEventType()
    {
        // Arrange
        var transactionId = Guid.NewGuid();
        var eventType = "Failed";

        // Act
        var transactionEvent = TransactionEvent.Create(transactionId, eventType, "Error data");

        // Assert
        transactionEvent.EventType.Should().Be(eventType);
    }
}

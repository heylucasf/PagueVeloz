using FluentAssertions;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using PV.Application.UseCases.Clients.Handles;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class RestoreClientHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger<RestoreClientHandle>> _loggerMock;
    private readonly RestoreClientHandle _handler;

    public RestoreClientHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<RestoreClientHandle>>();
        _handler = new RestoreClientHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldRestoreClient_WhenClientIsDeleted()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var client = Client.Create("Test Client", Document.CreateCPF("12345678901"));
        typeof(Client).GetProperty("Id")!.SetValue(client, clientId);
        client.Delete();

        var query = new RestoreClientQuery(clientId);

        _uowMock.Setup(u => u.Clients.GetByIdForUpdateDeleteAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().Be(Unit.Value);
        client.IsDeleted.Should().BeFalse();
        
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

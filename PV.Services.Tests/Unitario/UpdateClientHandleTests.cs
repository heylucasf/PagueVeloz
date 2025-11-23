using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using PV.Application.DTOs;
using PV.Application.UseCases.Clients.Commands;
using PV.Application.UseCases.Clients.Handles;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class UpdateClientHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger<UpdateClientHandle>> _loggerMock;
    private readonly UpdateClientHandle _handler;

    public UpdateClientHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<UpdateClientHandle>>();
        _handler = new UpdateClientHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldUpdateClient_WhenClientExists()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var client = Client.Create("Old Name", Document.CreateCPF("12345678901"));
        typeof(Client).GetProperty("Id")!.SetValue(client, clientId);

        var command = new UpdateClientCommand(clientId, "New Name", "98765432100");

        _uowMock.Setup(u => u.Clients.GetByIdForUpdateDeleteAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("New Name");
        
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

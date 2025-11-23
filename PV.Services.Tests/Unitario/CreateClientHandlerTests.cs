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

public class CreateClientHandlerTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger<CreateClientHandler>> _loggerMock;
    private readonly CreateClientHandler _handler;

    public CreateClientHandlerTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<CreateClientHandler>>();
        _handler = new CreateClientHandler(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateClient_WhenCommandIsValid()
    {
        // Arrange
        var command = new CreateClientCommand
        {
            Name = "Test Client",
            Document = "12345678901"
        };

        _uowMock.Setup(u => u.Clients.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test Client");
        
        _uowMock.Verify(u => u.Clients.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

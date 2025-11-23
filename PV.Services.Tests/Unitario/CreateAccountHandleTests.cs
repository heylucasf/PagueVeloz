using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Commands;
using PV.Application.UseCases.Accounts.Handles;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class CreateAccountHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger<CreateAccountHandle>> _loggerMock;
    private readonly CreateAccountHandle _handler;

    public CreateAccountHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<CreateAccountHandle>>();
        _handler = new CreateAccountHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateAccount_WhenCommandIsValid()
    {
        // Arrange
        var command = new CreateAccountCommand
        {
            ClientId = Guid.NewGuid(),
            InitialBalance = 100,
            CreditLimit = 500,
            Currency = "BRL"
        };

        _uowMock.Setup(u => u.Accounts.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Balance.Should().Be(100);
        result.CreditLimit.Should().Be(500);
        
        _uowMock.Verify(u => u.Accounts.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

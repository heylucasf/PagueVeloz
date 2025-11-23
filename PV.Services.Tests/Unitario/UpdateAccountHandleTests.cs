using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Commands;
using PV.Application.UseCases.Accounts.Handles;
using PV.Domain.Entities;
using PV.Domain.Enums;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class UpdateAccountHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger<UpdateAccountHandle>> _loggerMock;
    private readonly UpdateAccountHandle _handler;

    public UpdateAccountHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<UpdateAccountHandle>>();
        _handler = new UpdateAccountHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldUpdateStatus_WhenAccountExists()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        
        // Reflection to set ID since it's private set
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var command = new UpdateAccountCommand(accountId, "Blocked");

        _uowMock.Setup(u => u.Accounts.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("blocked");
        
        _uowMock.Verify(u => u.Accounts.Update(account), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenAccountNotFound()
    {
        // Arrange
        var command = new UpdateAccountCommand(Guid.NewGuid(), "blocked");

        _uowMock.Setup(u => u.Accounts.GetByIdForUpdateDeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);

        // Act
        var action = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<KeyNotFoundException>();
    }
}

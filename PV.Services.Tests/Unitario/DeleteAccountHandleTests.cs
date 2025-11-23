using FluentAssertions;
using MediatR;
using Microsoft.Extensions.Logging;
using Moq;
using PV.Application.UseCases.Accounts.Handles;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class DeleteAccountHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger<DeleteAccountHandle>> _loggerMock;
    private readonly DeleteAccountHandle _handler;

    public DeleteAccountHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<DeleteAccountHandle>>();
        _handler = new DeleteAccountHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldDeleteAccount_WhenAccountExists()
    {
        // Arrange
        var accountId = Guid.NewGuid();
        var account = Account.Create(Guid.NewGuid(), Money.Zero(Currency.BRL), Money.Zero(Currency.BRL));
        typeof(Account).GetProperty("Id")!.SetValue(account, accountId);

        var query = new DeleteAccountQuery(accountId);

        _uowMock.Setup(u => u.Accounts.GetByIdForUpdateDeleteAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().Be(Unit.Value);
        account.IsDeleted.Should().BeTrue();
        
        _uowMock.Verify(u => u.Accounts.Update(account), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

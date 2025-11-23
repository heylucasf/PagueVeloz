using FluentAssertions;
using Serilog;
using Moq;
using PV.Application.UseCases.Accounts.Handles;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class GetAllAccountsByClientIdHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly GetAllAccountsByClientIdHandle _handler;

    public GetAllAccountsByClientIdHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger>();
        _handler = new GetAllAccountsByClientIdHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnAccounts_WhenClientHasAccounts()
    {
        var clientId = Guid.NewGuid();
        var accounts = new List<Account>
        {
            Account.Create(clientId, Money.Create(100, Currency.BRL), Money.Zero(Currency.BRL)),
            Account.Create(clientId, Money.Create(200, Currency.BRL), Money.Zero(Currency.BRL))
        };

        var query = new GetAllAccountsByClientIdQuery(clientId);

        _uowMock.Setup(u => u.Accounts.GetByClientIdAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(accounts);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().HaveCount(2);
        result.All(a => a.ClientId == clientId).Should().BeTrue();
    }
}

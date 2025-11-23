using FluentAssertions;
using Serilog;
using Moq;
using PV.Application.UseCases.Clients.Handles;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class GetAllClientsHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly GetAllClientsHandle _handler;

    public GetAllClientsHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger>();
        _handler = new GetAllClientsHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnClients()
    {
        var clients = new List<Client>
        {
            Client.Create("Client 1", Document.CreateCPF("12345678901")),
            Client.Create("Client 2", Document.CreateCPF("98765432100"))
        };

        _uowMock.Setup(u => u.Clients.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(clients);
        var result = await _handler.Handle(new(), CancellationToken.None);
        result.Should().HaveCount(2);
    }
}

using FluentAssertions;
using MediatR;
using Serilog;
using Moq;
using PV.Application.UseCases.Clients.Handles;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class DeleteClientHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly DeleteClientHandle _handler;

    public DeleteClientHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger>();
        _handler = new DeleteClientHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldDeleteClient_WhenClientExists()
    {
        var clientId = Guid.NewGuid();
        var document = Document.CreateCPF("12345678901");
        var client = Client.Create("Test Client", document);
        typeof(Client).GetProperty("Id")!.SetValue(client, clientId);

        var query = new DeleteClientQuery(clientId);

        _uowMock.Setup(u => u.Clients.GetByIdForUpdateDeleteAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().Be(Unit.Value);
        client.IsDeleted.Should().BeTrue();
        
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}

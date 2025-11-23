using FluentAssertions;
using Serilog;
using Moq;
using PV.Application.UseCases.Clients.Handles;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Entities;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class GetClientByDocumentHandleTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<ILogger> _loggerMock;
    private readonly GetClientByDocumentHandle _handler;

    public GetClientByDocumentHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger>();
        _handler = new GetClientByDocumentHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnClient_WhenClientExists()
    {
        var documentNumber = "12345678901";
        var document = Document.CreateCPF(documentNumber);
        var client = Client.Create("Test Client", document);

        var query = new GetClientByDocumentQuery(documentNumber);

        _uowMock.Setup(u => u.Clients.GetByDocumentAsync(documentNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);
        var result = await _handler.Handle(query, CancellationToken.None);
        result.Should().NotBeNull();
        result.Name.Should().Be("Test Client");
    }
}

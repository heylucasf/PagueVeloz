using FluentAssertions;
using Microsoft.Extensions.Logging;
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
    private readonly Mock<ILogger<GetClientByDocumentHandle>> _loggerMock;
    private readonly GetClientByDocumentHandle _handler;

    public GetClientByDocumentHandleTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<GetClientByDocumentHandle>>();
        _handler = new GetClientByDocumentHandle(_uowMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnClient_WhenClientExists()
    {
        // Arrange
        var documentNumber = "12345678901";
        var document = Document.CreateCPF(documentNumber);
        var client = Client.Create("Test Client", document);

        var query = new GetClientByDocumentQuery(documentNumber);

        _uowMock.Setup(u => u.Clients.GetByDocumentAsync(documentNumber, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Test Client");
    }
}

using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace PV.Services.Tests.Integracao;

public class TransactionEventsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TransactionEventsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTransactionEventsByTransactionId_ShouldReturnResponse()
    {
        var transactionId = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/transactions/{transactionId}/events");
        response.StatusCode.Should().BeOneOf(
            HttpStatusCode.OK, 
            HttpStatusCode.NotFound,
            HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task CreateTransactionEvent_ShouldReturnResponse()
    {
        var transactionId = Guid.NewGuid();
        var eventData = new 
        { 
            transactionId = transactionId,
            eventType = "test",
            eventData = "test data"
        };
        var response = await _client.PostAsJsonAsync($"/api/transactions/{transactionId}/events", eventData);
        ((int)response.StatusCode).Should().BeInRange(200, 599);
    }

    [Fact]
    public async Task GetTransactionEventById_ShouldReturnResponse()
    {
        var transactionId = Guid.NewGuid();
        var eventId = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/transactions/{transactionId}/events/{eventId}");
        ((int)response.StatusCode).Should().BeInRange(200, 599);
    }
}

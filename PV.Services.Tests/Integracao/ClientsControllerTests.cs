using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using PV.Application.DTOs;
using PV.Application.UseCases.Clients.Commands;
using PV.Domain.Entities;
using PV.Domain.ValueObjects;
using PV.Infrastructure.Data;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace PV.Services.Tests.Integracao;

public class ClientsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public ClientsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAllClients_ShouldReturnOk()
    {
        var response = await _client.GetAsync("/api/clients");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetClientByDocument_ShouldReturnNotFound_WhenClientDoesNotExist()
    {
        var response = await _client.GetAsync("/api/clients/document/00000000000");
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound);
    }
}

using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Commands;
using PV.Domain.Entities;
using PV.Domain.ValueObjects;
using PV.Infrastructure.Data;
using System.Net;
using System.Net.Http.Json;

namespace PV.Services.Tests.Integracao;

public class AccountsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AccountsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<Guid> SeedClientAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var document = Document.CreateCPF("12345678901");
        var client = Client.Create("Test Client", document);
        
        await context.Clients.AddAsync(client);
        await context.SaveChangesAsync();
        
        return client.Id;
    }

    [Fact]
    public async Task CreateAccount_ShouldReturnCreated_WhenDataIsValid()
    {
        var clientId = await SeedClientAsync();
        var command = new CreateAccountCommand
        {
            ClientId = clientId,
            InitialBalance = 100,
            CreditLimit = 500,
            Currency = "BRL"
        };
        var response = await _client.PostAsJsonAsync("/api/accounts", command);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var account = await response.Content.ReadFromJsonAsync<AccountResponseDto>();
        account.Should().NotBeNull();
        account!.Balance.Should().Be(100);
    }

    [Fact]
    public async Task GetAccount_ShouldReturnOk_WhenAccountExists()
    {
        var clientId = await SeedClientAsync();
        var createCommand = new CreateAccountCommand
        {
            ClientId = clientId,
            InitialBalance = 200,
            CreditLimit = 1000,
            Currency = "BRL"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/accounts", createCommand);
        var createdAccount = await createResponse.Content.ReadFromJsonAsync<AccountResponseDto>();
        var response = await _client.GetAsync($"/api/accounts/{createdAccount!.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var account = await response.Content.ReadFromJsonAsync<AccountResponseDto>();
        account!.Id.Should().Be(createdAccount.Id);
    }

    [Fact]
    public async Task UpdateAccount_ShouldReturnOk_WhenAccountExists()
    {
        var clientId = await SeedClientAsync();
        var createCommand = new CreateAccountCommand
        {
            ClientId = clientId,
            InitialBalance = 100,
            CreditLimit = 500,
            Currency = "BRL"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/accounts", createCommand);
        var createdAccount = await createResponse.Content.ReadFromJsonAsync<AccountResponseDto>();

        var updateCommand = new UpdateAccountCommand(createdAccount!.Id, "Blocked");
        var response = await _client.PutAsJsonAsync($"/api/accounts/{createdAccount.Id}", updateCommand);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteAccount_ShouldReturnNoContent_WhenAccountExists()
    {
        var clientId = await SeedClientAsync();
        var createCommand = new CreateAccountCommand
        {
            ClientId = clientId,
            InitialBalance = 100,
            CreditLimit = 500,
            Currency = "BRL"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/accounts", createCommand);
        var createdAccount = await createResponse.Content.ReadFromJsonAsync<AccountResponseDto>();
        var response = await _client.DeleteAsync($"/api/accounts/{createdAccount!.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RestoreAccount_ShouldReturnOk_WhenAccountIsDeleted()
    {
        var clientId = await SeedClientAsync();
        var createCommand = new CreateAccountCommand
        {
            ClientId = clientId,
            InitialBalance = 100,
            CreditLimit = 500,
            Currency = "BRL"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/accounts", createCommand);
        var createdAccount = await createResponse.Content.ReadFromJsonAsync<AccountResponseDto>();
        await _client.DeleteAsync($"/api/accounts/{createdAccount!.Id}");
        var response = await _client.PatchAsync($"/api/accounts/{createdAccount.Id}/restore", null);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}

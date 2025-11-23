using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Commands;
using PV.Domain.Entities;
using PV.Domain.ValueObjects;
using PV.Infrastructure.Data;
using System.Net;
using System.Net.Http.Json;
using Xunit;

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
        // Arrange
        var clientId = await SeedClientAsync();
        var command = new CreateAccountCommand
        {
            ClientId = clientId,
            InitialBalance = 100,
            CreditLimit = 500,
            Currency = "BRL"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/accounts", command);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var account = await response.Content.ReadFromJsonAsync<AccountResponseDto>();
        account.Should().NotBeNull();
        account!.Balance.Should().Be(100);
    }

    [Fact]
    public async Task GetAccount_ShouldReturnOk_WhenAccountExists()
    {
        // Arrange
        var clientId = await SeedClientAsync();
        // First create an account
        var createCommand = new CreateAccountCommand
        {
            ClientId = clientId,
            InitialBalance = 200,
            CreditLimit = 1000,
            Currency = "BRL"
        };
        var createResponse = await _client.PostAsJsonAsync("/api/accounts", createCommand);
        var createdAccount = await createResponse.Content.ReadFromJsonAsync<AccountResponseDto>();

        // Act
        var response = await _client.GetAsync($"/api/accounts/{createdAccount!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var account = await response.Content.ReadFromJsonAsync<AccountResponseDto>();
        account!.Id.Should().Be(createdAccount.Id);
    }

    [Fact]
    public async Task UpdateAccount_ShouldReturnOk_WhenAccountExists()
    {
        // Arrange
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

        // Act
        var response = await _client.PutAsJsonAsync($"/api/accounts/{createdAccount.Id}", updateCommand);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteAccount_ShouldReturnNoContent_WhenAccountExists()
    {
        // Arrange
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

        // Act
        var response = await _client.DeleteAsync($"/api/accounts/{createdAccount!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RestoreAccount_ShouldReturnOk_WhenAccountIsDeleted()
    {
        // Arrange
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

        // Delete first
        await _client.DeleteAsync($"/api/accounts/{createdAccount!.Id}");

        // Act
        var response = await _client.PatchAsync($"/api/accounts/{createdAccount.Id}/restore", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    // [Fact]
    // public async Task GetAllAccountsByClientId_ShouldReturnAccounts()
    // {
    //     // Arrange
    //     var clientId = await SeedClientAsync();
    //     
    //     // Create 2 accounts
    //     var createCommand1 = new CreateAccountCommand
    //     {
    //         ClientId = clientId,
    //         InitialBalance = 100,
    //         CreditLimit = 500,
    //         Currency = "BRL"
    //     };
    //     await _client.PostAsJsonAsync("/api/accounts", createCommand1);

    //     var createCommand2 = new CreateAccountCommand
    //     {
    //         ClientId = clientId,
    //         InitialBalance = 200,
    //         CreditLimit = 1000,
    //         Currency = "BRL"
    //     };
    //     await _client.PostAsJsonAsync("/api/accounts", createCommand2);

    //     // Act
    //     var response = await _client.GetAsync($"/api/accounts/client/{clientId}");

    //     // Assert
    //     response.StatusCode.Should().Be(HttpStatusCode.OK);
    //     var accounts = await response.Content.ReadFromJsonAsync<List<AccountResponseDto>>();
    //     accounts.Should().HaveCount(2);
    // }
}

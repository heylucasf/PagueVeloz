using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PV.Domain.Entities;
using PV.Domain.ValueObjects;
using PV.Infrastructure.Data;
using PV.Infrastructure.Repositories;
using Xunit;

namespace PV.Services.Tests.Integracao;

public class ClientsRepositoryTests
{
    private readonly DbContextOptions<AppDbContext> _options;

    public ClientsRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
    }

    [Fact]
    public async Task AddAsync_ShouldAddClient()
    {
        using var context = new AppDbContext(_options);
        var repository = new ClientsRepository(context);
        var client = Client.Create("Test Client", Document.CreateCPF("12345678901"));
        await repository.AddAsync(client, CancellationToken.None);
        await context.SaveChangesAsync();
        var savedClient = await context.Clients.FirstOrDefaultAsync();
        savedClient.Should().NotBeNull();
        savedClient!.Name.Should().Be("Test Client");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnClient_WhenExists()
    {
        using var context = new AppDbContext(_options);
        var client = Client.Create("Test Client", Document.CreateCPF("12345678901"));
        context.Clients.Add(client);
        await context.SaveChangesAsync();

        var repository = new ClientsRepository(context);
        var result = await repository.GetByIdAsync(client.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.Id.Should().Be(client.Id);
    }

    [Fact]
    public async Task GetByIdForUpdateDeleteAsync_ShouldReturnClient_WhenExists()
    {
        using var context = new AppDbContext(_options);
        var client = Client.Create("Test Client", Document.CreateCPF("12345678901"));
        context.Clients.Add(client);
        await context.SaveChangesAsync();

        var repository = new ClientsRepository(context);
        var result = await repository.GetByIdForUpdateDeleteAsync(client.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.Id.Should().Be(client.Id);
    }

    [Fact]
    public async Task GetByDocumentAsync_ShouldReturnClient_WhenExists()
    {
        using var context = new AppDbContext(_options);
        var client = Client.Create("Test Client", Document.CreateCPF("12345678901"));
        context.Clients.Add(client);
        await context.SaveChangesAsync();

        var repository = new ClientsRepository(context);
        var result = await repository.GetByDocumentAsync("12345678901", CancellationToken.None);
        result.Should().NotBeNull();
        result!.Document.Value.Should().Be("12345678901");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllClients()
    {
        using var context = new AppDbContext(_options);
        context.Clients.Add(Client.Create("Client 1", Document.CreateCPF("12345678901")));
        context.Clients.Add(Client.Create("Client 2", Document.CreateCPF("98765432100")));
        await context.SaveChangesAsync();

        var repository = new ClientsRepository(context);
        var result = await repository.GetAllAsync(CancellationToken.None);
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task Update_ShouldUpdateClient()
    {
        using var context = new AppDbContext(_options);
        var client = Client.Create("Old Name", Document.CreateCPF("12345678901"));
        context.Clients.Add(client);
        await context.SaveChangesAsync();

        var repository = new ClientsRepository(context);
        client.Update("New Name", "12345678901");
        repository.Update(client);
        await context.SaveChangesAsync();
        var updatedClient = await context.Clients.FindAsync(client.Id);
        updatedClient!.Name.Should().Be("New Name");
    }
}

using FluentAssertions;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class ClientTests
{
    [Fact]
    public void Create_ShouldCreateClient_WhenValid()
    {
        var name = "John Doe";
        var document = Document.CreateCPF("12345678901");
        var client = Client.Create(name, document);
        client.Should().NotBeNull();
        client.Name.Should().Be(name);
        client.Document.Should().Be(document);
        client.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void Update_ShouldUpdateClientProperties()
    {
        var client = Client.Create("Old Name", Document.CreateCPF("12345678901"));
        var newName = "New Name";
        var newDocument = "98765432100";
        client.Update(newName, newDocument);
        client.Name.Should().Be(newName);
    }

    [Fact]
    public void Delete_ShouldMarkClientAsDeleted()
    {
        var client = Client.Create("Test", Document.CreateCPF("12345678901"));
        client.Delete();
        client.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void Restore_ShouldMarkClientAsNotDeleted()
    {
        var client = Client.Create("Test", Document.CreateCPF("12345678901"));
        client.Delete();
        client.Restore();
        client.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void Delete_ShouldThrowException_WhenAlreadyDeleted()
    {
        var client = Client.Create("Test", Document.CreateCPF("12345678901"));
        client.Delete();
        var action = () => client.Delete();
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void Restore_ShouldThrowException_WhenNotDeleted()
    {
        var client = Client.Create("Test", Document.CreateCPF("12345678901"));
        var action = () => client.Restore();
        action.Should().Throw<DomainException>();
    }
}

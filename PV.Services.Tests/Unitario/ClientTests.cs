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
        // Arrange
        var name = "John Doe";
        var document = Document.CreateCPF("12345678901");

        // Act
        var client = Client.Create(name, document);

        // Assert
        client.Should().NotBeNull();
        client.Name.Should().Be(name);
        client.Document.Should().Be(document);
        client.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void Update_ShouldUpdateClientProperties()
    {
        // Arrange
        var client = Client.Create("Old Name", Document.CreateCPF("12345678901"));
        var newName = "New Name";
        var newDocument = "98765432100";

        // Act
        client.Update(newName, newDocument);

        // Assert
        client.Name.Should().Be(newName);
    }

    [Fact]
    public void Delete_ShouldMarkClientAsDeleted()
    {
        // Arrange
        var client = Client.Create("Test", Document.CreateCPF("12345678901"));

        // Act
        client.Delete();

        // Assert
        client.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public void Restore_ShouldMarkClientAsNotDeleted()
    {
        // Arrange
        var client = Client.Create("Test", Document.CreateCPF("12345678901"));
        client.Delete();

        // Act
        client.Restore();

        // Assert
        client.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void Delete_ShouldThrowException_WhenAlreadyDeleted()
    {
        // Arrange
        var client = Client.Create("Test", Document.CreateCPF("12345678901"));
        client.Delete();

        // Act
        var action = () => client.Delete();

        // Assert
        action.Should().Throw<DomainException>();
    }

    [Fact]
    public void Restore_ShouldThrowException_WhenNotDeleted()
    {
        // Arrange
        var client = Client.Create("Test", Document.CreateCPF("12345678901"));

        // Act
        var action = () => client.Restore();

        // Assert
        action.Should().Throw<DomainException>();
    }
}

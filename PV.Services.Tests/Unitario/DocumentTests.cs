using FluentAssertions;
using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;
using Xunit;

namespace PV.Services.Tests.Unitario;

public class DocumentTests
{
    [Fact]
    public void CreateCPF_ShouldReturnDocument_WhenValid()
    {
        var cpf = "12345678901"; 
        var document = Document.CreateCPF(cpf);
        document.Should().NotBeNull();
        document.Value.Should().Be(cpf);
        document.Type.Should().Be(DocumentType.CPF);
    }

    [Fact]
    public void CreateCNPJ_ShouldReturnDocument_WhenValid()
    {
        var cnpj = "12345678000199"; 
        var document = Document.CreateCNPJ(cnpj);
        document.Should().NotBeNull();
        document.Value.Should().Be(cnpj);
        document.Type.Should().Be(DocumentType.CNPJ);
    }

    [Fact]
    public void Create_ShouldThrowException_WhenCPFInvalid()
    {
        Assert.Throws<ArgumentException>(() => Document.CreateCPF("123")); 
        Assert.Throws<ArgumentException>(() => Document.CreateCPF(""));
    }

    [Fact]
    public void Create_ShouldThrowException_WhenCNPJInvalid()
    {
        Assert.Throws<ArgumentException>(() => Document.CreateCNPJ("123")); 
        Assert.Throws<ArgumentException>(() => Document.CreateCNPJ(""));
    }

    [Fact]
    public void Equals_ShouldReturnTrue_WhenValuesAreSame()
    {
        var doc1 = Document.CreateCPF("12345678901");
        var doc2 = Document.CreateCPF("12345678901");
        doc1.Equals(doc2).Should().BeTrue();
    }

    [Fact]
    public void ToString_ShouldReturnFormattedValue()
    {
        var doc = Document.CreateCPF("12345678901");
        var str = doc.ToString();
        str.Should().NotBeNullOrEmpty();
        str.Should().Contain("123");
    }
}

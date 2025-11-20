using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;

namespace PV.Domain.Entities;

public class Client
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Document Document { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public ICollection<Account> Accounts { get; private set; } = new List<Account>();
    private Client() { }

    private Client(string name, Document document)
    {
        Id = Guid.NewGuid();
        Name = name;
        Document = document;
        CreatedAt = DateTime.UtcNow;
    }

    public static Client Create(string name, Document document)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Nome não pode ser vazio");

        if (name.Length < 3)
            throw new DomainException("Nome deve ter pelo menos 3 caracteres");

        if (document == null)
            throw new DomainException("Documento é obrigatório");

        return new Client(name, document);
    }

    public void UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new DomainException("Nome não pode ser vazio");

        if (newName.Length < 3)
            throw new DomainException("Nome deve ter pelo menos 3 caracteres");

        Name = newName;
    }
}
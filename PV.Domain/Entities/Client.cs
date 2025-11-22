using PV.Domain.Exceptions;
using PV.Domain.ValueObjects;

namespace PV.Domain.Entities;

public class Client
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Document Document { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }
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

    public void Update(string newName, string document)
    {
        if (!string.IsNullOrWhiteSpace(newName))
        {
            if (newName.Length < 3)
                throw new DomainException("Nome deve ter pelo menos 3 caracteres");
            Name = newName;
        }

        if (!string.IsNullOrWhiteSpace(document))
        {
            Document = Document.Create(document);
        }
    }

    public void Delete()
    {
        if (IsDeleted)
            throw new DomainException("Cliente já está deletado");
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    public void Restore()
    {
        if (!IsDeleted)
            throw new DomainException("Cliente não está deletado");
        IsDeleted = false;
        DeletedAt = null;
    }
}
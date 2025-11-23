namespace PV.Domain.Entities;

public class TransactionType
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

    private TransactionType() { }
}

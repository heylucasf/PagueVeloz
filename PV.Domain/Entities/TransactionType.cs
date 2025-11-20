namespace PV.Domain.Entities;

public class TransactionType
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

    private TransactionType() { }

    //private TransactionType(TransactionTypeEnum type)
    //{
    //    Id = (int)type;
    //    Name = type.ToString();
    //}

    //public static TransactionType FromEnum(TransactionTypeEnum type)
    //{
    //    return new TransactionType(type);
    //}

    //public TransactionTypeEnum ToEnum()
    //{
    //    return (TransactionTypeEnum)Id;
    //}

    //public static IEnumerable<TransactionType> GetAll()
    //{
    //    return Enum.GetValues<TransactionTypeEnum>()
    //        .Select(FromEnum);
    //}
}

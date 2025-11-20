namespace PV.Application.UseCases.Transactions.Commands;

public record CreateTransactionCommand
{
    public string ReferenceId { get; init; } = string.Empty;
    public Guid AccountId { get; init; }
    public string Operation { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = "BRL";
    public Dictionary<string, string>? Metadata { get; init; }
}
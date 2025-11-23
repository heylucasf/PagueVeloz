using PV.Domain.Entities;

namespace PV.Application.DTOs
{
    public record AccountResponseDto
    {
        public Guid Id { get; init; }
        public Guid ClientId { get; init; }
        public decimal Balance { get; init; }
        public decimal ReservedBalance { get; init; }
        public decimal CreditLimit { get; init; }
        public decimal AvailableBalance { get; init; }
        public string Currency { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }

        public static AccountResponseDto FromAccount(Account account)
        {
            return new AccountResponseDto
            {
                Id = account.Id,
                ClientId = account.ClientId,
                Balance = account.Balance.Amount,
                ReservedBalance = account.ReservedBalance.Amount,
                CreditLimit = account.CreditLimit.Amount,
                AvailableBalance = account.GetAvailableBalance().Amount,
                Currency = account.Balance.Currency.Code,
                Status = account.Status.ToString().ToLowerInvariant(),
                CreatedAt = account.CreatedAt
            };
        }
    }
}

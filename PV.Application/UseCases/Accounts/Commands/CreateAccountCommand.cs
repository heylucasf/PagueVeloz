using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Accounts.Commands;

public record CreateAccountCommand : IRequest<AccountResponseDto>
{
    public Guid ClientId { get; init; }
    public string Currency { get; init; } = "BRL";
    public decimal InitialBalance { get; init; }
    public decimal CreditLimit { get; init; }
}
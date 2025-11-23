using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Accounts.Commands
{
    public class UpdateAccountCommand : IRequest<AccountResponseDto>
    {
        public Guid Id { get; }
        public string Status { get; }

        public UpdateAccountCommand(Guid id, string status)
        {
            Id = id;
            Status = status;
        }
    }
}

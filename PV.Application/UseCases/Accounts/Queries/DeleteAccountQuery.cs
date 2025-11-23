using MediatR;

namespace PV.Application.UseCases.Accounts.Queries
{
    public class DeleteAccountQuery : IRequest<Unit>
    {
        public Guid AccountId { get; }
        public DeleteAccountQuery(Guid accountId)
        {
            AccountId = accountId;
        }
    }
}

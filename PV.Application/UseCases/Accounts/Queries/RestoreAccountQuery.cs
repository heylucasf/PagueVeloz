using MediatR;

namespace PV.Application.UseCases.Accounts.Queries
{
    public class RestoreAccountQuery : IRequest<Unit>
    {
        public Guid AccountId { get; }
        public RestoreAccountQuery(Guid accountId)
        {
            AccountId = accountId;
        }
    }
}

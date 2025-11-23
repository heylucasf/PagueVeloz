using MediatR;

namespace PV.Application.UseCases.Clients.Queries
{
    public class RestoreClientQuery : IRequest<Unit>
    {
        public Guid Id { get; }

        public RestoreClientQuery(Guid id)
        {
            Id = id;
        }
    }
}

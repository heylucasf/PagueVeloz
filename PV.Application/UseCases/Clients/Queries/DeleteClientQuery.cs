using MediatR;

namespace PV.Application.UseCases.Clients.Queries
{
    public class DeleteClientQuery : IRequest<Unit>
    {
        public Guid Id { get; }
        public DeleteClientQuery(Guid id)
        {
            Id = id;
        }
    }
}

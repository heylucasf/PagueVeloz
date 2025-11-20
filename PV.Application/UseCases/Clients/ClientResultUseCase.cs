using PV.Domain.Entities;

namespace PV.Application.UseCases.Clients
{
    public record ClientResult
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Document { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }

        public static ClientResult FromClient(Client client)
        {
            return new ClientResult
            {
                Id = client.Id,
                Name = client.Name,
                Document = client.Document.Value,
                CreatedAt = client.CreatedAt
            };
        }
    }
}

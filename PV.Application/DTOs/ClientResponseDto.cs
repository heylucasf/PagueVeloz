using PV.Domain.Entities;

namespace PV.Application.DTOs
{
    public record ClientResponseDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Document { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }

        public static ClientResponseDto FromClient(Client client)
        {
            return new ClientResponseDto
            {
                Id = client.Id,
                Name = client.Name,
                Document = client.Document.Value,
                CreatedAt = client.CreatedAt
            };
        }
    }
}

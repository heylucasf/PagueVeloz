using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Clients.Commands
{
    public class UpdateClientCommand : IRequest<ClientResponseDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Document { get; set; } = string.Empty;

        public UpdateClientCommand(Guid id, string name, string document)
        {
            Id = id;
            Name = name;
            Document = document;
        }
    }
}

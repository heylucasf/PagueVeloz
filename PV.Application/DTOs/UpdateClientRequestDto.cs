using MediatR;

namespace PV.Application.DTOs
{
    public class UpdateClientRequestDto : IRequest<ClientResponseDto>
    {
        public string Name { get; set; } = string.Empty;
        public string Document { get; set; } = string.Empty;
    }
}

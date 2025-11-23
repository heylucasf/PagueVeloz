using MediatR;

namespace PV.Application.DTOs
{
    public class UpdateAccountRequestDto : IRequest<AccountResponseDto>
    {
        public string Status { get; set; } = string.Empty;
    }
}

using MediatR;
using PV.Application.DTOs;

namespace PV.Application.UseCases.Clients.Commands;

public record CreateClientCommand : IRequest<ClientResponseDto>
{
    public string Name { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
}
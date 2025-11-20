namespace PV.Application.UseCases.Clients.Commands;

public record CreateClientCommand
{
    public string Name { get; init; } = string.Empty;
    public string Document { get; init; } = string.Empty;
}
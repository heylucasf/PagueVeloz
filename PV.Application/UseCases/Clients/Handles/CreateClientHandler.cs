using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.DTOs;
using PV.Application.UseCases.Clients.Commands;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;

namespace PV.Application.UseCases.Clients.Handles;

public class CreateClientHandler : IRequestHandler<CreateClientCommand, ClientResponseDto>
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CreateClientHandler> _logger;

    public CreateClientHandler(IUnitOfWork uow, ILogger<CreateClientHandler> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<ClientResponseDto> Handle(CreateClientCommand command, CancellationToken cancellationToken)
    {
        var document = Document.Create(command.Document);

        var existing = await _uow.Clients.GetByDocumentAsync(document.Value, cancellationToken);
        if (existing != null)
            throw new DomainException($"Já existe cliente com o documento {command.Document}");

        var client = Client.Create(command.Name, document);

        await _uow.Clients.AddAsync(client, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Cliente criado {ClientId}", client.Id);

        return ClientResponseDto.FromClient(client);
    }
}

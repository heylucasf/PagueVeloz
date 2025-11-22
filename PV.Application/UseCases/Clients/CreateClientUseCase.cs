using Microsoft.Extensions.Logging;
using PV.Application.UseCases.Clients.Commands;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;
using PV.Domain.ValueObjects;

namespace PV.Application.UseCases.Clients;

public class CreateClientUseCase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CreateClientUseCase> _logger;

    public CreateClientUseCase(IUnitOfWork uow, ILogger<CreateClientUseCase> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<ClientResult> ExecuteAsync(CreateClientCommand command, CancellationToken cancellationToken)
    {
        var document = Document.Create(command.Document);

        var existing = await _uow.Clients.GetByDocumentAsync(document.Value, cancellationToken);
        if (existing != null)
        {
            throw new DomainException($"Já existe um cliente cadastrado com o documento: {command.Document}");
        }

        var client = Client.Create(command.Name, document);

        await _uow.Clients.AddAsync(client, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Cliente criado: {ClientId} - {Name}", client.Id, client.Name);

        return ClientResult.FromClient(client);
    }
}
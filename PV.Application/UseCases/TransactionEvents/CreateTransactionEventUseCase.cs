using Microsoft.Extensions.Logging;
using PV.Application.UseCases.TransactionEvents.Commands;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.TransactionEvents;

public class CreateTransactionEventUseCase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CreateTransactionEventUseCase> _logger;

    public CreateTransactionEventUseCase(IUnitOfWork uow, ILogger<CreateTransactionEventUseCase> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<TransactionEventResultUseCase> ExecuteAsync(CreateTransactionEventCommand command, CancellationToken cancellationToken)
    {
        var transaction = await _uow.Transactions.GetByIdAsync(command.TransactionId, cancellationToken);
        if (transaction == null)
        {
            throw new DomainException($"Transação não encontrada: {command.TransactionId}");
        }

        var transactionEvent = TransactionEvent.Create(
            command.TransactionId,
            command.EventType,
            command.EventData
        );

        await _uow.TransactionEvents.AddAsync(transactionEvent, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Evento de transação criado: {EventId} - {EventType}", 
            transactionEvent.Id, transactionEvent.EventType);

        return TransactionEventResultUseCase.FromTransactionEvent(transactionEvent);
    }
}
using MediatR;
using Microsoft.Extensions.Logging;
using PV.Application.DTOs;
using PV.Application.UseCases.TransactionEvents.Commands;
using PV.Domain.Entities;
using PV.Domain.Exceptions;
using PV.Domain.Interfaces;

namespace PV.Application.UseCases.TransactionEvents.Handles;

public class CreateTransactionEventHandle : IRequestHandler<CreateTransactionEventCommand, TransactionEventResponseDto>
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CreateTransactionEventHandle> _logger;

    public CreateTransactionEventHandle(IUnitOfWork uow, ILogger<CreateTransactionEventHandle> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<TransactionEventResponseDto> Handle(CreateTransactionEventCommand command, CancellationToken cancellationToken)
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

        return TransactionEventResponseDto.FromTransactionEvent(transactionEvent);
    }
}
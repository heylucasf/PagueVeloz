using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PV.Application.DTOs;
using PV.Application.UseCases.TransactionEvents.Commands;
using PV.Application.UseCases.TransactionEvents.Queries;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/transactions/{transactionId:guid}/events")]
public class TransactionEventsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TransactionEventsController> _logger;

    public TransactionEventsController(IMediator mediator, ILogger<TransactionEventsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TransactionEventResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(Guid transactionId, [FromBody] CreateTransactionEventCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(command with { TransactionId = transactionId }, cancellationToken);
            return CreatedAtAction(nameof(GetByTransactionId), new { transactionId = result.TransactionId }, result);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao criar evento de transação");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar evento de transação");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TransactionEventResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByTransactionId(Guid transactionId, CancellationToken cancellationToken)
    {
        var events = await _mediator.Send(new GetTransactionEventsByIdQuery(transactionId), cancellationToken);
        return Ok(events);
    }

}
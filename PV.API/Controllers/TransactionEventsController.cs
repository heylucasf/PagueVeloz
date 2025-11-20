using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PV.Application.UseCases.TransactionEvents;
using PV.Application.UseCases.TransactionEvents.Commands;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/transactions/{transactionId:guid}/events")]
public class TransactionEventsController : ControllerBase
{
    private readonly CreateTransactionEventUseCase _createUseCase;
    private readonly GetTransactionEventsByTransactionIdUseCase _getByTransactionIdUseCase;
    private readonly IValidator<CreateTransactionEventCommand> _validator;
    private readonly ILogger<TransactionEventsController> _logger;

    public TransactionEventsController(
        CreateTransactionEventUseCase createUseCase,
        GetTransactionEventsByTransactionIdUseCase getByTransactionIdUseCase,
        IValidator<CreateTransactionEventCommand> validator,
        ILogger<TransactionEventsController> logger)
    {
        _createUseCase = createUseCase;
        _getByTransactionIdUseCase = getByTransactionIdUseCase;
        _validator = validator;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TransactionEventResultUseCase>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByTransactionId(Guid transactionId, CancellationToken cancellationToken)
    {
        var events = await _getByTransactionIdUseCase.ExecuteAsync(transactionId, cancellationToken);
        return Ok(events);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TransactionEventResultUseCase), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        Guid transactionId, 
        [FromBody] CreateTransactionEventCommand command, 
        CancellationToken cancellationToken)
    {
        try
        {
            var commandWithTransactionId = command with { TransactionId = transactionId };

            var validationResult = await _validator.ValidateAsync(commandWithTransactionId, cancellationToken);
            if (!validationResult.IsValid)
            {
                return BadRequest(new
                {
                    errors = validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        message = e.ErrorMessage
                    })
                });
            }

            var result = await _createUseCase.ExecuteAsync(commandWithTransactionId, cancellationToken);
            
            return CreatedAtAction(
                nameof(GetByTransactionId), 
                new { transactionId = result.TransactionId }, 
                result);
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
}
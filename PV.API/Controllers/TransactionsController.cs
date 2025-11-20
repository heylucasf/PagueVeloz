using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PV.Application.UseCases.Transactions;
using PV.Application.UseCases.Transactions.Commands;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly CreateTransactionUseCase _createTransactionUseCase;
    private readonly IValidator<CreateTransactionCommand> _validator;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(
        CreateTransactionUseCase createTransactionUseCase,
        IValidator<CreateTransactionCommand> validator,
        ILogger<TransactionsController> logger)
    {
        _createTransactionUseCase = createTransactionUseCase;
        _validator = validator;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TransactionResultUseCase), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Process(
        [FromBody] CreateTransactionCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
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

            var result = await _createTransactionUseCase.ExecuteAsync(command, cancellationToken);

            return Ok(result);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao processar transação");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar transação");
            return StatusCode(500, new { error = "Erro interno ao processar transação" });
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(Guid id)
    {
        // TODO: Implementar GetTransactionByIdUseCase
        return Ok(new { message = "Implementar query use case" });
    }
}
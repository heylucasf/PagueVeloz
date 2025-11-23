using MediatR;
using Microsoft.AspNetCore.Mvc;
using PV.Application.DTOs;
using PV.Application.UseCases.Transactions.Commands;
using PV.Application.UseCases.Transactions.Queries;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly Serilog.ILogger _logger;

    public TransactionsController(IMediator mediator, Serilog.ILogger logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TransactionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Process([FromBody] CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(command, cancellationToken);
            return Ok(result);
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[TRANSACTION] Erro de domínio - {ErrorMessage}", ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[TRANSACTION] Erro ao processar - {ErrorMessage}", ex.Message);
            return StatusCode(500, new { error = "Erro interno ao processar transa??o" });
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(IEnumerable<TransactionResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(new GetTransactionByIdQuery(id), cancellationToken);
            if (result == null) return NotFound();
            return Ok(result);
        }
        catch (DomainException ex)
        {
            _logger.Error(ex, "[TRANSACTION] Erro ao obter - {ErrorMessage}", ex.Message);
            return BadRequest(new { error = ex.Message
        });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[TRANSACTION] Erro ao obter - {ErrorMessage}", ex.Message);
            return StatusCode(500, new { error = "Erro interno ao processar requisi??o" });
        }
    }
}
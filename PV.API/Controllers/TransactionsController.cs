using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PV.Application.DTOs;
using PV.Application.UseCases.Transactions.Commands;
using PV.Application.UseCases.Transactions.Handles;
using PV.Application.UseCases.Transactions.Queries;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(IMediator mediator, ILogger<TransactionsController> logger)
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
            _logger.LogError(ex, "Erro ao obter a transação");
            return BadRequest(new { error = ex.Message
        });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter a transação");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }
}
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Commands;
using PV.Application.UseCases.Clients.Commands;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger _logger;

    public ClientsController(IMediator mediator, ILogger<ClientsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClientResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateClientCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetByDocument), new { document = result.Document }, result);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao criar cliente");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar cliente");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }

    [HttpGet("{document}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByDocument(string document, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetClientByDocumentQuery(document);
            var result = await _mediator.Send(query, cancellationToken);
            if (result == null) return NotFound();

            return Ok(result);
        }
        catch (DomainException ex)
        {
            _logger.LogError(ex, "Erro ao obter cliente por documento");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter cliente por documento");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllClientsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateClient(Guid id, [FromBody] UpdateClientRequestDto command, CancellationToken cancellationToken)
    {
        try
        {
            var result =  await _mediator.Send(new UpdateClientCommand(id, command.Name, command.Document), cancellationToken);
            return Ok(new { message = "Cliente atualizado com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao atualizar cliente");
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar cliente");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteClient(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new DeleteClientQuery(id), cancellationToken);
            return Ok(new { message = "Cliente deletado com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao excluir cliente");
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Cliente não encontrado" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao excluir cliente");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }

    [HttpPatch("{id:guid}/restore")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RestoreClient(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new RestoreClientQuery(id), cancellationToken);
            return Ok(new { message = "Cliente restaurado com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao restaurar cliente");
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Cliente não encontrado" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao restaurar cliente");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }
}

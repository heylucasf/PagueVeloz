using MediatR;
using Microsoft.AspNetCore.Mvc;
using PV.Application.DTOs;
using PV.Application.UseCases.Clients.Commands;
using PV.Application.UseCases.Clients.Queries;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly Serilog.ILogger _logger;

    public ClientsController(IMediator mediator, Serilog.ILogger logger)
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
            _logger.Warning(ex, "[CLIENT] Erro de dom�nio ao criar cliente");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[CLIENT] Erro ao criar cliente");
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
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
            if (result == null)
            {
                _logger.Information("[CLIENT] Cliente n�o encontrado - Document: {Document}", document);
                return NotFound();
            }

            return Ok(result);
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[CLIENT] Erro ao obter cliente por documento");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[CLIENT] Erro ao obter cliente por documento");
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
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
            var result = await _mediator.Send(new UpdateClientCommand(id, command.Name, command.Document), cancellationToken);
            _logger.Information("[CLIENT] Cliente atualizado - Id: {ClientId}", id);
            return Ok(new { message = "Cliente atualizado com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[CLIENT] Erro de dom�nio ao atualizar cliente - Id: {ClientId}", id);
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            _logger.Information("[CLIENT] Atualiza��o falhou - cliente n�o encontrado - Id: {ClientId}", id);
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[CLIENT] Erro ao atualizar cliente - Id: {ClientId}", id);
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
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
            _logger.Information("[CLIENT] Cliente deletado - Id: {ClientId}", id);
            return Ok(new { message = "Cliente deletado com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[CLIENT] Erro de dom�nio ao excluir cliente - Id: {ClientId}", id);
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            _logger.Information("[CLIENT] Exclus�o falhou - cliente n�o encontrado - Id: {ClientId}", id);
            return NotFound(new { error = "Cliente n�o encontrado" });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[CLIENT] Erro ao excluir cliente - Id: {ClientId}", id);
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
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
            _logger.Information("[CLIENT] Cliente restaurado - Id: {ClientId}", id);
            return Ok(new { message = "Cliente restaurado com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[CLIENT] Erro de dom�nio ao restaurar cliente - Id: {ClientId}", id);
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            _logger.Information("[CLIENT] Restaura��o falhou - cliente n�o encontrado - Id: {ClientId}", id);
            return NotFound(new { error = "Cliente n�o encontrado" });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[CLIENT] Erro ao restaurar cliente - Id: {ClientId}", id);
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
        }
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using PV.Application.DTOs;
using PV.Application.UseCases.Accounts.Commands;
using PV.Application.UseCases.Accounts.Queries;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly Serilog.ILogger _logger;

    public AccountsController(IMediator mediator, Serilog.ILogger logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(AccountResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[ACCOUNT] Erro de dom�nio ao criar conta");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[ACCOUNT] Erro ao criar conta");
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _mediator.Send(new GetAccountByIdQuery(id), cancellationToken);
            if (result == null) return NotFound();

            return Ok(result);
        }
        catch (DomainException ex)
        {
            _logger.Error(ex, "[ACCOUNT] Erro ao obter a Conta por ID");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[ACCOUNT] Erro ao obter a Conta por ID");
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
        }
    }

    [HttpGet("/api/clients/{clientId:guid}/accounts")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByClientId(Guid clientId, CancellationToken cancellationToken)
    {
        try
        {
            var results = await _mediator.Send(new GetAllAccountsByClientIdQuery(clientId), cancellationToken);
            if (results == null) return NotFound();
            return Ok(results);
        }
        catch (DomainException ex)
        {
            _logger.Error(ex, "[ACCOUNT] Erro ao obter Contas por Client ID");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[ACCOUNT] Erro ao obter Contas por Client ID");
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateAccount(Guid id, [FromBody] UpdateAccountRequestDto command, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new UpdateAccountCommand(id, command.Status), cancellationToken);
            return Ok(new { message = "Conta atualizada com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[ACCOUNT] Erro de dom�nio ao atualizar conta");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[ACCOUNT] Erro ao atualizar conta");
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteAccount(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new DeleteAccountQuery(id), cancellationToken);
            return Ok(new { message = "Conta exclu�da com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[ACCOUNT] Erro de dom�nio ao excluir conta");
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Conta n�o encontrada" });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[ACCOUNT] Erro ao excluir conta");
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
            await _mediator.Send(new RestoreAccountQuery(id), cancellationToken);
            return Ok(new { message = "Conta restaurada com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.Warning(ex, "[ACCOUNT] Erro de dom�nio ao restaurar conta");
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Conta n�o encontrada" });
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "[ACCOUNT] Erro ao restaurar conta");
            return StatusCode(500, new { error = "Erro interno ao processar requisi��o" });
        }
    }
}
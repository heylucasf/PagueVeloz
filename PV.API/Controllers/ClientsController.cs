using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PV.Application.UseCases.Clients;
using PV.Application.UseCases.Clients.Commands;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly CreateClientUseCase _createClientUseCase;
    private readonly IValidator<CreateClientCommand> _createValidator;
    private readonly ILogger<ClientsController> _logger;
    private readonly GetClientByDocumentUseCase _getClientByDocument;
    private readonly GetAllClientsUseCase _getAllClientsUseCase;
    private readonly IValidator<UpdateClientCommand> _updateValidator;
    private readonly UpdateClientUseCase _updateClientUseCase;
    private readonly DeleteClientUseCase _deleteClientUseCase;
    private readonly RestoreClientUseCase _restoreClientUseCase;

    public ClientsController(
        CreateClientUseCase createClientUseCase,
        IValidator<CreateClientCommand> validator,
        ILogger<ClientsController> logger,
        GetClientByDocumentUseCase getClientByDocument,
        GetAllClientsUseCase getAllClientsUseCase,
        IValidator<UpdateClientCommand> updateClientCommand,
        UpdateClientUseCase updateClientUseCase,
        DeleteClientUseCase deleteClientUseCase,
        RestoreClientUseCase restoreClientUseCase)
    {
        _createClientUseCase = createClientUseCase;
        _createValidator = validator;
        _logger = logger;
        _getClientByDocument = getClientByDocument;
        _getAllClientsUseCase = getAllClientsUseCase;
        _updateValidator = updateClientCommand;
        _updateClientUseCase = updateClientUseCase;
        _deleteClientUseCase = deleteClientUseCase;
        _restoreClientUseCase = restoreClientUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClientResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateClientCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(command, cancellationToken);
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

            var result = await _createClientUseCase.ExecuteAsync(command, cancellationToken);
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
            var result = await _getClientByDocument.ExecuteAsync(document, cancellationToken);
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
        var result = await _getAllClientsUseCase.ExecuteAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateClient(Guid id, [FromBody] UpdateClientCommand command, CancellationToken cancellationToken)
    {
        var validationResult = await _updateValidator.ValidateAsync(command, cancellationToken);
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

        try
        {
            await _updateClientUseCase.ExecuteAsync(id, command, cancellationToken);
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
            await _deleteClientUseCase.ExecuteAsync(id, cancellationToken);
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
            await _restoreClientUseCase.ExecuteAsync(id, cancellationToken);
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

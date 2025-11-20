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
    private readonly IValidator<CreateClientCommand> _validator;
    private readonly ILogger<ClientsController> _logger;
    private readonly GetClientByDocumentUseCase _getClientByDocument;
    private readonly GetAllClientsUseCase _getAllClientsUseCase;

    public ClientsController(
        CreateClientUseCase createClientUseCase,
        IValidator<CreateClientCommand> validator,
        ILogger<ClientsController> logger,
        GetClientByDocumentUseCase getClientByDocument,
        GetAllClientsUseCase getAllClientsUseCase)
    {
        _createClientUseCase = createClientUseCase;
        _validator = validator;
        _logger = logger;
        _getClientByDocument = getClientByDocument;
        _getAllClientsUseCase = getAllClientsUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClientResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateClientCommand command, CancellationToken cancellationToken)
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

            var result = await _createClientUseCase.ExecuteAsync(command, cancellationToken);
            return CreatedAtAction(nameof(GetByDocument), new { id = result.Id }, result);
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

    [HttpPut("{id}")]
    public IActionResult UpdateClient(int id)
    {
        // TODO: Implmentar UpdateClient; Nome, Document, DocumentType
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteClient(int id)
    {
        //TODO Implementar DeleteClient mas por status. Exemplo: Campo isDeleted true ou false, não deletar do banco.
        return NoContent();
    } 
}

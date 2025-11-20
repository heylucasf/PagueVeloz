using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PV.Application.UseCases.Accounts;
using PV.Application.UseCases.Accounts.Commands;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController : ControllerBase
{
    private readonly CreateAccountUseCase _createAccountUseCase;
    private readonly IValidator<CreateAccountCommand> _validator;
    private readonly ILogger<AccountsController> _logger;
    private readonly GetAccountByIdUseCase _getAccountByIdUseCase;
    private readonly GetAllAccountsByClientIdUseCase _getAccountsByClientIdUseCase;

    public AccountsController(
        CreateAccountUseCase createAccountUseCase,
        IValidator<CreateAccountCommand> validator,
        ILogger<AccountsController> logger,
        GetAccountByIdUseCase getAccountByIdUseCase,
        GetAllAccountsByClientIdUseCase getAllAccountsByClientIdUseCase)
    {
        _createAccountUseCase = createAccountUseCase;
        _validator = validator;
        _logger = logger;
        _getAccountByIdUseCase = getAccountByIdUseCase;
        _getAccountsByClientIdUseCase = getAllAccountsByClientIdUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(AccountResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command, CancellationToken cancellationToken)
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

            var result = await _createAccountUseCase.ExecuteAsync(command, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao criar conta");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar conta");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _getAccountByIdUseCase.ExecuteAsync(id, cancellationToken);
            if (result == null) return NotFound();

            return Ok(result);
        }
        catch (DomainException ex)
        {
            _logger.LogError(ex, "Erro ao obter a Conta por ID");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter a Conta por ID");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }

    [HttpGet("/api/clients/{clientId:guid}/accounts")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByClientId(Guid clientId, CancellationToken cancellationToken)
    {
        try
        {
            var results = await _getAccountsByClientIdUseCase.ExecuteAsync(clientId, cancellationToken);
            if (results == null) return NotFound();
            return Ok(results);
        }
        catch (DomainException ex)
        {
            _logger.LogError(ex, "Erro ao obter Contas por Client ID");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao obter Contas por Client ID");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }

    [HttpPut]
    public IActionResult Update()
    {
        //TODO: Implementar Update de conta; status
        return StatusCode(501, new { error = "Not Implemented" });
    }

    [HttpDelete]
    public IActionResult Delete()
    {
        //TODO: Implementar Delete de conta mas por status. Exemplo: Campo isDeleted true ou false, não deletar do banco.
        return StatusCode(501, new { error = "Not Implemented" });
    }
}
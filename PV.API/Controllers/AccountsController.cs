using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PV.Application.UseCases.Accounts;
using PV.Application.UseCases.Accounts.Commands;
using PV.Application.UseCases.Clients;
using PV.Domain.Exceptions;

namespace PV.API.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController : ControllerBase
{
    private readonly CreateAccountUseCase _createAccountUseCase;
    private readonly IValidator<CreateAccountCommand> _createValidator;
    private readonly ILogger<AccountsController> _logger;
    private readonly GetAccountByIdUseCase _getAccountByIdUseCase;
    private readonly GetAllAccountsByClientIdUseCase _getAccountsByClientIdUseCase;
    private readonly IValidator<UpdateAccountCommand> _updateValidator;
    private readonly UpdateAccountUseCase _updateAccountUseCase;
    private readonly DeleteAccountUseCase _deleteAccountUseCase;
    private readonly RestoreAccountUseCase _restoreAccountUseCase;

    public AccountsController(
        CreateAccountUseCase createAccountUseCase,
        IValidator<CreateAccountCommand> createValidator,
        ILogger<AccountsController> logger,
        GetAccountByIdUseCase getAccountByIdUseCase,
        GetAllAccountsByClientIdUseCase getAllAccountsByClientIdUseCase,
        IValidator<UpdateAccountCommand> updateValidator,
        UpdateAccountUseCase updateAccountUseCase,
        DeleteAccountUseCase deleteAccountUseCase,
        RestoreAccountUseCase restoreAccountUseCase)
    {
        _createAccountUseCase = createAccountUseCase;
        _createValidator = createValidator;
        _logger = logger;
        _getAccountByIdUseCase = getAccountByIdUseCase;
        _getAccountsByClientIdUseCase = getAllAccountsByClientIdUseCase;
        _updateValidator = updateValidator;
        _updateAccountUseCase = updateAccountUseCase;
        _deleteAccountUseCase = deleteAccountUseCase;
        _restoreAccountUseCase = restoreAccountUseCase;

    }

    [HttpPost]
    [ProducesResponseType(typeof(AccountResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command, CancellationToken cancellationToken)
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
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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

    [HttpPatch("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateAccount(Guid id, [FromBody] UpdateAccountCommand command, CancellationToken cancellationToken)
    {
        try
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

            await _updateAccountUseCase.ExecuteAsync(id, command, cancellationToken);
            return Ok(new { message = "Conta atualizada com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao atualizar conta");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar conta");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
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
            await _deleteAccountUseCase.ExecuteAsync(id, cancellationToken);
            return Ok(new { message = "Conta excluída com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao excluir conta");
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Conta não encontrada" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao excluir conta");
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
            await _restoreAccountUseCase.ExecuteAsync(id, cancellationToken);
            return Ok(new { message = "Conta restaurada com sucesso" });
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Erro de domínio ao restaurar conta");
            return BadRequest(new { error = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { error = "Conta não encontrada" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao restaurar conta");
            return StatusCode(500, new { error = "Erro interno ao processar requisição" });
        }
    }
}
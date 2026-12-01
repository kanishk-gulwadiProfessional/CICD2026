using CiCd.Models;
using CiCd.Services;
using Microsoft.AspNetCore.Mvc;

namespace CiCd.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BankAccountsController(IBankAccountService bankAccountService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BankAccount>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<BankAccount>> GetAccounts() =>
        Ok(bankAccountService.GetAllAccounts());

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BankAccount), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<BankAccount> GetAccountById(Guid id)
    {
        var account = bankAccountService.GetAccountById(id);
        return account is null ? NotFound() : Ok(account);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BankAccount), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<BankAccount> CreateAccount(CreateBankAccountRequest request)
    {
        var account = bankAccountService.CreateAccount(request.AccountHolderName);
        return CreatedAtAction(nameof(GetAccountById), new { id = account.Id }, account);
    }

    [HttpPost("{id:guid}/deposit")]
    [ProducesResponseType(typeof(BankAccount), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<BankAccount> Deposit(Guid id, BalanceChangeRequest request) =>
        MapOperationResult(bankAccountService.Deposit(id, request.Amount));

    [HttpPost("{id:guid}/withdraw")]
    [ProducesResponseType(typeof(BankAccount), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<BankAccount> Withdraw(Guid id, BalanceChangeRequest request) =>
        MapOperationResult(bankAccountService.Withdraw(id, request.Amount));

    private ActionResult<BankAccount> MapOperationResult(BankAccountOperationResult result)
    {
        if (result.NotFound)
        {
            return NotFound(new ProblemDetails { Title = result.Error });
        }

        if (result.Error is not null)
        {
            return BadRequest(new ProblemDetails { Title = result.Error });
        }

        return Ok(result.Account);
    }
}

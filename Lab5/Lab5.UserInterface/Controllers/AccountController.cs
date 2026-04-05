using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;
using Itmo.ObjectOrientedProgramming.Lab5.UserInterface.Models;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.UserInterface.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    public ActionResult<Account> CreateAccount([FromHeader(Name = "Session-Id")] Guid sessionId, [FromBody] CreateAccountRequest request)
    {
        try
        {
            Account account = _accountService.CreateAccount(sessionId, request.AccountNumber, request.Pin);
            return Ok(account);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("balance")]
    public ActionResult<decimal> GetBalance([FromHeader(Name = "Session-Id")] Guid sessionId)
    {
        try
        {
            decimal balance = _accountService.GetBalance(sessionId);
            return Ok(balance);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }

    [HttpPost("withdraw")]
    public ActionResult Withdraw([FromHeader(Name = "Session-Id")] Guid sessionId, [FromBody] WithdrawRequest request)
    {
        try
        {
            _accountService.Withdraw(sessionId, request.Amount);
            return Ok();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("deposit")]
    public ActionResult Deposit([FromHeader(Name = "Session-Id")] Guid sessionId, [FromBody] DepositRequest request)
    {
        try
        {
            _accountService.Deposit(sessionId, request.Amount);
            return Ok();
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

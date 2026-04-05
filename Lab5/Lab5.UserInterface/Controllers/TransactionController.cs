using Itmo.ObjectOrientedProgramming.Lab5.Core.Domain.Model;
using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.UserInterface.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpGet("history")]
    public ActionResult<IReadOnlyCollection<Transaction>> GetTransactionHistory([FromHeader(Name = "Session-Id")] Guid sessionId)
    {
        try
        {
            IReadOnlyCollection<Transaction> history = _transactionService.GetTransactionHistory(sessionId);
            return Ok(history);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}

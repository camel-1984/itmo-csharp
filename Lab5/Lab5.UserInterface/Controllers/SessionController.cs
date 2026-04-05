using Itmo.ObjectOrientedProgramming.Lab5.Core.Ports.Left;
using Itmo.ObjectOrientedProgramming.Lab5.UserInterface.Models;
using Microsoft.AspNetCore.Mvc;

namespace Itmo.ObjectOrientedProgramming.Lab5.UserInterface.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("user")]
    public ActionResult<Guid> CreateUserSession([FromBody] CreateUserSessionRequest request)
    {
        try
        {
            Guid sessionId = _sessionService.CreateUserSession(request.AccountNumber, request.Pin);
            return Ok(sessionId);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("admin")]
    public ActionResult<Guid> CreateAdminSession([FromBody] CreateAdminSessionRequest request)
    {
        try
        {
            Guid sessionId = _sessionService.CreateAdminSession(request.SystemPassword);
            return Ok(sessionId);
        }
        catch (ArgumentException ex)
        {
            return Unauthorized(ex.Message);
        }
    }

    [HttpDelete("{sessionId:guid}")]
    public ActionResult DeleteSession(Guid sessionId)
    {
        _sessionService.DeleteSession(sessionId);
        return NoContent();
    }
}

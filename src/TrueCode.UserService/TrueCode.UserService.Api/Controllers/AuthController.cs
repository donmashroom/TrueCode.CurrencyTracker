using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrueCode.UserService.Application.Abstractions;
using TrueCode.UserService.Application.Commands;

namespace TrueCode.UserService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ITokenBlacklist _tokenBlacklist;

    public AuthController(
        IMediator mediator,
        ITokenBlacklist tokenBlacklist)
    {
        _mediator = mediator;
        _tokenBlacklist = tokenBlacklist;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterUserCommand command,
        CancellationToken ct)
    {
        await _mediator.Send(command, ct);
        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginUserCommand command,
        CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
            return Unauthorized(result.Error);

        return Ok(new { token = result.Value });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        if (string.IsNullOrEmpty(token))
            return BadRequest();

        await _tokenBlacklist.AddAsync(token, DateTime.UtcNow.AddMinutes(60)); // или до exp токена
        return Ok();
    }
}
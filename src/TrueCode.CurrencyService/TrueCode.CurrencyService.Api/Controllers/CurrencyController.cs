using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using TrueCode.CurrencyService.Application.Queries;

namespace TrueCode.CurrencyService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurrencyController : ControllerBase
{
    private readonly IMediator _mediator;

    public CurrencyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllCurrenciesQuery(), ct);
        return Ok(result);
    }

    [HttpGet("favorites")]
    public async Task<IActionResult> GetFavoriteCurrencies(CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Name);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out Guid userId))
            return Unauthorized();

        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var result = await _mediator.Send(new GetUserFavoriteCurrenciesQuery(userId, token), ct);
        return Ok(result);
    }
}
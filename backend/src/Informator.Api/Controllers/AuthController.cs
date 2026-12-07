using Informator.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Informator.Api.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken ct)
    {
        var result = await authService.RegisterAsync(command, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand command, CancellationToken ct)
    {
        var result = await authService.LoginAsync(command, ct);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<MeResult>> Me(CancellationToken ct)
    {
        var claimValue = User.FindFirstValue("Id");
        if(!int.TryParse(claimValue, out int claimValueInt)) return StatusCode(StatusCodes.Status401Unauthorized);

        return await authService.MeAsync(claimValueInt, ct);
    }
}

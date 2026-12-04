using Informator.Application.Auth;
using Microsoft.AspNetCore.Mvc;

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
}

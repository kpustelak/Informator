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
}

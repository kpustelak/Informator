using Informator.Application.Workspaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Informator.Api.Controllers;

[ApiController]
[Route("workspaces")]
[Authorize]
public sealed class WorkspacesController(WorkspaceService workspaceService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateWorkspaceCommand command, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue("Id"), out int userId)) return StatusCode(StatusCodes.Status401Unauthorized);

        var result = await workspaceService.CreateWorkspaceAsync(command, userId, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpGet]
    public async Task<ActionResult<List<UserWorkspaceResult>>> List(CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue("Id"), out int userId)) return StatusCode(StatusCodes.Status401Unauthorized);

        return await workspaceService.ListWorkspacesAsync(userId, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserWorkspaceResult>> Get(int id, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue("Id"), out int userId)) return StatusCode(StatusCodes.Status401Unauthorized);
        return await workspaceService.GetUserWorkspaceAsync(userId, id, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue("Id"), out int userId)) return StatusCode(StatusCodes.Status401Unauthorized);
        await workspaceService.DeleteUserWorkspaceAsync(userId, id, ct);
        return NoContent();
    }
}


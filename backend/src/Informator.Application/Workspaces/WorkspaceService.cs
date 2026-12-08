using FluentValidation;
using Informator.Application.Common.Errors;
using Informator.Domain.Entities;

namespace Informator.Application.Workspaces;

public class WorkspaceService(IValidator<CreateWorkspaceCommand> validator, IWorkspaceRepository workspaceRepository)
{
    public async Task<WorkspaceResult> CreateWorkspaceAsync(CreateWorkspaceCommand command, int userId, CancellationToken ct)
    {
        var result = validator.Validate(command);
        if (!result.IsValid) throw AppException.Validation(string.Join(Environment.NewLine, result.Errors.Select(x => x.ErrorMessage)));

        var workspace = new Workspace
        {
            Name = command.Name.Trim(),
            UserWorkspaceRoles = [new UserWorkspaceRole { UserId = userId, Role = WorkspaceRole.Admin }]
        };

        workspaceRepository.AddWorkspace(workspace);
        await workspaceRepository.SaveChangesAsync(ct);

        return new WorkspaceResult(workspace.Id, workspace.Name);
    }

    public async Task<List<UserWorkspaceResult>> ListWorkspacesAsync(int userId, CancellationToken ct)
    {
        var memberships = await workspaceRepository.GetUserWorkspacesAsync(userId, ct);
        return memberships
            .Select(x => new UserWorkspaceResult(x.WorkspaceId, x.Workspace.Name, x.Role))
            .ToList();
    }

    public async Task<UserWorkspaceResult> GetUserWorkspaceAsync(int userId, int workspaceId, CancellationToken ct)
    {
        var role = await GetRoleOrThrowAsync(userId, workspaceId, ct);
        var workspace = await workspaceRepository.GetWorkspaceAsync(workspaceId, ct)
                        ?? throw AppException.NotFound("Workspace not found.");

        return new UserWorkspaceResult(workspace.Id, workspace.Name, role);
    }

    public async Task DeleteUserWorkspaceAsync(int userId, int workspaceId, CancellationToken ct)
    {
        var role = await GetRoleOrThrowAsync(userId, workspaceId, ct);
        if (role != WorkspaceRole.Admin) throw AppException.Forbidden("Only workspace admin can delete the workspace.");

        var workspace = await workspaceRepository.GetWorkspaceAsync(workspaceId, ct)
                        ?? throw AppException.NotFound("Workspace not found.");
        workspaceRepository.DeleteWorkspace(workspace);
        await workspaceRepository.SaveChangesAsync(ct);
    }

    private async Task<WorkspaceRole> GetRoleOrThrowAsync(int userId, int workspaceId, CancellationToken ct)
        => await workspaceRepository.GetUserWorkspaceRoleAsync(userId, workspaceId, ct)
           ?? throw AppException.NotFound("Workspace not found.");

}

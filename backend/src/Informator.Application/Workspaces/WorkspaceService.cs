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
}

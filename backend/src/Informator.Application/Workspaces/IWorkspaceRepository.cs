using Informator.Domain.Entities;

namespace Informator.Application.Workspaces;

public interface IWorkspaceRepository
{
    Task<Workspace?> GetWorkspaceAsync(int workspaceId, CancellationToken ct);
    Task<List<UserWorkspaceRole>> GetUserWorkspacesAsync(int userId, CancellationToken ct);
    Task<WorkspaceRole?> GetUserWorkspaceRoleAsync(int userId, int workspaceId, CancellationToken ct);
    void AddWorkspace(Workspace workspace);
    void DeleteWorkspace(Workspace workspace);
    Task SaveChangesAsync(CancellationToken ct);
}

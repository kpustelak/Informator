using Informator.Application.Workspaces;
using Informator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Informator.Infrastructure.Persistence;

public sealed class WorkspaceRepository(AppDbContext db) : IWorkspaceRepository
{
    public async Task<Workspace?> GetWorkspaceAsync(int workspaceId, CancellationToken ct)
        => await db.Workspaces.FirstOrDefaultAsync(x => x.Id == workspaceId, ct);

    public async Task<List<UserWorkspaceRole>> GetUserWorkspacesAsync(int userId, CancellationToken ct)
        => await db.UserWorkspaceRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Include(x => x.Workspace)
            .ToListAsync(ct);

    public Task<WorkspaceRole?> GetUserWorkspaceRoleAsync(int userId, int workspaceId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public void AddWorkspace(Workspace workspace)
    {
        throw new NotImplementedException();
    }

    public void DeleteWorkspace(Workspace workspace)
    {
        throw new NotImplementedException();
    }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}

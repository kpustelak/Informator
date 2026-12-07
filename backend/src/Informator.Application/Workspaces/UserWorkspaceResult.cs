using Informator.Domain.Entities;

namespace Informator.Application.Workspaces;

public record UserWorkspaceResult(int Id, string Name, WorkspaceRole Role);

namespace Informator.Domain.Entities;

public enum WorkspaceRole
{
    Admin,
    Editor
}

public class UserWorkspaceRole
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = null!;
    public WorkspaceRole Role { get; set; }
}

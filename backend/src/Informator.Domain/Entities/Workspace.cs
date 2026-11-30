namespace Informator.Domain.Entities;

public class Workspace
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<UserWorkspaceRole> UserWorkspaceRoles { get; set; } = [];
}

namespace Informator.Domain.Entities;

public abstract record BlockType;

public sealed record BlockTitle (string Title) : BlockType;
public sealed record BlockDescription (string Description) : BlockType;
public sealed record BlockImage (int ImageId) : BlockType;
public sealed record BlockGallery (List<int> ImageIds) : BlockType;
public sealed record BlockUrl (string Label, string Url) : BlockType;

public class Page
{
    public int  Id { get; set; }
    public int WorkspaceId  { get; set; }
    public Workspace Workspace { get; set; } = null!;
    public required string Title { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Slug  { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public BlockType BlockData { get; set; } = null!;
}

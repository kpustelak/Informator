using Informator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Informator.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<UserWorkspaceRole> UserWorkspaceRoles => Set<UserWorkspaceRole>();
    public DbSet<Page> Pages => Set<Page>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(x => x.Email).HasMaxLength(254);
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Workspace>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(40);
        });

        modelBuilder.Entity<UserWorkspaceRole>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.WorkspaceId }).IsUnique();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Page>(e =>
        {
            e.HasIndex(x => x.Id).IsUnique();
            e.Property(x => x.Title).HasMaxLength(254).IsRequired();
            e.Property(x => x.Description).HasMaxLength(254);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.Property(x => x.Slug).HasMaxLength(254);
        })
    }
}

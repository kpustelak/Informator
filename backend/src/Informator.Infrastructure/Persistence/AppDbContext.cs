using Informator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Informator.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<UserWorkspaceRole> UserWorkspaceRoles => Set<UserWorkspaceRole>();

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
    }
}

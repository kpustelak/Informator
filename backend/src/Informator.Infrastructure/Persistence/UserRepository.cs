using Informator.Application.Users;
using Informator.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Informator.Infrastructure.Persistence;

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task<User?> GetUserAsync(int id, CancellationToken ct) =>
        await db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<User?> GetUserByEmailAsync(string email, CancellationToken ct) =>
        await db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);

    public void AddUser(User user) =>
        db.Users.Add(user);

    public void DeleteUser(User user) =>
        db.Users.Remove(user);

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}

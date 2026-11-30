using Informator.Domain.Entities;

namespace Informator.Application.Users;

public interface IUserRepository
{
    Task<User?> GetUserAsync(int id, CancellationToken ct);
    Task<User?> GetUserByEmailAsync(string email, CancellationToken ct);
    void AddUser(User user);
    void DeleteUser(User user);
    Task SaveChangesAsync(CancellationToken ct);
}

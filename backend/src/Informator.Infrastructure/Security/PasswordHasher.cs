using Informator.Application.Common.Security;
using Informator.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Informator.Infrastructure.Security;

public sealed class PasswordHasher(IPasswordHasher<User> passwordHasher) : IPasswordHasher
{
    public string Hash(string password) => passwordHasher.HashPassword( null!  ,password);
}

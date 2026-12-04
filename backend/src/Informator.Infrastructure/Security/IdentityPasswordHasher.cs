using Informator.Application.Common.Security;
using Informator.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Informator.Infrastructure.Security;

public sealed class IdentityPasswordHasher(IPasswordHasher<User> passwordHasher) : IIdentityPasswordHasher
{
    public string Hash(string password) => passwordHasher.HashPassword( null!  ,password);

    public bool Verify(string hash, string password) {
        switch (passwordHasher.VerifyHashedPassword(null! ,hash , password))
        {
            case PasswordVerificationResult.Success:
            {
                return true;
            }
            case PasswordVerificationResult.SuccessRehashNeeded:
            {
                return true;
            }
            case PasswordVerificationResult.Failed:
            {
                return false;
            }
            default:
            {
                return false;
            }
        }
    }
}

namespace Informator.Application.Common.Security;

public interface IIdentityPasswordHasher
{
    string Hash(string password);
}

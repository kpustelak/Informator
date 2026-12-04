namespace Informator.Application.Common.Security;

public interface IIdentityPasswordHasher
{
    string Hash(string password);
    bool Verify(string hash, string password);

}

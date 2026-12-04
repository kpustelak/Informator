using Informator.Domain.Entities;

namespace Informator.Application.Common.Security;

public interface IJwtTokenGenerator
{
    JwtToken Generate(User user);
}

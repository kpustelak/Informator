namespace Informator.Application.Common.Security;

public record JwtToken(string Token, int ExpiresInMinutes);

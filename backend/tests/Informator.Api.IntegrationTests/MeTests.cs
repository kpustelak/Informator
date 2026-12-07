using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Informator.Application.Auth;
using Informator.Infrastructure.Persistence;
using Informator.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Informator.Api.IntegrationTests;

public class MeTests(InformatorApiFactory factory) : IClassFixture<InformatorApiFactory>
{
    private const string Password = "Password123";
    private static readonly Uri MeUri = new("/auth/me", UriKind.Relative);

    private static async Task<(string Email, string Token)> RegisterAndLoginAsync(HttpClient client)
    {
        var email = $"{Guid.NewGuid()}@test.pl";
        var register = await client.PostAsJsonAsync("/auth/register", new RegisterUserCommand(email, Password));
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        var login = await client.PostAsJsonAsync("/auth/login", new LoginCommand(email, Password));
        var body = await login.Content.ReadFromJsonAsync<LoginResult>();
        Assert.NotNull(body);
        return (email, body.AccessToken);
    }

    private string CreateToken(string key, DateTime expires)
    {
        var jwt = factory.Services.GetRequiredService<IOptions<JwtOptions>>().Value;

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            NotBefore = expires.AddMinutes(-30),
            IssuedAt = expires.AddMinutes(-30),
            Expires = expires,
            Subject = new ClaimsIdentity([new Claim("Id", "1")]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256)
        });
    }

    [Fact]
    public async Task MeReturnsCurrentUser()
    {
        var client = factory.CreateClient();
        var (email, token) = await RegisterAndLoginAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await client.GetAsync(MeUri);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<MeResult>();
        Assert.Equal(email, body?.Email);
    }

    [Fact]
    public async Task MeWithoutToken()
    {
        var client = factory.CreateClient();

        var res = await client.GetAsync(MeUri);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task MeWithTokenSignedByWrongKey()
    {
        var client = factory.CreateClient();
        var token = CreateToken("wrong-key-wrong-key-wrong-key-wrong-key", DateTime.UtcNow.AddMinutes(10));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await client.GetAsync(MeUri);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task MeWithExpiredToken()
    {
        var client = factory.CreateClient();
        var key = factory.Services.GetRequiredService<IOptions<JwtOptions>>().Value.Key;
        var token = CreateToken(key, DateTime.UtcNow.AddMinutes(-10));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await client.GetAsync(MeUri);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task MeWhenUserNoLongerExists()
    {
        var client = factory.CreateClient();
        var (email, token) = await RegisterAndLoginAsync(client);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Users.Where(x => x.Email == email).ExecuteDeleteAsync();
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var res = await client.GetAsync(MeUri);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }
}

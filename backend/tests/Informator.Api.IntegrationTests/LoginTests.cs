using System.Net;
using System.Net.Http.Json;
using Informator.Application.Auth;
using Xunit;

namespace Informator.Api.IntegrationTests;

public class LoginTests(InformatorApiFactory factory) : IClassFixture<InformatorApiFactory>
{
    private const string Password = "Password123";

    private static async Task<string> RegisterUserAsync(HttpClient client)
    {
        var email = $"{Guid.NewGuid()}@test.pl";
        var res = await client.PostAsJsonAsync("/auth/register", new RegisterUserCommand(email, Password));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        return email;
    }

    [Fact]
    public async Task LoginIsSuccessful()
    {
        var client = factory.CreateClient();
        var email = await RegisterUserAsync(client);

        var res = await client.PostAsJsonAsync("/auth/login", new LoginCommand(email, Password));

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<LoginResult>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        Assert.True(body.ExpiresIn > 0);
    }

    [Fact]
    public async Task LoginIgnoresEmailCase()
    {
        var client = factory.CreateClient();
        var email = await RegisterUserAsync(client);

        var res = await client.PostAsJsonAsync("/auth/login", new LoginCommand(email.ToUpperInvariant(), Password));

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }

    [Fact]
    public async Task LoginWithWrongPassword()
    {
        var client = factory.CreateClient();
        var email = await RegisterUserAsync(client);

        var res = await client.PostAsJsonAsync("/auth/login", new LoginCommand(email, "WrongPassword123"));

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task LoginWithUnknownEmail()
    {
        var client = factory.CreateClient();

        var res = await client.PostAsJsonAsync("/auth/login", new LoginCommand($"{Guid.NewGuid()}@test.pl", Password));

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task WrongPasswordAndUnknownEmailReturnSameResponse()
    {
        var client = factory.CreateClient();
        var email = await RegisterUserAsync(client);

        var wrongPassword = await client.PostAsJsonAsync("/auth/login", new LoginCommand(email, "WrongPassword123"));
        var unknownEmail = await client.PostAsJsonAsync("/auth/login", new LoginCommand($"{Guid.NewGuid()}@test.pl", Password));

        var wrongPasswordBody = await wrongPassword.Content.ReadFromJsonAsync<ProblemBody>();
        var unknownEmailBody = await unknownEmail.Content.ReadFromJsonAsync<ProblemBody>();

        Assert.Equal(wrongPassword.StatusCode, unknownEmail.StatusCode);
        Assert.Equal(wrongPasswordBody?.Detail, unknownEmailBody?.Detail);
    }

    [Fact]
    public async Task LoginWithEmptyFields()
    {
        var client = factory.CreateClient();

        var res = await client.PostAsJsonAsync("/auth/login", new LoginCommand("", ""));

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    private sealed record ProblemBody(string? Detail);
}

using System.Net;
using System.Net.Http.Json;
using Informator.Application.Auth;
using Xunit;

namespace Informator.Api.IntegrationTests;

public class RegisterTests(InformatorApiFactory factory) : IClassFixture<InformatorApiFactory>
{
    [Fact]
    public async Task RegisterIsSuccessful()
    {
        var email = $"{Guid.NewGuid()}@testtest.pl";

        var res = await factory.CreateClient()
            .PostAsJsonAsync("/auth/register", new RegisterUserCommand(email, "Password123123"));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
    }

    [Fact]
    public async Task RegisterWithUsedEmail()
    {
        var email = $"{Guid.NewGuid()}@test.pl";

        await factory.CreateClient()
            .PostAsJsonAsync("/auth/register", new RegisterUserCommand(email, "Password123"));
        var res = await factory.CreateClient()
            .PostAsJsonAsync("/auth/register", new RegisterUserCommand(email, "Password1231@#!@#"));

        Assert.Equal(HttpStatusCode.Conflict, res.StatusCode);
    }

    [Fact]
    public async Task RegisterWithInvalidEmail()
    {
        var email = $"{Guid.NewGuid()}";
        var res = await factory.CreateClient()
            .PostAsJsonAsync("/auth/register", new RegisterUserCommand(email, "Password123"));
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }
}

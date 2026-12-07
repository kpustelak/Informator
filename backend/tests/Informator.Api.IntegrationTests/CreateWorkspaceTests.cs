using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Informator.Application.Auth;
using Informator.Application.Workspaces;
using Informator.Domain.Entities;
using Informator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Informator.Api.IntegrationTests;

public class CreateWorkspaceTests(InformatorApiFactory factory) : IClassFixture<InformatorApiFactory>
{
    private const string Password = "Password123";
    private static readonly Uri WorkspacesUri = new("/workspaces", UriKind.Relative);

    private async Task<HttpClient> CreateAuthorizedClientAsync()
    {
        var client = factory.CreateClient();
        var email = $"{Guid.NewGuid()}@test.pl";

        var register = await client.PostAsJsonAsync("/auth/register", new RegisterUserCommand(email, Password));
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        var login = await client.PostAsJsonAsync("/auth/login", new LoginCommand(email, Password));
        var body = await login.Content.ReadFromJsonAsync<LoginResult>();
        Assert.NotNull(body);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.AccessToken);
        return client;
    }

    [Fact]
    public async Task CreateWorkspaceMakesCreatorAdmin()
    {
        var client = await CreateAuthorizedClientAsync();
        var me = await client.GetFromJsonAsync<MeResult>("/auth/me");
        Assert.NotNull(me);

        var res = await client.PostAsJsonAsync(WorkspacesUri, new CreateWorkspaceCommand("My blog"));

        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<WorkspaceResult>();
        Assert.NotNull(body);
        Assert.True(body.Id > 0);
        Assert.Equal("My blog", body.Name);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var role = await db.UserWorkspaceRoles.SingleAsync(x => x.WorkspaceId == body.Id);
        Assert.Equal(me.Id, role.UserId);
        Assert.Equal(WorkspaceRole.Admin, role.Role);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345678901234567890123456789012345678901")]
    public async Task CreateWorkspaceWithInvalidName(string name)
    {
        var client = await CreateAuthorizedClientAsync();

        var res = await client.PostAsJsonAsync(WorkspacesUri, new CreateWorkspaceCommand(name));

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task CreateWorkspaceWithoutToken()
    {
        var client = factory.CreateClient();

        var res = await client.PostAsJsonAsync(WorkspacesUri, new CreateWorkspaceCommand("My blog"));

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }
}

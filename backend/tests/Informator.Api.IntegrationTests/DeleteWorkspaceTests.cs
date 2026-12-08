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

public class DeleteWorkspaceTests(InformatorApiFactory factory) : IClassFixture<InformatorApiFactory>
{
    private const string Password = "Password123";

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

    private static async Task<WorkspaceResult> CreateWorkspaceAsync(HttpClient client, string name)
    {
        var res = await client.PostAsJsonAsync("/workspaces", new CreateWorkspaceCommand(name));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);

        var body = await res.Content.ReadFromJsonAsync<WorkspaceResult>();
        Assert.NotNull(body);
        return body;
    }

    private static async Task<int> GetUserIdAsync(HttpClient client)
    {
        var me = await client.GetFromJsonAsync<MeResult>("/auth/me");
        Assert.NotNull(me);
        return me.Id;
    }

    [Fact]
    public async Task AdminDeletesWorkspace()
    {
        var client = await CreateAuthorizedClientAsync();
        var workspace = await CreateWorkspaceAsync(client, "My-blog");

        var res = await client.DeleteAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);

        var get = await client.GetAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False(await db.Workspaces.AnyAsync(x => x.Id == workspace.Id));
        Assert.False(await db.UserWorkspaceRoles.AnyAsync(x => x.WorkspaceId == workspace.Id));
    }

    [Fact]
    public async Task EditorGets403()
    {
        var owner = await CreateAuthorizedClientAsync();
        var workspace = await CreateWorkspaceAsync(owner, "My-blog");

        var editor = await CreateAuthorizedClientAsync();
        var editorId = await GetUserIdAsync(editor);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.UserWorkspaceRoles.Add(new UserWorkspaceRole { UserId = editorId, WorkspaceId = workspace.Id, Role = WorkspaceRole.Editor });
            await db.SaveChangesAsync();
        }

        var res = await editor.DeleteAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);

        var get = await owner.GetAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
    }

    [Fact]
    public async Task NonMemberGets404()
    {
        var owner = await CreateAuthorizedClientAsync();
        var workspace = await CreateWorkspaceAsync(owner, "My-blog");

        var stranger = await CreateAuthorizedClientAsync();
        var res = await stranger.DeleteAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);

        var get = await owner.GetAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
    }

    [Fact]
    public async Task DeleteWithoutTokenGets401()
    {
        var owner = await CreateAuthorizedClientAsync();
        var workspace = await CreateWorkspaceAsync(owner, "My-blog");

        var anonymous = factory.CreateClient();
        var res = await anonymous.DeleteAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }
}

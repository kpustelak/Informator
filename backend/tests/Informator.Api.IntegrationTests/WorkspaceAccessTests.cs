using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Informator.Application.Auth;
using Informator.Application.Workspaces;
using Informator.Domain.Entities;
using Xunit;

namespace Informator.Api.IntegrationTests;

public class WorkspaceAccessTests(InformatorApiFactory factory) : IClassFixture<InformatorApiFactory>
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

    [Fact]
    public async Task MemberGetsOwnWorkspaceWithRole()
    {
        var client = await CreateAuthorizedClientAsync();
        var workspace = await CreateWorkspaceAsync(client, "My-blog");

        var res = await client.GetAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);

        var body = await res.Content.ReadFromJsonAsync<UserWorkspaceResult>();
        Assert.NotNull(body);
        Assert.Equal(workspace.Id, body.Id);
        Assert.Equal("My-blog", body.Name);
        Assert.Equal(WorkspaceRole.Admin, body.Role );
    }

    [Fact]
    public async Task NonMemberGets404()
    {
        var owner = await CreateAuthorizedClientAsync();
        var workspace = await CreateWorkspaceAsync(owner, "My-blog");

        var stranger = await CreateAuthorizedClientAsync();
        var res = await stranger.GetAsync($"/workspaces/{workspace.Id}");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);

    }


}

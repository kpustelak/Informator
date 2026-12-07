using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Informator.Application.Auth;
using Informator.Application.Workspaces;
using Informator.Domain.Entities;
using Xunit;

namespace Informator.Api.IntegrationTests;

public class ListWorkspacesTests(InformatorApiFactory factory) : IClassFixture<InformatorApiFactory>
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

    private static async Task<WorkspaceResult> CreateWorkspaceAsync(HttpClient client, string name)
    {
        var res = await client.PostAsJsonAsync(WorkspacesUri, new CreateWorkspaceCommand(name));
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);

        var body = await res.Content.ReadFromJsonAsync<WorkspaceResult>();
        Assert.NotNull(body);
        return body;
    }

    [Fact]
    public async Task ListReturnsOnlyMyWorkspacesWithRole()
    {
        var clientA = await CreateAuthorizedClientAsync();
        var clientB = await CreateAuthorizedClientAsync();
        var first = await CreateWorkspaceAsync(clientA, "Blog A1");
        var second = await CreateWorkspaceAsync(clientA, "Blog A2");
        var foreign = await CreateWorkspaceAsync(clientB, "Blog B");

        var res = await clientA.GetAsync(WorkspacesUri);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<List<UserWorkspaceResult>>();
        Assert.NotNull(body);
        Assert.Equal(2, body.Count);
        Assert.Contains(body, x => x.Id == first.Id && x.Name == "Blog A1" && x.Role == WorkspaceRole.Admin);
        Assert.Contains(body, x => x.Id == second.Id && x.Name == "Blog A2" && x.Role == WorkspaceRole.Admin);
        Assert.DoesNotContain(body, x => x.Id == foreign.Id);
    }

    [Fact]
    public async Task ListIsEmptyForNewUser()
    {
        var client = await CreateAuthorizedClientAsync();

        var body = await client.GetFromJsonAsync<List<UserWorkspaceResult>>(WorkspacesUri);

        Assert.NotNull(body);
        Assert.Empty(body);
    }

    [Fact]
    public async Task ListWithoutToken()
    {
        var client = factory.CreateClient();

        var res = await client.GetAsync(WorkspacesUri);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }
}

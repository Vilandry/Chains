using System.Net;
using System.Net.Http.Json;

namespace Chains.Tests;

public class AdminEndpointTests : IDisposable
{
    private readonly ChainsFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    private async Task<HttpClient> SignInAsAdminAsync()
    {
        var client = _factory.CreateApiClient();
        var response = await client.LoginAsync(ChainsFactory.AdminEmail, ChainsFactory.AdminPassword);
        response.EnsureSuccessStatusCode();
        return client;
    }

    private async Task<HttpClient> SignInAsNewPlayerAsync(string userName)
    {
        var client = _factory.CreateApiClient();
        (await client.RegisterAsync(userName)).EnsureSuccessStatusCode();
        return client;
    }

    private static async Task<AdminUserDto> FindUserAsync(HttpClient admin, string email)
    {
        var users = await admin.GetFromJsonAsync<AdminUserDto[]>("/api/admin/users");
        return users!.Single(u => u.Email == email);
    }

    [Fact]
    public async Task SeededAdmin_HasAdminAndPlayerRoles()
    {
        var admin = await SignInAsAdminAsync();

        var me = await admin.GetFromJsonAsync<UserDto>("/api/auth/me");

        Assert.Contains("Admin", me!.Roles);
        Assert.Contains("Player", me.Roles);
    }

    [Fact]
    public async Task AdminUsers_WhenAnonymous_ReturnsUnauthorized()
    {
        var response = await _factory.CreateApiClient().GetAsync("/api/admin/users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AdminUsers_AsRegularPlayer_ReturnsForbidden()
    {
        var player = await SignInAsNewPlayerAsync("alice");

        var response = await player.GetAsync("/api/admin/users");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminUsers_AsAdmin_ListsAllUsers()
    {
        await SignInAsNewPlayerAsync("alice");
        var admin = await SignInAsAdminAsync();

        var users = await admin.GetFromJsonAsync<AdminUserDto[]>("/api/admin/users");

        Assert.Contains(users!, u => u.Email == "alice@test.com" && u.UserName == "alice");
        Assert.Contains(users!, u => u.Email == ChainsFactory.AdminEmail);
    }

    [Fact]
    public async Task GrantAdmin_EndsOldSession_AndNewLoginHasAdminAccess()
    {
        var player = await SignInAsNewPlayerAsync("alice");
        var admin = await SignInAsAdminAsync();
        var alice = await FindUserAsync(admin, "alice@test.com");

        var grant = await admin.PutAsync($"/api/admin/users/{alice.Id}/admin", null);

        Assert.Equal(HttpStatusCode.NoContent, grant.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await player.GetAsync("/api/admin/users")).StatusCode);

        await player.LoginAsync("alice", ChainsFactory.UserPassword);
        Assert.Equal(HttpStatusCode.OK, (await player.GetAsync("/api/admin/users")).StatusCode);
    }

    [Fact]
    public async Task RevokeAdmin_RemovesAccessImmediately()
    {
        var admin = await SignInAsAdminAsync();
        var secondAdmin = await SignInAsNewPlayerAsync("alice");
        var alice = await FindUserAsync(admin, "alice@test.com");
        await admin.PutAsync($"/api/admin/users/{alice.Id}/admin", null);

        var revoke = await admin.DeleteAsync($"/api/admin/users/{alice.Id}/admin");

        Assert.Equal(HttpStatusCode.NoContent, revoke.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await secondAdmin.GetAsync("/api/admin/users")).StatusCode);
    }

    [Fact]
    public async Task RevokeAdmin_OnSelf_ReturnsBadRequest()
    {
        var admin = await SignInAsAdminAsync();
        var self = await FindUserAsync(admin, ChainsFactory.AdminEmail);

        var response = await admin.DeleteAsync($"/api/admin/users/{self.Id}/admin");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GrantAdmin_ForUnknownUser_ReturnsNotFound()
    {
        var admin = await SignInAsAdminAsync();

        var response = await admin.PutAsync("/api/admin/users/does-not-exist/admin", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GrantAdmin_AsRegularPlayer_ReturnsForbidden()
    {
        var player = await SignInAsNewPlayerAsync("alice");

        var response = await player.PutAsync("/api/admin/users/anything/admin", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}

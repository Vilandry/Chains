using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public class AuthEndpointTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public AuthEndpointTests()
    {
        _client = _factory.CreateApiClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private async Task<AppUser> GetUserAsync(string userName)
    {
        using var scope = _factory.Services.CreateScope();
        var user = await scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>().FindByNameAsync(userName);
        return user!;
    }

    [Fact]
    public async Task Me_WhenAnonymous_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithValidData_CreatesUserWithoutPlayerAndSignsIn()
    {
        var response = await _client.RegisterAsync("alice");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        Assert.Equal("alice", user!.UserName);
        Assert.Equal("alice@test.com", user.Email);
        Assert.False(user.HasPlayer);
        Assert.Equal(["Player"], user.Roles);

        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Register_RecordsTermsAcceptance()
    {
        await _client.RegisterAsync("alice");

        var user = await GetUserAsync("alice");

        Assert.NotNull(user.TermsAcceptedAtUtc);
    }

    [Fact]
    public async Task Register_WithoutAcceptingTerms_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            userName = "alice",
            email = "alice@test.com",
            confirmEmail = "alice@test.com",
            password = ChainsFactory.UserPassword,
            confirmPassword = ChainsFactory.UserPassword,
            acceptTerms = false,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("AcceptTerms", (await response.ReadErrorsAsync()).Keys);
    }

    [Fact]
    public async Task Register_WithMismatchedEmails_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            userName = "alice",
            email = "alice@test.com",
            confirmEmail = "other@test.com",
            password = ChainsFactory.UserPassword,
            confirmPassword = ChainsFactory.UserPassword,
            acceptTerms = true,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("ConfirmEmail", (await response.ReadErrorsAsync()).Keys);
    }

    [Fact]
    public async Task Register_WithMismatchedPasswords_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            userName = "alice",
            email = "alice@test.com",
            confirmEmail = "alice@test.com",
            password = ChainsFactory.UserPassword,
            confirmPassword = "something-else-entirely",
            acceptTerms = true,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("ConfirmPassword", (await response.ReadErrorsAsync()).Keys);
    }

    [Theory]
    [InlineData("short")]
    [InlineData("aaaaaaaaaaaaaaaa")]
    public async Task Register_WithWeakPassword_ReturnsBadRequest(string password)
    {
        var response = await _client.RegisterAsync("alice", password: password);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Password", (await response.ReadErrorsAsync()).Keys);
    }

    [Fact]
    public async Task Register_WithOverlongPassword_ReturnsBadRequest()
    {
        var response = await _client.RegisterAsync("alice", password: new string('x', 129) + "yz12");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("has space")]
    [InlineData("bad@name")]
    [InlineData("this_username_is_way_too_long")]
    public async Task Register_WithInvalidUserName_ReturnsBadRequest(string userName)
    {
        var response = await _client.RegisterAsync(userName, email: "someone@test.com");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("UserName", (await response.ReadErrorsAsync()).Keys);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("Root")]
    public async Task Register_WithReservedUserName_ReturnsBadRequest(string userName)
    {
        var response = await _client.RegisterAsync(userName, email: "someone@test.com");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("UserName", (await response.ReadErrorsAsync()).Keys);
    }

    [Fact]
    public async Task Register_WithDuplicateUserName_IgnoringCase_ReturnsBadRequest()
    {
        await _client.RegisterAsync("Alice", "alice@test.com");

        var response = await _client.RegisterAsync("alice", "other@test.com");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("UserName", (await response.ReadErrorsAsync()).Keys);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
    {
        await _client.RegisterAsync("alice", "alice@test.com");

        var response = await _client.RegisterAsync("bob", "alice@test.com");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Email", (await response.ReadErrorsAsync()).Keys);
    }

    [Fact]
    public async Task Register_StoresSaltedPbkdf2Hash_NotThePassword()
    {
        await _client.RegisterAsync("alice");
        await _client.RegisterAsync("bob");

        var alice = await GetUserAsync("alice");
        var bob = await GetUserAsync("bob");

        Assert.NotEqual(ChainsFactory.UserPassword, alice.PasswordHash);
        Assert.NotEqual(alice.PasswordHash, bob.PasswordHash);

        // Identity v3 format: marker 0x01, PRF 2 (HMAC-SHA512), then the iteration count (big endian).
        var bytes = Convert.FromBase64String(alice.PasswordHash!);
        Assert.Equal(0x01, bytes[0]);
        Assert.Equal(2, bytes[4]);
        Assert.Equal(210_000, (bytes[5] << 24) | (bytes[6] << 16) | (bytes[7] << 8) | bytes[8]);
    }

    [Fact]
    public async Task Login_WithEmail_IgnoringCase_Succeeds()
    {
        await _client.RegisterAsync("alice");
        await _client.PostAsync("/api/auth/logout", null);

        var response = await _client.LoginAsync("ALICE@test.com", ChainsFactory.UserPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Login_WithUserName_Succeeds()
    {
        await _client.RegisterAsync("alice");
        await _client.PostAsync("/api/auth/logout", null);

        var response = await _client.LoginAsync("Alice", ChainsFactory.UserPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        await _client.RegisterAsync("alice");
        await _client.PostAsync("/api/auth/logout", null);

        var response = await _client.LoginAsync("alice", "wrong-password-entirely");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithUnknownUser_ReturnsSameErrorAsWrongPassword()
    {
        await _client.RegisterAsync("alice");
        await _client.PostAsync("/api/auth/logout", null);

        var wrongPassword = await _client.LoginAsync("alice", "wrong-password-entirely");
        var unknownUser = await _client.LoginAsync("nobody", "wrong-password-entirely");

        Assert.Equal(HttpStatusCode.Unauthorized, unknownUser.StatusCode);
        Assert.Equal(
            await wrongPassword.Content.ReadAsStringAsync(),
            await unknownUser.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Login_AfterRepeatedFailures_LocksAccount()
    {
        await _client.RegisterAsync("alice");
        await _client.PostAsync("/api/auth/logout", null);

        for (var i = 0; i < 5; i++)
        {
            await _client.LoginAsync("alice", "wrong-password-entirely");
        }

        var response = await _client.LoginAsync("alice", ChainsFactory.UserPassword);

        Assert.Equal(HttpStatusCode.Locked, response.StatusCode);
    }

    [Fact]
    public async Task Logout_EndsSession()
    {
        await _client.RegisterAsync("alice");

        var logout = await _client.PostAsync("/api/auth/logout", null);

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Responses_IncludeSecurityHeaders()
    {
        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
    }

    [Fact]
    public async Task AuthCookie_IsHttpOnlySecureAndStrict()
    {
        var response = await _client.RegisterAsync("alice");

        var cookie = response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("chains.auth="));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }
}

public class RateLimitTests
{
    [Fact]
    public async Task Login_WhenLimitExceeded_ReturnsTooManyRequests()
    {
        using var factory = new ChainsFactory(authPermitLimit: 3);
        using var client = factory.CreateApiClient();

        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 4; i++)
        {
            statuses.Add((await client.LoginAsync("nobody", "wrong-password-entirely")).StatusCode);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, statuses[^1]);
        Assert.DoesNotContain(HttpStatusCode.TooManyRequests, statuses.Take(3));
    }
}

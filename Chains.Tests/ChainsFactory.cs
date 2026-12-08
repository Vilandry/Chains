using Chains.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Chains.Tests;

// Each factory instance gets its own in-memory SQLite database, so tests are isolated.
public class ChainsFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@chains.test";
    public const string AdminPassword = "Adm1n-Passw0rd!";
    public const string UserPassword = "correct-horse-battery";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    /// <summary>The server's dice. Queue rolls to decide encounters; with none queued, nothing happens.</summary>
    public ScriptedRandom Dice { get; } = new();
    private readonly int _authPermitLimit;

    // The default limit is high so ordinary tests never trip the rate limiter.
    public ChainsFactory(int authPermitLimit = 1000)
    {
        _authPermitLimit = authPermitLimit;
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Admin:Email", AdminEmail);
        builder.UseSetting("Admin:Password", AdminPassword);
        builder.UseSetting("RateLimiting:AuthPermitLimit", _authPermitLimit.ToString());

        builder.ConfigureServices(services =>
        {
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>)
                    || d.ServiceType == typeof(DbContextOptions))
                .ToList();
            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));

            services.RemoveAll<Random>();
            services.AddSingleton<Random>(Dice);
        });
    }

    // The auth cookie is Secure, so the client must talk to an https base address.
    public HttpClient CreateApiClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}

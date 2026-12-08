using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Chains.Data;
using Chains.Game.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// "dotnet run --project Chains -- simulate-combat [fights]" prints the combat balance tables and exits (Game/Simulation).
if (args is ["simulate-combat", ..])
{
    var fights = args.Length > 1 && int.TryParse(args[1], out var n) ? n : 2000;
    Console.WriteLine(Chains.Game.Simulation.CombatSimulator.Report(fights));
    Console.WriteLine(Chains.Game.Simulation.CombatSimulator.Report(fights, ambushed: true));
    return;
}

// "dotnet run --project Chains -- tile-keys" lists the tile pictures the map uses, one a line (for
// Client/scripts/sprites/make_tiles.py).
if (args is ["tile-keys", ..])
{
    foreach (var key in Chains.Game.WorldMap.BuildTiles().Select(t => t.ImageKey).OfType<string>().Distinct().Order())
    {
        Console.WriteLine(key);
    }
    return;
}

var builder = WebApplication.CreateBuilder(args);

#region Services: web API and game

// Enums travel as text ("North", "City") so the client doesn't depend on their numbers.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// The map never changes while the server runs, so one shared in-memory copy serves every request.
builder.Services.AddSingleton<MapService>();

// Per request, like the database context it uses.
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<HappeningService>();
builder.Services.AddScoped<CombatService>();
builder.Services.AddScoped<EffectService>();
builder.Services.AddScoped<LootService>();
builder.Services.AddScoped<TreasureService>();
builder.Services.AddScoped<DigService>();
builder.Services.AddScoped<ConsumeService>();
builder.Services.AddScoped<CampService>();
builder.Services.AddScoped<VendorService>();
builder.Services.AddScoped<BuildingService>();
builder.Services.AddScoped<DungeonService>();
// The dice for encounters. Random.Shared is safe to share between requests; tests swap in scripted dice.
builder.Services.AddSingleton(Random.Shared);

#endregion

#region Services: database and accounts

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_-";

        // NIST 800-63B: favor length over composition rules.
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredUniqueChars = 4;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// PBKDF2-HMAC-SHA512 with a random per-user salt. Hashes made with older settings are upgraded on login.
builder.Services.Configure<PasswordHasherOptions>(options => options.IterationCount = 210_000);

// The React client expects status codes, not redirects to a login page.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "chains.auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Events.OnRedirectToLogin = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

// Check the security stamp on every request so role changes and revocations apply immediately.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.Zero);

#endregion

#region Services: rate limiting

// The "auth" policy limits login and registration attempts per IP address, to slow down password guessing.
// Tests raise the limit through the RateLimiting:AuthPermitLimit setting.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", context =>
    {
        var limit = context.RequestServices.GetRequiredService<IConfiguration>()
            .GetValue("RateLimiting:AuthPermitLimit", 10);

        return RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = limit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
            });
    });
});

#endregion

var app = builder.Build();

#region Startup tasks

// Order matters: the schema (and the seeded map tiles) must exist before the map is loaded or users are seeded.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    app.Services.GetRequiredService<MapService>().Load(db);
    await Roles.SeedAsync(scope.ServiceProvider);
    await AdminSeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
}

#endregion

#region HTTP pipeline

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Basic hardening headers on every response.
app.Use(async (context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers.XFrameOptions = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    await next();
});

app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

#endregion

app.Run();

// Makes the entry point visible to WebApplicationFactory in the test project.
public partial class Program;

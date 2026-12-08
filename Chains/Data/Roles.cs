using Microsoft.AspNetCore.Identity;

namespace Chains.Data;

public static class Roles
{
    public const string Player = "Player";
    public const string Admin = "Admin";

    public static readonly string[] All = [Player, Admin];

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}

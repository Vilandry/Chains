using Microsoft.AspNetCore.Identity;

namespace Chains.Data;

public static class AdminSeeder
{
    // Creates the initial admin from configuration (Admin:Email, Admin:Password, optional Admin:UserName).
    // Does nothing when the credentials are not configured, so no default admin ever exists.
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new AppUser
            {
                UserName = configuration["Admin:UserName"] ?? "admin",
                Email = email,
                TermsAcceptedAtUtc = DateTime.UtcNow,
            };

            var created = await userManager.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException(
                    "Could not seed the admin user: " + string.Join("; ", created.Errors.Select(e => e.Description)));
            }

            await userManager.AddToRoleAsync(user, Roles.Player);
        }

        if (!await userManager.IsInRoleAsync(user, Roles.Admin))
        {
            await userManager.AddToRoleAsync(user, Roles.Admin);
        }
    }
}

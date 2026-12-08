using Microsoft.AspNetCore.Identity;

namespace Chains.Data;

// Identity/auth concerns only. Game state lives in Player.
public class AppUser : IdentityUser
{
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? TermsAcceptedAtUtc { get; set; }

    // Created in the second registration step (character creation).
    public Player? Player { get; set; }
}

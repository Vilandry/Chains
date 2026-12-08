using Chains.Data;
using Chains.Game.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Chains.Controllers
{
    /// <summary>
    /// The answer (409 Conflict) when a hostile creature attacked as the player tried to do something: the action
    /// didn't happen, and <see cref="Combat"/> is the fight that started (or its end, when the first strike felled the
    /// player). <see cref="Message"/> says who attacked; <see cref="Ambushed"/> is always true, to tell it apart.
    /// </summary>
    public record AmbushResponse(string Message, bool Ambushed, CombatResponse Combat);

    /// <summary>
    /// Helpers shared by the game's API controllers. Abstract, so MVC never treats it as a controller of its own.
    /// </summary>
    public abstract class BaseController(AppDbContext db, UserManager<AppUser> userManager) : ControllerBase
    {
        /// <summary>The database, for derived controllers (so they don't capture their own copy).</summary>
        protected AppDbContext Db { get; } = db;

        protected UserManager<AppUser> UserManager { get; } = userManager;

        /// <summary>
        /// The signed-in user's character, or null if they have none yet. Tracked, so changes to it
        /// (HP, position, rewards...) are saved by the next SaveChanges.
        /// </summary>
        protected Task<Player?> FindPlayerAsync()
        {
            var userId = UserManager.GetUserId(User);
            return Db.Players.FirstOrDefaultAsync(p => p.UserId == userId);
        }

        /// <summary>
        /// Whether a hostile creature on the player's tile attacks as they try to act (see Game/Rules/AmbushRules).
        /// Call it after the checks that would refuse the action outright (in a fight, in a building), before the
        /// action changes anything.
        /// </summary>
        /// <returns>
        /// Null when nothing attacks: go on with the action. Otherwise the answer to send instead: 409 with an
        /// <see cref="AmbushResponse"/>, or 400 when the attack could not start.
        /// </returns>
        protected async Task<IActionResult?> AmbushAsync(Player player)
        {
            var combat = HttpContext.RequestServices.GetRequiredService<CombatService>();
            return await combat.AmbushAsync(player) switch
            {
                null => null,
                { View: { } view } => Conflict(new AmbushResponse(view.Log[0], true, CombatController.ToResponse(view))),
                { Error: var error } => BadRequest(new { message = error }),
            };
        }

        /// <summary>The answer for an account without a character.</summary>
        protected NotFoundObjectResult NoCharacter() => NotFound(new { message = "Create a character first." });
    }
}

using Chains.Data;
using Chains.Game.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Chains.Controllers;

#region Request and response models

/// <summary>
/// Which inventory entry to consume (the <c>Id</c> the inventory endpoints return, not the item's catalog id).
/// The player is always the signed-in character, never chosen by the client.
/// </summary>
public record ConsumeRequest(int InventoryItemId);

/// <summary>The character's vitals after consuming, and how many of the item are left.</summary>
public record ConsumeResponse(int Nourishment, int Hydration, int QuantityLeft);

#endregion

/// <summary>Using up consumable items, e.g. eating a ration.</summary>
[ApiController]
[Route("api/consume")]
[Authorize]
public class ConsumeController(AppDbContext db, ConsumeService consumables, UserManager<AppUser> userManager)
    : BaseController(db, userManager)
{
    /// <summary>Consumes one copy of a backpack item and applies its effect.</summary>
    /// <response code="400">Not in the inventory, not a consumable, or a consumable that can't be used yet.</response>
    [HttpPost]
    public async Task<IActionResult> Consume(ConsumeRequest request)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        var result = await consumables.ConsumeAsync(player, request.InventoryItemId);
        return result.View is { } view
            ? Ok(new ConsumeResponse(view.Nourishment, view.Hydration, view.QuantityLeft))
            : BadRequest(new { message = result.Error });
    }
}

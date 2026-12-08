using Chains.Data;
using Chains.Game.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

#region Request and response models

/// <summary>Picks up a whole loot stack; <c>Cell</c> is the backpack cell it was dropped on, if any.</summary>
public record TakeLootRequest(int LootItemId, int? Cell = null);

/// <summary>Something a killed creature left, waiting to be picked up.</summary>
public record LootItemResponse(int Id, int Quantity, ItemResponse Item);

/// <summary>What is still lying there, and the player's inventory to put it in.</summary>
public record LootResponse(IReadOnlyList<LootItemResponse> Items, InventoryResponse Inventory);

#endregion

/// <summary>Picking up what a killed creature left behind. The drops are rolled when a fight is won (CombatService).</summary>
/// <remarks>Every call answers with what is left and the inventory, like the vendor endpoints.</remarks>
[ApiController]
[Route("api/loot")]
[Authorize]
public class LootController(AppDbContext db, LootService loot, InventoryService inventory, UserManager<AppUser> userManager)
    : BaseController(db, userManager)
{
    #region Endpoints

    /// <summary>What is lying there (maybe nothing), and the inventory.</summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var player = await FindPlayerAsync();
        return player is null ? NoCharacter() : Ok(await BuildResponseAsync(player));
    }

    /// <summary>Puts one loot stack, all of it, into the backpack.</summary>
    /// <response code="400">No such loot, or the backpack is full.</response>
    [HttpPost("take")]
    public Task<IActionResult> Take(TakeLootRequest request) =>
        ActAsync(player => loot.TakeAsync(player.Id, request.LootItemId, request.Cell));

    /// <summary>Picks up everything that fits.</summary>
    /// <response code="400">Nothing to loot, or the backpack filled up (what fit was still taken).</response>
    [HttpPost("take-all")]
    public Task<IActionResult> TakeAll() => ActAsync(player => loot.TakeAllAsync(player.Id));

    /// <summary>Leaves the rest behind for good.</summary>
    /// <response code="204">Done; reload the game state.</response>
    [HttpPost("leave")]
    public async Task<IActionResult> Leave()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        await loot.LeaveAsync(player.Id);
        return NoContent();
    }

    #endregion

    #region Helpers

    public static LootItemResponse ToResponse(LootItem loot) =>
        new(loot.Id, loot.Quantity, InventoryMapper.ToResponse(loot.Item));

    private async Task<IActionResult> ActAsync(Func<Player, Task<string?>> action)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await action(player) is { } error)
        {
            return BadRequest(new { message = error });
        }

        return Ok(await BuildResponseAsync(player));
    }

    private async Task<LootResponse> BuildResponseAsync(Player player)
    {
        var fresh = await Db.Players.AsNoTracking().SingleAsync(p => p.Id == player.Id);
        var lying = await loot.GetAsync(fresh.Id);
        return new LootResponse([.. lying.Select(ToResponse)], await InventoryMapper.BuildAsync(inventory, fresh));
    }

    #endregion
}

using Chains.Data;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

#region Request and response models

/// <summary>Picks up a whole find; <c>Cell</c> is the backpack cell it was dropped on, if any.</summary>
public record TakeDugItemRequest(int DugItemId, int? Cell = null);

/// <summary>
/// Something the last dig turned up. <see cref="Treasure"/>: someone's buried things (its quantity is the pile's as
/// it is now), rather than loot that was never anyone's.
/// </summary>
public record DugItemResponse(int Id, int Quantity, bool Treasure, ItemResponse Item);

/// <summary>What is still waiting from the last dig, the player's inventory, and their energy.</summary>
public record DigFindsResponse(IReadOnlyList<DugItemResponse> Items, InventoryResponse Inventory, int Energy);

/// <summary>
/// What a dig came to: <see cref="Outcome"/> is Nothing, Loot, ShovelBroke or Treasure (Treasure with no treasure
/// buried here finds loot instead: then <see cref="Finds"/> holds no treasure). <see cref="Message"/> says it in words.
/// </summary>
public record DigResponse(DigOutcome Outcome, string Message, DigFindsResponse Finds);

#endregion

/// <summary>
/// Digging on the spot with a shovel (see DigRules), and picking up what it turned up. Every call answers with what is
/// waiting and the inventory, like the loot endpoints.
/// </summary>
[ApiController]
[Route("api/dig")]
[Authorize]
public class DigController(
    AppDbContext db, DigService digs, InventoryService inventory, CombatService combat, EffectService effects, MapService map,
    UserManager<AppUser> userManager)
    : BaseController(db, userManager)
{
    #region Endpoints

    /// <summary>What the last dig turned up and is still waiting (maybe nothing), and the inventory.</summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var player = await FindPlayerAsync();
        return player is null ? NoCharacter() : Ok(await BuildResponseAsync(player));
    }

    /// <summary>
    /// Digs once here. It is a step (effects count down). Never brings creatures, but a hostile one here may attack
    /// instead (409, <see cref="AmbushResponse"/>).
    /// </summary>
    /// <response code="400">In a fight or a building, no shovel, or too tired.</response>
    [HttpPost]
    public async Task<IActionResult> Dig()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await combat.IsFightingAsync(player.Id))
        {
            return BadRequest(new { message = "You can't dig in the middle of a fight." });
        }

        if (player.BuildingId is not null)
        {
            return BadRequest(new { message = BuildingService.LeaveFirst });
        }

        if (player.DungeonTileId is not null)
        {
            return BadRequest(new { message = "The dungeon floor is solid rock: there is nothing to dig here." });
        }

        if (await AmbushAsync(player) is { } ambushed)
        {
            return ambushed;
        }

        var tile = map.Get(player.X, player.Y)!;
        await effects.StepAsync(player); // saved with the dig, only if it happens
        var (error, result) = await digs.DigAsync(player, tile.ChallengeRating);
        if (error is not null)
        {
            Db.ChangeTracker.Clear(); // no dig, no step
            return BadRequest(new { message = error });
        }

        return Ok(new DigResponse(result!.Outcome, Describe(result), await BuildResponseAsync(player)));
    }

    /// <summary>Puts one find, all of it, into the backpack.</summary>
    /// <response code="400">No such find, someone else took the treasure, or the backpack is full.</response>
    [HttpPost("take")]
    public async Task<IActionResult> Take(TakeDugItemRequest request)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await digs.TakeAsync(player.Id, request.DugItemId, request.Cell) is { } error)
        {
            return BadRequest(new { message = error });
        }

        return Ok(await BuildResponseAsync(player));
    }

    /// <summary>Leaves the rest: treasure stays buried, loot is lost.</summary>
    [HttpPost("leave")]
    public async Task<IActionResult> Leave()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        await digs.LeaveAsync(player.Id);
        return NoContent();
    }

    #endregion

    #region Helpers

    private static string Describe(DigResult result) => result.Outcome switch
    {
        DigOutcome.Nothing => "You dig for a while, but find nothing.",
        DigOutcome.ShovelBroke => "Your shovel breaks on a stone.",
        _ when result.Finds.Any(f => f.TreasureItemId is not null) => "Your shovel hits something: someone buried things here!",
        _ when result.Finds.Count > 0 => "You dig something up.",
        _ => "You dig for a while, but find nothing.",
    };

    public static DugItemResponse ToResponse(DugItem find) =>
        new(find.Id, find.TreasureItem?.Quantity ?? find.Quantity, find.TreasureItemId is not null, InventoryMapper.ToResponse(find.Item));

    private async Task<DigFindsResponse> BuildResponseAsync(Player player)
    {
        var fresh = await Db.Players.AsNoTracking().SingleAsync(p => p.Id == player.Id);
        var finds = await digs.GetAsync(fresh.Id);
        return new DigFindsResponse([.. finds.Select(ToResponse)], await InventoryMapper.BuildAsync(inventory, fresh), fresh.Energy);
    }

    #endregion
}

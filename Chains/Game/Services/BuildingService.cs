using Chains.Data;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>Going into and out of buildings.</summary>
/// <remarks>
/// A player inside a building keeps their tile position (X, Y) and gets a <see cref="Player.BuildingId"/>.
/// Entering a vendor tops up its shelves (<see cref="VendorService.RestockAsync"/>).
/// Inside, they can't walk, rest on the spot or fight; they leave first. In a tavern they can rent a room instead
/// (<see cref="RestAsync"/>). There are no rooms yet, so a player only ever
/// stands in an entrance.
/// </remarks>
public class BuildingService(AppDbContext db, VendorService vendors, EffectService effects)
{
    /// <summary>The answer to walking, resting or fighting while inside.</summary>
    public const string LeaveFirst = "Leave the building first.";

    /// <summary>The building the player is in, or null when outside. Not tracked.</summary>
    public async Task<Building?> CurrentAsync(Player player) =>
        player.BuildingId is { } id ? await db.Buildings.AsNoTracking().SingleOrDefaultAsync(b => b.Id == id) : null;

    /// <summary>Goes in through a building's entrance on the player's tile.</summary>
    /// <param name="player">Tracked: the change is saved here.</param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> EnterAsync(Player player, int buildingId)
    {
        if (player.BuildingId is not null)
        {
            return "You are already inside. Leave first.";
        }

        if (player.DungeonTileId is not null)
        {
            return Rules.DungeonRules.LeaveFirst;
        }

        if (await db.Combats.AnyAsync(c => c.PlayerId == player.Id))
        {
            return "You can't go inside in the middle of a fight.";
        }

        var building = await db.Buildings.AsNoTracking().SingleOrDefaultAsync(b => b.Id == buildingId);
        if (building is null || building.X != player.X || building.Y != player.Y)
        {
            return "There is no such building here.";
        }

        if (!building.IsEntrance)
        {
            return "That is not the way in.";
        }

        player.BuildingId = building.Id;
        await db.SaveChangesAsync();

        if (building is Vendor)
        {
            await vendors.RestockAsync(building.Id);
        }

        return null;
    }

    /// <summary>
    /// Steps back out onto the tile. Whatever the player sold here and did not buy back is gone for good.
    /// </summary>
    /// <param name="player">Tracked: the change is saved here.</param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> LeaveAsync(Player player)
    {
        if (player.BuildingId is null)
        {
            return "You are not inside a building.";
        }

        await db.TemporaryVendorItems.Where(t => t.PlayerId == player.Id).ExecuteDeleteAsync();
        player.BuildingId = null;
        await db.SaveChangesAsync();
        return null;
    }

    public const string NoRooms = "There are no rooms for rent here: find a tavern.";

    /// <summary>Rents a room for the night in the tavern the player is in (see <see cref="Rules.TavernRules"/>).</summary>
    /// <returns>An error for the player, or null on success.</returns>
    /// <param name="roomTier">Which of its rooms (<see cref="Rules.TavernRules.Rooms"/>), by tier; null for the best.</param>
    public async Task<string?> RestAsync(Player player, int? roomTier = null)
    {
        if (await CurrentAsync(player) is not Vendor { Type: BuildingType.Tavern } tavern)
        {
            return NoRooms;
        }

        if (Rules.TavernRules.Rest(player, tavern, roomTier) is { } error)
        {
            return error;
        }

        // A night in a tavern is a step: effects count down.
        await effects.StepAsync(player);

        await db.SaveChangesAsync();
        return null;
    }
}

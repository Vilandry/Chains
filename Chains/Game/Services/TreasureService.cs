using Chains.Data;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>
/// Leaves items on a tile as hidden treasure: when a player discards something, and everything they carry when they
/// die.
/// </summary>
/// <remarks>
/// Each dropped copy becomes treasure only with its rarity's chance (<see cref="TreasureRules"/>); the rest is lost.
/// Treasure is never announced; digging finds it (DigService).
/// </remarks>
public class TreasureService(AppDbContext db, Random random)
{
    #region Reading

    /// <summary>What lies hidden on the tile, with the items loaded.</summary>
    public Task<List<TreasureItem>> GetAsync(int x, int y) =>
        db.TreasureItems
            .Include(t => t.Item)
            .Where(t => t.X == x && t.Y == y)
            .OrderBy(t => t.Id)
            .ToListAsync();

    #endregion

    #region Dropping

    /// <summary>
    /// Throws away an inventory entry, the whole stack (equipped items too). What survives the roll stays on the
    /// player's tile as treasure.
    /// </summary>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> DiscardAsync(Player player, int inventoryItemId)
    {
        var entry = await db.InventoryItems
            .Include(e => e.Item)
            .SingleOrDefaultAsync(e => e.Id == inventoryItemId && e.PlayerId == player.Id);
        if (entry is null)
        {
            return "You don't have that item.";
        }

        db.InventoryItems.Remove(entry);
        await BuryAsync(player.X, player.Y, [entry]);
        await db.SaveChangesAsync();
        return null;
    }

    /// <summary>
    /// The player died: everything they carry is dropped on their tile, each copy becoming treasure or being lost.
    /// Only tracks the changes: the caller saves them (with the fight's end).
    /// </summary>
    /// <remarks>Call it before the player is moved away. Entries already deleted (a spent last arrow) are skipped.</remarks>
    public async Task DropEverythingAsync(Player player)
    {
        var carried = (await db.InventoryItems
                .Include(e => e.Item)
                .Where(e => e.PlayerId == player.Id)
                .OrderBy(e => e.Id) // a fixed order for the rolls
                .ToListAsync())
            .Where(e => db.Entry(e).State != EntityState.Deleted)
            .ToList();

        db.InventoryItems.RemoveRange(carried);
        await BuryAsync(player.X, player.Y, carried);
    }

    // Rolls each copy of the dropped entries (Item loaded) and adds the survivors to the tile's treasure.
    // Tracks the changes only.
    private async Task BuryAsync(int x, int y, IEnumerable<InventoryItem> dropped)
    {
        var lying = await db.TreasureItems.Where(t => t.X == x && t.Y == y).ToListAsync();

        foreach (var entry in dropped)
        {
            var surviving = TreasureRules.Surviving(random, entry.Item.Rarity, entry.Quantity);
            if (surviving == 0)
            {
                continue;
            }

            if (lying.FirstOrDefault(t => t.ItemId == entry.ItemId) is { } pile)
            {
                pile.Quantity += surviving;
            }
            else
            {
                pile = new TreasureItem { X = x, Y = y, ItemId = entry.ItemId, Quantity = surviving, BuriedSince = DateTime.UtcNow };
                db.TreasureItems.Add(pile);
                lying.Add(pile);
            }
        }
    }

    #endregion
}

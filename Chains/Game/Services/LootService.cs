using Chains.Data;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>What a killed creature left behind, and picking it up.</summary>
/// <remarks>
/// <para>
/// Winning a fight rolls the loot (<see cref="LootRules.Roll"/>) and keeps it as <see cref="LootItem"/> rows only
/// the winner sees. They stay until picked up, left behind (<see cref="LeaveAsync"/>), the player walks away, or
/// another win replaces them.
/// </para>
/// <para>Picking up is free and takes the whole stack; the backpack works as for buying (InventoryService).</para>
/// </remarks>
public class LootService(AppDbContext db, Random random, InventoryService inventory)
{
    public const string NothingHere = "There is nothing to loot.";
    public const string TryAgain = VendorService.TryAgain;

    #region Reading

    /// <summary>What is waiting for the player, with the items loaded, in the order it dropped.</summary>
    public Task<List<LootItem>> GetAsync(int playerId) =>
        db.LootItems
            .Include(l => l.Item)
            .Where(l => l.PlayerId == playerId)
            .OrderBy(l => l.Id)
            .ToListAsync();

    public Task<bool> HasLootAsync(int playerId) => db.LootItems.AnyAsync(l => l.PlayerId == playerId);

    #endregion

    #region Dropping

    /// <summary>
    /// Rolls what the creature leaves for the player, replacing anything still lying from an earlier fight.
    /// Only tracks the changes: the caller saves them with the fight's end.
    /// </summary>
    /// <returns>The new rows, with their items set.</returns>
    public async Task<IReadOnlyList<LootItem>> DropAsync(int playerId, Creature creature)
    {
        db.LootItems.RemoveRange(await db.LootItems.Where(l => l.PlayerId == playerId).ToListAsync());

        var catalog = await db.Items.ToListAsync();
        var rows = LootRules.Roll(random, creature.Type, creature.ChallengeRating, catalog)
            .Select(drop => new LootItem { PlayerId = playerId, ItemId = drop.Item.Id, Item = drop.Item, Quantity = drop.Quantity })
            .ToList();
        db.LootItems.AddRange(rows);
        return rows;
    }

    #endregion

    #region Picking up

    /// <summary>Puts a whole loot stack into the backpack.</summary>
    /// <param name="cell">The backpack cell it was dropped on; used when free and the player has no stack of it.</param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> TakeAsync(int playerId, int lootItemId, int? cell = null)
    {
        var loot = await db.LootItems.SingleOrDefaultAsync(l => l.Id == lootItemId && l.PlayerId == playerId);
        if (loot is null)
        {
            return NothingHere;
        }

        db.LootItems.Remove(loot);
        var backpack = await inventory.GetAsync(playerId);
        if (!inventory.AddToBackpack(backpack, playerId, loot.ItemId, loot.Quantity, cell))
        {
            db.ChangeTracker.Clear();
            return InventoryService.BackpackFull;
        }

        return await SaveAsync();
    }

    /// <summary>Picks up everything that fits; what doesn't stays lying.</summary>
    /// <returns>An error message for the player (the backpack filled up), or null when everything was taken.</returns>
    public async Task<string?> TakeAllAsync(int playerId)
    {
        var lying = await GetAsync(playerId);
        if (lying.Count == 0)
        {
            return NothingHere;
        }

        var backpack = await inventory.GetAsync(playerId);
        var full = false;
        foreach (var loot in lying)
        {
            if (inventory.AddToBackpack(backpack, playerId, loot.ItemId, loot.Quantity))
            {
                db.LootItems.Remove(loot);
            }
            else
            {
                full = true;
            }
        }

        return await SaveAsync() ?? (full ? InventoryService.BackpackFull : null);
    }

    /// <summary>Leaves whatever is still lying; it is gone for good.</summary>
    public Task LeaveAsync(int playerId) =>
        db.LootItems.Where(l => l.PlayerId == playerId).ExecuteDeleteAsync();

    #endregion

    private async Task<string?> SaveAsync()
    {
        try
        {
            await db.SaveChangesAsync();
            return null;
        }
        catch (DbUpdateException)
        {
            // Another request took it first, or took the cell.
            db.ChangeTracker.Clear();
            return TryAgain;
        }
    }
}

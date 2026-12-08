using Chains.Data;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>What one dig came to: the outcome, and what it turned up (empty for nothing or a broken shovel).</summary>
public record DigResult(DigOutcome Outcome, IReadOnlyList<DugItem> Finds);

/// <summary>Digging on the spot with a shovel (<see cref="DigRules"/>), and picking up what it turned up.</summary>
/// <remarks>
/// <para>
/// What a dig turns up is kept as <see cref="DugItem"/> rows only the digger sees, in the order shown. They stay
/// until picked up, left behind (<see cref="LeaveAsync"/>), the player walks away or digs again. Treasure left
/// behind stays buried; loot left behind is lost, like a creature's.
/// </para>
/// <para>Picking up takes the whole stack; the backpack works as for loot (InventoryService).</para>
/// </remarks>
public class DigService(AppDbContext db, Random random, InventoryService inventory)
{
    public const string NoShovel = "You need a shovel to dig.";
    public const string TooTired = "You are too tired to dig. Rest first.";
    public const string NothingHere = "There is nothing here to pick up.";
    public const string Gone = "Someone else got there first: it is gone.";

    #region Reading

    /// <summary>What the last dig turned up and is still waiting, in the order shown, with items (and piles) loaded.</summary>
    public Task<List<DugItem>> GetAsync(int playerId) =>
        db.DugItems
            .Include(d => d.Item)
            .Include(d => d.TreasureItem)
            .Where(d => d.PlayerId == playerId)
            .OrderBy(d => d.Id)
            .ToListAsync();

    #endregion

    #region Digging

    /// <summary>
    /// Digs once on the player's tile: needs a shovel and <see cref="DigRules.EnergyCost"/> energy. Replaces whatever
    /// the last dig left waiting. Saves everything tracked (the caller's effect step too).
    /// </summary>
    /// <param name="challengeRating">The tile's: how good the loot can be.</param>
    /// <returns>An error for the player, or the result.</returns>
    public async Task<(string? Error, DigResult? Result)> DigAsync(Player player, int challengeRating)
    {
        var carried = await inventory.GetAsync(player.Id);
        var shovel = carried.FirstOrDefault(e => e.ItemId == ItemCatalog.Shovel);
        if (shovel is null)
        {
            return (NoShovel, null);
        }

        if (player.Energy < DigRules.EnergyCost)
        {
            return (TooTired, null);
        }

        player.Energy -= DigRules.EnergyCost;
        db.DugItems.RemoveRange(await db.DugItems.Where(d => d.PlayerId == player.Id).ToListAsync());

        var outcome = DigRules.RollOutcome(random);
        var finds = new List<DugItem>();
        switch (outcome)
        {
            case DigOutcome.ShovelBroke:
                if (--shovel.Quantity == 0)
                {
                    db.InventoryItems.Remove(shovel);
                }
                break;
            case DigOutcome.Treasure:
                finds = await TreasureAsync(player);
                if (finds.Count == 0)
                {
                    finds = await LootAsync(player, challengeRating); // nothing buried here: loot instead
                }
                break;
            case DigOutcome.Loot:
                finds = await LootAsync(player, challengeRating);
                break;
        }

        db.DugItems.AddRange(finds);
        await db.SaveChangesAsync();
        return (null, new DigResult(outcome, finds));
    }

    // The tile's treasure piles, cheapest first, shaken; only the first few for the player's Strength.
    private async Task<List<DugItem>> TreasureAsync(Player player)
    {
        var line = await db.TreasureItems
            .Include(t => t.Item)
            .Where(t => t.X == player.X && t.Y == player.Y)
            .ToListAsync();
        line = [.. line.OrderBy(t => t.Item.Value).ThenBy(t => t.ItemId)];

        DigRules.Shake(random, line);

        return
        [
            .. line.Take(DigRules.VisibleTreasures(player.Strength)).Select(t => new DugItem
            {
                PlayerId = player.Id, ItemId = t.ItemId, Item = t.Item, Quantity = t.Quantity, TreasureItemId = t.Id,
                TreasureItem = t,
            }),
        ];
    }

    private async Task<List<DugItem>> LootAsync(Player player, int challengeRating)
    {
        var catalog = await db.Items.ToListAsync();
        return
        [
            .. DigRules.RollLoot(random, challengeRating, catalog).Select(drop => new DugItem
            {
                PlayerId = player.Id, ItemId = drop.Item.Id, Item = drop.Item, Quantity = drop.Quantity,
            }),
        ];
    }

    #endregion

    #region Picking up

    /// <summary>Puts one find, the whole stack (a treasure pile as it is now), into the backpack.</summary>
    /// <param name="cell">The backpack cell it was dropped on; used when free and the player has no stack of it.</param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> TakeAsync(int playerId, int dugItemId, int? cell = null)
    {
        var find = await db.DugItems
            .Include(d => d.TreasureItem)
            .SingleOrDefaultAsync(d => d.Id == dugItemId && d.PlayerId == playerId);
        if (find is null)
        {
            return NothingHere;
        }

        var quantity = find.Quantity;
        if (find.TreasureItemId is not null)
        {
            if (find.TreasureItem is null)
            {
                return Gone;
            }

            quantity = find.TreasureItem.Quantity;
            db.TreasureItems.Remove(find.TreasureItem); // other players' finds of it go too (cascade)
        }

        db.DugItems.Remove(find);
        var backpack = await inventory.GetAsync(playerId);
        if (!inventory.AddToBackpack(backpack, playerId, find.ItemId, quantity, cell))
        {
            db.ChangeTracker.Clear();
            return InventoryService.BackpackFull;
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Someone else took the pile at the same moment.
            db.ChangeTracker.Clear();
            return Gone;
        }

        return null;
    }

    /// <summary>Leaves whatever was found and not picked up: treasure stays buried, loot is lost. Saves.</summary>
    public async Task LeaveAsync(int playerId) =>
        await db.DugItems.Where(d => d.PlayerId == playerId).ExecuteDeleteAsync();

    #endregion
}

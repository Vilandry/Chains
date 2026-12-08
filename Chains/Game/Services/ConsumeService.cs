using Chains.Data;
using Chains.Data.Items;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>
/// Using up consumable items from the backpack. Each kind of consumable has its own effect; for now only
/// <see cref="Ration"/>s can be consumed.
/// </summary>
/// <remarks>To support a new kind, add a case to <see cref="Apply"/>.</remarks>
public class ConsumeService(AppDbContext db)
{
    public record ConsumeResult(string? Error, ConsumeView? View);

    /// <summary>Firewood is only burnt by making camp (api/game/camp), never consumed on its own.</summary>
    public const string FirewoodIsForCamp = "Firewood burns when you make camp.";

    /// <summary>The player's vitals after consuming, and how many are left in the stack.</summary>
    public record ConsumeView(int Nourishment, int Hydration, int QuantityLeft);

    /// <summary>Consumes one item from a backpack stack: applies its effect, then removes one copy.</summary>
    /// <param name="inventoryItemId">The inventory entry, as the inventory endpoints return it.</param>
    public async Task<ConsumeResult> ConsumeAsync(Player player, int inventoryItemId)
    {
        var entry = await db.InventoryItems
            .Include(e => e.Item)
            .FirstOrDefaultAsync(e => e.Id == inventoryItemId && e.PlayerId == player.Id);

        if (entry is null)
        {
            return new ConsumeResult("You don't have that item.", null);
        }

        if (entry.Item is not Consumable consumable)
        {
            return new ConsumeResult("You can't consume that.", null);
        }

        if (Apply(player, consumable) is { } error)
        {
            return new ConsumeResult(error, null);
        }

        // One copy is used up; the stack goes when it is empty.
        entry.Quantity--;
        if (entry.Quantity == 0)
        {
            db.InventoryItems.Remove(entry);
        }

        await db.SaveChangesAsync();
        return new ConsumeResult(null, new ConsumeView(player.Nourishment, player.Hydration, entry.Quantity));
    }

    // The effect of one consumable on the player, or an error when it can't be used (yet).
    private static string? Apply(Player player, Consumable consumable)
    {
        switch (consumable)
        {
            case Ration ration:
                ConsumeRation(player, ration);
                return null;
            case { Id: ItemCatalog.Firewood }:
                return FirewoodIsForCamp;
            default:
                return $"You can't use the {consumable.Name} yet.";
        }
    }

    /// <summary>
    /// Adds the ration's Nourishment and Hydration values, which may be negative (salted food makes you thirsty).
    /// Both stay between 0 and <see cref="Player.MaxVital"/>.
    /// </summary>
    public static void ConsumeRation(Player player, Ration ration)
    {
        player.Nourishment = Math.Clamp(player.Nourishment + ration.NourishmentValue, 0, Player.MaxVital);
        player.Hydration = Math.Clamp(player.Hydration + ration.HydrationValue, 0, Player.MaxVital);
    }
}

using Chains.Data;
using Chains.Data.Items;
using Chains.Game.Rules;

namespace Chains.Game.Services;

/// <summary>
/// Making camp (see <see cref="CampRules"/>): checks the player has camp supplies and firewood, burns one firewood,
/// and eats one of each food chosen for the meal.
/// </summary>
public class CampService(AppDbContext db, InventoryService inventory)
{
    public const string NoSupplies = "You need camp supplies to make camp.";
    public const string NoFirewood = "You need firewood to make camp.";
    public const string NotCampFood = "Only food and drink from your backpack can go into the camp meal.";
    public const string SameFoodTwice = "Choose each food only once.";

    /// <summary>Makes camp, eating one of each backpack entry in <paramref name="foodEntryIds"/>.</summary>
    /// <param name="foodEntryIds">Inventory entry ids (as the inventory endpoints return them), each at most once.</param>
    /// <returns>An error for the player, or null on success.</returns>
    /// <remarks>Fights and buildings are the caller's to check.</remarks>
    public async Task<string?> CampAsync(Player player, IReadOnlyCollection<int> foodEntryIds)
    {
        var carried = await inventory.GetAsync(player.Id);

        if (!carried.Any(e => e.ItemId == ItemCatalog.CampSupplies))
        {
            return NoSupplies;
        }

        if (carried.FirstOrDefault(e => e.ItemId == ItemCatalog.Firewood && e.BackpackCell is not null) is not { } firewood)
        {
            return NoFirewood;
        }

        if (foodEntryIds.Distinct().Count() != foodEntryIds.Count)
        {
            return SameFoodTwice;
        }

        var food = new List<InventoryItem>();
        foreach (var id in foodEntryIds)
        {
            var entry = carried.FirstOrDefault(e => e.Id == id && e.BackpackCell is not null);
            if (entry?.Item is not Ration ration || !CampRules.IsCampFood(ration))
            {
                return NotCampFood;
            }

            food.Add(entry);
        }

        if (CampRules.Camp(player, [.. food.Select(e => (Ration)e.Item)]) is { } error)
        {
            return error;
        }

        foreach (var entry in food.Append(firewood))
        {
            UseOne(entry);
        }

        await db.SaveChangesAsync();
        return null;
    }

    // One copy is used up; the stack goes when it is empty.
    private void UseOne(InventoryItem entry)
    {
        entry.Quantity--;
        if (entry.Quantity == 0)
        {
            db.InventoryItems.Remove(entry);
        }
    }
}

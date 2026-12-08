using Chains.Data;
using Chains.Data.Items;
using Chains.Game.Services;

namespace Chains.Controllers;

/// <summary>Turns inventory rows and items into the responses the inventory and building endpoints share.</summary>
public static class InventoryMapper
{
    /// <summary>The player's whole inventory: what they wear, the backpack and the weight carried.</summary>
    public static async Task<InventoryResponse> BuildAsync(InventoryService inventory, Player player)
    {
        var entries = await inventory.GetAsync(player.Id);
        var carried = InventoryService.CarriedWeight(entries);

        return new InventoryResponse(
            entries.Where(e => e.Slot is not null).OrderBy(e => e.Slot).Select(ToResponse).ToList(),
            entries.Where(e => e.Slot is null).Select(ToResponse).ToList(),
            carried,
            player.CarryCapacity,
            carried > player.CarryCapacity,
            InventoryService.BackpackSize);
    }

    public static InventoryEntryResponse ToResponse(InventoryItem entry) =>
        new(entry.Id, entry.Slot, entry.BackpackCell, entry.Quantity, ToResponse(entry.Item));

    public static ItemResponse ToResponse(Item item)
    {
        var basic = new ItemResponse(
            item.Id, item.Name, item.GetType().Name, item.Weight, item.Value, item.Rarity, item.ImageKey);
        return item switch
        {
            Armor a => basic with { ArmorClass = a.ArmorClass, ArmorSlot = a.Slot, Defense = a.Defense },
            Weapon w => basic with
            {
                WeaponKind = w.Kind, Handedness = w.Handedness,
                Damage = w.Damage, DamageType = w.DamageType, Defense = w.Defense,
            },
            Garment g => basic with { GarmentSlot = g.Slot },
            Ration r => basic with { NourishmentValue = r.NourishmentValue, HydrationValue = r.HydrationValue },
            _ => basic,
        };
    }
}

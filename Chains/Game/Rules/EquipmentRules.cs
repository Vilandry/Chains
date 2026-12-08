using Chains.Data.Items;
using Chains.Game.Services;

namespace Chains.Game.Rules;

/// <summary>
/// Which slot a piece of equipment goes into, and what has to come off to make room for it.
/// Pure rules, no database: <see cref="InventoryService"/> applies them.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Armor goes into the slot it is made for (a helmet into Helmet).</item>
/// <item>A necklace goes into Necklace; a ring into the first free ring slot (3 at most).</item>
/// <item>A shield or ammunition (arrows) goes into OffHand; an off-hand weapon (a dirk) into either hand;
/// every other weapon into MainHand. Picked automatically, an off-hand weapon goes into OffHand when the main
/// hand already holds a one-handed weapon and the off hand is empty.</item>
/// <item>A two-handed weapon also needs OffHand empty, and nothing can go into OffHand while one is held.
/// The exception: ammunition stays next to a two-handed ranged weapon (a bow and its arrows).</item>
/// <item>Equipping into a taken slot swaps: the old item goes back to the backpack. Rings are the exception:
/// with three on, the player has to choose which one to take off.</item>
/// </list>
/// </remarks>
public static class EquipmentRules
{
    private static readonly EquipmentSlot[] RingSlots = [EquipmentSlot.Ring1, EquipmentSlot.Ring2, EquipmentSlot.Ring3];

    /// <summary>
    /// The slot the item should go into, given what is worn. Null when there is no room
    /// that a swap can make (all three ring slots are full).
    /// </summary>
    /// <param name="equippedAt">What is in a slot right now, or null if it is empty.</param>
    public static EquipmentSlot? ChooseSlot(Equipment item, Func<EquipmentSlot, Equipment?> equippedAt) => item switch
    {
        Armor armor => ArmorSlotFor(armor.Slot),
        Garment { Slot: GarmentSlot.Necklace } => EquipmentSlot.Necklace,
        Garment { Slot: GarmentSlot.Ring } => RingSlots.Cast<EquipmentSlot?>().FirstOrDefault(s => equippedAt(s!.Value) is null),
        Weapon { Kind: WeaponKind.Shield or WeaponKind.Ammunition } => EquipmentSlot.OffHand,
        Weapon { Handedness: Handedness.OffHand }
            when equippedAt(EquipmentSlot.MainHand) is Weapon { Handedness: not Handedness.TwoHanded }
                && equippedAt(EquipmentSlot.OffHand) is null => EquipmentSlot.OffHand,
        Weapon => EquipmentSlot.MainHand,
        _ => throw new ArgumentOutOfRangeException(nameof(item), item.GetType().Name, "Unknown kind of equipment."),
    };

    /// <summary>
    /// Every slot the item may be put into by hand: the three ring slots for a ring, both hands for an off-hand
    /// weapon, otherwise just the one slot it is made for.
    /// </summary>
    public static IReadOnlyList<EquipmentSlot> AllowedSlots(Equipment item) => item switch
    {
        Garment { Slot: GarmentSlot.Ring } => RingSlots,
        Weapon { Handedness: Handedness.OffHand, Kind: not (WeaponKind.Shield or WeaponKind.Ammunition) } => HandSlots,
        _ => [ChooseSlot(item, NoSlots)!.Value],
    };

    private static readonly EquipmentSlot[] HandSlots = [EquipmentSlot.MainHand, EquipmentSlot.OffHand];

    private static Equipment? NoSlots(EquipmentSlot slot) => null;

    /// <summary>
    /// The slots that must be emptied before <paramref name="item"/> goes into <paramref name="target"/>.
    /// Only slots that actually hold something are returned.
    /// </summary>
    /// <param name="equippedAt">What is in a slot right now, or null if it is empty.</param>
    public static IEnumerable<EquipmentSlot> SlotsToFree(
        Equipment item, EquipmentSlot target, Func<EquipmentSlot, Equipment?> equippedAt)
    {
        var slots = new List<EquipmentSlot> { target };

        // Both hands are needed for a two-handed weapon...
        if (item is Weapon { Handedness: Handedness.TwoHanded } twoHanded
            && !(CombatRules.ShootsArrows(twoHanded) && equippedAt(EquipmentSlot.OffHand) is Weapon { Kind: WeaponKind.Ammunition }))
        {
            slots.Add(EquipmentSlot.OffHand);
        }

        // ...so anything going into the off hand has to push a two-handed weapon out of the main hand.
        // Arrows next to a bow are fine.
        if (target == EquipmentSlot.OffHand
            && equippedAt(EquipmentSlot.MainHand) is Weapon { Handedness: Handedness.TwoHanded } held
            && !(item is Weapon { Kind: WeaponKind.Ammunition } && CombatRules.ShootsArrows(held)))
        {
            slots.Add(EquipmentSlot.MainHand);
        }

        return slots.Distinct().Where(slot => equippedAt(slot) is not null);
    }

    private static EquipmentSlot ArmorSlotFor(ArmorSlot slot) => slot switch
    {
        ArmorSlot.Helmet => EquipmentSlot.Helmet,
        ArmorSlot.Cape => EquipmentSlot.Cape,
        ArmorSlot.Body => EquipmentSlot.Body,
        ArmorSlot.Arms => EquipmentSlot.Arms,
        ArmorSlot.Boots => EquipmentSlot.Boots,
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, null),
    };
}

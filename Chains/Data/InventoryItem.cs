using Chains.Data.Items;

namespace Chains.Data;

/// <summary>
/// Something a player is carrying: a quantity of one <see cref="Items.Item"/>, either in the backpack
/// or equipped in one slot.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Backpack entries (<see cref="Slot"/> is null) stack: one row per item, e.g. "Healing Draught × 3",
/// and each sits in its own <see cref="BackpackCell"/> of the 8x8 backpack grid.</item>
/// <item>Equipped entries are always a single copy, and each slot holds at most one entry.</item>
/// </list>
/// The database enforces both (see AppDbContext). Use Game/InventoryService to change entries,
/// so stacks are merged and split correctly.
/// </remarks>
public class InventoryItem
{
    public int Id { get; set; }

    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int Quantity { get; set; } = 1;

    /// <summary>Where it is equipped, or null when it is in the backpack.</summary>
    public EquipmentSlot? Slot { get; set; }

    /// <summary>
    /// Its square in the backpack grid, 0-63, counted left to right then top to bottom.
    /// Null when it is equipped.
    /// </summary>
    public int? BackpackCell { get; set; }
}

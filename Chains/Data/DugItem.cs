using Chains.Data.Items;

namespace Chains.Data;

/// <summary>
/// Something the player's last dig turned up, waiting to be picked up. Only that player sees it.
/// </summary>
/// <remarks>
/// <para>
/// Either a pile of treasure on the tile (<see cref="TreasureItemId"/> set: taking it takes the whole pile, as it is
/// then, and nobody else can dig it up any more), or loot the dig found that was never anyone's (no treasure row:
/// <see cref="ItemId"/> and <see cref="Quantity"/> say what).
/// </para>
/// <para>
/// Rows are made by Game/Services/DigService, in the order shown. They last until picked up, left behind, the player
/// walks away or digs again. A treasure row goes when its pile does (someone else took it).
/// </para>
/// </remarks>
public class DugItem
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    /// <summary>How many were found. For treasure, the pile's own quantity counts (it may have grown since).</summary>
    public int Quantity { get; set; } = 1;

    /// <summary>The treasure pile this is, or null for loot found while digging.</summary>
    public int? TreasureItemId { get; set; }
    public TreasureItem? TreasureItem { get; set; }
}

using Chains.Data.Items;

namespace Chains.Data;

/// <summary>
/// Items lying hidden on a tile: what players discarded there, or what they carried when they died there.
/// </summary>
/// <remarks>
/// <para>
/// Treasure is hidden: nobody is told about it when they walk onto the tile. Players dig it up with a shovel
/// (see Game/Services/DigService).
/// </para>
/// <para>
/// Not everything that is dropped becomes treasure: each copy survives with a chance that grows with its rarity
/// (see Game/Rules/TreasureRules); the rest is lost for good. Rows are made by Game/Services/TreasureService.
/// One row per item and tile: later drops of the same item are added to it, like a backpack stack.
/// </para>
/// </remarks>
public class TreasureItem
{
    public int Id { get; set; }

    // The tile it lies on.
    public int X { get; set; }
    public int Y { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int Quantity { get; set; } = 1;

    /// <summary>When the first of these was left here (UTC). Later drops of the same item join the pile and keep it.</summary>
    public DateTime BuriedSince { get; set; }
}

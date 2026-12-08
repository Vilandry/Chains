using Chains.Data.Items;

namespace Chains.Data;

/// <summary>
/// Something a creature the player killed left behind, waiting to be picked up. Only that player sees it.
/// </summary>
/// <remarks>
/// Rows are made when a fight is won (see Game/Services/LootService) and last until the player picks them up,
/// leaves them, walks away or wins another fight, whichever comes first. One row per item, like a backpack stack.
/// </remarks>
public class LootItem
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int Quantity { get; set; } = 1;
}

using Chains.Data.Items;

namespace Chains.Data;

/// <summary>
/// Something a player sold to a vendor, kept so that player alone can buy it back. The vendor's own wares
/// never run out and are not stored; these rows are the only stock a vendor holds.
/// </summary>
/// <remarks>
/// Rows last only while the player stays in the building: leaving deletes them (see BuildingService).
/// Buying back costs exactly what the vendor paid (<see cref="UnitPrice"/>), so selling and buying back
/// leaves the player's purse where it was.
/// </remarks>
public class TemporaryVendorItem
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    /// <summary>The vendor it was sold to.</summary>
    public int VendorId { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    /// <summary>How many copies were sold; one row per item, so selling again adds to it.</summary>
    public int Quantity { get; set; } = 1;

    /// <summary>What the vendor paid for each copy, and what buying one back costs.</summary>
    public int UnitPrice { get; set; }
}

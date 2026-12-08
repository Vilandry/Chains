using Chains.Data.Items;

namespace Chains.Data;

/// <summary>
/// One item a vendor has on offer right now, the same for every player, in endless supply, until
/// <see cref="ValidUntil"/>. A vendor's whole offer is its rows here.
/// </summary>
/// <remarks>
/// Not refreshed in the background: when a player enters the vendor, expired rows are dropped and the stock is
/// topped up (see <c>VendorService.RestockAsync</c> and <c>Game/Rules/VendorStockRules</c>). What players sell
/// does not join it; that is <see cref="TemporaryVendorItem"/>.
/// </remarks>
public class VendorItemList
{
    /// <summary>The vendor selling the item. With <see cref="ItemId"/>, the key: an item is on offer once.</summary>
    public int VendorId { get; set; }

    /// <summary>The item on offer.</summary>
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    /// <summary>
    /// When it goes off the shelf (UTC): 15-195 minutes after it was put there, longer for dearer items. Never
    /// (<see cref="DateTime.MaxValue"/>) for what the vendor always sells (VendorRules.AlwaysSells).
    /// </summary>
    public DateTime ValidUntil { get; set; }
}

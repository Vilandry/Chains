using Chains.Data;
using Chains.Data.Items;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>What vendors sell, and buying and selling with them.</summary>
/// <remarks>
/// <para>
/// A vendor's wares are its <see cref="VendorItemList"/> rows, the same for every player; each lasts until its
/// <c>ValidUntil</c> and never runs out while it does: buying one changes nothing on the vendor's side. The
/// shelves are topped up only when a player walks in (<see cref="RestockAsync"/>), never in the background. What a player sells
/// is kept as a <see cref="TemporaryVendorItem"/> that only that player can buy back, at the price they got,
/// until they leave the building.
/// </para>
/// <para>
/// Every trade is one save: the purse, the backpack and the vendor's stock change together or not at all.
/// The purse can't go below zero (the database checks it too), so two quick purchases can't overspend.
/// </para>
/// </remarks>
public class VendorService(AppDbContext db, InventoryService inventory, Random random)
{
    public const string NoVendor = "There is nobody here to trade with.";
    public const string TryAgain = "Something changed in the meantime. Try again.";

    #region Reading

    /// <summary>
    /// The items the vendor has on offer now (its unexpired <see cref="VendorItemList"/> rows), cheapest tier
    /// first; empty if there is no such vendor.
    /// </summary>
    public async Task<IReadOnlyList<Item>> GetVendorItemsAsync(int vendorId)
    {
        var vendor = await db.Buildings.OfType<Vendor>().AsNoTracking().SingleOrDefaultAsync(v => v.Id == vendorId);
        if (vendor is null)
        {
            return [];
        }

        var now = DateTime.UtcNow;
        var items = await db.VendorItemList.AsNoTracking()
            .Where(o => o.VendorId == vendorId && o.ValidUntil > now)
            .Select(o => o.Item)
            .ToListAsync();
        // Checked again in case the vendor's tier or the rules changed since the item went on the shelf.
        return [.. items
            .Where(item => VendorRules.IsEligible(vendor, item))
            .OrderBy(VendorRules.TierOf)
            .ThenBy(item => item.Name)];
    }

    /// <summary>
    /// Tidies the vendor's shelves as a player comes in: drops what has expired, then rolls how many items it
    /// wants (<see cref="VendorStockRules.DesiredStock"/>) and, if it has fewer, adds new ones it may sell
    /// (<see cref="VendorRules.IsEligible"/>), cheap ones more likely. Having more than it wants is fine.
    /// </summary>
    /// <remarks>
    /// If two players come in at once, the second one's additions may clash with the first's; the shelves are
    /// stocked either way, so the clash is ignored.
    /// </remarks>
    public async Task RestockAsync(int vendorId)
    {
        var vendor = await db.Buildings.OfType<Vendor>().AsNoTracking().SingleOrDefaultAsync(v => v.Id == vendorId);
        if (vendor is null)
        {
            return;
        }

        var now = DateTime.UtcNow;
        await db.VendorItemList.Where(o => o.VendorId == vendorId && o.ValidUntil <= now).ExecuteDeleteAsync();

        var onOffer = (await db.VendorItemList.Where(o => o.VendorId == vendorId).Select(o => o.ItemId).ToListAsync())
            .ToHashSet();

        // What it always sells is always there, and never expires. It doesn't count towards the rolled stock.
        var staples = VendorRules.AlwaysSells(vendor.Type);
        foreach (var itemId in staples.Where(id => !onOffer.Contains(id)))
        {
            db.VendorItemList.Add(new VendorItemList { VendorId = vendorId, ItemId = itemId, ValidUntil = DateTime.MaxValue });
        }

        var missing = VendorStockRules.DesiredStock(random) - onOffer.Count(id => !staples.Contains(id));

        // Worth and tier are worked out in C#, so the (small) item table is filtered here rather than in SQL.
        var eligible = (await db.Items.AsNoTracking().ToListAsync())
            .Where(item => VendorRules.IsEligible(vendor, item) && !staples.Contains(item.Id))
            .OrderBy(item => item.Value).ThenBy(item => item.Id)
            .ToList();
        if (missing > 0 && eligible.Count > 0)
        {
            var (cheapest, dearest) = (eligible[0].Value, eligible[^1].Value);
            var pool = eligible.Where(item => !onOffer.Contains(item.Id)).ToList();
            foreach (var item in VendorStockRules.Pick(random, pool, missing, cheapest, dearest))
            {
                db.VendorItemList.Add(new VendorItemList
                {
                    VendorId = vendorId,
                    ItemId = item.Id,
                    ValidUntil = VendorStockRules.ValidUntil(
                        random, VendorStockRules.Dearness(item.Value, cheapest, dearest), now),
                });
            }
        }

        if (!db.ChangeTracker.HasChanges())
        {
            return;
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear(); // someone else stocked it at the same moment
        }
    }

    /// <summary>What the player sold to this vendor and can still buy back, with the items loaded.</summary>
    public Task<List<TemporaryVendorItem>> GetBuyBackAsync(int playerId, int vendorId) =>
        db.TemporaryVendorItems
            .Include(t => t.Item)
            .Where(t => t.PlayerId == playerId && t.VendorId == vendorId)
            .OrderBy(t => t.Id)
            .ToListAsync();

    /// <summary>The vendor the player is standing in, or null when outside or in another kind of building.</summary>
    public Task<Vendor?> CurrentVendorAsync(Player player) =>
        player.BuildingId is { } id
            ? db.Buildings.OfType<Vendor>().AsNoTracking().SingleOrDefaultAsync(v => v.Id == id)
            : Task.FromResult<Vendor?>(null);

    #endregion

    #region Trading

    /// <summary>Buys one of the vendor's wares for <see cref="VendorRules.SellPrice"/>.</summary>
    /// <param name="player">Tracked: the purse is saved here.</param>
    /// <param name="cell">The backpack cell it was dropped on; used when free and the player has no stack of it.</param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> BuyAsync(Player player, int itemId, int? cell = null)
    {
        if (await CurrentVendorAsync(player) is not { } vendor)
        {
            return NoVendor;
        }

        var item = (await GetVendorItemsAsync(vendor.Id)).FirstOrDefault(i => i.Id == itemId);
        if (item is null)
        {
            return $"{vendor.Name} doesn't sell that.";
        }

        return await PayAndTakeAsync(player, item, VendorRules.SellPrice(item), cell, () => { });
    }

    /// <summary>Buys back one copy of something the player sold here, for what the vendor paid.</summary>
    /// <param name="player">Tracked: the purse is saved here.</param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> BuyBackAsync(Player player, int temporaryItemId, int? cell = null)
    {
        if (await CurrentVendorAsync(player) is not { } vendor)
        {
            return NoVendor;
        }

        var sold = await db.TemporaryVendorItems
            .Include(t => t.Item)
            .SingleOrDefaultAsync(t => t.Id == temporaryItemId && t.PlayerId == player.Id && t.VendorId == vendor.Id);
        if (sold is null)
        {
            return "That is not for sale.";
        }

        return await PayAndTakeAsync(player, sold.Item, sold.UnitPrice, cell, () =>
        {
            if (--sold.Quantity == 0)
            {
                db.TemporaryVendorItems.Remove(sold);
            }
        });
    }

    /// <summary>
    /// Sells items from a backpack stack for <see cref="VendorRules.BuyPrice"/> each. The vendor keeps them
    /// for this player to buy back until they leave.
    /// </summary>
    /// <param name="player">Tracked: the purse is saved here.</param>
    /// <param name="quantity">How many from the stack; at most what the stack holds.</param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> SellAsync(Player player, int inventoryItemId, int quantity = 1)
    {
        if (await CurrentVendorAsync(player) is not { } vendor)
        {
            return NoVendor;
        }

        var entry = await db.InventoryItems
            .Include(e => e.Item)
            .SingleOrDefaultAsync(e => e.Id == inventoryItemId && e.PlayerId == player.Id);
        if (entry is null)
        {
            return "You don't have that item.";
        }

        if (entry.Slot is not null)
        {
            return "Take it off first.";
        }

        if (!VendorRules.Buys(vendor.Type, entry.Item))
        {
            return $"{vendor.Name} doesn't deal in that.";
        }

        var price = VendorRules.BuyPrice(entry.Item);
        if (price == 0)
        {
            return $"{vendor.Name} won't pay anything for the {entry.Item.Name}.";
        }

        if (quantity < 1 || quantity > entry.Quantity)
        {
            return $"You have {entry.Quantity} of those.";
        }

        if (entry.Quantity == quantity)
        {
            db.InventoryItems.Remove(entry);
        }
        else
        {
            entry.Quantity -= quantity;
        }

        player.Purse += price * quantity;

        var kept = await db.TemporaryVendorItems.SingleOrDefaultAsync(t =>
            t.PlayerId == player.Id && t.VendorId == vendor.Id && t.ItemId == entry.ItemId);
        if (kept is null)
        {
            db.TemporaryVendorItems.Add(new TemporaryVendorItem
            {
                PlayerId = player.Id, VendorId = vendor.Id, ItemId = entry.ItemId, Quantity = quantity, UnitPrice = price,
            });
        }
        else
        {
            // Sold before at the same price: the rules only change between sessions, never during one.
            kept.Quantity += quantity;
        }

        return await SaveAsync();
    }

    #endregion

    #region Helpers

    // Takes the price from the purse, makes the vendor's side of the change, and puts one item in the backpack,
    // all in one save (InventoryService.AddAsync saves every tracked change). If the backpack is full, nothing changes.
    private async Task<string?> PayAndTakeAsync(Player player, Item item, int price, int? cell, Action vendorSide)
    {
        if (player.Purse < price)
        {
            return $"You can't afford the {item.Name}: it costs {price} and you have {player.Purse}.";
        }

        player.Purse -= price;
        vendorSide();

        try
        {
            if (await inventory.AddAsync(player.Id, item.Id, 1, cell) is { } error)
            {
                UndoChanges();
                return error;
            }
        }
        catch (DbUpdateException)
        {
            // Another request got there first (spent the money, or took the cell or the stack).
            db.ChangeTracker.Clear();
            return TryAgain;
        }

        return null;
    }

    private async Task<string?> SaveAsync()
    {
        try
        {
            await db.SaveChangesAsync();
            return null;
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            return TryAgain;
        }
    }

    // Puts every tracked entity back as it was loaded; nothing has been saved yet.
    private void UndoChanges()
    {
        foreach (var entry in db.ChangeTracker.Entries().ToList())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.State = EntityState.Detached;
                    break;
                case EntityState.Modified or EntityState.Deleted:
                    entry.CurrentValues.SetValues(entry.OriginalValues);
                    entry.State = EntityState.Unchanged;
                    break;
            }
        }
    }

    #endregion
}

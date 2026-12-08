using Chains.Data;
using Chains.Data.Items;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>
/// Changes what a player carries: adding items, equipping, unequipping and moving them in the backpack.
/// </summary>
/// <remarks>
/// <para>
/// Always go through this service rather than editing <see cref="InventoryItem"/> rows directly:
/// it keeps one backpack stack per item, one item per equipment slot and one stack per backpack cell,
/// which the database also enforces.
/// </para>
/// <para>
/// Items that change places are saved in steps inside one transaction: first the moving item leaves its
/// place, then the others move, then it arrives. In a single save the unique indexes could see two items
/// in one slot or cell for a moment and refuse it.
/// </para>
/// Equipping is allowed any time; combat is planned as a single transaction, so it never happens "during" one.
/// </remarks>
public class InventoryService(AppDbContext db)
{
    /// <summary>The backpack is an 8x8 grid; every stack takes one cell, whatever its size.</summary>
    public const int BackpackColumns = 8;
    public const int BackpackSize = BackpackColumns * BackpackColumns;

    public const string BackpackFull = "Your backpack is full.";

    #region Reading

    /// <summary>Everything the player carries, with the item definitions loaded.</summary>
    public Task<List<InventoryItem>> GetAsync(int playerId) =>
        db.InventoryItems
            .Include(e => e.Item)
            .Where(e => e.PlayerId == playerId)
            .OrderBy(e => e.Slot).ThenBy(e => e.BackpackCell)
            .ToListAsync();

    /// <summary>Total weight of everything carried, equipped items included. Needs <c>Item</c> loaded.</summary>
    /// <remarks>Summed here rather than in SQL: SQLite stores decimals as text and can't add them up.</remarks>
    public static decimal CarriedWeight(IEnumerable<InventoryItem> inventory) =>
        inventory.Sum(e => e.Item.Weight * e.Quantity);

    #endregion

    #region Adding

    /// <summary>
    /// Puts items into the backpack: onto the stack if the player already has some, otherwise into
    /// <paramref name="preferredCell"/> if it is free, else the first free cell.
    /// </summary>
    /// <remarks>Saves every tracked change, so callers can make theirs (a purse, say) in the same save.</remarks>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> AddAsync(int playerId, int itemId, int quantity = 1, int? preferredCell = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);

        var inventory = await GetAsync(playerId);
        if (!AddToBackpack(inventory, playerId, itemId, quantity, preferredCell))
        {
            return BackpackFull;
        }

        await db.SaveChangesAsync();
        return null;
    }

    /// <summary>
    /// Like <see cref="AddAsync"/>, but only tracks the change, for a caller that saves it with its own.
    /// </summary>
    /// <param name="inventory">Everything the player carries, tracked (<see cref="GetAsync"/>); kept up to date.</param>
    /// <returns>False, changing nothing, when the backpack is full.</returns>
    public bool AddToBackpack(List<InventoryItem> inventory, int playerId, int itemId, int quantity, int? preferredCell = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);

        if (BackpackStackOf(inventory, itemId) is { } stack)
        {
            stack.Quantity += quantity;
            return true;
        }

        if (PreferredOrFirstFreeCell(inventory, preferredCell) is not { } cell)
        {
            return false;
        }

        var entry = new InventoryItem { PlayerId = playerId, ItemId = itemId, Quantity = quantity, BackpackCell = cell };
        db.InventoryItems.Add(entry);
        inventory.Add(entry);
        return true;
    }

    #endregion

    #region Equipping

    /// <summary>
    /// Equips one copy of a backpack entry, or the whole stack for arrows. Whatever is in the way goes back to the
    /// backpack.
    /// </summary>
    /// <param name="target">
    /// The slot it was dropped on, or null to let <see cref="EquipmentRules.ChooseSlot"/> pick.
    /// Only rings have a choice (any of the three ring slots).
    /// </param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> EquipAsync(int playerId, int inventoryItemId, EquipmentSlot? target = null)
    {
        var inventory = await GetAsync(playerId);

        var entry = inventory.FirstOrDefault(e => e.Id == inventoryItemId);
        if (entry is null)
        {
            return "You don't have that item.";
        }

        if (entry.Slot is not null)
        {
            // Dragging an item onto the slot it already sits in changes nothing.
            return entry.Slot == target ? null : "That is already equipped.";
        }

        if (entry.Item is not Equipment equipment)
        {
            return "That can't be equipped.";
        }

        var equipped = inventory.Where(e => e.Slot is not null).ToDictionary(e => e.Slot!.Value);

        if (target is null)
        {
            target = EquipmentRules.ChooseSlot(equipment, slot => equipped.GetValueOrDefault(slot)?.Item as Equipment);
            if (target is null)
            {
                return $"You already wear {Garment.MaxRingsEquipped} rings. Take one off first.";
            }
        }
        else if (!EquipmentRules.AllowedSlots(equipment).Contains(target.Value))
        {
            return $"The {entry.Item.Name} doesn't go there.";
        }

        // Arrows onto arrows: one stack in the off hand.
        if (equipped.GetValueOrDefault(target.Value) is { } same && same.ItemId == entry.ItemId && IsAmmunition(equipment))
        {
            same.Quantity += entry.Quantity;
            db.InventoryItems.Remove(entry);
            await db.SaveChangesAsync();
            return null;
        }

        var displaced = EquipmentRules
            .SlotsToFree(equipment, target.Value, slot => equipped.GetValueOrDefault(slot)?.Item as Equipment)
            .Select(slot => equipped[slot])
            .ToList();

        await using var transaction = await db.Database.BeginTransactionAsync();

        // 1. The item leaves its cell (when the whole stack goes), so a displaced item can take that cell.
        // Arrows always go as a whole stack: the archer shoots from it.
        var takesWholeStack = entry.Quantity == 1 || IsAmmunition(equipment);
        var freedCell = takesWholeStack ? entry.BackpackCell : null;
        if (takesWholeStack)
        {
            entry.BackpackCell = null;
            await db.SaveChangesAsync();
        }

        // 2. Whatever is in the way goes back to the backpack, the first one into the freed cell: a swap.
        foreach (var old in displaced)
        {
            if (!PutInBackpack(inventory, old, preferredCell: freedCell))
            {
                db.ChangeTracker.Clear();
                return BackpackFull;
            }
        }
        await db.SaveChangesAsync();

        // 3. The item takes the slot; the rest of a stack stays in the backpack.
        if (takesWholeStack)
        {
            entry.Slot = target;
        }
        else
        {
            entry.Quantity--;
            db.InventoryItems.Add(new InventoryItem
            {
                PlayerId = playerId, ItemId = entry.ItemId, Quantity = 1, Slot = target,
            });
        }
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
        return null;
    }

    /// <summary>Takes off whatever is in the slot and puts it in the backpack.</summary>
    /// <param name="cell">
    /// The backpack cell it was dropped on, or null for the first free one. If the player already has a stack
    /// of the item, it joins that stack instead. If the cell holds something that fits the slot, the two swap.
    /// </param>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> UnequipAsync(int playerId, EquipmentSlot slot, int? cell = null)
    {
        if (cell is < 0 or >= BackpackSize)
        {
            return "There is no such backpack cell.";
        }

        var inventory = await GetAsync(playerId);

        var entry = inventory.FirstOrDefault(e => e.Slot == slot);
        if (entry is null)
        {
            return "Nothing is equipped there.";
        }

        // Dropped onto something that can go into this slot: equipping that one swaps them,
        // and the old item lands in the cell it frees.
        var occupant = cell is null ? null : inventory.FirstOrDefault(e => e.BackpackCell == cell);
        if (occupant is { Item: Equipment fits } && EquipmentRules.AllowedSlots(fits).Contains(slot))
        {
            return await EquipAsync(playerId, occupant.Id, slot);
        }

        if (!PutInBackpack(inventory, entry, preferredCell: occupant is null ? cell : null))
        {
            return BackpackFull;
        }

        await db.SaveChangesAsync();
        return null;
    }

    #endregion

    #region Moving in the backpack

    /// <summary>Moves a backpack stack to another cell; if that cell is taken, the two swap.</summary>
    /// <returns>An error message for the player, or null on success.</returns>
    public async Task<string?> MoveAsync(int playerId, int inventoryItemId, int cell)
    {
        if (cell is < 0 or >= BackpackSize)
        {
            return "There is no such backpack cell.";
        }

        var inventory = await GetAsync(playerId);

        var entry = inventory.FirstOrDefault(e => e.Id == inventoryItemId);
        if (entry is null)
        {
            return "You don't have that item.";
        }

        if (entry.Slot is not null)
        {
            return await UnequipAsync(playerId, entry.Slot.Value, cell);
        }

        if (entry.BackpackCell == cell)
        {
            return null;
        }

        var occupant = inventory.FirstOrDefault(e => e.BackpackCell == cell);
        var from = entry.BackpackCell;

        await using var transaction = await db.Database.BeginTransactionAsync();

        entry.BackpackCell = null;
        await db.SaveChangesAsync();

        if (occupant is not null)
        {
            occupant.BackpackCell = from ?? FirstFreeCell(inventory);
            await db.SaveChangesAsync();
        }

        entry.BackpackCell = cell;
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
        return null;
    }

    #endregion

    #region Helpers

    private static bool IsAmmunition(Equipment equipment) => equipment is Weapon { Kind: WeaponKind.Ammunition };

    private static InventoryItem? BackpackStackOf(List<InventoryItem> inventory, int itemId) =>
        inventory.FirstOrDefault(e => e.Slot is null && e.BackpackCell is not null && e.ItemId == itemId);

    private static int? PreferredOrFirstFreeCell(List<InventoryItem> inventory, int? preferredCell) =>
        preferredCell is >= 0 and < BackpackSize && inventory.All(e => e.BackpackCell != preferredCell)
            ? preferredCell
            : FirstFreeCell(inventory);

    /// <summary>The lowest cell nobody uses, or null when the backpack is full.</summary>
    private static int? FirstFreeCell(List<InventoryItem> inventory)
    {
        var used = inventory.Where(e => e.BackpackCell is not null).Select(e => e.BackpackCell!.Value).ToHashSet();
        return Enumerable.Range(0, BackpackSize).Cast<int?>().FirstOrDefault(c => !used.Contains(c!.Value));
    }

    // Moves an equipped entry into the backpack: onto its item's stack, else into the preferred cell if
    // that is free, else into the first free cell. Changes are tracked, not saved. False if there is no room.
    private bool PutInBackpack(List<InventoryItem> inventory, InventoryItem equippedEntry, int? preferredCell)
    {
        if (BackpackStackOf(inventory, equippedEntry.ItemId) is { } stack)
        {
            stack.Quantity += equippedEntry.Quantity;
            db.InventoryItems.Remove(equippedEntry);
            inventory.Remove(equippedEntry);
            return true;
        }

        var cell = preferredCell is not null && inventory.All(e => e.BackpackCell != preferredCell)
            ? preferredCell
            : FirstFreeCell(inventory);
        if (cell is null)
        {
            return false;
        }

        equippedEntry.Slot = null;
        equippedEntry.BackpackCell = cell;
        return true;
    }

    #endregion
}

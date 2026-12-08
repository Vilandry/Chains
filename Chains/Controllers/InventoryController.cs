using Chains.Data;
using Chains.Data.Items;
using Chains.Game.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

#region Request and response models

/// <summary>Optional body of equip: the slot the item was dropped on. Without it the server picks.</summary>
public record EquipRequest(EquipmentSlot? Slot);

/// <summary>Takes off the item in <c>Slot</c>; <c>Cell</c> is the backpack cell it was dropped on, if any.</summary>
public record UnequipRequest(EquipmentSlot Slot, int? Cell = null);

/// <summary>Moves an item to a backpack cell, 0-63.</summary>
public record MoveItemRequest(int Cell);

/// <summary>
/// One item definition, flattened for the client. <see cref="ItemType"/> says which kind it is;
/// fields that don't apply to that kind are null (a loot item has no Damage). A ration's Nourishment and
/// Hydration values may be negative.
/// </summary>
public record ItemResponse(
    int Id, string Name, string ItemType, decimal Weight, int Value, Rarity Rarity, string ImageKey,
    ArmorClass? ArmorClass = null, ArmorSlot? ArmorSlot = null, GarmentSlot? GarmentSlot = null,
    WeaponKind? WeaponKind = null, Handedness? Handedness = null,
    int? Damage = null, DamageType? DamageType = null, int? Defense = null,
    int? NourishmentValue = null, int? HydrationValue = null);

/// <summary>
/// One inventory entry: <c>Id</c> is what equip and move use. Equipped entries have a <c>Slot</c>,
/// backpack entries a <c>BackpackCell</c> (0-63, left to right, then top to bottom).
/// </summary>
public record InventoryEntryResponse(int Id, EquipmentSlot? Slot, int? BackpackCell, int Quantity, ItemResponse Item);

public record InventoryResponse(
    IReadOnlyList<InventoryEntryResponse> Equipped,
    IReadOnlyList<InventoryEntryResponse> Backpack,
    decimal CarriedWeight,
    int CarryCapacity,
    bool Overencumbered,
    int BackpackSize);

#endregion

/// <summary>The signed-in character's inventory: what they carry, equipping, unequipping and discarding.</summary>
[ApiController]
[Route("api/inventory")]
[Authorize]
public class InventoryController(
    AppDbContext db, InventoryService inventory, TreasureService treasure, UserManager<AppUser> userManager)
    : BaseController(db, userManager)
{
    #region Endpoints

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var player = await FindPlayerAsync();
        return player is null ? NoCharacter() : Ok(await BuildResponseAsync(player));
    }

    /// <summary>
    /// Equips one copy of a backpack entry, into the slot in the body or the one it is made for.
    /// Anything in the way goes back to the backpack.
    /// </summary>
    /// <response code="400">
    /// Not in the inventory, already equipped, not equipment, the wrong slot, no free ring slot, or no room
    /// in the backpack for what comes off.
    /// </response>
    [HttpPost("{id:int}/equip")]
    public async Task<IActionResult> Equip(int id, EquipRequest? request)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await ResultAsync(player, await inventory.EquipAsync(player.Id, id, request?.Slot));
    }

    /// <summary>Moves whatever is in the slot back to the backpack.</summary>
    /// <response code="400">The slot is empty, no such cell, or the backpack is full.</response>
    [HttpPost("unequip")]
    public async Task<IActionResult> Unequip(UnequipRequest request)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await ResultAsync(player, await inventory.UnequipAsync(player.Id, request.Slot, request.Cell));
    }

    /// <summary>Moves an item to a backpack cell; whatever is there takes its old place.</summary>
    /// <response code="400">Not in the inventory, or no such cell.</response>
    [HttpPost("{id:int}/move")]
    public async Task<IActionResult> Move(int id, MoveItemRequest request)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await ResultAsync(player, await inventory.MoveAsync(player.Id, id, request.Cell));
    }

    /// <summary>
    /// Throws away a whole inventory entry, equipped or in the backpack. It is left on the tile as hidden treasure,
    /// or lost for good (see TreasureService).
    /// </summary>
    /// <response code="400">Not in the inventory.</response>
    [HttpPost("{id:int}/discard")]
    public async Task<IActionResult> Discard(int id)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await ResultAsync(player, await treasure.DiscardAsync(player, id));
    }

    #endregion

    #region Helpers

    // Every change answers with the whole new inventory, so the client never has to work out the result itself.
    private async Task<IActionResult> ResultAsync(Player player, string? error) =>
        error is null ? Ok(await BuildResponseAsync(player)) : BadRequest(new { message = error });

    private Task<InventoryResponse> BuildResponseAsync(Player player) => InventoryMapper.BuildAsync(inventory, player);

    #endregion
}

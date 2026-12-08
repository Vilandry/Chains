using Chains.Data;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

#region Request and response models

public record EnterBuildingRequest(int BuildingId);

/// <summary>Buys one of the vendor's wares; <c>Cell</c> is the backpack cell it was dropped on, if any.</summary>
public record BuyRequest(int ItemId, int? Cell = null);

/// <summary>Buys back one copy of something sold here; <c>TemporaryItemId</c> is the buy-back row's id.</summary>
public record BuyBackRequest(int TemporaryItemId, int? Cell = null);

/// <summary>Sells <c>Quantity</c> items (default one) from a backpack stack.</summary>
public record SellRequest(int InventoryItemId, int Quantity = 1);

/// <summary>A building on the current tile, or the one the player is in.</summary>
public record BuildingSummaryResponse(int Id, string Name, BuildingType Type, bool IsVendor);

/// <summary>One of the vendor's wares: never runs out. <c>Price</c> is what buying one costs.</summary>
public record WareResponse(ItemResponse Item, int Price, int Tier);

/// <summary>Something the player sold here: only they can buy it back, at <c>Price</c> each, until they leave.</summary>
public record BuyBackResponse(int Id, int Quantity, int Price, ItemResponse Item);

/// <summary>What the vendor pays for one item of a backpack entry. Entries the vendor won't buy are left out.</summary>
public record SellOfferResponse(int InventoryItemId, int Price);

/// <summary>A tavern's room for the night: its tier, what it costs and how much HP it heals (see TavernRules).</summary>
public record RoomResponse(int Tier, string Name, int Price, int Hp);

/// <summary>Which room to rent, by tier (one of the building's <c>rooms</c>); left out, the best.</summary>
public record RestRequest(int? Tier);

/// <summary>
/// The building the player is in. <see cref="Rooms"/> (the best first, at most 3) is set in taverns only. For a vendor, its wares, the player's buy-back items and what it pays for
/// each backpack entry; for other buildings those lists are empty and <c>Tier</c> is null.
/// </summary>
public record BuildingResponse(
    int Id, string Name, BuildingType Type, int? Tier, bool IsVendor, int Purse,
    IReadOnlyList<WareResponse> Wares,
    IReadOnlyList<BuyBackResponse> BuyBack,
    IReadOnlyList<SellOfferResponse> SellOffers,
    InventoryResponse Inventory,
    IReadOnlyList<RoomResponse>? Rooms = null);

#endregion

/// <summary>Going into buildings, and trading with vendors while inside.</summary>
/// <remarks>Every trade answers with the whole building, so the client never works out prices or stock itself.</remarks>
[ApiController]
[Route("api/building")]
[Authorize]
public class BuildingController(
    AppDbContext db, BuildingService buildings, VendorService vendors, InventoryService inventory,
    UserManager<AppUser> userManager)
    : BaseController(db, userManager)
{
    #region Endpoints

    /// <summary>The building the player is in.</summary>
    /// <response code="204">The player is outside.</response>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return player.BuildingId is null ? NoContent() : Ok(await BuildResponseAsync(player));
    }

    /// <summary>Goes in through the entrance of a building on the player's tile.</summary>
    /// <response code="400">Already inside, fighting, no such building here, or not its entrance.</response>
    [HttpPost("enter")]
    public Task<IActionResult> Enter(EnterBuildingRequest request) =>
        ActAsync(player => buildings.EnterAsync(player, request.BuildingId));

    /// <summary>Steps back outside. What the player sold here and didn't buy back is gone.</summary>
    /// <response code="204">Outside now; reload the game state.</response>
    /// <response code="400">Not inside a building.</response>
    [HttpPost("leave")]
    public async Task<IActionResult> Leave()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await buildings.LeaveAsync(player) is { } error ? BadRequest(new { message = error }) : NoContent();
    }

    /// <summary>Buys one of the vendor's wares.</summary>
    /// <response code="400">Not in a vendor, not sold here, not enough money, or the backpack is full.</response>
    [HttpPost("buy")]
    public Task<IActionResult> Buy(BuyRequest request) =>
        ActAsync(player => vendors.BuyAsync(player, request.ItemId, request.Cell));

    /// <summary>Buys back one copy of something the player sold here.</summary>
    /// <response code="400">Not in a vendor, no such buy-back item, not enough money, or the backpack is full.</response>
    [HttpPost("buy-back")]
    public Task<IActionResult> BuyBack(BuyBackRequest request) =>
        ActAsync(player => vendors.BuyBackAsync(player, request.TemporaryItemId, request.Cell));

    /// <summary>Sells items from a backpack stack.</summary>
    /// <response code="400">Not in a vendor, not in the backpack, or something this vendor doesn't buy.</response>
    [HttpPost("sell")]
    public Task<IActionResult> Sell(SellRequest request) =>
        ActAsync(player => vendors.SellAsync(player, request.InventoryItemId, request.Quantity));

    /// <summary>
    /// Rents a room in the tavern the player is in: a night's sleep with supper, for Tier × 10 coins. Energy,
    /// Nourishment and Hydration fill up and Tier × 15 HP comes back (see TavernRules). Reload the game state for
    /// the vitals.
    /// </summary>
    /// <response code="400">Not in a tavern, no such room, not enough money, or nothing to gain.</response>
    [HttpPost("rest")]
    public Task<IActionResult> Rest(
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] RestRequest? request) =>
        ActAsync(player => buildings.RestAsync(player, request?.Tier));

    #endregion

    #region Helpers

    private async Task<IActionResult> ActAsync(Func<Player, Task<string?>> action)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await action(player) is { } error)
        {
            return BadRequest(new { message = error });
        }

        return Ok(await BuildResponseAsync(player));
    }

    private async Task<BuildingResponse> BuildResponseAsync(Player player)
    {
        // Read afresh: a failed trade may have left the tracked player out of date.
        var fresh = await Db.Players.AsNoTracking().SingleAsync(p => p.Id == player.Id);
        var building = await buildings.CurrentAsync(fresh)
            ?? throw new InvalidOperationException("The player is not inside a building.");
        var inventoryResponse = await InventoryMapper.BuildAsync(inventory, fresh);

        if (building is not Vendor vendor)
        {
            return new BuildingResponse(
                building.Id, building.Name, building.Type, null, false, fresh.Purse, [], [], [], inventoryResponse);
        }

        var wares = (await vendors.GetVendorItemsAsync(vendor.Id))
            .Select(item => new WareResponse(InventoryMapper.ToResponse(item), VendorRules.SellPrice(item), VendorRules.TierOf(item)))
            .ToList();

        var buyBack = (await vendors.GetBuyBackAsync(fresh.Id, vendor.Id))
            .Select(t => new BuyBackResponse(t.Id, t.Quantity, t.UnitPrice, InventoryMapper.ToResponse(t.Item)))
            .ToList();

        var entries = await inventory.GetAsync(fresh.Id);
        var offers = entries
            .Where(e => e.Slot is null && VendorRules.Buys(vendor.Type, e.Item) && VendorRules.BuyPrice(e.Item) > 0)
            .Select(e => new SellOfferResponse(e.Id, VendorRules.BuyPrice(e.Item)))
            .ToList();

        IReadOnlyList<RoomResponse>? rooms = vendor.Type == BuildingType.Tavern
            ? [.. TavernRules.Rooms(vendor.Tier).Select(r => new RoomResponse(r.Tier, r.Name, r.Price, r.Hp))]
            : null;
        return new BuildingResponse(
            vendor.Id, vendor.Name, vendor.Type, vendor.Tier, true, fresh.Purse, wares, buyBack, offers, inventoryResponse, rooms);
    }

    #endregion
}

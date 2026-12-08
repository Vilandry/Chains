using Chains.Data;
using Chains.Game.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Chains.Controllers;

#region Request and response models

/// <summary>
/// A quest the player took: clear the dungeon <see cref="DungeonName"/>, home of <see cref="Theme"/> creatures, by
/// killing its boss. It opens from the tile (<see cref="X"/>, <see cref="Y"/>).
/// </summary>
public record QuestResponse(
    int Id, QuestStatus Status, string TavernName, int DungeonId, string DungeonName, CreatureType Theme,
    int BossChallengeRating, int X, int Y);

public record EnterDungeonRequest(int DungeonId);

#endregion

/// <summary>Quests, given in taverns (see <see cref="DungeonService"/>).</summary>
[ApiController]
[Route("api/quest")]
[Authorize]
public class QuestController(AppDbContext db, DungeonService dungeons, UserManager<AppUser> userManager)
    : BaseController(db, userManager)
{
    /// <summary>The player's active quest.</summary>
    /// <response code="204">No active quest.</response>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await dungeons.ActiveQuestAsync(player.Id) is { } quest ? Ok(ToResponse(quest)) : NoContent();
    }

    /// <summary>Takes a quest in the tavern the player is in. Makes its dungeon.</summary>
    /// <response code="400">Not in a tavern, or already on a quest.</response>
    [HttpPost("accept")]
    public async Task<IActionResult> Accept()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await dungeons.AcceptQuestAsync(player) is { } error)
        {
            return BadRequest(new { message = error });
        }

        return Ok(ToResponse((await dungeons.ActiveQuestAsync(player.Id))!));
    }

    /// <summary>TESTING ONLY: puts the player on the tile the quest's dungeon opens from. Reload the game state.</summary>
    /// <response code="400">No active quest, or in a fight.</response>
    [HttpPost("teleport")]
    public Task<IActionResult> Teleport() => ActAsync(dungeons.TeleportToDungeonAsync);

    /// <summary>
    /// TESTING ONLY: after killing the boss, takes the player from the dungeon into the tavern that gave the quest.
    /// Reload the game state.
    /// </summary>
    /// <response code="400">Not in a dungeon whose boss the player killed.</response>
    [HttpPost("return-to-tavern")]
    public Task<IActionResult> ReturnToTavern() => ActAsync(dungeons.ReturnToTavernAsync);

    private async Task<IActionResult> ActAsync(Func<Player, Task<string?>> action)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await action(player) is { } error ? BadRequest(new { message = error }) : NoContent();
    }

    private static QuestResponse ToResponse(Quest quest) => new(
        quest.Id, quest.Status, quest.Tavern.Name, quest.DungeonId, quest.Dungeon.Name, quest.Dungeon.Theme,
        quest.Dungeon.BossChallengeRating, quest.Dungeon.X, quest.Dungeon.Y);
}

/// <summary>Going down into a dungeon and climbing back out. Walking inside is api/game/move.</summary>
[ApiController]
[Route("api/dungeon")]
[Authorize]
public class DungeonController(AppDbContext db, DungeonService dungeons, UserManager<AppUser> userManager)
    : BaseController(db, userManager)
{
    /// <summary>Enters a dungeon opening from the player's tile, into its entry room. Reload the game state.</summary>
    /// <response code="400">No such dungeon here (or not one the player can see), in a building, a dungeon or a fight.</response>
    [HttpPost("enter")]
    public async Task<IActionResult> Enter(EnterDungeonRequest request)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await dungeons.EnterAsync(player, request.DungeonId) is { } error ? BadRequest(new { message = error }) : NoContent();
    }

    /// <summary>Climbs out of the dungeon onto the map, from its entry room. Reload the game state.</summary>
    /// <response code="400">Not in a dungeon, not at its entry, or in a fight.</response>
    [HttpPost("leave")]
    public async Task<IActionResult> Leave()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await dungeons.LeaveAsync(player) is { } error ? BadRequest(new { message = error }) : NoContent();
    }
}

using System.ComponentModel.DataAnnotations;
using Chains.Data;
using Chains.Game;
using Chains.Game.Rules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

#region Request and response models

public record CreatePlayerRequest(
    // Only caps the payload size here; the real name rules are in CharacterRules.ValidateName.
    [Required, MaxLength(64)] string Name,
    int PortraitIndex,
    int Strength,
    int Agility,
    int Constitution,
    int Charisma,
    int Intelligence);

public record PlayerResponse(
    string Name, int PortraitIndex, int Level, int Hp, int MaxHp,
    int Strength, int Agility, int Constitution, int Charisma, int Intelligence, int X, int Y);

#endregion

/// <summary>
/// The signed-in user's character. Creating it is step 2 of registration; each account has exactly one.
/// </summary>
[ApiController]
[Route("api/player")]
[Authorize]
public class PlayerController(AppDbContext db, UserManager<AppUser> userManager) : BaseController(db, userManager)
{
    #region Endpoints

    /// <summary>Creates the character and places it on the map's start tile.</summary>
    /// <response code="200">The new character.</response>
    /// <response code="400">The name, portrait or stats break a rule; errors are keyed by field.</response>
    /// <response code="409">This account already has a character.</response>
    [HttpPost]
    public async Task<IActionResult> Create(CreatePlayerRequest request)
    {
        var userId = UserManager.GetUserId(User)!;

        if (await Db.Players.AnyAsync(p => p.UserId == userId))
        {
            return Conflict(new { message = "You already have a character." });
        }

        // Collect every problem before answering, so the form can show them all at once.
        ValidatePortrait(request.PortraitIndex);
        ValidateStats(request);

        var name = request.Name.Trim();
        var normalizedName = CharacterRules.NormalizeName(name);
        await ValidateNameAsync(name, normalizedName);

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var player = new Player
        {
            UserId = userId,
            Name = name,
            NormalizedName = normalizedName,
            PortraitIndex = request.PortraitIndex,
            Strength = request.Strength,
            Agility = request.Agility,
            Constitution = request.Constitution,
            Charisma = request.Charisma,
            Intelligence = request.Intelligence,
            X = WorldMap.StartX,
            Y = WorldMap.StartY,
        };
        var kit = StarterKits.For(player);
        player.Inventory = StarterKits.InventoryOf(kit).ToList();
        player.Purse = kit.Purse;
        Db.Players.Add(player);

        try
        {
            await Db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // The checks above passed, but a parallel request got there first: it took the name,
            // or created this account's character. The unique indexes turned that into this exception.
            return Conflict(new { message = "That name was just taken, or you already have a character." });
        }

        return Ok(ToResponse(player));
    }

    /// <summary>Returns the signed-in user's character, or 404 if they haven't created one.</summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = UserManager.GetUserId(User)!;
        var player = await Db.Players.AsNoTracking().FirstOrDefaultAsync(p => p.UserId == userId);
        return player is null ? NotFound() : Ok(ToResponse(player));
    }

    #endregion

    #region Validation

    private void ValidatePortrait(int portraitIndex)
    {
        if (portraitIndex < 0 || portraitIndex >= CharacterRules.PortraitCount)
        {
            ModelState.AddModelError(nameof(CreatePlayerRequest.PortraitIndex), "Choose a valid portrait.");
        }
    }

    private void ValidateStats(CreatePlayerRequest request)
    {
        var stats = new Dictionary<string, int>
        {
            [nameof(request.Strength)] = request.Strength,
            [nameof(request.Agility)] = request.Agility,
            [nameof(request.Constitution)] = request.Constitution,
            [nameof(request.Charisma)] = request.Charisma,
            [nameof(request.Intelligence)] = request.Intelligence,
        };

        foreach (var (field, message) in CharacterRules.ValidateStats(stats))
        {
            ModelState.AddModelError(field, message);
        }
    }

    private async Task ValidateNameAsync(string name, string normalizedName)
    {
        if (CharacterRules.ValidateName(name) is { } nameError)
        {
            ModelState.AddModelError(nameof(CreatePlayerRequest.Name), nameError);
        }
        else if (await Db.Players.AnyAsync(p => p.NormalizedName == normalizedName))
        {
            ModelState.AddModelError(nameof(CreatePlayerRequest.Name), "This name is already taken.");
        }
    }

    #endregion

    private static PlayerResponse ToResponse(Player p) => new(
        p.Name, p.PortraitIndex, p.Level, p.Hp, p.MaxHp,
        p.Strength, p.Agility, p.Constitution, p.Charisma, p.Intelligence, p.X, p.Y);
}

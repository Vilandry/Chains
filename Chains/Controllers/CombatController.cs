using Chains.Data;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

#region Request and response models

public record StartCombatRequest(int CreatureId);

/// <summary>
/// The player's side of the fight. <c>Arrows</c> is how many are left in the off hand while a bow or crossbow is
/// held, else null. <c>AttackModifier</c> is what the stats add to hitting and damage with the main hand; the off hand
/// weapon (a dirk), if any, strikes after it without one.
/// </summary>
public record CombatantHeroResponse(
    string Name, int PortraitIndex, int Level, int Hp, int MaxHp, int Energy, int Nourishment, int Hydration, int MaxVital,
    int Defense, int WeaponDamage, string? WeaponName, int? Arrows,
    int AttackModifier, string? OffHandName, int? OffHandDamage, IReadOnlyList<EffectResponse> Effects);

/// <summary>The creature's side of the fight. Morale runs from 0 to <c>FullMorale</c>; at 0 it dies.</summary>
public record CombatantFoeResponse(
    int Id, string Name, CreatureType Type, Hostility Hostility, int ChallengeRating,
    int Hp, int MaxHp, int Morale, int FullMorale, string ImageKey, IReadOnlyList<EffectResponse> Effects);

/// <summary>What a won fight gave. <c>Loot</c> is what the creature left, to pick up through api/loot.</summary>
public record CombatRewardsResponse(int Experience, int Gold, int Healed, IReadOnlyList<LootItemResponse> Loot);

/// <summary>
/// A fight after an action. <c>Status</c> is Active while it goes on (it is always the player's turn then);
/// Won, Lost or Fled in the answer that ends it, which is the last time the fight can be seen.
/// <c>Rewards</c> is only set for Won.
/// </summary>
public record CombatResponse(
    CombatStatus Status, CombatantHeroResponse Hero, CombatantFoeResponse Foe, IReadOnlyList<string> Log,
    CombatRewardsResponse? Rewards);

#endregion

/// <summary>Fighting a creature: starting, attacking and fleeing. The rules are in Game/Services/CombatService.</summary>
[ApiController]
[Route("api/combat")]
[Authorize]
public class CombatController(AppDbContext db, CombatService combat, UserManager<AppUser> userManager) : BaseController(db, userManager)
{
    #region Endpoints

    /// <summary>The fight the character is in.</summary>
    /// <response code="204">Not fighting.</response>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        return await combat.GetAsync(player) is { } view ? Ok(ToResponse(view)) : NoContent();
    }

    /// <summary>Attacks a creature on the character's tile. The character acts first.</summary>
    /// <response code="400">Already fighting, no such creature here, or someone else is fighting it.</response>
    [HttpPost("start")]
    public async Task<IActionResult> Start(StartCombatRequest request) =>
        await ActAsync(player => combat.StartAsync(player, request.CreatureId));

    /// <summary>Attacks with the main hand weapon; the creature answers when its turn comes.</summary>
    [HttpPost("attack")]
    public async Task<IActionResult> Attack() => await ActAsync(combat.AttackAsync);

    /// <summary>Runs away: the creature attacks one last time, then the fight is over.</summary>
    [HttpPost("flee")]
    public async Task<IActionResult> Flee() => await ActAsync(combat.FleeAsync);

    #endregion

    #region Helpers

    private async Task<IActionResult> ActAsync(Func<Player, Task<CombatResult>> action)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        var result = await action(player);
        return result.View is { } view ? Ok(ToResponse(view)) : BadRequest(new { message = result.Error });
    }

    /// <summary>The fight as the client sees it. Also sent when a creature ambushes the player (BaseController).</summary>
    internal static CombatResponse ToResponse(CombatView view)
    {
        var (p, c, gear) = (view.Player, view.Creature, view.Gear);
        return new CombatResponse(
            view.Status,
            new CombatantHeroResponse(
                p.Name, p.PortraitIndex, p.Level, p.Hp, p.MaxHp, p.Energy, p.Nourishment, p.Hydration,
                GameController.MaxVital, gear.Defense, gear.WeaponDamage, gear.WeaponName, gear.Arrows,
                gear.Modifier, gear.OffHandName, gear.OffHandDamage, GameController.ToResponses(view.PlayerEffects)),
            new CombatantFoeResponse(
                c.Id, c.Name, c.Type, c.Hostility, c.ChallengeRating, c.Hp, c.MaxHp, c.Morale, CombatRules.FullMorale, c.ImageKey,
                GameController.ToResponses(view.CreatureEffects)),
            view.Log,
            view.Rewards is { } r
                ? new CombatRewardsResponse(r.Experience, r.Gold, r.Healed, [.. r.Loot.Select(LootController.ToResponse)])
                : null);
    }

    #endregion
}

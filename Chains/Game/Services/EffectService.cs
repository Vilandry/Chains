using Chains.Data;
using Chains.Data.Effects;
using Chains.Data.Items;
using Chains.Game.Effects;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>The effects on a player right now, and what they add up to.</summary>
public record PlayerEffectState(IReadOnlyList<ActiveEffectView> Active, Modifiers Modifiers);

/// <summary>
/// Effects on players and creatures, with the database: loading them, steps, and items giving them. The rules
/// themselves are in <see cref="EffectRules"/>, what each effect does in <see cref="EffectCatalog"/>.
/// </summary>
/// <remarks>
/// A player's step (<see cref="StepAsync"/>) is a move, a gathering, a rest or a night in a tavern; the caller saves.
/// In a fight (<see cref="CombatService"/>) each of the player's actions (a hit or fleeing) is a step, and each of the
/// creature's turns is its step. Creatures shake off every effect when a fight starts.
/// </remarks>
public class EffectService(AppDbContext db, Random random)
{
    /// <summary>The player's effects, stored and conditions, and their modifiers.</summary>
    public async Task<PlayerEffectState> ForPlayerAsync(Player player)
    {
        await LoadAsync(player);
        var situation = await SituationAsync(player);
        var active = EffectRules.Active(player.Effects, situation);
        return new PlayerEffectState(active, EffectRules.ModifiersFor(active, situation));
    }

    /// <summary>One step for the player: effects do their harm (never below 1 HP) and count down. The caller saves.</summary>
    public async Task<IReadOnlyList<EffectStep>> StepAsync(Player player)
    {
        await LoadAsync(player);
        return EffectRules.Step(player, player.Effects, minHp: 1);
    }

    /// <summary>One step for a creature: its turn in a fight. It may die of it. Needs its effects loaded.</summary>
    public static IReadOnlyList<EffectStep> Step(Creature creature) => EffectRules.Step(creature, creature.Effects, minHp: 0);

    /// <summary>The modifiers of a creature's effects. Needs its effects loaded.</summary>
    public static Modifiers ModifiersFor(Creature creature) =>
        EffectRules.ModifiersFor(EffectRules.Active(creature.Effects, EffectSituation.None), EffectSituation.None);

    /// <summary>Applies an effect to a player or a creature (their effects loaded). See <see cref="EffectRules.Apply"/>.</summary>
    public static void Apply(IEffectBearer bearer, EffectKind kind, int level, int? steps)
    {
        switch (bearer)
        {
            case Player player:
                EffectRules.Apply(player.Effects, kind, level, steps, () => new PlayerEffect { PlayerId = player.Id });
                break;
            case Creature creature:
                EffectRules.Apply(creature.Effects, kind, level, steps, () => new CreatureEffect { CreatureId = creature.Id });
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(bearer), bearer.GetType().Name, "Can't bear effects.");
        }
    }

    /// <summary>
    /// The item's effects for this trigger, each rolled against its chance and given to whom it is for: the item's
    /// holder (<see cref="EffectTarget.Self"/>) or the one they fight (<see cref="EffectTarget.Opponent"/>, skipped
    /// when there is none). Needs the item's Effects and the bearers' effects loaded.
    /// </summary>
    /// <returns>The effects that took hold, and on whom.</returns>
    public IReadOnlyList<(ItemEffect Effect, IEffectBearer Bearer)> GiveFromItem(
        Item item, EffectTrigger trigger, IEffectBearer holder, IEffectBearer? opponent)
    {
        var given = new List<(ItemEffect, IEffectBearer)>();
        foreach (var effect in item.Effects.Where(e => e.Trigger == trigger))
        {
            var bearer = effect.Target == EffectTarget.Self ? holder : opponent;
            if (bearer is null || random.Next(0, 100) >= effect.ChancePercent)
            {
                continue;
            }

            Apply(bearer, effect.Kind, effect.Level, effect.Steps);
            given.Add((effect, bearer));
        }
        return given;
    }

    /// <summary>Loads the player's stored effects, unless they already are.</summary>
    public async Task LoadAsync(Player player)
    {
        var effects = db.Entry(player).Collection(p => p.Effects);
        if (!effects.IsLoaded)
        {
            await effects.LoadAsync();
        }
    }

    /// <summary>Loads the creature's effects, unless they already are.</summary>
    public async Task LoadAsync(Creature creature)
    {
        var effects = db.Entry(creature).Collection(c => c.Effects);
        if (!effects.IsLoaded)
        {
            await effects.LoadAsync();
        }
    }

    private async Task<EffectSituation> SituationAsync(Player player)
    {
        var carried = await db.InventoryItems
            .Include(e => e.Item)
            .Where(e => e.PlayerId == player.Id)
            .ToListAsync();
        return new EffectSituation(
            [.. carried.Where(e => e.Slot != null).Select(e => e.Item)],
            InventoryService.CarriedWeight(carried),
            player.CarryCapacity);
    }
}

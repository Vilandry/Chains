using Chains.Data;
using Chains.Data.Effects;
using Chains.Game.Effects;

namespace Chains.Game.Rules;

/// <summary>An effect in force right now: a stored one, or a condition (which has no steps and can't be cleansed).</summary>
public record ActiveEffectView(EffectKind Kind, int Level, int? StepsLeft, bool IsCondition)
{
    public EffectDefinition Definition => EffectCatalog.Get(Kind);
}

/// <summary>What one step of an effect did: the HP it took, and whether it has run out.</summary>
public record EffectStep(EffectKind Kind, int Level, int Damage, bool Ended);

/// <summary>
/// How effects come and go, for players and creatures alike. Pure: works on the bearer's list of effects, which EF
/// saves (a removed effect is deleted). What each effect does is in <see cref="EffectCatalog"/>.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>An effect lasts a number of steps, or (null) until cleansed. Conditions hold while their condition does.</item>
/// <item>Applying a kind already there keeps the higher level and starts the duration over from the new one: a
/// Poisoned II about to run out, hit by a Poisoned I for 5 steps, stays Poisoned II for 5 steps.</item>
/// <item>Cleansing removes stored effects, all of them or only buffs or only debuffs.</item>
/// </list>
/// </remarks>
public static class EffectRules
{
    /// <summary>Applies an effect (see the remarks for re-applying). Cleansing effects cleanse first.</summary>
    /// <param name="create">Makes the row for a new effect (a <see cref="PlayerEffect"/> or <see cref="CreatureEffect"/>).</param>
    /// <returns>The effect as it stands now.</returns>
    public static T Apply<T>(List<T> effects, EffectKind kind, int level, int? steps, Func<T> create) where T : ActiveEffect
    {
        var definition = EffectCatalog.Get(kind);
        if (definition.IsCondition)
        {
            throw new ArgumentException($"{kind} is a condition: it comes and goes by itself.", nameof(kind));
        }
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        if (steps is < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(steps), steps, "An effect lasts at least one step.");
        }

        if (definition.CleansesOnApply is { } polarity)
        {
            effects.RemoveAll(e => e.Kind != kind && EffectCatalog.Get(e.Kind).Polarity == polarity);
        }

        var effect = effects.FirstOrDefault(e => e.Kind == kind);
        if (effect is null)
        {
            effect = create();
            effect.Kind = kind;
            effects.Add(effect);
        }

        effect.Level = Math.Max(effect.Level, level);
        effect.StepsLeft = steps;
        return effect;
    }

    /// <summary>Removes the stored effects of this polarity (null: every one).</summary>
    /// <returns>How many were removed.</returns>
    public static int Cleanse<T>(List<T> effects, EffectPolarity? polarity = null) where T : ActiveEffect =>
        effects.RemoveAll(e => polarity is null || EffectCatalog.Get(e.Kind).Polarity == polarity);

    /// <summary>
    /// One step for the bearer: each effect does its harm, then counts down; those that run out are removed.
    /// HP never goes below <paramref name="minHp"/> (1 for players outside fights: effects don't kill them there; 0 in a
    /// fight).
    /// </summary>
    public static IReadOnlyList<EffectStep> Step<T>(IEffectBearer bearer, List<T> effects, int minHp) where T : ActiveEffect
    {
        var steps = new List<EffectStep>();
        foreach (var effect in effects.ToList())
        {
            var damage = Math.Min(EffectCatalog.Get(effect.Kind).StepDamage(effect.Level), Math.Max(0, bearer.Hp - minHp));
            bearer.Hp -= damage;

            var ended = effect.StepsLeft is 1;
            if (ended)
            {
                effects.Remove(effect);
            }
            else if (effect.StepsLeft is { } left)
            {
                effect.StepsLeft = left - 1;
            }
            steps.Add(new EffectStep(effect.Kind, effect.Level, damage, ended));
        }
        return steps;
    }

    /// <summary>Everything in force: the stored effects, then the conditions that hold in this situation.</summary>
    public static IReadOnlyList<ActiveEffectView> Active(IEnumerable<ActiveEffect> stored, EffectSituation situation) =>
    [
        .. stored.Select(e => new ActiveEffectView(e.Kind, e.Level, e.StepsLeft, false)),
        .. EffectCatalog.All
            .Where(d => d.IsCondition)
            .Select(d => (d.Kind, Level: d.ConditionLevel(situation)))
            .Where(c => c.Level > 0)
            .Select(c => new ActiveEffectView(c.Kind, c.Level, null, true)),
    ];

    /// <summary>What the effects in force add up to.</summary>
    public static Modifiers ModifiersFor(IEnumerable<ActiveEffectView> active, EffectSituation situation) =>
        active.Aggregate(Modifiers.None, (modifiers, e) => e.Definition.Modify(modifiers, e.Level, situation));
}

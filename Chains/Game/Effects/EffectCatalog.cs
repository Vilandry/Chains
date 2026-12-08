using Chains.Data;
using Chains.Data.Effects;
using Chains.Data.Items;

namespace Chains.Game.Effects;

/// <summary>
/// Everything effects may change about the numbers of the game. Each active effect gets the modifiers so far and
/// returns them changed (<see cref="EffectDefinition.Modify"/>); the rules then read the total. A new kind of change
/// is a new property here, applied in one place.
/// </summary>
/// <param name="EnergyCostPercent">Energy a move costs, in % of the tile's roughness (rounded up).</param>
/// <param name="Defense">Added to defense in a fight: the player's armour, or taken off a player's hits on a creature.</param>
/// <param name="Damage">Added to the damage of each hit that lands (never below 1).</param>
/// <param name="AttackModifier">Added to the stats' attack modifier (hitting and damage) of a player's main hand.</param>
public record Modifiers(int EnergyCostPercent = 100, int Defense = 0, int Damage = 0, int AttackModifier = 0)
{
    public static Modifiers None { get; } = new();

    /// <summary>What a move over ground of this roughness costs in Energy.</summary>
    public int EnergyCost(int roughness) => (roughness * EnergyCostPercent + 99) / 100;
}

/// <summary>
/// What effects may look at besides their level: what the bearer wears and carries. Empty for creatures.
/// </summary>
public record EffectSituation(IReadOnlyList<Item> Equipped, decimal CarriedWeight, int CarryCapacity)
{
    public static EffectSituation None { get; } = new([], 0, int.MaxValue);
}

/// <summary>
/// What one kind of effect is and does. Override only the hooks it needs:
/// <list type="bullet">
/// <item><see cref="Modify"/>: passive, changes numbers (energy cost, defense, damage) while it lasts;</item>
/// <item><see cref="StepDamage"/>: active, hurts its bearer every step;</item>
/// <item><see cref="CleansesOnApply"/>: washes away other effects when it is applied;</item>
/// <item><see cref="ConditionLevel"/>: a condition, worked out from the situation instead of being applied.</item>
/// </list>
/// </summary>
public abstract class EffectDefinition
{
    public abstract EffectKind Kind { get; }

    /// <summary>The name without its level, e.g. "Poisoned".</summary>
    public abstract string Name { get; }

    public abstract EffectPolarity Polarity { get; }

    /// <summary>What it does at this level, for the player to read.</summary>
    public abstract string Describe(int level);

    /// <summary>
    /// A condition is never applied or stored: it holds exactly while <see cref="ConditionLevel"/> is above 0, and
    /// can't be cleansed.
    /// </summary>
    public virtual bool IsCondition => false;

    /// <summary>For a condition: its level in this situation, 0 when it doesn't hold.</summary>
    public virtual int ConditionLevel(EffectSituation situation) => 0;

    public virtual Modifiers Modify(Modifiers modifiers, int level, EffectSituation situation) => modifiers;

    /// <summary>HP lost every step (a player's action, or a creature's turn in a fight).</summary>
    public virtual int StepDamage(int level) => 0;

    /// <summary>When applied, removes every other effect of this polarity (null: cleanses nothing).</summary>
    public virtual EffectPolarity? CleansesOnApply => null;
}

/// <summary>Every effect's definition, by kind. The numbers are tunable here.</summary>
public static class EffectCatalog
{
    /// <summary>Energy a move costs while overencumbered, in % of the usual.</summary>
    public static int OverencumberedEnergyCostPercent { get; set; } = 200;

    /// <summary>HP a step of poison takes per level.</summary>
    public static int PoisonDamagePerLevel { get; set; } = 2;

    /// <summary>Defense Fortified gives per level.</summary>
    public static int FortifiedDefensePerLevel { get; set; } = 2;

    private static readonly Dictionary<EffectKind, EffectDefinition> Definitions = new EffectDefinition[]
    {
        new Overencumbered(),
        new Poisoned(),
        new Fortified(),
        new Purified(),
    }.ToDictionary(d => d.Kind);

    public static EffectDefinition Get(EffectKind kind) => Definitions[kind];

    public static IEnumerable<EffectDefinition> All => Definitions.Values;

    /// <summary>"Poisoned II"; level 1 is just "Poisoned".</summary>
    public static string NameAt(EffectKind kind, int level) =>
        level <= 1 ? Get(kind).Name : $"{Get(kind).Name} {Roman(level)}";

    private static string Roman(int n)
    {
        (int Value, string Numeral)[] numerals = [(10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")];
        var result = "";
        foreach (var (value, numeral) in numerals)
        {
            while (n >= value)
            {
                result += numeral;
                n -= value;
            }
        }
        return result;
    }

    private sealed class Overencumbered : EffectDefinition
    {
        public override EffectKind Kind => EffectKind.Overencumbered;
        public override string Name => "Overencumbered";
        public override EffectPolarity Polarity => EffectPolarity.Debuff;
        public override bool IsCondition => true;

        public override string Describe(int level) =>
            $"You carry more than you can bear: moving costs {OverencumberedEnergyCostPercent}% of the usual Energy.";

        public override int ConditionLevel(EffectSituation situation) =>
            situation.CarriedWeight > situation.CarryCapacity ? 1 : 0;

        public override Modifiers Modify(Modifiers modifiers, int level, EffectSituation situation) =>
            modifiers with { EnergyCostPercent = modifiers.EnergyCostPercent * OverencumberedEnergyCostPercent / 100 };
    }

    private sealed class Poisoned : EffectDefinition
    {
        public override EffectKind Kind => EffectKind.Poisoned;
        public override string Name => "Poisoned";
        public override EffectPolarity Polarity => EffectPolarity.Debuff;
        public override string Describe(int level) => $"Loses {StepDamage(level)} HP every step.";
        public override int StepDamage(int level) => level * PoisonDamagePerLevel;
    }

    private sealed class Fortified : EffectDefinition
    {
        public override EffectKind Kind => EffectKind.Fortified;
        public override string Name => "Fortified";
        public override EffectPolarity Polarity => EffectPolarity.Buff;
        public override string Describe(int level) => $"+{level * FortifiedDefensePerLevel} defense.";

        public override Modifiers Modify(Modifiers modifiers, int level, EffectSituation situation) =>
            modifiers with { Defense = modifiers.Defense + level * FortifiedDefensePerLevel };
    }

    private sealed class Purified : EffectDefinition
    {
        public override EffectKind Kind => EffectKind.Purified;
        public override string Name => "Purified";
        public override EffectPolarity Polarity => EffectPolarity.Buff;
        public override string Describe(int level) => "Every ailment was washed away.";
        public override EffectPolarity? CleansesOnApply => EffectPolarity.Debuff;
    }
}

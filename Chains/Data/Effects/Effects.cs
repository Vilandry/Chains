namespace Chains.Data.Effects;

// Stored as text in the database (see AppDbContext), so values can be reordered or added freely.

/// <summary>
/// Every kind of effect. What each one does is in Game/Effects/EffectCatalog.cs; the database only stores which kind,
/// its level and how many steps are left.
/// </summary>
public enum EffectKind
{
    /// <summary>Carrying more than <see cref="Player.CarryCapacity"/>. A condition: never stored.</summary>
    Overencumbered,

    /// <summary>Loses HP every step.</summary>
    Poisoned,

    /// <summary>Extra defense.</summary>
    Fortified,

    /// <summary>Applying it washes away every debuff.</summary>
    Purified,
}

/// <summary>Whether an effect helps or hurts. Some cleansing only removes one of the two.</summary>
public enum EffectPolarity
{
    Buff,
    Debuff,
}

/// <summary>
/// An effect someone is under right now: which kind, how strong (level 1 is "I", 2 is "II"...) and for how many more
/// steps. Players and creatures each have their own table (<see cref="PlayerEffect"/>, <see cref="CreatureEffect"/>).
/// </summary>
/// <remarks>
/// One row per kind per bearer (a unique index). Applying the same kind again keeps the higher level and starts the
/// duration over, from the new one (see Game/Rules/EffectRules.Apply).
/// </remarks>
public abstract class ActiveEffect
{
    public int Id { get; set; }

    public EffectKind Kind { get; set; }

    /// <summary>1 and up: Poisoned I, Poisoned II...</summary>
    public int Level { get; set; } = 1;

    /// <summary>
    /// How many more steps it lasts; null lasts until cleansed. A player's step is a move, a gathering, a rest, a
    /// night in a tavern, or an action in a fight (a hit or fleeing); a creature's step is its turn in a fight.
    /// </summary>
    public int? StepsLeft { get; set; }
}

/// <summary>An effect on a player. Stays across logins and fights.</summary>
public class PlayerEffect : ActiveEffect
{
    public int PlayerId { get; set; }
}

/// <summary>An effect on a creature. Creatures shake off every effect when a fight starts.</summary>
public class CreatureEffect : ActiveEffect
{
    public int CreatureId { get; set; }
}

/// <summary>When an item gives its effect.</summary>
public enum EffectTrigger
{
    /// <summary>When a hit with it (or, for arrows, shot with it) does damage in a fight.</summary>
    OnHit,

    /// <summary>When the player uses it (clicks it). Prepared: nothing calls it yet.</summary>
    OnUse,
}

/// <summary>Who gets an item's effect.</summary>
public enum EffectTarget
{
    /// <summary>Whoever holds or uses the item.</summary>
    Self,

    /// <summary>The one being fought.</summary>
    Opponent,
}

/// <summary>
/// An item giving an effect: a poisoned dagger poisons what it hits (OnHit, Opponent), a potion fortifies its drinker
/// (OnUse, Self). Part of the item's catalog entry, shared by every copy, seeded with the items.
/// </summary>
public class ItemEffect
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    public EffectTrigger Trigger { get; set; }

    public EffectTarget Target { get; set; }

    public EffectKind Kind { get; set; }

    public int Level { get; set; } = 1;

    /// <summary>How many steps the effect lasts; null until cleansed.</summary>
    public int? Steps { get; set; }

    /// <summary>Chance (in %) that it takes hold each time it triggers.</summary>
    public int ChancePercent { get; set; } = 100;
}

/// <summary>Something that can be under effects: its HP is what damaging effects take.</summary>
public interface IEffectBearer
{
    int Hp { get; set; }
    int MaxHp { get; }
}

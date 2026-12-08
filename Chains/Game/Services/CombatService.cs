using Chains.Data;
using Chains.Data.Effects;
using Chains.Game.Effects;
using Chains.Data.Items;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>How a fight stands after an action.</summary>
public enum CombatStatus
{
    /// <summary>Still going; it is the player's turn.</summary>
    Active,

    /// <summary>The creature died (HP or morale at 0).</summary>
    Won,

    /// <summary>The player's HP reached 0.</summary>
    Lost,

    /// <summary>The player ran away.</summary>
    Fled,
}

/// <summary>What a won fight gave the player. <c>Loot</c> is what the creature left, still to be picked up (LootService).</summary>
public record CombatRewards(int Experience, int Gold, int Healed, IReadOnlyList<LootItem> Loot);

/// <summary>What the player has equipped, as far as combat cares.</summary>
/// <param name="WeaponDamage">For a bow or crossbow with arrows, its damage plus the arrow's.</param>
/// <param name="Shoots">A bow in the main hand and arrows in the off hand: first strike, one arrow a shot.</param>
/// <param name="Arrows">How many arrows are in the off hand while a bow is held, else null.</param>
/// <param name="Modifier">What the player's stats add to hitting and damage with the main hand
/// (<see cref="CombatRules.AttackModifier"/>).</param>
/// <param name="Casts">A scepter in the main hand: first strike like a bow, magic damage, no arrows.</param>
/// <param name="OffHandDamage">Damage of an off-hand weapon (a dirk), which strikes after the main hand; else null.</param>
/// <param name="Effects">What the player's effects add (already in <c>Defense</c> and <c>Modifier</c>; their
/// <c>Damage</c> is added to each hit that lands).</param>
/// <param name="Conditions">The conditions the player is under (Overencumbered...), as worked out for this gear.</param>
public record CombatGear(
    int Defense, int WeaponDamage, string? WeaponName, bool Shoots, int? Arrows,
    int Modifier = 0, int? OffHandDamage = null, string? OffHandName = null, bool Casts = false, Modifiers? Effects = null,
    IReadOnlyList<ActiveEffectView>? Conditions = null)
{
    /// <summary>What the player's effects add; never null.</summary>
    public Modifiers EffectModifiers => Effects ?? Modifiers.None;

    /// <summary>Whether the main hand strikes from afar, and so gets the first strike.</summary>
    public bool StrikesFromAfar => Shoots || Casts;
}

/// <summary>
/// A fight as it stands after a call, for the controller to send. Ended fights are already deleted.
/// <c>PlayerEffects</c> and <c>CreatureEffects</c> are what each side is under.
/// </summary>
public record CombatView(
    CombatStatus Status, Player Player, Creature Creature, CombatGear Gear, IReadOnlyList<string> Log, CombatRewards? Rewards,
    IReadOnlyList<ActiveEffectView> PlayerEffects, IReadOnlyList<ActiveEffectView> CreatureEffects);

/// <summary>The result of a combat call: an error message for the player, or the fight.</summary>
public record CombatResult(string? Error, CombatView? View)
{
    public static CombatResult Fail(string error) => new(error, null);
    public static CombatResult Ok(CombatView view) => new(null, view);
}

/// <summary>
/// Runs fights between a player and a creature, turn by turn. The numbers are in <see cref="CombatRules"/>.
/// </summary>
/// <remarks>
/// <para>
/// A player starts a fight by attacking (<see cref="StartAsync"/>); a hostile creature by ambushing a player who tries
/// to move, rest, gather or camp (<see cref="AmbushAsync"/>, see <see cref="AmbushRules"/>). The one who starts acts
/// first. A player with a bow and arrows, or with a scepter, gets <see cref="CombatRules.RangedFirstStrikeTurns"/>
/// extra turns at the start either way: after the ambusher's first strike when ambushed.
/// A scepter's magic needs nothing in the off hand.
/// </para>
/// <para>
/// A bow or crossbow needs arrows in the off hand. Each shot uses one; after a win most are picked up again
/// (<see cref="CombatRules.ArrowsRecoveredPercent"/>). Without arrows the player fights as if unarmed.
/// </para>
/// <para>
/// Each request is one player action (<see cref="AttackAsync"/> or <see cref="FleeAsync"/>). When the player has
/// no turns left, the creature's turn is played straight away, then the player's next turn begins, so every
/// answer leaves the fight waiting for the player's next decision.
/// </para>
/// <list type="bullet">
/// <item>Creature turn: effects; dead at 0 HP; dead when its morale breaks; otherwise it attacks.</item>
/// <item>Player action (each attack or flee): effects (it is a step for them); at 0 HP <see cref="PlayerDiedAsync"/>;
/// otherwise the player attacks or flees.</item>
/// </list>
/// A fight is one row in Combats while it lasts. A player who stops acting for
/// <see cref="CombatRules.InactivityTimeout"/> can be pushed out by another player attacking the same creature.
/// </remarks>
public class CombatService(
    AppDbContext db, Random random, InventoryService inventory, LootService loot, EffectService effects, TreasureService treasure,
    DungeonService dungeons)
{
    #region Reading

    /// <summary>The player's fight, or null when they are not fighting.</summary>
    public async Task<CombatView?> GetAsync(Player player)
    {
        var combat = await LoadAsync(player.Id);
        return combat is null ? null : View(CombatStatus.Active, combat, (await GearAsync(player)).Gear, null);
    }

    /// <summary>Whether the player is in a fight, and so can't walk away.</summary>
    public Task<bool> IsFightingAsync(int playerId) => db.Combats.AnyAsync(c => c.PlayerId == playerId);

    /// <summary>Whether a fight that started at this time of last action is still held by its player.</summary>
    public static bool IsHeld(DateTime lastActionAt, DateTime now) => now - lastActionAt < CombatRules.InactivityTimeout;

    #endregion

    #region Starting

    /// <summary>
    /// The player attacks a creature on their tile. Its morale is set from its HP first, and creatures that
    /// never disappear heal fully (disposable ones keep their wounds).
    /// </summary>
    public async Task<CombatResult> StartAsync(Player player, int creatureId)
    {
        if (await IsFightingAsync(player.Id))
        {
            return CombatResult.Fail("You are already fighting.");
        }

        if (player.BuildingId is not null)
        {
            return CombatResult.Fail(BuildingService.LeaveFirst);
        }

        var creature = await db.Creatures.Include(c => c.Effects).FirstOrDefaultAsync(c => c.Id == creatureId && c.X == player.X && c.Y == player.Y && c.DungeonTileId == player.DungeonTileId);
        if (creature is null)
        {
            return CombatResult.Fail("There is no such creature here.");
        }

        if (await db.Combats.FirstOrDefaultAsync(c => c.CreatureId == creature.Id) is { } other)
        {
            if (IsHeld(other.LastActionAt, DateTime.UtcNow))
            {
                return CombatResult.Fail($"Someone else is already fighting {The(creature)}.");
            }

            // The other player walked away from the fight; it is over for them. (A penalty for that comes later.)
            db.Combats.Remove(other);
            await db.SaveChangesAsync();
        }

        GetReady(creature);

        var (gear, _, _) = await GearAsync(player);
        var combat = new Combat { Player = player, Creature = creature };
        AddLog(combat, $"You attack {The(creature)}.");
        FirstPlayerTurn(combat, gear);
        db.Combats.Add(combat);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Someone started on the same creature at the same moment (unique index on CreatureId).
            db.ChangeTracker.Clear();
            return CombatResult.Fail($"Someone else is already fighting {The(creature)}.");
        }

        return CombatResult.Ok(View(CombatStatus.Active, combat, gear, null));
    }

    /// <summary>
    /// A hostile creature on the player's tile may attack as the player tries to do something (move, rest, gather,
    /// camp): see <see cref="AmbushRules"/>. When it does, the fight starts with its strike, then the player's turn
    /// (with the extra turns of a bow or scepter).
    /// </summary>
    /// <returns>
    /// Null when nothing attacks: no creature, a neutral one, one that doesn't care for the player, a lucky roll, or
    /// the creature is busy fighting someone else. Otherwise the fight (Lost if the first strike felled the player),
    /// or an error if another player engaged the creature at the same moment.
    /// </returns>
    public async Task<CombatResult?> AmbushAsync(Player player)
    {
        if (player.BuildingId is not null || await IsFightingAsync(player.Id))
        {
            return null;
        }

        var creature = await db.Creatures.Include(c => c.Effects).FirstOrDefaultAsync(c => c.X == player.X && c.Y == player.Y && c.DungeonTileId == player.DungeonTileId);
        if (creature is null)
        {
            return null;
        }

        var fledFromIt = await HasFledFromAsync(player.Id, creature.Id);
        if (AmbushRules.Attitude(creature, AmbushRules.EffectiveLevel(player), fledFromIt) != CreatureAttitude.Approaches)
        {
            return null;
        }

        var other = await db.Combats.FirstOrDefaultAsync(c => c.CreatureId == creature.Id);
        if (other is not null && IsHeld(other.LastActionAt, DateTime.UtcNow))
        {
            return null; // busy with someone else
        }

        if (!AmbushRules.RollsAttack(random) || AmbushRules.RollsAvoid(player, random))
        {
            return null; // it lets the player be this time, or they slip away
        }

        if (other is not null)
        {
            db.Combats.Remove(other); // its player walked away from it
        }

        GetReady(creature);
        var (gear, _, _) = await GearAsync(player);
        var combat = new Combat { Player = player, Creature = creature };
        AddLog(combat, $"{Capitalized(The(creature))} attacks you!");
        CreatureAttack(combat, gear);

        var status = StartPlayerTurn(combat);
        if (status == CombatStatus.Lost)
        {
            await PlayerDiedAsync(combat); // the fight is over before it began: no row for it
        }
        else
        {
            FirstPlayerTurn(combat, gear, ambushed: true);
            db.Combats.Add(combat);
        }

        var view = View(status, combat, gear, null);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Someone started on the same creature at the same moment (unique index on CreatureId).
            db.ChangeTracker.Clear();
            return CombatResult.Fail($"Someone else is already fighting {The(creature)}.");
        }

        return CombatResult.Ok(view);
    }

    /// <summary>Whether the player fled from this boss before (<see cref="FleedFromCombat"/>).</summary>
    public Task<bool> HasFledFromAsync(int playerId, int creatureId) =>
        db.FleedFromCombats.AnyAsync(f => f.PlayerId == playerId && f.CreatureId == creatureId);

    // Before a fight: the creature shakes off every effect; creatures that never disappear heal fully (disposable ones
    // keep their wounds); morale from HP. Needs its effects loaded.
    private static void GetReady(Creature creature)
    {
        EffectRules.Cleanse(creature.Effects);

        if (creature.ChallengeRating >= CreatureRules.NonDisposableCreatureChallengeRatingThreshold)
        {
            creature.Hp = creature.MaxHp;
        }
        creature.Morale = CombatRules.MoraleFor(creature.Hp, creature.MaxHp);
    }

    // The player's first turn: one action, plus the first-strike turns of a bow with arrows or a scepter.
    private static void FirstPlayerTurn(Combat combat, CombatGear gear, bool ambushed = false)
    {
        combat.PlayerTurnsLeft = 1 + (gear.StrikesFromAfar ? CombatRules.RangedFirstStrikeTurns : 0);
        if (gear.Shoots)
        {
            AddLog(combat, ambushed
                ? $"Your {gear.WeaponName} still lets you shoot before it closes in."
                : $"Your {gear.WeaponName} lets you shoot before it can reach you.");
        }
        else if (gear.Casts)
        {
            AddLog(combat, ambushed
                ? $"Your {gear.WeaponName} still lets you strike with magic before it closes in."
                : $"Your {gear.WeaponName} lets you strike with magic before it can reach you.");
        }
        else if (gear.Arrows is not null)
        {
            AddLog(combat, $"You have no arrows: your {gear.WeaponName} is no better than your fists.");
        }
    }

    #endregion

    #region Player actions

    /// <summary>The player attacks with the main hand weapon; then the creature's turn, if it is due.</summary>
    public async Task<CombatResult> AttackAsync(Player player)
    {
        var combat = await LoadAsync(player.Id);
        if (combat is null)
        {
            return CombatResult.Fail("You are not fighting anything.");
        }

        // Each action is a step for the player's effects, before the gear is worked out: one may just have run out.
        if (ApplyPlayerEffects(combat))
        {
            return await FinishActionAsync(combat, (await GearAsync(player)).Gear, CombatStatus.Lost);
        }

        var (gear, arrows, equipped) = await GearAsync(player);
        var mainHand = equipped.FirstOrDefault(e => e.Slot == EquipmentSlot.MainHand)?.Item;
        var offHand = equipped.FirstOrDefault(e => e.Slot == EquipmentSlot.OffHand)?.Item;

        if (PlayerAttack(combat, gear) > 0)
        {
            // What the weapon (and a shot arrow) gives on a hit: poison for the creature, a blessing for the player...
            // (A bow without arrows is only a stick: the fists hit, not the bow.)
            GiveOnHit(combat, gear.WeaponName is not null && gear.Arrows is not 0 ? mainHand : null);
            GiveOnHit(combat, gear.Shoots ? offHand : null);
        }
        if (gear.Shoots)
        {
            gear = SpendArrow(combat, gear, arrows!);
        }
        if (gear.OffHandDamage is { } offHandDamage && combat.Creature.Hp > 0
            && OffHandAttack(combat, offHandDamage, gear.OffHandName!, gear) > 0)
        {
            GiveOnHit(combat, offHand);
        }
        combat.PlayerTurnsLeft--;

        var status = combat.Creature.Hp == 0 ? Killed(combat)
            : combat.PlayerTurnsLeft > 0 ? CombatStatus.Active
            : CreatureTurn(combat, gear);

        return await FinishActionAsync(combat, gear, status);
    }

    /// <summary>
    /// The player runs. The creature gets one last attack, then the fight is over.
    /// </summary>
    /// <remarks>
    /// Fleeing always works for now; chances to fail, and a penalty, may come later. A boss
    /// (<see cref="AmbushRules.BossChallengeRating"/>) never attacks the player on its own again
    /// (<see cref="FleedFromCombat"/>).
    /// </remarks>
    public async Task<CombatResult> FleeAsync(Player player)
    {
        var combat = await LoadAsync(player.Id);
        if (combat is null)
        {
            return CombatResult.Fail("You are not fighting anything.");
        }

        if (ApplyPlayerEffects(combat))
        {
            return await FinishActionAsync(combat, (await GearAsync(player)).Gear, CombatStatus.Lost);
        }

        var (gear, _, _) = await GearAsync(player);

        AddLog(combat, "You turn and run.");
        CreatureAttack(combat, gear);

        CombatStatus status;
        if (player.Hp == 0)
        {
            status = CombatStatus.Lost;
        }
        else
        {
            AddLog(combat, $"You get away from {The(combat.Creature)}.");
            status = CombatStatus.Fled;
            if (AmbushRules.IsBoss(combat.Creature) && !await HasFledFromAsync(player.Id, combat.Creature.Id))
            {
                // A boss remembers who ran from it, and doesn't come after them again.
                db.FleedFromCombats.Add(new FleedFromCombat { PlayerId = player.Id, CreatureId = combat.Creature.Id });
                AddLog(combat, $"{Capitalized(The(combat.Creature))} lets you go; it won't come after you again.");
            }
        }

        return await FinishActionAsync(combat, gear, status);
    }

    #endregion

    #region Turns

    // The creature's whole turn, then the start of the player's next one.
    private CombatStatus CreatureTurn(Combat combat, CombatGear gear)
    {
        var creature = combat.Creature;

        ApplyCreatureEffects(combat);

        if (creature.Hp == 0)
        {
            return Killed(combat);
        }

        if (MoraleBreaks(creature))
        {
            AddLog(combat, $"{Capitalized(The(creature))} loses all will to fight and collapses.");
            return CombatStatus.Won;
        }

        CreatureAttack(combat, gear);
        return StartPlayerTurn(combat);
    }

    private CombatStatus StartPlayerTurn(Combat combat)
    {
        if (combat.Player.Hp == 0)
        {
            return CombatStatus.Lost;
        }

        combat.PlayerTurnsLeft = 1;
        return CombatStatus.Active;
    }

    /// <summary>
    /// Effects on the creature at the start of its turn (poison...): its turn is its step, so they do their harm and
    /// count down.
    /// </summary>
    private static void ApplyCreatureEffects(Combat combat)
    {
        var creature = combat.Creature;
        foreach (var step in EffectService.Step(creature))
        {
            var name = EffectCatalog.NameAt(step.Kind, step.Level).ToLowerInvariant();
            if (step.Damage > 0)
            {
                AddLog(combat, $"{Capitalized(The(creature))} suffers {step.Damage} from being {name}.");
            }
            if (step.Ended)
            {
                AddLog(combat, $"{Capitalized(The(creature))} is no longer {name}.");
            }
        }
    }

    /// <summary>
    /// Effects on the player as they act: in a fight each action (a hit or fleeing) is a step, so they do their harm and
    /// count down. Unlike outside a fight, they can kill.
    /// </summary>
    /// <returns>Whether they killed the player.</returns>
    private static bool ApplyPlayerEffects(Combat combat)
    {
        foreach (var step in EffectRules.Step(combat.Player, combat.Player.Effects, minHp: 0))
        {
            var name = EffectCatalog.NameAt(step.Kind, step.Level).ToLowerInvariant();
            if (step.Damage > 0)
            {
                AddLog(combat, $"You suffer {step.Damage} from being {name}.");
            }
            if (step.Ended)
            {
                AddLog(combat, $"You are no longer {name}.");
            }
        }
        return combat.Player.Hp == 0;
    }

    // An item's on-hit effects, for the player (Self) or the creature (Opponent).
    private void GiveOnHit(Combat combat, Item? item)
    {
        if (item is null)
        {
            return;
        }

        foreach (var (effect, bearer) in effects.GiveFromItem(item, EffectTrigger.OnHit, combat.Player, combat.Creature))
        {
            var name = EffectCatalog.NameAt(effect.Kind, effect.Level).ToLowerInvariant();
            AddLog(combat, bearer is Creature ? $"{Capitalized(The(combat.Creature))} is {name}." : $"You are {name}.");
        }
    }

    /// <summary>
    /// Whether the creature's nerve breaks, which kills it. For now only at 0 morale; later low morale will
    /// give a chance to break.
    /// </summary>
    private static bool MoraleBreaks(Creature creature) => creature.Morale <= 0;

    private CombatStatus Killed(Combat combat)
    {
        AddLog(combat, $"{Capitalized(The(combat.Creature))} falls.");
        return CombatStatus.Won;
    }

    #endregion

    #region Attacks

    // The main hand strike, with the stats' modifier (CombatRules.PlayerStrike). A critical also lowers morale.
    private int PlayerAttack(Combat combat, CombatGear gear)
    {
        var creature = combat.Creature;
        var damage = Strike(creature, gear.WeaponDamage, gear.Modifier, gear, out var critical);

        AddLog(combat, gear.Casts
            ? damage == 0 ? $"Your spell misses {The(creature)}."
                : critical ? $"Critical hit! Your spell sears {The(creature)} for {damage}, and its courage falters."
                : $"Your spell hits {The(creature)} for {damage}."
            : damage == 0 ? $"You miss {The(creature)}."
            : critical ? $"Critical hit! You strike {The(creature)} for {damage}, and its courage falters."
            : $"You hit {The(creature)} for {damage}.");
        return damage;
    }

    // The off hand weapon strikes after the main hand, without the stats' modifier.
    private int OffHandAttack(Combat combat, int damage, string weaponName, CombatGear gear)
    {
        var creature = combat.Creature;
        var weapon = weaponName.ToLowerInvariant();
        damage = Strike(creature, damage, 0, gear, out var critical);

        AddLog(combat, damage == 0 ? $"Your {weapon} misses."
            : critical ? $"Critical hit! Your {weapon} strikes {The(creature)} for {damage}, and its courage falters."
            : $"Your {weapon} hits {The(creature)} for {damage}.");
        return damage;
    }

    // Rolls a strike and applies it to the creature. Returns the damage, 0 for a miss.
    // A hit that lands gets the player's effects' damage, less the creature's effects' defense (still at least 1).
    private int Strike(Creature creature, int weaponDamage, int modifier, CombatGear gear, out bool critical)
    {
        var damage = CombatRules.PlayerStrike(random, weaponDamage, modifier, creature.ChallengeRating, out critical);
        if (damage > 0)
        {
            damage = Math.Max(1, damage + gear.EffectModifiers.Damage - EffectService.ModifiersFor(creature).Defense);
        }
        if (critical)
        {
            creature.Morale = Math.Max(0, creature.Morale - CombatRules.CriticalMoraleLoss);
        }
        creature.Hp = Math.Max(0, creature.Hp - damage);
        return damage;
    }

    // CombatRules.CreatureStrike; 0 or less is no harm.
    private void CreatureAttack(Combat combat, CombatGear gear)
    {
        var creature = combat.Creature;
        var player = combat.Player;
        var damage = CombatRules.CreatureStrike(random, creature.ChallengeRating, gear.Defense);
        if (damage > 0)
        {
            damage = Math.Max(0, damage + EffectService.ModifiersFor(creature).Damage);
        }

        if (damage <= 0)
        {
            AddLog(combat, $"{Capitalized(The(creature))} attacks, but does you no harm.");
            return;
        }

        player.Hp = Math.Max(0, player.Hp - damage);
        AddLog(combat, $"{Capitalized(The(creature))} hits you for {damage}.");
    }

    // One arrow leaves the off hand stack. Returns the gear as it is now: unable to shoot after the last arrow.
    private CombatGear SpendArrow(Combat combat, CombatGear gear, InventoryItem arrows)
    {
        combat.ArrowsShot++;
        if (--arrows.Quantity > 0)
        {
            return gear with { Arrows = arrows.Quantity };
        }

        db.InventoryItems.Remove(arrows);
        AddLog(combat, "That was your last arrow.");
        return gear with
        {
            Shoots = false, Arrows = 0, WeaponDamage = CombatRules.UnarmedDamage,
            Modifier = CombatRules.AttackModifier(null, combat.Player.Strength, combat.Player.Agility, combat.Player.Intelligence)
                + gear.EffectModifiers.AttackModifier,
        };
    }

    #endregion

    #region Ending

    // Saves the action. An ended fight is deleted; a won one also removes the dead creature.
    private async Task<CombatResult> FinishActionAsync(Combat combat, CombatGear gear, CombatStatus status)
    {
        CombatRewards? rewards = null;
        switch (status)
        {
            case CombatStatus.Won:
                rewards = Victory(combat) with { Loot = await loot.DropAsync(combat.PlayerId, combat.Creature) };
                AddLog(combat, rewards.Loot.Count == 0
                    ? $"{Capitalized(The(combat.Creature))} had nothing worth taking."
                    : $"{Capitalized(The(combat.Creature))} left something behind: "
                        + string.Join(", ", rewards.Loot.Select(l => l.Quantity == 1 ? l.Item.Name : $"{l.Item.Name} × {l.Quantity}")) + ".");
                await PickUpArrowsAsync(combat);
                await dungeons.BossDefeatedAsync(combat.Creature, combat.PlayerId); // a dungeon boss ends its quest
                db.Creatures.Remove(combat.Creature); // the fight goes with it (cascade)
                break;
            case CombatStatus.Lost:
                await PlayerDiedAsync(combat);
                db.Combats.Remove(combat);
                break;
            case CombatStatus.Fled:
                db.Combats.Remove(combat);
                break;
        }

        combat.LastActionAt = DateTime.UtcNow;
        combat.Version++;
        var view = View(status, combat, gear, rewards);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another request played this turn first (e.g. a double click).
            db.ChangeTracker.Clear();
            return CombatResult.Fail("That turn was already played.");
        }

        return CombatResult.Ok(view);
    }

    // Heals VictoryHealPercent of max HP, gives experience and gold.
    private CombatRewards Victory(Combat combat)
    {
        var player = combat.Player;
        var challenge = combat.Creature.ChallengeRating;

        var healed = Math.Min(player.MaxHp * CombatRules.VictoryHealPercent / 100, player.MaxHp - player.Hp);
        player.Hp += healed;

        var experience = challenge * CombatRules.ExperiencePerChallengeRating;
        player.Experience += experience; // levelling up comes later

        var gold = random.Next(
            challenge * CombatRules.GoldMinPerChallengeRating, challenge * CombatRules.GoldMaxPerChallengeRating + 1);
        player.Purse += gold;

        AddLog(combat, $"You win! You gain {experience} experience and {gold} gold, and recover {healed} HP.");
        return new CombatRewards(experience, gold, healed, []);
    }

    /// <summary>
    /// The player's HP reached 0. Everything they carry drops where they fell, as hidden treasure or lost for good
    /// (see TreasureService). They wake up in the town hall with full HP; losing experience and such comes later.
    /// </summary>
    private async Task PlayerDiedAsync(Combat combat)
    {
        var player = combat.Player;
        await treasure.DropEverythingAsync(player); // before they are moved away
        player.Hp = player.MaxHp;
        player.DungeonTileId = null; // out of any dungeon too
        player.X = WorldMap.TownHallX;
        player.Y = WorldMap.TownHallY;
        AddLog(combat, "You fall... and wake up in the town hall, patched up. Your belongings were left where you fell.");
    }

    // After a win the player gathers most of the arrows shot: back onto the off hand stack if arrows are there
    // (or the off hand is empty next to a bow), else into the backpack. With no room, they stay on the ground.
    private async Task PickUpArrowsAsync(Combat combat)
    {
        var found = combat.ArrowsShot * CombatRules.ArrowsRecoveredPercent / 100;
        if (found == 0)
        {
            return;
        }

        // The last arrow may have gone in this very action: its row is still tracked, so it comes back to life.
        var spent = db.ChangeTracker.Entries<InventoryItem>().FirstOrDefault(e =>
            e.State == EntityState.Deleted && e.Entity.PlayerId == combat.PlayerId && e.Entity.ItemId == ItemCatalog.Arrows);
        if (spent is not null)
        {
            spent.Entity.Quantity = found;
            spent.State = EntityState.Modified;
            AddLog(combat, $"You pick up {found} of your {combat.ArrowsShot} arrows.");
            return;
        }

        var carried = await inventory.GetAsync(combat.PlayerId);
        var offHand = carried.FirstOrDefault(e => e.Slot == EquipmentSlot.OffHand);
        var mainHand = carried.FirstOrDefault(e => e.Slot == EquipmentSlot.MainHand);

        if (offHand?.ItemId == ItemCatalog.Arrows)
        {
            offHand.Quantity += found;
        }
        else if (offHand is null && CombatRules.ShootsArrows(mainHand?.Item as Weapon))
        {
            db.InventoryItems.Add(new InventoryItem
            {
                PlayerId = combat.PlayerId, ItemId = ItemCatalog.Arrows, Quantity = found, Slot = EquipmentSlot.OffHand,
            });
        }
        else if (!inventory.AddToBackpack(carried, combat.PlayerId, ItemCatalog.Arrows, found))
        {
            AddLog(combat, "Your backpack is full: you leave your arrows on the ground.");
            return;
        }

        AddLog(combat, $"You pick up {found} of your {combat.ArrowsShot} arrows.");
    }

    #endregion

    #region Helpers

    private Task<Combat?> LoadAsync(int playerId) =>
        db.Combats
            .Include(c => c.Creature).ThenInclude(c => c.Effects)
            .Include(c => c.Player).ThenInclude(p => p.Effects)
            .FirstOrDefaultAsync(c => c.PlayerId == playerId);

    /// <summary>
    /// Defense of everything worn (armor, and weapons' defense); damage of the main hand weapon, plus the arrow's
    /// for a bow (a scepter needs no arrows), and the stats' modifier for it; an off hand weapon. Also the off hand arrow stack, tracked, for a
    /// bow to shoot from. The player's effects count too (<see cref="EffectService.ForPlayerAsync"/>). Also returns what
    /// is worn, with the items' effects loaded.
    /// </summary>
    private async Task<(CombatGear Gear, InventoryItem? Arrows, List<InventoryItem> Equipped)> GearAsync(Player player)
    {
        var equipped = await db.InventoryItems
            .Include(e => e.Item).ThenInclude(i => i.Effects)
            .Where(e => e.PlayerId == player.Id && e.Slot != null)
            .ToListAsync();

        var state = await effects.ForPlayerAsync(player);
        var gear = GearFor(
            [.. equipped.Select(e => (e.Item, e.Slot!.Value, e.Quantity))], player.Strength, player.Agility, player.Intelligence,
            state.Modifiers) with { Conditions = [.. state.Active.Where(e => e.IsCondition)] };
        var arrows = gear.Shoots ? equipped.First(e => e.Slot == EquipmentSlot.OffHand) : null;
        return (gear, arrows, equipped);
    }

    /// <summary>
    /// What worn items amount to in a fight (see <see cref="GearAsync"/>): defense (never below 0, though a bow takes
    /// some away), and a bow's or scepter's damage less <see cref="CombatRules.HeavyArmorRangedPenalty"/> for each
    /// heavy armor piece worn. Pure, so the combat simulator
    /// (Game/Simulation) uses the very same numbers.
    /// </summary>
    /// <param name="effects">What the player's effects add to defense and the attack modifier; none when null.</param>
    public static CombatGear GearFor(
        IReadOnlyList<(Item Item, EquipmentSlot Slot, int Quantity)> equipped, int strength, int agility, int intelligence,
        Modifiers? effects = null)
    {
        effects ??= Modifiers.None;
        var gear = GearWithoutEffects(equipped, strength, agility, intelligence);
        return gear with
        {
            Defense = Math.Max(0, gear.Defense + effects.Defense),
            Modifier = gear.Modifier + effects.AttackModifier,
            Effects = effects,
        };
    }

    private static CombatGear GearWithoutEffects(
        IReadOnlyList<(Item Item, EquipmentSlot Slot, int Quantity)> equipped, int strength, int agility, int intelligence)
    {
        // A bow's negative defense can take it down to 0, never below.
        var defense = Math.Max(0, equipped.Sum(e => e.Item switch { Armor a => a.Defense, Weapon w => w.Defense, _ => 0 }));
        var weapon = equipped.FirstOrDefault(e => e.Slot == EquipmentSlot.MainHand).Item as Weapon;
        var offHand = equipped.FirstOrDefault(e => e.Slot == EquipmentSlot.OffHand);
        int Modifier(Weapon? used) => CombatRules.AttackModifier(used, strength, agility, intelligence);
        var heavyPieces = equipped.Count(e => e.Item is Armor { ArmorClass: ArmorClass.Heavy });
        int FromAfar(int damage) => CombatRules.RangedDamageInArmor(damage, heavyPieces);

        if (CombatRules.IsScepter(weapon))
        {
            return new CombatGear(defense, FromAfar(weapon!.Damage), weapon.Name, false, null, Modifier(weapon), Casts: true);
        }
        if (weapon is { Kind: WeaponKind.Ranged })
        {
            return offHand.Item is Weapon { Kind: WeaponKind.Ammunition } arrow
                ? new CombatGear(defense, FromAfar(weapon.Damage + arrow.Damage), weapon.Name, true, offHand.Quantity, Modifier(weapon))
                : new CombatGear(defense, CombatRules.UnarmedDamage, weapon.Name, false, 0, Modifier(null));
        }

        var gear = weapon is null or { Kind: WeaponKind.Shield or WeaponKind.Ammunition }
            ? new CombatGear(defense, CombatRules.UnarmedDamage, null, false, null, Modifier(null))
            : new CombatGear(defense, weapon.Damage, weapon.Name, false, null, Modifier(weapon));

        return offHand.Item is Weapon { Kind: WeaponKind.Melee } second
            ? gear with { OffHandDamage = second.Damage, OffHandName = second.Name }
            : gear;
    }

    // The player's stored effects as they are now (an item may have just given one), with the gear's conditions.
    private static CombatView View(CombatStatus status, Combat combat, CombatGear gear, CombatRewards? rewards) =>
        new(status, combat.Player, combat.Creature, gear, combat.Log.ToList(), rewards,
            [.. EffectRules.Active(combat.Player.Effects, Game.Effects.EffectSituation.None), .. gear.Conditions ?? []],
            EffectRules.Active(combat.Creature.Effects, Game.Effects.EffectSituation.None));

    private static void AddLog(Combat combat, string line)
    {
        combat.Log.Add(line);
        if (combat.Log.Count > CombatRules.LogLength)
        {
            combat.Log.RemoveRange(0, combat.Log.Count - CombatRules.LogLength);
        }
    }

    private static string The(Creature creature) => $"the {creature.Name.ToLowerInvariant()}";

    private static string Capitalized(string text) => char.ToUpperInvariant(text[0]) + text[1..];

    #endregion
}

using Chains.Data;
using Chains.Data.Items;

namespace Chains.Game;

/// <summary>
/// Builds new item definitions and refuses impossible ones, so a bad item fails where it is written
/// instead of later in the database or in the middle of a game.
/// </summary>
/// <example>
/// <code>
/// var sword = ItemFactory.Weapon("Iron Sword", WeaponKind.Melee, Handedness.OneHanded,
///     damage: 6, damageType: DamageType.Physical, defense: 1, weight: 3m, value: 40);
/// db.Items.Add(sword);
/// </code>
/// </example>
public static partial class ItemFactory
{
    public const int NameMaxLength = 64;

    #region Simple items

    public static Consumable Consumable(string name, decimal weight, int value, Rarity rarity = Rarity.Common, string? imageKey = null) =>
        Init(new Consumable(), name, weight, value, rarity, imageKey);

    /// <summary>
    /// Food and drink: changes Nourishment and Hydration when consumed. Either value may be negative
    /// (salted meat feeds you but makes you thirsty), but a ration must change at least one of them.
    /// </summary>
    public static Ration Ration(
        string name, int nourishment, int hydration, decimal weight, int value,
        Rarity rarity = Rarity.Common, string? imageKey = null)
    {
        if (nourishment == 0 && hydration == 0)
        {
            throw new ArgumentException("A ration must change nourishment, hydration or both.", nameof(nourishment));
        }

        var ration = Init(new Ration(), name, weight, value, rarity, imageKey);
        ration.NourishmentValue = nourishment;
        ration.HydrationValue = hydration;
        return ration;
    }

    public static Loot Loot(string name, decimal weight, int value, Rarity rarity = Rarity.Common, string? imageKey = null) =>
        Init(new Loot(), name, weight, value, rarity, imageKey);

    #endregion

    #region Equipment

    public static Armor Armor(
        string name, ArmorClass armorClass, ArmorSlot slot, int defense,
        decimal weight, int value, Rarity rarity = Rarity.Common, string? imageKey = null)
    {
        RequireNotNegative(defense, nameof(defense));
        var armor = Init(new Armor(), name, weight, value, rarity, imageKey);
        armor.ArmorClass = armorClass;
        armor.Slot = slot;
        armor.Defense = defense;
        return armor;
    }

    public static Weapon Weapon(
        string name, WeaponKind kind, Handedness handedness, int damage, DamageType damageType, int defense,
        decimal weight, int value, Rarity rarity = Rarity.Common, string? imageKey = null)
    {
        RequireNotNegative(damage, nameof(damage));

        // A bow or crossbow leaves the archer open: its defense is 0 or below. Every other weapon's is 0 or above.
        if (kind == WeaponKind.Ranged && damageType == DamageType.Physical)
        {
            if (defense > 0)
            {
                throw new ArgumentException("A bow or crossbow can't add defense; it takes some away.", nameof(defense));
            }
        }
        else
        {
            RequireNotNegative(defense, nameof(defense));
        }

        // A shield is held in the off hand, next to a one-handed weapon.
        if (kind == WeaponKind.Shield && handedness != Handedness.OneHanded)
        {
            throw new ArgumentException("A shield must be one-handed.", nameof(handedness));
        }

        // Ammunition sits in the off hand too, and only does damage.
        if (kind == WeaponKind.Ammunition && (handedness != Handedness.OneHanded || defense != 0))
        {
            throw new ArgumentException("Ammunition must be one-handed and have no defense.", nameof(kind));
        }

        // Only a light melee weapon fits either hand.
        if (handedness == Handedness.OffHand && kind != WeaponKind.Melee)
        {
            throw new ArgumentException("Only a melee weapon can be an off-hand weapon.", nameof(handedness));
        }

        var weapon = Init(new Weapon(), name, weight, value, rarity, imageKey);
        weapon.Kind = kind;
        weapon.Handedness = handedness;
        weapon.Damage = damage;
        weapon.DamageType = damageType;
        weapon.Defense = defense;
        return weapon;
    }

    public static Garment Garment(
        string name, GarmentSlot slot, decimal weight, int value, Rarity rarity = Rarity.Common, string? imageKey = null)
    {
        var garment = Init(new Garment(), name, weight, value, rarity, imageKey);
        garment.Slot = slot;
        return garment;
    }

    #endregion

    #region Validation

    // Fills and checks the properties every item has.
    private static T Init<T>(T item, string name, decimal weight, int value, Rarity rarity, string? imageKey) where T : Item
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("An item needs a name.", nameof(name));
        }

        if (name.Trim().Length > NameMaxLength)
        {
            throw new ArgumentException($"Item names are at most {NameMaxLength} characters.", nameof(name));
        }

        if (weight < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weight), weight, "Weight can't be negative.");
        }

        RequireNotNegative(value, nameof(value));

        item.Name = name.Trim();
        item.Weight = weight;
        item.Value = value;
        item.Rarity = rarity;
        item.ImageKey = string.IsNullOrWhiteSpace(imageKey) ? ImageKeyFor(item.Name) : imageKey.Trim();
        return item;
    }

    /// <summary>The default picture name for an item: "Iron Helm" → "iron-helm".</summary>
    public static string ImageKeyFor(string name) =>
        string.Join('-', NonWordRuns().Split(name.ToLowerInvariant()).Where(part => part.Length > 0));

    [System.Text.RegularExpressions.GeneratedRegex(@"[^a-z0-9]+")]
    private static partial System.Text.RegularExpressions.Regex NonWordRuns();

    private static void RequireNotNegative(int number, string parameter)
    {
        if (number < 0)
        {
            throw new ArgumentOutOfRangeException(parameter, number, $"{parameter} can't be negative.");
        }
    }

    #endregion
}

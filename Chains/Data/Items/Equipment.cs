namespace Chains.Data.Items;

/// <summary>Anything that can be worn or held: armor, weapons and garments.</summary>
/// <remarks>Equipping is not implemented yet.</remarks>
public abstract class Equipment : Item;

/// <summary>Protective clothing for one body slot, e.g. a leather helmet (Light, Helmet).</summary>
public class Armor : Equipment
{
    public ArmorClass ArmorClass { get; set; }

    public ArmorSlot Slot { get; set; }

    /// <summary>How much damage it stops.</summary>
    public int Defense { get; set; }

    /*public static int ArmorClassToInt(ArmorClass armorClass) => armorClass switch
    {
        ArmorClass.Cloth => 1,
        ArmorClass.Light => 2,
        ArmorClass.Medium => 3,
        ArmorClass.Heavy => 4,
        _ => throw new ArgumentOutOfRangeException(nameof(armorClass), armorClass, null)
    };*/
}

/// <summary>Something held in the hands: a sword, a bow, a shield or a spellcasting focus.</summary>
public class Weapon : Equipment
{
    public Handedness Handedness { get; set; }

    public WeaponKind Kind { get; set; }

    public int Damage { get; set; }

    public DamageType DamageType { get; set; }

    /// <summary>Every weapon blocks a little, even a sword; shields mostly block.</summary>
    public int Defense { get; set; }
}

/// <summary>Jewellery: necklaces and rings.</summary>
public class Garment : Equipment
{
    /// <summary>How many rings a character can wear at once. Not enforced until equipping exists.</summary>
    public const int MaxRingsEquipped = 3;

    public GarmentSlot Slot { get; set; }
}

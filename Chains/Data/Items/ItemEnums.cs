namespace Chains.Data.Items;

// Stored as text in the database (see AppDbContext), so values can be reordered or added freely.

public enum Rarity
{
    Common,
    Rare,
    Epic,
    Artifact,
}

#region Armor

/// <summary>How heavy the armor is. Heavier armor will protect more but slow you down.</summary>
public enum ArmorClass
{
    Cloth,
    Light,
    Medium,
    Heavy,
}

/// <summary>Where the armor is worn. One piece per slot.</summary>
public enum ArmorSlot
{
    Helmet,
    Cape,
    Body,
    Arms,
    Boots,
}

#endregion

#region Weapon

public enum Handedness
{
    OneHanded,
    TwoHanded,
    // One-handed and light enough for either hand (a dirk): in the off hand it strikes too (dual wielding).
    OffHand,
}

public enum WeaponKind
{
    Melee,
    Ranged,
    Shield,
    // Arrows and the like: carried in the off hand, next to a two-handed ranged weapon. Only damage, no defense.
    // A shot does the bow's damage plus the arrow's.
    Ammunition,
    // Spellcasting and summoning foci. Not used yet.
    Other,
}

public enum DamageType
{
    Physical,
    Magic,
}

#endregion

#region Garment

public enum GarmentSlot
{
    Necklace,
    Ring,
}

#endregion

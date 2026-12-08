namespace Chains.Data.Items;

/// <summary>The places on a character where equipment can be worn or held.</summary>
/// <remarks>Which item goes where is decided by Game/EquipmentRules.</remarks>
public enum EquipmentSlot
{
    // Armor, one per slot.
    Helmet,
    Cape,
    Body,
    Arms,
    Boots,

    // Weapons. A two-handed weapon takes MainHand and keeps OffHand empty; shields go in OffHand.
    MainHand,
    OffHand,

    // Garments.
    Necklace,
    Ring1,
    Ring2,
    Ring3,
}

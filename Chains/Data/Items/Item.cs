using Chains.Data.Effects;

namespace Chains.Data.Items;

/// <summary>
/// A kind of item, e.g. "Iron Sword" or "Wolf Pelt": what every copy of it has in common.
/// </summary>
/// <remarks>
/// <para>
/// This is the item catalog, not one physical object. A player's inventory will point at these rows with
/// a quantity, so everyone carrying an Iron Sword shares one definition. Anything that differs between
/// copies (durability, enchantments) belongs on the inventory entry, not here.
/// </para>
/// <para>
/// All item kinds live in one Items table; the <c>ItemType</c> column says which class a row is
/// (Consumable, Loot, Armor, Weapon or Garment). Columns of other kinds are null.
/// </para>
/// </remarks>
public abstract class Item
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// How heavy one of these is. A player can carry <c>Strength × 30</c> in total
    /// (see <see cref="Player.CarryCapacity"/>). Decimal so light things like rings can weigh 0.1.
    /// </summary>
    public decimal Weight { get; set; }

    /// <summary>What one of these is worth, in coins.</summary>
    public int Value { get; set; }

    public Rarity Rarity { get; set; }

    /// <summary>
    /// Which picture to show, e.g. "longsword". Several items can share one picture.
    /// For now the client maps it to a file in Client/src/assets/items; later it can become an image URL.
    /// </summary>
    public string ImageKey { get; set; } = string.Empty;

    /// <summary>The effects it gives, and when (see <see cref="ItemEffect"/>). Seeded from Game/ItemCatalog.ItemEffects.</summary>
    public List<ItemEffect> Effects { get; set; } = [];
}

/// <summary>Used up in one go for a single effect, e.g. a potion or a loaf of bread.</summary>
/// <remarks>The effect itself is not designed yet.</remarks>
public class Consumable : Item;

/// <summary>Has no use of its own; it is collected to be sold, e.g. a wolf pelt or a silver goblet.</summary>
public class Loot : Item;

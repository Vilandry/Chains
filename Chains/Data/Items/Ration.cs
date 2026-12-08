namespace Chains.Data.Items;

/// <summary>Food and drink: eating one restores Nourishment and Hydration (up to <see cref="Player.MaxVital"/>).</summary>
public class Ration : Consumable
{
    /// <summary>How much Nourishment one restores.</summary>
    public int NourishmentValue { get; set; }

    /// <summary>How much Hydration one restores.</summary>
    public int HydrationValue { get; set; }
}

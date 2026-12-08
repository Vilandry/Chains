using Chains.Data;

namespace Chains.Game.Rules;

/// <summary>
/// How buildings fit together: which types are vendors, and what makes a group of rooms one building.
/// </summary>
public static class BuildingRules
{
    /// <summary>The building types that sell items; their rows are <see cref="Vendor"/>s, all others are not.</summary>
    public static IReadOnlyList<BuildingType> VendorTypes { get; } =
        [BuildingType.Tavern, BuildingType.Armorsmith, BuildingType.Weaponsmith];

    public static bool IsVendorType(BuildingType type) => VendorTypes.Contains(type);

    /// <summary>
    /// What is wrong with these buildings, one message per problem; empty when they are fine. Each group of
    /// rooms (same GroupId) must have exactly one entrance, stand on one tile, and have one type. The database
    /// only enforces "at most one entrance", so seeded buildings are checked with this (see the tests).
    /// </summary>
    public static IReadOnlyList<string> Problems(IEnumerable<Building> buildings)
    {
        var problems = new List<string>();
        foreach (var group in buildings.GroupBy(b => b.GroupId))
        {
            var entrances = group.Count(b => b.IsEntrance);
            if (entrances != 1)
            {
                problems.Add($"Building '{group.Key}' has {entrances} entrances; it needs exactly one.");
            }

            if (group.Select(b => (b.X, b.Y)).Distinct().Count() > 1)
            {
                problems.Add($"Building '{group.Key}' stands on more than one tile.");
            }

            if (group.Select(b => b.Type).Distinct().Count() > 1)
            {
                problems.Add($"Building '{group.Key}' has rooms of different types.");
            }
        }

        return problems;
    }
}

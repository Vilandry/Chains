using System.Text.RegularExpressions;

namespace Chains.Game.Rules;

/// <summary>
/// Rules for creating a character: name, portrait and starting stats.
/// </summary>
/// <remarks>
/// Client/src/character.js mirrors these rules so the form can give instant feedback.
/// This class is the source of truth: when a rule changes here, change it there too.
/// </remarks>
public static class CharacterRules
{
    #region Stats

    public const int BaseStat = 10;
    public const int MinStat = 7;
    public const int MaxStat = 14;

    /// <summary>Free points every new character gets on top of the base stats.</summary>
    public const int BonusPoints = 3;

    /// <summary>
    /// At most <see cref="MaxLowStats"/> stats may be below this value, i.e. only one stat may drop to 7.
    /// </summary>
    public const int LowStatThreshold = 8;
    public const int MaxLowStats = 1;

    public static readonly string[] StatNames = ["Strength", "Agility", "Constitution", "Charisma", "Intelligence"];

    /// <summary>
    /// The exact sum every new character's stats must have (5 × 10 + 3 = 53).
    /// Lowering a stat gives its point back, so the total never changes, only how it is spread.
    /// </summary>
    public static int RequiredStatTotal => StatNames.Length * BaseStat + BonusPoints;

    /// <summary>Checks a full set of starting stats.</summary>
    /// <param name="stats">Stat values keyed by stat name, e.g. <c>"Strength" → 12</c>.</param>
    /// <returns>
    /// Error messages keyed by field: a stat name for a value out of range, or <c>"Stats"</c> for
    /// problems with the set as a whole. Empty when the stats are valid.
    /// </returns>
    public static Dictionary<string, string> ValidateStats(IReadOnlyDictionary<string, int> stats)
    {
        var errors = new Dictionary<string, string>();

        foreach (var (name, value) in stats)
        {
            if (value < MinStat || value > MaxStat)
            {
                errors[name] = $"{name} must be between {MinStat} and {MaxStat}.";
            }
        }

        if (stats.Values.Count(v => v < LowStatThreshold) > MaxLowStats)
        {
            errors["Stats"] = $"Only {MaxLowStats} stat may be below {LowStatThreshold}.";
        }

        // Checked last on purpose: an unspent or overspent total is the most useful "Stats" message to show.
        var total = stats.Values.Sum();
        if (total != RequiredStatTotal)
        {
            var remaining = RequiredStatTotal - total;
            errors["Stats"] = remaining > 0
                ? $"You still have {remaining} point(s) to spend."
                : $"You spent {-remaining} point(s) too many.";
        }

        return errors;
    }

    #endregion

    #region Portrait

    /// <summary>Number of pictures in Client/src/assets/portraits.png; valid indexes are 0 to 11.</summary>
    public const int PortraitCount = 12;

    #endregion

    #region Name

    public const int NameMinLength = 3;
    public const int NameMaxLength = 32;
    public const int NameMaxSpaces = 4;

    // Letters from any alphabet (so "Ádám" works), with single spaces, apostrophes or hyphens between them.
    // Must start and end with a letter: "O'Brien", "Jean-Luc", "Anna Maria" pass; "Bob--", "'Bob", "A  B" do not.
    private static readonly Regex NamePattern = new(@"^\p{L}+(?:[ '\-]\p{L}+)*$", RegexOptions.Compiled);

    /// <summary>Checks a character name. Trim it before calling.</summary>
    /// <returns>An error message, or <c>null</c> when the name is valid.</returns>
    public static string? ValidateName(string name)
    {
        if (name.Length < NameMinLength || name.Length > NameMaxLength)
        {
            return $"Name must be {NameMinLength}-{NameMaxLength} characters long.";
        }

        if (!NamePattern.IsMatch(name))
        {
            return "Name may only contain letters, spaces, ' and -, and must start and end with a letter.";
        }

        if (name.Count(c => c == ' ') > NameMaxSpaces)
        {
            return $"Name may contain at most {NameMaxSpaces} spaces.";
        }

        return null;
    }

    /// <summary>
    /// The form of a name used to check uniqueness, so "Aragorn" and "ARAGORN" count as the same name.
    /// Stored in <c>Player.NormalizedName</c>, which has the unique index.
    /// </summary>
    public static string NormalizeName(string name) => name.ToUpperInvariant();

    #endregion
}

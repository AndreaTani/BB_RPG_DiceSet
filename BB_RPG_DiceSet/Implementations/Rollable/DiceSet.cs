using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace BB_RPG_DiceSet;

/// <summary>
/// Class <c>DiceSet</c> models a set of uniform dice plus a bonus/penalty as defined in several RPG Games with a string description like "2d4+2" or "8d6"
/// </summary>
public partial class DiceSet : IRollable
{
    // The whole string must be dice notation: optional count, "d" or "D", sides, optional signed bonus.
    // Spaces are allowed around the notation and around the sign. Only ASCII digits are accepted.
    private const string NotationPattern = @"^\s*(?<count>[0-9]*)[dD](?<sides>[0-9]+)\s*(?:(?<sign>[+-])\s*(?<bonus>[0-9]+))?\s*$";

    private readonly IRandomSource _random;

    /// <summary>
    /// Create a set of uniform dice plus a bonus/penalty
    /// </summary>
    /// <param name="description">Dice notation in the form NdS+B, where N is the number of dice (optional, 1 if missing),
    /// S the number of sides and B an optional bonus (+) or penalty (-), such as "2d6+3", "d20" or "3D10 - 4".
    /// The rules are the same as <see cref="Parse(string, IRandomSource?)"/></param>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    /// <exception cref="ArgumentNullException"><paramref name="description"/> is <see langword="null"/></exception>
    /// <exception cref="ArgumentException"><paramref name="description"/> is not valid dice notation; the message says why</exception>
    public DiceSet(string description, IRandomSource? random = null)
    {
        ArgumentNullException.ThrowIfNull(description);

        if (!TryParseNotation(description, out NotationValues values, out string? error))
        {
            throw new ArgumentException(error, nameof(description));
        }

        Label = description;
        Count = values.Count;
        Sides = values.Sides;
        Bonus = values.Bonus;
        _random = random ?? CryptoRandomSource.Instance;
    }

    private DiceSet(string description, NotationValues values, IRandomSource? random)
    {
        Label = description;
        Count = values.Count;
        Sides = values.Sides;
        Bonus = values.Bonus;
        _random = random ?? CryptoRandomSource.Instance;
    }

    /// <summary>
    /// The number of dice in the set, such as 2 for "2d6+3"
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// The number of sides of each die in the set, such as 6 for "2d6+3"
    /// </summary>
    public int Sides { get; }

    /// <summary>
    /// The bonus (positive) or penalty (negative) added to every roll, such as 3 for "2d6+3"
    /// </summary>
    public int Bonus { get; }

    /// <inheritdoc/>
    /// <remarks>Defaults to the description given to the constructor</remarks>
    public string Label { get; set; }

    /// <inheritdoc/>
    public int Min => Count + Bonus;

    /// <inheritdoc/>
    public int Max => (Count * Sides) + Bonus;

    /// <summary>
    /// Parse dice notation into a <see cref="DiceSet"/>.
    /// <para>The whole string must be valid notation NdS+B: an optional number of dice N (1 if missing, at least 1),
    /// "d" or "D", the number of sides S (at least 1) and an optional bonus (+B) or penalty (-B).
    /// Spaces are allowed around the notation and around the sign.</para>
    /// <para>Examples: "2d6+3", "d20", "3D10-4", " 2d6 + 3 ". Rejected: "3d6x", "hello d20 world", "0d6", "d0", "1d6+-3".</para>
    /// </summary>
    /// <param name="notation">The dice notation to parse</param>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    /// <returns>A new <see cref="DiceSet"/> whose <see cref="Label"/> is <paramref name="notation"/></returns>
    /// <exception cref="ArgumentNullException"><paramref name="notation"/> is <see langword="null"/></exception>
    /// <exception cref="ArgumentException"><paramref name="notation"/> is not valid dice notation, or a number or the possible
    /// results do not fit in an <see cref="int"/>; the message says why</exception>
    public static DiceSet Parse(string notation, IRandomSource? random = null)
    {
        ArgumentNullException.ThrowIfNull(notation);

        if (!TryParseNotation(notation, out NotationValues values, out string? error))
        {
            throw new ArgumentException(error, nameof(notation));
        }

        return new DiceSet(notation, values, random);
    }

    /// <summary>
    /// Try to parse dice notation into a <see cref="DiceSet"/>, with the same rules as <see cref="Parse(string, IRandomSource?)"/>.
    /// Never throws: invalid or <see langword="null"/> input returns <see langword="false"/>
    /// </summary>
    /// <example>
    /// <code>
    /// if (DiceSet.TryParse(userInput, out DiceSet? dice))
    /// {
    ///     Console.WriteLine(dice.Roll());
    /// }
    /// </code>
    /// </example>
    /// <param name="notation">The dice notation to parse</param>
    /// <param name="result">The parsed <see cref="DiceSet"/> when the method returns <see langword="true"/>; otherwise <see langword="null"/></param>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    /// <returns><see langword="true"/> if <paramref name="notation"/> is valid dice notation; otherwise <see langword="false"/></returns>
    public static bool TryParse([NotNullWhen(true)] string? notation, [NotNullWhen(true)] out DiceSet? result, IRandomSource? random = null)
    {
        if (notation is null || !TryParseNotation(notation, out NotationValues values, out _))
        {
            result = null;
            return false;
        }

        result = new DiceSet(notation, values, random);
        return true;
    }

    /// <inheritdoc/>
    public int Roll()
    {
        var result = RollSeparate();
        return result.Total;
    }

    /// <inheritdoc/>
    public DiceResult RollSeparate()
    {
        int diceRoll = 0;

        for (int i = 0; i < Count; i++)
        {
            diceRoll += _random.Next(1, Sides + 1);
        }

        return new DiceResult(diceRoll, Bonus);
    }

    /// <summary>
    /// Returns the dice set in normalized dice notation, always with the number of dice:
    /// "d20" gives "1d20", "2d4+2" gives "2d4+2", "1d20-1" gives "1d20-1" and "2d6+0" gives "2d6"
    /// </summary>
    /// <returns>A <see cref="string"/> such as "2d4+2"</returns>
    public override string ToString()
    {
        string bonus = Bonus == 0 ? string.Empty : Bonus.ToString("+0;-0", CultureInfo.InvariantCulture);
        return string.Create(CultureInfo.InvariantCulture, $"{Count}d{Sides}{bonus}");
    }

    private static bool TryParseNotation(string notation, out NotationValues values, [NotNullWhen(false)] out string? error)
    {
        values = default;

        Match match = NotationRegex().Match(notation);
        if (!match.Success)
        {
            error = $"'{notation}' is not valid dice notation. Use NdS+B, such as \"2d6+3\", \"d20\" or \"3d10-4\".";
            return false;
        }

        string countText = match.Groups["count"].Value;
        long count = 1;
        if (countText.Length > 0 && !TryParseNumber(countText, out count))
        {
            error = $"The number of dice in '{notation}' is too large.";
            return false;
        }

        if (!TryParseNumber(match.Groups["sides"].Value, out long sides))
        {
            error = $"The number of sides in '{notation}' is too large.";
            return false;
        }

        long bonus = 0;
        if (match.Groups["bonus"].Success)
        {
            if (!TryParseNumber(match.Groups["bonus"].Value, out bonus))
            {
                error = $"The bonus in '{notation}' is too large.";
                return false;
            }

            if (match.Groups["sign"].Value == "-")
            {
                bonus = -bonus;
            }
        }

        if (count < 1)
        {
            error = $"The number of dice in '{notation}' must be at least 1.";
            return false;
        }

        if (sides < 1)
        {
            error = $"The number of sides in '{notation}' must be at least 1.";
            return false;
        }

        // count and sides are at most int.MaxValue, so these fit in a long
        long min = count + bonus;
        long max = (count * sides) + bonus;
        if (min < int.MinValue || max > int.MaxValue)
        {
            error = string.Create(CultureInfo.InvariantCulture, $"The results of '{notation}' would not fit in an int: they range from {min} to {max}.");
            return false;
        }

        values = new NotationValues((int)count, (int)sides, (int)bonus);
        error = null;
        return true;
    }

    // Parses ASCII digits into a value from 0 to int.MaxValue; false if the number is larger
    private static bool TryParseNumber(string digits, out long value)
    {
        if (int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out int parsed))
        {
            value = parsed;
            return true;
        }

        value = 0;
        return false;
    }

    [GeneratedRegex(NotationPattern, RegexOptions.CultureInvariant)]
    private static partial Regex NotationRegex();

    private readonly record struct NotationValues(int Count, int Sides, int Bonus);
}

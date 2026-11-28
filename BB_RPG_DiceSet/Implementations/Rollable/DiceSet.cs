using System.Globalization;
using System.Text.RegularExpressions;

namespace BB_RPG_DiceSet;

/// <summary>
/// Class <c>DiceSet</c> models a set of uniform dice plus a bonus/penalty as defined in several RPG Games with a string description like "2d4+2" or "8d6"
/// </summary>
public partial class DiceSet : IRollable
{
    private const string NotationPattern = @"(\d*)(d\d+)(\+?\-?\d*)";

    private readonly IRandomSource _random;

    /// <summary>
    /// Create a set of uniform dice plus a bonus/penalty
    /// </summary>
    /// <param name="description">Must be a string in the classic form like NdT+B where N: Number of dice, T: Type of dice, B: bonus/penalty</param>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    /// <exception cref="ArgumentException"></exception>
    public DiceSet(string description, IRandomSource? random = null)
    {
        ArgumentNullException.ThrowIfNull(description);

        Match match = NotationRegex().Match(description);
        if (!match.Success)
        {
            throw new ArgumentException($"'{description}' is not a valid dice notation, such as \"2d6+3\".", nameof(description));
        }

        Label = description;
        _random = random ?? CryptoRandomSource.Instance;

        string numberOfDiceDefinition = match.Groups[1].Value;
        string numberOfSidesDefinition = match.Groups[2].Value;
        string bonusDefinition = match.Groups[3].Value;

        Count = numberOfDiceDefinition.Length == 0 ? 1 : int.Parse(numberOfDiceDefinition, CultureInfo.InvariantCulture);
        Sides = int.Parse(numberOfSidesDefinition[1..], CultureInfo.InvariantCulture);
        Bonus = bonusDefinition.Length == 0 ? 0 : int.Parse(bonusDefinition, CultureInfo.InvariantCulture);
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

    [GeneratedRegex(NotationPattern)]
    private static partial Regex NotationRegex();
}

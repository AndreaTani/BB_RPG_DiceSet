using System.Globalization;
using System.Text.RegularExpressions;

namespace BB_RPG_DiceSet;

/// <summary>
/// Class <c>DiceSet</c> models a set of uniform dice plus a bonus/penalty as defined in several RPG Games with a string description like "2d4+2" or "8d6"
/// </summary>
public partial class DiceSet : IRollable
{
    private const string NotationPattern = @"(\d*)(d\d+)(\+?\-?\d*)";

    private readonly int _numberOfDice;
    private readonly int _numberOfSides;
    private readonly int _bonus;
    private readonly IRandomSource _random;

    private readonly int _min;
    private readonly int _max;

    private string _label;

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

        _label = description;
        _random = random ?? CryptoRandomSource.Instance;

        string numberOfDiceDefinition = match.Groups[1].Value;
        string numberOfSidesDefinition = match.Groups[2].Value;
        string bonusDefinition = match.Groups[3].Value;

        _numberOfDice = numberOfDiceDefinition.Length == 0 ? 1 : int.Parse(numberOfDiceDefinition, CultureInfo.InvariantCulture);
        _numberOfSides = int.Parse(numberOfSidesDefinition[1..], CultureInfo.InvariantCulture);
        _bonus = bonusDefinition.Length == 0 ? 0 : int.Parse(bonusDefinition, CultureInfo.InvariantCulture);

        _min = _numberOfDice + _bonus;
        _max = (_numberOfDice * _numberOfSides) + _bonus;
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
        var diceResult = new DiceResult { Base = 0, Bonus = 0 };

        for (int i = 0; i < _numberOfDice; i++)
        {
            diceResult.Base += _random.Next(1, _numberOfSides + 1);
        }

        diceResult.Bonus = _bonus;

        return diceResult;
    }

    /// <inheritdoc/>
    public string GetLabel()
    {
        return _label;
    }

    /// <inheritdoc/>
    public void SetLabel(string label)
    {
        _label = label;
    }

    /// <inheritdoc/>
    public int Max()
    {
        return _max;
    }

    /// <inheritdoc/>
    public int Min()
    {
        return _min;
    }

    [GeneratedRegex(NotationPattern)]
    private static partial Regex NotationRegex();
}

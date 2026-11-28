using System.Globalization;

namespace BB_RPG_DiceSet;

/// <summary>
/// A flat bonus (positive or zero) or penalty (negative) that always rolls the same value. Implements the <see cref="IRollable"/> interface
/// </summary>
public class Bonus : IRollable
{
    /// <summary>
    /// Create a bonus with a positive or Zero value and a penalty with negative value
    /// </summary>
    /// <param name="bonusValue">The value returned by every roll; negative for a penalty</param>
    public Bonus(int bonusValue)
    {
        Value = bonusValue;
        Label = string.Empty;
    }

    /// <summary>
    /// The value returned by every roll; negative for a penalty
    /// </summary>
    public int Value { get; }

    /// <inheritdoc/>
    /// <remarks>Defaults to an empty string</remarks>
    public string Label { get; set; }

    /// <inheritdoc/>
    public int Min => Value;

    /// <inheritdoc/>
    public int Max => Value;

    /// <inheritdoc/>
    public int Roll()
    {
        return Value;
    }

    /// <inheritdoc/>
    public DiceResult RollSeparate()
    {
        return new DiceResult(0, Roll());
    }

    /// <summary>
    /// Returns the bonus with its sign, such as "+2", "-3" or "+0"
    /// </summary>
    /// <returns>A <see cref="string"/> such as "+2"</returns>
    public override string ToString()
    {
        return Value.ToString("+0;-0;+0", CultureInfo.InvariantCulture);
    }
}

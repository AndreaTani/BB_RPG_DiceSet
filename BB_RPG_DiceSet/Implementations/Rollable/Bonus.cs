namespace BB_RPG_DiceSet;

/// <summary>
/// A flat bonus (positive or zero) or penalty (negative) that always rolls the same value. Implements the <see cref="IRollable"/> interface
/// </summary>
public class Bonus : IRollable
{
    private readonly int _bonusValue;
    private string _label;

    /// <summary>
    /// Create a bonus with a positive or Zero value and a penalty with negative value
    /// </summary>
    /// <param name="bonusValue">The value returned by every roll; negative for a penalty</param>
    public Bonus(int bonusValue)
    {
        _bonusValue = bonusValue;
        _label = string.Empty;
    }

    /// <inheritdoc/>
    public int Roll()
    {
        return _bonusValue;
    }

    /// <inheritdoc/>
    public DiceResult RollSeparate()
    {
        return new DiceResult { Base = 0, Bonus = Roll() };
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
        return _bonusValue;
    }

    /// <inheritdoc/>
    public int Min()
    {
        return _bonusValue;
    }
}

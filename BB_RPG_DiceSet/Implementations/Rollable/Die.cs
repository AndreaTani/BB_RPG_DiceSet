namespace BB_RPG_DiceSet;

/// <summary>
/// Models a generic game die, like a standard 6 sided die or a polyhedric die. Implements the <see cref="IRollable"/> interface
/// </summary>
public class Die : IRollable
{
    private readonly int _sides;
    private readonly IRandomSource _random;
    private string _label;

    /// <summary>
    /// Create a game die with a positive <see cref="int"/> number of sides
    /// </summary>
    /// <param name="sides">number of sides</param>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public Die(int sides, IRandomSource? random = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, 1);

        _sides = sides;
        _random = random ?? CryptoRandomSource.Instance;
        _label = $"D{sides}";
    }

    /// <inheritdoc/>
    public int Roll()
    {
        return _random.Next(1, _sides + 1);
    }

    /// <inheritdoc/>
    public DiceResult RollSeparate()
    {
        return new DiceResult { Base = Roll(), Bonus = 0 };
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
        return _sides;
    }

    /// <inheritdoc/>
    public int Min()
    {
        return 1;
    }
}

using System.Globalization;

namespace BB_RPG_DiceSet;

/// <summary>
/// Models a generic game die, like a standard 6 sided die or a polyhedric die. Implements the <see cref="IRollable"/> interface
/// </summary>
public class Die : IRollable
{
    private readonly IRandomSource _random;

    /// <summary>
    /// Create a game die with a positive <see cref="int"/> number of sides
    /// </summary>
    /// <param name="sides">number of sides</param>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public Die(int sides, IRandomSource? random = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, 1);

        Sides = sides;
        Label = string.Create(CultureInfo.InvariantCulture, $"D{sides}");
        _random = random ?? CryptoRandomSource.Instance;
    }

    /// <summary>
    /// The number of sides of the die
    /// </summary>
    public int Sides { get; }

    /// <inheritdoc/>
    /// <remarks>Defaults to "D" followed by the number of sides, such as "D20"</remarks>
    public string Label { get; set; }

    /// <inheritdoc/>
    public int Min => 1;

    /// <inheritdoc/>
    public int Max => Sides;

    /// <inheritdoc/>
    public int Roll()
    {
        return _random.Next(1, Sides + 1);
    }

    /// <inheritdoc/>
    public DiceResult RollSeparate()
    {
        return new DiceResult(Roll(), 0);
    }

    /// <summary>
    /// Returns the die in dice notation, such as "d20"
    /// </summary>
    /// <returns>A <see cref="string"/> such as "d20"</returns>
    public override string ToString()
    {
        return string.Create(CultureInfo.InvariantCulture, $"d{Sides}");
    }
}

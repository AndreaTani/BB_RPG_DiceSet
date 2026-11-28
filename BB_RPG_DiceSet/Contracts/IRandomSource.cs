using System.Diagnostics.CodeAnalysis;

namespace BB_RPG_DiceSet;

/// <summary>
/// A source of random integers used by dice to roll.
/// Use <see cref="CryptoRandomSource"/> (the default) for fair, unpredictable rolls,
/// <see cref="SeededRandomSource"/> to replay the same rolls from a seed,
/// or your own implementation (for example in tests).
/// </summary>
public interface IRandomSource
{
    /// <summary>
    /// Returns a random integer that is greater than or equal to <paramref name="minInclusive"/>
    /// and less than <paramref name="maxExclusive"/>
    /// </summary>
    /// <param name="minInclusive">The smallest value that can be returned</param>
    /// <param name="maxExclusive">One more than the largest value that can be returned; must be greater than <paramref name="minInclusive"/></param>
    /// <returns>An <see cref="int"/> in the range [<paramref name="minInclusive"/>, <paramref name="maxExclusive"/>)</returns>
    [SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Same name as System.Random.Next; only implementing it from Visual Basic needs [Next] in brackets")]
    int Next(int minInclusive, int maxExclusive);
}

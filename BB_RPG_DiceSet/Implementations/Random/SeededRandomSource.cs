namespace BB_RPG_DiceSet;

/// <summary>
/// An <see cref="IRandomSource"/> built from a seed: the same seed always gives the same sequence
/// of numbers, so rolls can be replayed (for example to repeat a game session or in tests).
/// <para>Not thread-safe: use one instance per thread or per game session.</para>
/// <para>Not for anything security-related: the sequence can be predicted from the seed.</para>
/// </summary>
/// <param name="seed">The seed that determines the sequence of numbers</param>
public sealed class SeededRandomSource(int seed) : IRandomSource
{
    private readonly Random _random = new(seed);

    /// <inheritdoc/>
    public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
}

using System.Security.Cryptography;

namespace BB_RPG_DiceSet;

/// <summary>
/// The default <see cref="IRandomSource"/>: uses the operating system's cryptographically secure
/// random number generator, so rolls are fair and cannot be predicted. Thread-safe: the single
/// <see cref="Instance"/> can be shared by every die
/// </summary>
public sealed class CryptoRandomSource : IRandomSource
{
    private CryptoRandomSource()
    {
    }

    /// <summary>
    /// The shared instance, used by dice when no random source is given
    /// </summary>
    public static CryptoRandomSource Instance { get; } = new();

    /// <inheritdoc/>
    public int Next(int minInclusive, int maxExclusive) => RandomNumberGenerator.GetInt32(minInclusive, maxExclusive);
}

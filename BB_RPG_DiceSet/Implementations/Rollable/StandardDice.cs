namespace BB_RPG_DiceSet;

/// <summary>
/// Standard four sided die
/// </summary>
public class D4 : Die
{
    /// <summary>
    /// Create a standard four sided die
    /// </summary>
    public D4() : base(4) { }

    /// <summary>
    /// Create a standard four sided die that rolls with the given random source
    /// </summary>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public D4(IRandomSource? random) : base(4, random) { }
}

/// <summary>
/// Standard six sided die
/// </summary>
public class D6 : Die
{
    /// <summary>
    /// Create a standard six sided die
    /// </summary>
    public D6() : base(6) { }

    /// <summary>
    /// Create a standard six sided die that rolls with the given random source
    /// </summary>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public D6(IRandomSource? random) : base(6, random) { }
}

/// <summary>
/// Standard eight sided die
/// </summary>
public class D8 : Die
{
    /// <summary>
    /// Create a standard eight sided die
    /// </summary>
    public D8() : base(8) { }

    /// <summary>
    /// Create a standard eight sided die that rolls with the given random source
    /// </summary>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public D8(IRandomSource? random) : base(8, random) { }
}

/// <summary>
/// Standard ten sided die
/// </summary>
public class D10 : Die
{
    /// <summary>
    /// Create a standard ten sided die
    /// </summary>
    public D10() : base(10) { }

    /// <summary>
    /// Create a standard ten sided die that rolls with the given random source
    /// </summary>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public D10(IRandomSource? random) : base(10, random) { }
}

/// <summary>
/// Standard twelve sided die
/// </summary>
public class D12 : Die
{
    /// <summary>
    /// Create a standard twelve sided die
    /// </summary>
    public D12() : base(12) { }

    /// <summary>
    /// Create a standard twelve sided die that rolls with the given random source
    /// </summary>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public D12(IRandomSource? random) : base(12, random) { }
}

/// <summary>
/// Standard twenty sided die
/// </summary>
public class D20 : Die
{
    /// <summary>
    /// Create a standard twenty sided die
    /// </summary>
    public D20() : base(20) { }

    /// <summary>
    /// Create a standard twenty sided die that rolls with the given random source
    /// </summary>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public D20(IRandomSource? random) : base(20, random) { }
}

/// <summary>
/// Standard one hundred sided (aka percentile) die
/// </summary>
public class D100 : Die
{
    /// <summary>
    /// Create a standard one hundred sided die
    /// </summary>
    public D100() : base(100) { }

    /// <summary>
    /// Create a standard one hundred sided die that rolls with the given random source
    /// </summary>
    /// <param name="random">The source of random numbers for the rolls; <see langword="null"/> uses <see cref="CryptoRandomSource.Instance"/></param>
    public D100(IRandomSource? random) : base(100, random) { }
}

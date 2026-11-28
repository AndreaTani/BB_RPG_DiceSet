namespace BB_RPG_DiceSet.Test;

/// <summary>
/// Test helper: an <see cref="IRandomSource"/> that returns the given values in order,
/// starting again from the first one after the last. A value outside the requested range
/// fails the test, so a test cannot feed a roll the real dice could never produce.
/// </summary>
internal sealed class SequenceRandom : IRandomSource
{
    private readonly int[] _values;
    private int _next;

    public SequenceRandom(params int[] values)
    {
        if (values.Length == 0)
        {
            throw new ArgumentException("At least one value is needed.", nameof(values));
        }

        _values = values;
    }

    public int Next(int minInclusive, int maxExclusive)
    {
        int value = _values[_next];
        _next = (_next + 1) % _values.Length;

        Assert.InRange(value, minInclusive, maxExclusive - 1);
        return value;
    }
}

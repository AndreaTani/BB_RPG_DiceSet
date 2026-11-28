namespace BB_RPG_DiceSet.Test.Samples;

/// <summary>
/// Sample <see cref="IModifier"/> (not part of the package): rolls twice and keeps the result with the
/// higher total, as in the "advantage" rule of many tabletop RPGs. On a tie the first result is kept.
/// </summary>
internal sealed class AdvantageModifier : IModifier
{
    public DiceResult Modify(IRollable rollable)
    {
        ArgumentNullException.ThrowIfNull(rollable);

        DiceResult first = rollable.RollSeparate();
        DiceResult second = rollable.RollSeparate();

        return second.Total > first.Total ? second : first;
    }
}

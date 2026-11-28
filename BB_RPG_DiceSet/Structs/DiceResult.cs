using System.Diagnostics.CodeAnalysis;

namespace BB_RPG_DiceSet;

/// <summary>
/// Struct <c>DiceResult</c> models the result from a dice set
/// <para>Base</para> models the dice roll part from the dice set description
/// <para>Bonus</para> models the bonus/penalty part from the dice set description
/// </summary>
public struct DiceResult
{
    /// <summary>
    /// The dice roll part of the result
    /// </summary>
    [SuppressMessage("Design", "CA1051:Do not declare visible instance fields", Justification = "Public API kept until the 2.0 API changes (steps 4-8)")]
    public int Base;

    /// <summary>
    /// The bonus/penalty part of the result
    /// </summary>
    [SuppressMessage("Design", "CA1051:Do not declare visible instance fields", Justification = "Public API kept until the 2.0 API changes (steps 4-8)")]
    public int Bonus;

    /// <summary>
    /// Returns the sum of the dice roll part and the bonus/penalty part from the dice set
    /// </summary>
    public readonly int Total => Base + Bonus;
}

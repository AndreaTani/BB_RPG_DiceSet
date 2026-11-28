namespace BB_RPG_DiceSet;

/// <summary>
/// The result of a roll, split into the dice part and the bonus/penalty part.
/// Two results are equal when both parts are equal
/// </summary>
/// <param name="Base">The dice roll part of the result</param>
/// <param name="Bonus">The bonus/penalty part of the result</param>
public readonly record struct DiceResult(int Base, int Bonus)
{
    /// <summary>
    /// The sum of the dice roll part and the bonus/penalty part
    /// </summary>
    public int Total => Base + Bonus;
}

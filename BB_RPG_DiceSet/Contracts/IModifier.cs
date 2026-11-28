namespace BB_RPG_DiceSet;

/// <summary>
/// Implement this interface to create game-specific ways to modify a roll, such as
/// advantage, disadvantage or character trait modifiers.
/// <para>A modifier returns a <see cref="DiceResult"/> rather than a plain number, so the dice part
/// (<see cref="DiceResult.Base"/>) and the bonus/penalty part (<see cref="DiceResult.Bonus"/>) stay separate
/// and callers can still tell them apart, for example to spot a natural 20.</para>
/// </summary>
public interface IModifier
{
    /// <summary>
    /// Roll <paramref name="rollable"/> and modify the result, as defined by the implementation
    /// (for example: roll twice and keep the higher result)
    /// </summary>
    /// <param name="rollable">The dice-like object to roll; it can be a die, a dice set, a bonus or a whole tray</param>
    /// <returns>The modified <see cref="DiceResult"/>, with its dice part and bonus/penalty part kept separate</returns>
    /// <exception cref="ArgumentNullException">Implementations should throw this when <paramref name="rollable"/> is <see langword="null"/></exception>
    DiceResult Modify(IRollable rollable);
}

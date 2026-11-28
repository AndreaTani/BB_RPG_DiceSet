namespace BB_RPG_DiceSet;

/// <summary>
/// Define a dice-like object that can be rolled
/// </summary>
public interface IRollable
{
    /// <summary>
    /// The label of the dice-like object. Can be used to identify the kind of dice-like object used,
    /// for what purpose or the damage type for certain RPG systems
    /// </summary>
    string Label { get; set; }

    /// <summary>
    /// The minimum number a roll of the dice-like object can return
    /// </summary>
    int Min { get; }

    /// <summary>
    /// The maximum number a roll of the dice-like object can return
    /// </summary>
    int Max { get; }

    /// <summary>
    /// Roll the dice-like object
    /// </summary>
    /// <returns>A <see cref="DiceResult"/> containing the base result and the bonus/penalty result</returns>
    DiceResult RollSeparate();

    /// <summary>
    /// Roll the dice-like object; every call on the same object can give a different result
    /// </summary>
    /// <returns>An <see cref="int"/> containing the total result of the roll</returns>
    int Roll();
}

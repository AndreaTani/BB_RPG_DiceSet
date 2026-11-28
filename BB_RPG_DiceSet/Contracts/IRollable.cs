namespace BB_RPG_DiceSet
{
    /// <summary>
    /// Define a dice-like Object that can be Rolled
    /// </summary>
    public interface IRollable
    {
        /// <summary>
        /// Roll the dice-like object, every time is called on the same object gives a different result
        /// </summary>
        /// <returns>An <see cref="int"/> containing the total result of the roll</returns>
        public int Roll();

        /// <summary>
        /// Roll the dice-like object
        /// </summary>
        /// <returns>A <see cref="DiceResult"/> struct containing the base result and the bonus/penalty result</returns>
        public DiceResult RollSeparate();

        /// <summary>
        /// Gets the label of the dice-like object
        /// </summary>
        /// <returns>A <see cref="string"/> containing the label of the dice-like object. Can be used to identify the kind of dice-like object used, for what purpose or the damage type for certain RPG systems</returns>
        public string GetLabel();

        /// <summary>
        /// Sets the label of the dice-like object
        /// </summary>
        /// <param name="label">The new label to be set for the dice-like object</param>
        public void SetLabel(string label);

        /// <summary>
        /// Gets the maximum number a dice-like object can return
        /// </summary>
        /// <returns><see cref="int"/></returns>
        public int Max();

        /// <summary>
        /// Gets the minimum number a dice-like object can return
        /// </summary>
        /// <returns><see cref="int"/></returns>
        public int Min();
    }
}

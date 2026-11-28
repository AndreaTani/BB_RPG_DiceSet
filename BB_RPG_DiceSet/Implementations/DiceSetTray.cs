namespace BB_RPG_DiceSet
{
    /// <summary>
    /// A group of <see cref="IRollable"/> objects (dice, dice sets, bonuses) that are rolled together
    /// </summary>
    public class DiceSetTray : List<IRollable>
    {
        /// <summary>
        /// Create an empty <c>DiceSetTray</c>
        /// </summary>
        public DiceSetTray()
        {
        }

        /// <summary>
        /// Create a <c>DiceSetTray</c> from a single <c>IRollable</c> item
        /// </summary>
        /// <param name="item">A single <c>IRollable</c> item</param>
        public DiceSetTray(IRollable item)
        {
            base.Add(item);
        }

        /// <summary>
        /// Create a <c>DiceSetTray</c> from a list of <c>IRollable</c> items
        /// </summary>
        /// <param name="list">A List of IRollable items. The items are copied, so later changes to <paramref name="list"/> do not affect the tray</param>
        public DiceSetTray(List<IRollable> list) : base(list)
        {
        }

        /// <summary>
        /// Add a <c>IRollable</c> item to the <c>DiceSetTray</c>
        /// </summary>
        /// <param name="rollable">A single IRollable item</param>
        public new void Add(IRollable rollable)
        {
            base.Add(rollable);
        }

        /// <summary>
        /// Add a list of <c>IRollable</c> items to the <c>DiceSetTray</c>
        /// </summary>
        /// <param name="list">A list of IRollable items</param>
        public void AddRange(List<IRollable> list)
        {
            base.AddRange(list);
        }

        /// <summary>
        /// Roll the <c>DiceSetTray</c>
        /// </summary>
        /// <returns>An <see cref="int"/> containing the total result of the roll</returns>
        public int Roll()
        {
            var result = RollSeparate();
            return result.Total;
        }

        /// <summary>
        /// Roll the <c>DiceSetTray</c>
        /// </summary>
        /// <returns>A <see cref="DiceResult"/> struct containing the base result and the bonus/penalty result</returns>
        public DiceResult RollSeparate()
        {
            int diceRoll = 0;
            int bonusRoll = 0;

            var result = RollTray();

            foreach (var item in result)
            {
                diceRoll += item.Base;
                bonusRoll += item.Bonus;
            }

            return new DiceResult() { Base = diceRoll, Bonus = bonusRoll };
        }

        /// <summary>
        /// Roll the <c>DiceSetTray</c>
        /// </summary>
        /// <returns>A list with one <see cref="DiceResult"/> for each dice-like object in the tray, in order, with their base and bonus/penalty results</returns>
        public List<DiceResult> RollTray()
        {
            var result = new List<DiceResult>();

            foreach (var item in this)
            {
                var resultItem = item.RollSeparate();
                result.Add(resultItem);
            }

            return result;
        }

        /// <summary>
        /// Gets the minimum number the tray can return (the sum of every item's minimum)
        /// </summary>
        /// <returns><see cref="int"/></returns>
        public int Min()
        {
            return this.Sum(t => t.Min());
        }

        /// <summary>
        /// Gets the maximum number the tray can return (the sum of every item's maximum)
        /// </summary>
        /// <returns><see cref="int"/></returns>
        public int Max()
        {
            return this.Sum(t => t.Max());
        }
    }
}

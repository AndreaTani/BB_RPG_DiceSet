using System.Collections;

namespace BB_RPG_DiceSet;

/// <summary>
/// A group of <see cref="IRollable"/> items (dice, dice sets, bonuses, even other trays) that are rolled together.
/// <para>The tray is itself an <see cref="IRollable"/>, so trays can be nested and passed to an <see cref="IModifier"/>.
/// Each item is rolled with its own random source.</para>
/// <para>Create one empty, from a collection, or with a collection initializer:
/// <c>new DiceSetTray { new D6(), new DiceSet("2d4"), new Bonus(2) }</c></para>
/// </summary>
public sealed class DiceSetTray : IRollable, IReadOnlyList<IRollable>
{
    private readonly List<IRollable> _items = [];

    /// <summary>
    /// Create an empty <c>DiceSetTray</c>
    /// </summary>
    public DiceSetTray()
    {
    }

    /// <summary>
    /// Create a <c>DiceSetTray</c> holding the given items, in order.
    /// The items are copied, so later changes to <paramref name="items"/> do not affect the tray
    /// </summary>
    /// <param name="items">The items to put in the tray</param>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or one of its items is <see langword="null"/></exception>
    /// <exception cref="ArgumentException">An item is a tray that contains this tray (see <see cref="Add(IRollable)"/>)</exception>
    public DiceSetTray(IEnumerable<IRollable> items)
    {
        AddRange(items);
    }

    /// <inheritdoc/>
    /// <remarks>Defaults to "Tray"</remarks>
    public string Label { get; set; } = "Tray";

    /// <summary>
    /// The number of items in the tray
    /// </summary>
    public int Count => _items.Count;

    /// <summary>
    /// The minimum number the tray can return: the sum of every item's <see cref="IRollable.Min"/>
    /// </summary>
    /// <remarks>This property hides LINQ's <c>Min()</c> extension methods on the tray, so <c>tray.Min(i =&gt; i.Max)</c>
    /// does not compile; use <c>tray.Select(i =&gt; i.Max).Min()</c> instead</remarks>
    public int Min => _items.Sum(item => item.Min);

    /// <summary>
    /// The maximum number the tray can return: the sum of every item's <see cref="IRollable.Max"/>
    /// </summary>
    /// <remarks>This property hides LINQ's <c>Max()</c> extension methods on the tray, so <c>tray.Max(i =&gt; i.Min)</c>
    /// does not compile; use <c>tray.Select(i =&gt; i.Min).Max()</c> instead</remarks>
    public int Max => _items.Sum(item => item.Max);

    /// <summary>
    /// Gets the item at the given position in the tray
    /// </summary>
    /// <param name="index">The zero-based position of the item</param>
    /// <returns>The <see cref="IRollable"/> item at <paramref name="index"/></returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative or not less than <see cref="Count"/></exception>
    public IRollable this[int index] => _items[index];

    /// <summary>
    /// Add an item to the end of the tray
    /// </summary>
    /// <param name="item">The item to add; it can be another tray</param>
    /// <exception cref="ArgumentNullException"><paramref name="item"/> is <see langword="null"/></exception>
    /// <exception cref="ArgumentException">Adding <paramref name="item"/> would create a cycle: it is this tray,
    /// or a tray that contains this tray at any depth</exception>
    public void Add(IRollable item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (ReferenceEquals(item, this) || (item is DiceSetTray tray && tray.ContainsNested(this)))
        {
            throw new ArgumentException("A tray cannot contain itself, directly or through a nested tray.", nameof(item));
        }

        _items.Add(item);
    }

    /// <summary>
    /// Add several items to the end of the tray, in order, with the same rules as <see cref="Add(IRollable)"/>
    /// </summary>
    /// <param name="items">The items to add</param>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or one of its items is <see langword="null"/></exception>
    /// <exception cref="ArgumentException">An item would create a cycle (see <see cref="Add(IRollable)"/>)</exception>
    public void AddRange(IEnumerable<IRollable> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        foreach (IRollable item in items)
        {
            Add(item);
        }
    }

    /// <summary>
    /// Remove the first occurrence of an item from the tray
    /// </summary>
    /// <param name="item">The item to remove</param>
    /// <returns><see langword="true"/> if the item was in the tray and was removed; otherwise <see langword="false"/></returns>
    public bool Remove(IRollable item)
    {
        return _items.Remove(item);
    }

    /// <summary>
    /// Remove every item from the tray
    /// </summary>
    public void Clear()
    {
        _items.Clear();
    }

    /// <inheritdoc/>
    public int Roll()
    {
        return RollSeparate().Total;
    }

    /// <summary>
    /// Roll every item in the tray
    /// </summary>
    /// <returns>A <see cref="DiceResult"/> whose base and bonus/penalty are the sums over every item's result</returns>
    public DiceResult RollSeparate()
    {
        int diceRoll = 0;
        int bonusRoll = 0;

        foreach (DiceResult result in RollTray())
        {
            diceRoll += result.Base;
            bonusRoll += result.Bonus;
        }

        return new DiceResult(diceRoll, bonusRoll);
    }

    /// <summary>
    /// Roll every item in the tray and keep the results apart
    /// </summary>
    /// <returns>One <see cref="DiceResult"/> for each item in the tray, in order</returns>
    public IReadOnlyList<DiceResult> RollTray()
    {
        var results = new List<DiceResult>(_items.Count);

        foreach (IRollable item in _items)
        {
            results.Add(item.RollSeparate());
        }

        return results;
    }

    /// <summary>
    /// Returns an enumerator over the items in the tray, in order
    /// </summary>
    /// <returns>An enumerator over the items</returns>
    public IEnumerator<IRollable> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>
    /// Returns the items of the tray in brackets, such as "[1d6, 3d10-4, +15]"; an empty tray gives "[]"
    /// and nested trays appear nested, such as "[d20, [d6, +2]]"
    /// </summary>
    /// <returns>A <see cref="string"/> such as "[1d6, 3d10-4, +15]"</returns>
    public override string ToString()
    {
        return "[" + string.Join(", ", _items.Select(item => item.ToString())) + "]";
    }

    // True if target is one of the items, or is inside a nested tray at any depth
    private bool ContainsNested(DiceSetTray target)
    {
        foreach (IRollable item in _items)
        {
            if (ReferenceEquals(item, target) || (item is DiceSetTray nested && nested.ContainsNested(target)))
            {
                return true;
            }
        }

        return false;
    }
}

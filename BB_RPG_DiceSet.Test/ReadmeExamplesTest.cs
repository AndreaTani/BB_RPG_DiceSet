namespace BB_RPG_DiceSet.Test;

// The code examples of README.md, so a change to the API cannot silently break them.
// KEEP IN SYNC WITH README.md: when you change an example there, change it here too (and the other way round).
// The code is the same as in the README; where an assertion needs exact values, a fixed
// SequenceRandom or SeededRandomSource is passed, and Console output is kept as in the README.
public class ReadmeExamplesTest
{
    [Fact]
    public void StandardAndCustomDice()
    {
        Die d20 = new D20();         // a classic twenty-sided die
        int result = d20.Roll();     // 1 to 20
        Console.WriteLine($"d20: {result}");

        var d32 = new Die(32);       // a custom die with 32 sides
        Console.WriteLine($"d32: {d32.Roll()}");

        Assert.InRange(result, 1, 20);
        Assert.Equal(32, d32.Max);
    }

    [Fact]
    public void DiceSetsAndDiceNotation()
    {
        // The constructor and Parse do the same thing
        var fireball = new DiceSet("8d6");
        var attack = DiceSet.Parse("1d20+5");
        Console.WriteLine($"Fireball: {fireball.Roll()}, attack: {attack.Roll()}");

        // TryParse never throws: use it for input typed by a user
        if (DiceSet.TryParse("3d10-4", out DiceSet? damage))
        {
            Console.WriteLine($"Damage: {damage.Roll()}");
        }

        // Invalid notation throws an ArgumentException that says why
        string? message = null;
        try
        {
            DiceSet.Parse("0d6");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            // The number of dice in '0d6' must be at least 1. (Parameter 'notation')
            message = ex.Message;
        }

        Assert.Equal(8, fireball.Min);
        Assert.Equal(25, attack.Max);
        Assert.NotNull(damage);
        Assert.Equal("The number of dice in '0d6' must be at least 1. (Parameter 'notation')", message);
        Assert.Equal(2 * 6 + 3, DiceSet.Parse("2D6 + 3").Max);
        Assert.False(DiceSet.TryParse("3d6x", out _));
        Assert.False(DiceSet.TryParse("hello d20 world", out _));
        Assert.False(DiceSet.TryParse("d0", out _));
    }

    [Fact]
    public void BonusesAndPenalties()
    {
        var strength = new Bonus(3);   // always rolls 3
        var curse = new Bonus(-2);     // a penalty, always rolls -2
        Console.WriteLine($"{strength.Roll()} and {curse.Roll()}");

        Assert.Equal(3, strength.Roll());
        Assert.Equal(-2, curse.Roll());
    }

    [Fact]
    public void RollResults()
    {
        // In the README: new DiceSet("1d20+5"); here the die is fed a natural 20
        DiceResult result = new DiceSet("1d20+5", new SequenceRandom(20)).RollSeparate();
        Console.WriteLine($"Dice: {result.Base}, bonus: {result.Bonus}, total: {result.Total}");

        bool natural20 = false;
        if (result.Base == 20)
        {
            Console.WriteLine("Natural 20!");
            natural20 = true;
        }

        var (dice, bonus) = result;  // deconstruction
        Console.WriteLine($"{dice} + {bonus}");

        Assert.True(natural20);
        Assert.Equal(new DiceResult(20, 5), result);
        Assert.Equal(25, result.Total);
        Assert.Equal(20, dice);
        Assert.Equal(5, bonus);
    }

    [Fact]
    public void LabelsMinimumMaximumAndNotation()
    {
        var damage = new DiceSet("2d6+3") { Label = "Sword damage" };
        Console.WriteLine($"{damage.Label}: {damage.Min} to {damage.Max}");  // Sword damage: 5 to 15

        Console.WriteLine(new D20().ToString());           // d20
        Console.WriteLine(new DiceSet("d20").ToString());  // 1d20
        Console.WriteLine(new Bonus(-3).ToString());       // -3
        Console.WriteLine($"{damage.Count} dice with {damage.Sides} sides, bonus {damage.Bonus}");

        Assert.Equal("Sword damage: 5 to 15", $"{damage.Label}: {damage.Min} to {damage.Max}");
        Assert.Equal("d20", new D20().ToString());
        Assert.Equal("1d20", new DiceSet("d20").ToString());
        Assert.Equal("-3", new Bonus(-3).ToString());
        Assert.Equal("2 dice with 6 sides, bonus 3", $"{damage.Count} dice with {damage.Sides} sides, bonus {damage.Bonus}");
    }

    [Fact]
    public void DiceTrays()
    {
        // For example a special damage with several dice types and a bonus
        // (in the README the dice use the default random source)
        var tray = new DiceSetTray
        {
            new D6(new SequenceRandom(4)),
            new DiceSet("3d10-4", new SequenceRandom(10, 2, 7)),
            new Bonus(15),
        };

        // Roll the entire tray for a total number
        Console.WriteLine($"Tray: {tray}, result: {tray.Roll()}");  // Tray: [d6, 3d10-4, +15], result: ...

        // Roll the tray for the dice result and the bonus result separately
        DiceResult separate = tray.RollSeparate();
        Console.WriteLine($"Base = {separate.Base}, Bonus = {separate.Bonus}");

        // Roll every item in the tray and get one result per item, in order
        var items = new List<DiceResult>();
        foreach (DiceResult item in tray.RollTray())
        {
            Console.WriteLine($"Item: Base = {item.Base}, Bonus = {item.Bonus}");
            items.Add(item);
        }

        // Trays can be nested, and LINQ works over the items
        var fullAttack = new DiceSetTray { new D20(), tray };
        Console.WriteLine($"{fullAttack} from {fullAttack.Min} to {fullAttack.Max}");
        Console.WriteLine($"Dice in the tray: {tray.OfType<Die>().Count()}");

        Assert.Equal("[d6, 3d10-4, +15]", tray.ToString());
        Assert.Equal(4 + 19 - 4 + 15, tray.Roll());
        Assert.Equal(new DiceResult(4 + 19, -4 + 15), separate);
        Assert.Equal([new DiceResult(4, 0), new DiceResult(19, -4), new DiceResult(0, 15)], items);
        Assert.Equal("[d20, [d6, 3d10-4, +15]]", fullAttack.ToString());
        Assert.Equal(1 + 1 + 3 - 4 + 15, fullAttack.Min);
        Assert.Equal(20 + 6 + 30 - 4 + 15, fullAttack.Max);
        Assert.Single(tray.OfType<Die>());
    }

    [Fact]
    public void RepeatableRollsWithASeed()
    {
        var first = new DiceSet("4d6", new SeededRandomSource(42));
        var second = new DiceSet("4d6", new SeededRandomSource(42));

        Console.WriteLine(first.Roll() == second.Roll());  // True: same seed, same rolls

        for (int i = 0; i < 10; i++)
        {
            Assert.Equal(first.Roll(), second.Roll());
        }
    }

    [Fact]
    public void ModifiersAnAdvantageExample()
    {
        // In the README: new DiceSet("1d20+5"); here the two rolls are fed 8 and 17
        DiceResult attack = new ReadmeAdvantageModifier().Modify(new DiceSet("1d20+5", new SequenceRandom(8, 17)));
        Console.WriteLine($"Attack with advantage: {attack.Total} (natural {attack.Base})");

        Assert.Equal(new DiceResult(17, 5), attack);
        Assert.Throws<ArgumentNullException>(() => new ReadmeAdvantageModifier().Modify(null!));
    }

    [Fact]
    public void MigrationExamples()
    {
        var die = new D20();
        var diceSet = new DiceSet("3d6+2");

        die.Label = "Attack";
        string label = die.Label;
        Assert.Equal("Attack", label);

        int range = diceSet.Max - diceSet.Min;
        Assert.Equal(15, range);

        var result = new DiceResult(7, 3);
        result = result with { Bonus = result.Bonus + 1 };
        Assert.Equal(new DiceResult(7, 4), result);

        string userInput = "3d6x";
        string? error = null;
        if (!DiceSet.TryParse(userInput, out DiceSet? dice))
        {
            error = $"'{userInput}' is not valid dice notation";
            Console.WriteLine(error);
        }

        Assert.Null(dice);
        Assert.Equal("'3d6x' is not valid dice notation", error);

        var tray = new DiceSetTray { new Die(6), new Bonus(2) };
        IReadOnlyList<DiceResult> results = tray.RollTray();
#pragma warning disable CA1859 // the README shows that a tray can be used as an IReadOnlyList<IRollable>
        IReadOnlyList<IRollable> items = tray;
#pragma warning restore CA1859
        Assert.Equal(2, results.Count);
        Assert.Equal(2, items.Count);
        Assert.Equal(6, tray.Select(i => i.Max).Max());

        DiceResult modified = new ReadmeMigratedModifier().Modify(new D20(new SequenceRandom(3, 11)));
        Assert.Equal(new DiceResult(11, 0), modified);

        Assert.Equal("d20", new D20().ToString());
        Assert.Equal("+2", new Bonus(2).ToString());
        Assert.Equal("2d6+3", new DiceSet("2d6+3").ToString());
        Assert.Equal("[d6, +2]", tray.ToString());
    }

    // The AdvantageModifier class from README.md (named differently here so it doesn't clash with Samples.AdvantageModifier)
    private sealed class ReadmeAdvantageModifier : IModifier
    {
        public DiceResult Modify(IRollable rollable)
        {
            ArgumentNullException.ThrowIfNull(rollable);

            DiceResult first = rollable.RollSeparate();
            DiceResult second = rollable.RollSeparate();

            return second.Total > first.Total ? second : first;  // on a tie, keep the first
        }
    }

    // The 2.0 IModifier example from the README migration guide
    private sealed class ReadmeMigratedModifier : IModifier
    {
        public DiceResult Modify(IRollable rollable)
        {
            DiceResult first = rollable.RollSeparate();
            DiceResult second = rollable.RollSeparate();
            return second.Total > first.Total ? second : first;
        }
    }
}

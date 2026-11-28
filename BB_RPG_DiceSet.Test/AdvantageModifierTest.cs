using BB_RPG_DiceSet.Test.Samples;

namespace BB_RPG_DiceSet.Test;

public class AdvantageModifierTest
{
    [Theory]
    [InlineData(5, 17, 17)]
    [InlineData(17, 5, 17)]
    [InlineData(9, 9, 9)]
    public void GivenTwoFedRollsOfADie_WhenModify_ThenReturnsTheHigher(int firstRoll, int secondRoll, int expected)
    {
        var d20 = new D20(new SequenceRandom(firstRoll, secondRoll));

        DiceResult result = new AdvantageModifier().Modify(d20);

        Assert.Equal(new DiceResult(expected, 0), result);
    }

    [Fact]
    public void GivenDiceSetWithBonus_WhenModify_ThenKeepsTheBaseAndBonusSplit()
    {
        var diceSet = new DiceSet("1d20+5", new SequenceRandom(7, 15));

        DiceResult result = new AdvantageModifier().Modify(diceSet);

        Assert.Equal(new DiceResult(15, 5), result);
    }

    [Fact]
    public void GivenTieOnTotalWithDifferentParts_WhenModify_ThenKeepsTheFirstResult()
    {
        // Same total (7), different split: the first result wins
        var rollable = new FixedResults(new DiceResult(5, 2), new DiceResult(6, 1));

        DiceResult result = new AdvantageModifier().Modify(rollable);

        Assert.Equal(new DiceResult(5, 2), result);
    }

    [Fact]
    public void GivenBonus_WhenModify_ThenReturnsTheBonus()
    {
        DiceResult result = new AdvantageModifier().Modify(new Bonus(-2));

        Assert.Equal(new DiceResult(0, -2), result);
    }

    [Fact]
    public void GivenNestedTray_WhenModify_ThenReturnsTheHigherTrayResult()
    {
        var inner = new DiceSetTray { new D6(new SequenceRandom(2, 6)), new Bonus(1) };
        var outer = new DiceSetTray { new D20(new SequenceRandom(10, 8)), inner, new Bonus(3) };

        // first: 10 + 2, bonus 1 + 3 = 16; second: 8 + 6, bonus 1 + 3 = 18
        DiceResult result = new AdvantageModifier().Modify(outer);

        Assert.Equal(new DiceResult(14, 4), result);
    }

    [Fact]
    public void GivenNull_WhenModify_ThenThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new AdvantageModifier().Modify(null!));
    }

    // Returns the given results in order, to test how a modifier picks between them
    private sealed class FixedResults(params DiceResult[] results) : IRollable
    {
        private int _next;

        public string Label { get; set; } = string.Empty;

        public int Min => results.Min(r => r.Total);

        public int Max => results.Max(r => r.Total);

        public DiceResult RollSeparate() => results[_next++ % results.Length];

        public int Roll() => RollSeparate().Total;
    }
}

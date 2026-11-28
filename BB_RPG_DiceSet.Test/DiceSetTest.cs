namespace BB_RPG_DiceSet.Test;

public class DiceSetTest
{
    [Theory]
    [InlineData("abrasferw")]
    [InlineData("10+5")]
    [InlineData("d")]
    [InlineData("d+")]
    [InlineData("d-")]
    [InlineData("d+-")]
    [InlineData("d-+")]
    public void GivenDiceSet_WhenDefinitionNotMatch_ThenThrowArgumentExceptionInConstructor(string definition)
    {
        Assert.Throws<ArgumentException>(() => _ = new DiceSet(definition));
    }

    [Theory]
    [InlineData("d20", 1, 20)]
    [InlineData("2d4+2", 4, 10)]
    [InlineData("3d10-4", -1, 26)]
    [InlineData("8d6", 8, 48)]
    [InlineData("15d1", 15, 15)]
    public void GivenDiceSet_WhenDefinitonIsValid_ThenReturnResultInRange(string definition, int min, int max)
    {
        // Given
        var diceSet = new DiceSet(definition);

        // When
        int result = diceSet.Roll();

        // Then
        Assert.InRange(result, min, max);
    }

    [Theory]
    [InlineData("2d6", 2, 12)]
    [InlineData("3d10-4", -1, 26)]
    [InlineData("4d4+3", 7, 19)]
    public void GivenDiceSet_WhenRolledManyTimes_ThenEveryResultStaysInRange(string definition, int min, int max)
    {
        // Regression test: RollSeparate used to keep adding to a shared field,
        // so results grew on every call on the same DiceSet.
        var diceSet = new DiceSet(definition);

        for (int i = 0; i < 10_000; i++)
        {
            Assert.InRange(diceSet.Roll(), min, max);
        }
    }

    [Fact]
    public void GivenDiceSet_WhenRollSeparateCalledManyTimes_ThenBaseAndBonusDoNotAccumulate()
    {
        var diceSet = new DiceSet("2d6+3");

        for (int i = 0; i < 10_000; i++)
        {
            DiceResult result = diceSet.RollSeparate();

            Assert.InRange(result.Base, 2, 12);
            Assert.Equal(3, result.Bonus);
        }
    }

    [Fact]
    public void GivenDiceSetWithFedRandom_WhenRollSeparate_ThenBaseIsTheSumOfTheFedRolls()
    {
        var diceSet = new DiceSet("2d4+2", new SequenceRandom(3, 1));

        DiceResult result = diceSet.RollSeparate();

        Assert.Equal(4, result.Base);
        Assert.Equal(2, result.Bonus);
        Assert.Equal(6, result.Total);
    }

    [Fact]
    public void GivenDiceSetWithFedRandom_WhenRolledTwice_ThenEachRollUsesTheNextValues()
    {
        var diceSet = new DiceSet("2d6-1", new SequenceRandom(6, 6, 1, 2));

        Assert.Equal(11, diceSet.Roll());
        Assert.Equal(2, diceSet.Roll());
    }

    [Theory]
    [InlineData("2d4+2", 2, 4, 2, 4, 10)]
    [InlineData("d20", 1, 20, 0, 1, 20)]
    [InlineData("3d10-4", 3, 10, -4, -1, 26)]
    [InlineData("8d6", 8, 6, 0, 8, 48)]
    public void GivenDiceSet_ThenCountSidesBonusMinAndMaxMatchTheNotation(string notation, int count, int sides, int bonus, int min, int max)
    {
        var diceSet = new DiceSet(notation);

        Assert.Equal(count, diceSet.Count);
        Assert.Equal(sides, diceSet.Sides);
        Assert.Equal(bonus, diceSet.Bonus);
        Assert.Equal(min, diceSet.Min);
        Assert.Equal(max, diceSet.Max);
    }

    [Theory]
    [InlineData("2d4+2", "2d4+2")]
    [InlineData("8d6", "8d6")]
    [InlineData("d20", "1d20")]
    [InlineData("1d20-1", "1d20-1")]
    [InlineData("2d6+0", "2d6")]
    [InlineData("3d10-4", "3d10-4")]
    public void GivenDiceSet_WhenToString_ThenReturnsNormalizedNotation(string notation, string expected)
    {
        Assert.Equal(expected, new DiceSet(notation).ToString());
    }

    [Fact]
    public void GivenDiceSet_ThenLabelDefaultsToTheDescriptionAndCanBeSet()
    {
        var diceSet = new DiceSet("d20");

        Assert.Equal("d20", diceSet.Label);

        diceSet.Label = "Fireball";
        Assert.Equal("Fireball", diceSet.Label);
    }
}

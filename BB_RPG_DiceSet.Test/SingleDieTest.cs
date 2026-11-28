namespace BB_RPG_DiceSet.Test;

public class SingleDieTest
{
    [Theory]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(10)]
    [InlineData(12)]
    [InlineData(20)]
    [InlineData(100)]
    public void GivenNewDie_WhenRoll_ThenResultBetween_1andDieSides(int sides)
    {
        // Given
        var die = new Die(sides);

        // When
        var result = die.Roll();

        // Then
        Assert.InRange(result, 1, sides);
    }

    [Theory]
    [InlineData(6, 1)]
    [InlineData(6, 6)]
    [InlineData(20, 13)]
    public void GivenDieWithFedRandom_WhenRoll_ThenReturnsTheFedValue(int sides, int fedValue)
    {
        var die = new Die(sides, new SequenceRandom(fedValue));

        Assert.Equal(fedValue, die.Roll());

        DiceResult result = die.RollSeparate();
        Assert.Equal(fedValue, result.Base);
        Assert.Equal(0, result.Bonus);
    }

    [Fact]
    public void GivenStandardDiceWithFedRandom_WhenRoll_ThenReturnTheirHighestFace()
    {
        Die[] dice =
        [
            new D4(new SequenceRandom(4)),
            new D6(new SequenceRandom(6)),
            new D8(new SequenceRandom(8)),
            new D10(new SequenceRandom(10)),
            new D12(new SequenceRandom(12)),
            new D20(new SequenceRandom(20)),
            new D100(new SequenceRandom(100)),
        ];

        foreach (Die die in dice)
        {
            Assert.Equal(die.Max, die.Roll());
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    [InlineData(20)]
    public void GivenDie_ThenSidesMinAndMaxMatchTheSides(int sides)
    {
        var die = new Die(sides);

        Assert.Equal(sides, die.Sides);
        Assert.Equal(1, die.Min);
        Assert.Equal(sides, die.Max);
    }

    [Fact]
    public void GivenDie_ThenLabelDefaultsToTheSidesAndCanBeSet()
    {
        var die = new D20();

        Assert.Equal("D20", die.Label);

        die.Label = "Attack";
        Assert.Equal("Attack", die.Label);
    }

    [Theory]
    [InlineData(4, "d4")]
    [InlineData(20, "d20")]
    [InlineData(100, "d100")]
    public void GivenDie_WhenToString_ThenReturnsDiceNotation(int sides, string expected)
    {
        Assert.Equal(expected, new Die(sides).ToString());
    }
}

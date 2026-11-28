namespace BB_RPG_DiceSet.Test;

public class DiceResultTest
{
    [Theory]
    [InlineData(7, 3, 10)]
    [InlineData(4, -5, -1)]
    [InlineData(0, 0, 0)]
    public void GivenDiceResult_ThenTotalIsBasePlusBonus(int baseRoll, int bonus, int expectedTotal)
    {
        var result = new DiceResult(baseRoll, bonus);

        Assert.Equal(baseRoll, result.Base);
        Assert.Equal(bonus, result.Bonus);
        Assert.Equal(expectedTotal, result.Total);
    }

    [Fact]
    public void GivenTwoResultsWithTheSameParts_ThenTheyAreEqual()
    {
        var first = new DiceResult(7, 3);
        var second = new DiceResult(7, 3);

        Assert.Equal(first, second);
        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void GivenTwoResultsWithTheSameTotalButDifferentParts_ThenTheyAreNotEqual()
    {
        var first = new DiceResult(7, 3);
        var second = new DiceResult(8, 2);

        Assert.Equal(first.Total, second.Total);
        Assert.NotEqual(first, second);
        Assert.True(first != second);
    }
}

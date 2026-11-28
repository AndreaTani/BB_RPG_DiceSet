namespace BB_RPG_DiceSet.Test;

public class BonusTest
{
    [Theory]
    [InlineData(2)]
    [InlineData(0)]
    [InlineData(-3)]
    public void GivenBonus_ThenValueMinMaxAndRollAreTheValue(int value)
    {
        var bonus = new Bonus(value);

        Assert.Equal(value, bonus.Value);
        Assert.Equal(value, bonus.Min);
        Assert.Equal(value, bonus.Max);
        Assert.Equal(value, bonus.Roll());
        Assert.Equal(new DiceResult(0, value), bonus.RollSeparate());
    }

    [Theory]
    [InlineData(2, "+2")]
    [InlineData(0, "+0")]
    [InlineData(-3, "-3")]
    public void GivenBonus_WhenToString_ThenReturnsTheSignedValue(int value, string expected)
    {
        Assert.Equal(expected, new Bonus(value).ToString());
    }

    [Fact]
    public void GivenBonus_ThenLabelDefaultsToEmptyAndCanBeSet()
    {
        var bonus = new Bonus(2);

        Assert.Equal(string.Empty, bonus.Label);

        bonus.Label = "Strength";
        Assert.Equal("Strength", bonus.Label);
    }
}

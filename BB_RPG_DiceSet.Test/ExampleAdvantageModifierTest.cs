namespace BB_RPG_DiceSet.Test;

public class ExampleAdvantageModifierTest
{
    [Theory]
    [InlineData(5, 17, 17)]
    [InlineData(17, 5, 17)]
    [InlineData(9, 9, 9)]
    public void GivenTwoFedRolls_WhenModify_ThenReturnsTheHigher(int firstRoll, int secondRoll, int expected)
    {
        var d20 = new D20(new SequenceRandom(firstRoll, secondRoll));
        var advantage = new ExampleAdvantageModifier();

        int result = advantage.Modify(d20);

        Assert.Equal(expected, result);
    }
}

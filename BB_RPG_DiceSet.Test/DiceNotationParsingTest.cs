namespace BB_RPG_DiceSet.Test;

public class DiceNotationParsingTest
{
    public static TheoryData<string, int, int, int, int, int> ValidNotations => new()
    {
        // notation, count, sides, bonus, min, max
        { "2D6", 2, 6, 0, 2, 12 },
        { " 2d6 + 3 ", 2, 6, 3, 5, 15 },
        { "d20", 1, 20, 0, 1, 20 },
        { "3d10-4", 3, 10, -4, -1, 26 },
        { "2d4+2", 2, 4, 2, 4, 10 },
        { "15d1", 15, 1, 0, 15, 15 },
        { "1d6 - 3", 1, 6, -3, -2, 3 },
        { "2147483647d1", int.MaxValue, 1, 0, int.MaxValue, int.MaxValue },
    };

    public static TheoryData<string, string> InvalidNotations => new()
    {
        // notation, part of the expected message
        { "hello d20 world", "is not valid dice notation" },
        { "3d6x", "is not valid dice notation" },
        { "d", "is not valid dice notation" },
        { "1d6+-3", "is not valid dice notation" },
        { "", "is not valid dice notation" },
        { "   ", "is not valid dice notation" },
        { "10+5", "is not valid dice notation" },
        { "2d6+", "is not valid dice notation" },
        { "0d6", "number of dice" },
        { "d0", "number of sides" },
        { "99999999999d6", "number of dice" },
        { "d99999999999", "number of sides" },
        { "1d6+99999999999", "bonus" },
        { "2d2147483647", "would not fit in an int" },
        { "1d2147483647+1", "would not fit in an int" },
        { "2147483647d1+1", "would not fit in an int" },
    };

    public static TheoryData<string> RoundTripNotations => new()
    {
        "2d4+2", "d20", " 3D10 - 4 ", "8d6", "2d6+0", "1d100-1",
    };

    [Theory]
    [MemberData(nameof(ValidNotations))]
    public void GivenValidNotation_WhenParsed_ThenValuesMatch(string notation, int count, int sides, int bonus, int min, int max)
    {
        var diceSet = DiceSet.Parse(notation);

        Assert.Equal(count, diceSet.Count);
        Assert.Equal(sides, diceSet.Sides);
        Assert.Equal(bonus, diceSet.Bonus);
        Assert.Equal(min, diceSet.Min);
        Assert.Equal(max, diceSet.Max);
        Assert.Equal(notation, diceSet.Label);
    }

    [Theory]
    [MemberData(nameof(ValidNotations))]
    public void GivenValidNotation_WhenConstructed_ThenValuesMatch(string notation, int count, int sides, int bonus, int min, int max)
    {
        var diceSet = new DiceSet(notation);

        Assert.Equal(count, diceSet.Count);
        Assert.Equal(sides, diceSet.Sides);
        Assert.Equal(bonus, diceSet.Bonus);
        Assert.Equal(min, diceSet.Min);
        Assert.Equal(max, diceSet.Max);
    }

    [Theory]
    [MemberData(nameof(ValidNotations))]
    public void GivenValidNotation_WhenTryParse_ThenReturnsTrueAndTheDiceSet(string notation, int count, int sides, int bonus, int min, int max)
    {
        bool parsed = DiceSet.TryParse(notation, out DiceSet? diceSet);

        Assert.True(parsed);
        Assert.NotNull(diceSet);
        Assert.Equal(count, diceSet.Count);
        Assert.Equal(sides, diceSet.Sides);
        Assert.Equal(bonus, diceSet.Bonus);
        Assert.Equal(min, diceSet.Min);
        Assert.Equal(max, diceSet.Max);
    }

    [Theory]
    [MemberData(nameof(InvalidNotations))]
    public void GivenInvalidNotation_WhenParsed_ThenThrowsArgumentExceptionThatSaysWhy(string notation, string expectedMessagePart)
    {
        var exception = Assert.Throws<ArgumentException>(() => DiceSet.Parse(notation));

        Assert.Equal("notation", exception.ParamName);
        Assert.Contains(expectedMessagePart, exception.Message, StringComparison.Ordinal);
        Assert.Contains($"'{notation}'", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(InvalidNotations))]
    public void GivenInvalidNotation_WhenConstructed_ThenThrowsArgumentExceptionThatSaysWhy(string notation, string expectedMessagePart)
    {
        var exception = Assert.Throws<ArgumentException>(() => _ = new DiceSet(notation));

        Assert.Equal("description", exception.ParamName);
        Assert.Contains(expectedMessagePart, exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(InvalidNotations))]
    public void GivenInvalidNotation_WhenTryParse_ThenReturnsFalseAndNull(string notation, string expectedMessagePart)
    {
        _ = expectedMessagePart;

        bool parsed = DiceSet.TryParse(notation, out DiceSet? diceSet);

        Assert.False(parsed);
        Assert.Null(diceSet);
    }

    [Fact]
    public void GivenNull_WhenParsedOrConstructed_ThenThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => DiceSet.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => _ = new DiceSet(null!));
    }

    [Fact]
    public void GivenNull_WhenTryParse_ThenReturnsFalseWithoutThrowing()
    {
        bool parsed = DiceSet.TryParse(null, out DiceSet? diceSet);

        Assert.False(parsed);
        Assert.Null(diceSet);
    }

    [Fact]
    public void GivenParseWithFedRandom_WhenRolled_ThenRollsAreExact()
    {
        var diceSet = DiceSet.Parse(" 2D6 + 3 ", new SequenceRandom(4, 5));

        Assert.Equal(new DiceResult(9, 3), diceSet.RollSeparate());
    }

    [Fact]
    public void GivenTryParseWithFedRandom_WhenRolled_ThenRollsAreExact()
    {
        Assert.True(DiceSet.TryParse("3d10-4", out DiceSet? diceSet, new SequenceRandom(10, 1, 7)));

        Assert.Equal(14, diceSet.Roll());
    }

    [Theory]
    [MemberData(nameof(RoundTripNotations))]
    public void GivenDiceSet_WhenToStringIsParsed_ThenValuesAreTheSame(string notation)
    {
        var original = DiceSet.Parse(notation);

        var roundTripped = DiceSet.Parse(original.ToString());

        Assert.Equal(original.Count, roundTripped.Count);
        Assert.Equal(original.Sides, roundTripped.Sides);
        Assert.Equal(original.Bonus, roundTripped.Bonus);
    }
}

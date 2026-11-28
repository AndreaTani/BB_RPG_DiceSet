using FluentAssertions;

namespace BB_RPG_DiceSet.Test
{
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
            Action a = () => new DiceSet(definition);

            a.Should().Throw<ArgumentException>();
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
            result.Should().BeInRange(min, max);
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
                diceSet.Roll().Should().BeInRange(min, max);
            }
        }

        [Fact]
        public void GivenDiceSet_WhenRollSeparateCalledManyTimes_ThenBaseAndBonusDoNotAccumulate()
        {
            var diceSet = new DiceSet("2d6+3");

            for (int i = 0; i < 10_000; i++)
            {
                DiceResult result = diceSet.RollSeparate();

                result.Base.Should().BeInRange(2, 12);
                result.Bonus.Should().Be(3);
            }
        }
    }
}

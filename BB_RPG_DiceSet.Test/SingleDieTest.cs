namespace BB_RPG_DiceSet.Test
{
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
    }
}

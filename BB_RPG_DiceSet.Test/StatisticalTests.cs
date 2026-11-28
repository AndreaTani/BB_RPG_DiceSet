namespace BB_RPG_DiceSet.Test
{
    // Chi-square goodness-of-fit tests for the standard dice.
    // Each run rolls the die 1,000 times per face and compares the counts with a uniform
    // distribution at alpha = 0.001, so a correct RNG fails about 1 run in 1,000 per die.
    // A rare failure on its own is expected; repeated failures point to a real bias.
    public class StatisticalTests
    {
        private const int RollsPerFace = 1_000;

        public static TheoryData<int, double> StandardDice => new()
        {
            // sides, chi-square critical value for alpha 0.001 and (sides - 1) degrees of freedom
            { 4, 16.27 },
            { 6, 20.52 },
            { 8, 24.32 },
            { 10, 27.88 },
            { 12, 31.26 },
            { 20, 43.82 },
            { 100, 148.23 },
        };

        [Theory]
        [MemberData(nameof(StandardDice))]
        [Trait("Category", "Statistical")]
        public void GivenStandardDie_WhenRolledManyTimes_ThenDistributionPassesChiSquareTest(int sides, double criticalValue)
        {
            // Given
            Die die = CreateStandardDie(sides);
            int rolls = sides * RollsPerFace;
            var counts = new int[sides + 1];

            // When
            for (int i = 0; i < rolls; i++)
            {
                int result = die.Roll();
                Assert.InRange(result, 1, sides);
                counts[result]++;
            }

            // Then
            double expected = RollsPerFace;
            double chiSquare = 0;
            for (int face = 1; face <= sides; face++)
            {
                double difference = counts[face] - expected;
                chiSquare += difference * difference / expected;
            }

            Assert.True(chiSquare < criticalValue,
                $"D{sides}: chi-square {chiSquare:F2} is not below the critical value {criticalValue} (alpha 0.001, {sides - 1} degrees of freedom).");
        }

        private static Die CreateStandardDie(int sides) => sides switch
        {
            4 => new D4(),
            6 => new D6(),
            8 => new D8(),
            10 => new D10(),
            12 => new D12(),
            20 => new D20(),
            100 => new D100(),
            _ => throw new ArgumentOutOfRangeException(nameof(sides)),
        };
    }
}

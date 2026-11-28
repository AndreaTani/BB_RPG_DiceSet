namespace BB_RPG_DiceSet.Test;

public class RandomSourceTest
{
    [Fact]
    public void GivenSameSeed_WhenTwoSourcesGenerate_ThenSequencesAreEqual()
    {
        int[] first = Generate(new SeededRandomSource(42), 100);
        int[] second = Generate(new SeededRandomSource(42), 100);

        Assert.Equal(first, second);
    }

    [Fact]
    public void GivenDifferentSeeds_WhenTwoSourcesGenerate_ThenSequencesDiffer()
    {
        int[] first = Generate(new SeededRandomSource(1), 100);
        int[] second = Generate(new SeededRandomSource(2), 100);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void GivenSameSeed_WhenTwoDiceSetsRoll_ThenRollsAreReplayed()
    {
        var first = new DiceSet("3d6+1", new SeededRandomSource(7));
        var second = new DiceSet("3d6+1", new SeededRandomSource(7));

        for (int i = 0; i < 100; i++)
        {
            Assert.Equal(first.Roll(), second.Roll());
        }
    }

    [Fact]
    public void GivenCryptoInstance_WhenNextCalled_ThenValuesStayInRange()
    {
        var random = CryptoRandomSource.Instance;

        for (int i = 0; i < 10_000; i++)
        {
            Assert.InRange(random.Next(1, 7), 1, 6);
        }
    }

    [Fact]
    public void GivenCryptoInstance_ThenItIsASingleton()
    {
        Assert.Same(CryptoRandomSource.Instance, CryptoRandomSource.Instance);
    }

    [Fact]
    public void GivenNullRandomSource_WhenDiceRoll_ThenCryptoDefaultRollsInRange()
    {
        var die = new Die(20, null);
        var standardDie = new D6(null);
        var diceSet = new DiceSet("2d8+1", null);

        for (int i = 0; i < 1_000; i++)
        {
            Assert.InRange(die.Roll(), 1, 20);
            Assert.InRange(standardDie.Roll(), 1, 6);
            Assert.InRange(diceSet.Roll(), 3, 17);
        }
    }

    private static int[] Generate(SeededRandomSource random, int count)
    {
        var values = new int[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = random.Next(1, 101);
        }

        return values;
    }
}

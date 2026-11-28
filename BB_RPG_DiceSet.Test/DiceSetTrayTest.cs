namespace BB_RPG_DiceSet.Test;

public class DiceSetTrayTest
{
    [Theory]
    [InlineData(typeof(Die), 4, typeof(Bonus), 2, 3, 6)]  // Expected Min and Max are the last two arguments
    [InlineData(typeof(DiceSet), "2d6", typeof(Bonus), -3, -1, 9)]  // Expected Min and Max are the last two arguments
    [InlineData(typeof(Die), 4, typeof(DiceSet), "2d6", typeof(Bonus), -3, 0, 13)]  // Expected Min and Max are the last two arguments
    public void Test_GetMinRoll_AndGetMaxRoll_ForRollableCollection(params object[] rollableData)
    {
        // Arrange
        List<IRollable> rollables = CreateRollableCollectionFromInlineData(rollableData);

        // Get expected values directly from the last two arguments (assuming they are int)
        int expectedMin = (int)rollableData[rollableData.Length - 2];
        int expectedMax = (int)rollableData[rollableData.Length - 1];

        // Act
        int minRoll = rollables.Sum(r => r.Min());
        int maxRoll = rollables.Sum(r => r.Max());

        // Assert
        Assert.Equal(expectedMin, minRoll);
        Assert.Equal(expectedMax, maxRoll);
    }

    [Fact]
    public void GivenEmptyTray_WhenItemsAdded_ThenCountAndEnumerationSeeThem()
    {
        var die = new Die(6);
        var bonus = new Bonus(2);
        var tray = new DiceSetTray();

        tray.Add(die);
        tray.Add(bonus);

        Assert.Equal(2, tray.Count);
        Assert.Equal(new IRollable[] { die, bonus }, tray);
        Assert.Equal(2, tray.ToList().Count);
    }

    [Fact]
    public void GivenTrayFromSingleItem_ThenCountIsOne()
    {
        var die = new Die(6);

        var tray = new DiceSetTray(die);

        Assert.Single(tray);
        Assert.Same(die, tray[0]);
    }

    [Fact]
    public void GivenTray_WhenAddRangeCalled_ThenAllItemsAreInTheTray()
    {
        var tray = new DiceSetTray(new Die(4));

        tray.AddRange(new List<IRollable> { new DiceSet("2d6"), new Bonus(3) });

        Assert.Equal(3, tray.Count);
        Assert.Equal(1 + 2 + 3, tray.Min());
        Assert.Equal(4 + 12 + 3, tray.Max());
    }

    [Fact]
    public void GivenTrayUsedAsList_WhenItemAddedThroughBaseReference_ThenTrayRollsIt()
    {
        var tray = new DiceSetTray();
        List<IRollable> asList = tray;

        // List<T>.Add, not the DiceSetTray.Add that hides it
        asList.Add(new Bonus(5));

        Assert.Single(tray);
        Assert.Equal(5, tray.Roll());
        Assert.Single(tray.RollTray());
        Assert.Equal(5, tray.Min());
        Assert.Equal(5, tray.Max());
    }

    [Fact]
    public void GivenTrayFromList_WhenCallerChangesTheirList_ThenTrayIsNotAffected()
    {
        var source = new List<IRollable> { new Bonus(1), new Bonus(2) };
        var tray = new DiceSetTray(source);

        source.Add(new Bonus(100));
        tray.Add(new Bonus(10));

        Assert.Equal(3, tray.Count);
        Assert.Equal(13, tray.Roll());
        Assert.Equal(3, source.Count);
    }

    [Fact]
    public void GivenTrayWithDiceAndBonuses_WhenRolled_ThenResultsMatchTheItems()
    {
        var tray = new DiceSetTray();
        tray.Add(new Die(6));
        tray.Add(new DiceSet("3d10-4"));
        tray.Add(new Bonus(15));

        for (int i = 0; i < 1_000; i++)
        {
            Assert.InRange(tray.Roll(), tray.Min(), tray.Max());

            DiceResult separate = tray.RollSeparate();
            Assert.InRange(separate.Base, 1 + 3, 6 + 30);
            Assert.Equal(-4 + 15, separate.Bonus);

            Assert.Equal(3, tray.RollTray().Count);
        }
    }

    private static List<IRollable> CreateRollableCollectionFromInlineData(object[] rollableData)
    {
        var rollables = new List<IRollable>();
        foreach (object data in rollableData)
        {
            if (data is Type type)
            {
                if (type == typeof(Die))
                {
                    int sides = (int)rollableData[Array.IndexOf(rollableData, type) + 1];
                    rollables.Add(new Die(sides));
                }
                else if (type == typeof(DiceSet))
                {
                    string description = (string)rollableData[Array.IndexOf(rollableData, type) + 1];
                    rollables.Add(new DiceSet(description));
                }
                else if (type == typeof(Bonus))
                {
                    int bonusValue = (int)rollableData[Array.IndexOf(rollableData, type) + 1];
                    rollables.Add(new Bonus(bonusValue));
                }
            }
        }
        return rollables;
    }

    [Fact]
    public void GivenTrayWithFedRandom_WhenRolled_ThenResultsAreTheSumOfTheItems()
    {
        var tray = new DiceSetTray();
        tray.Add(new D6(new SequenceRandom(5)));
        tray.Add(new DiceSet("3d10-4", new SequenceRandom(10, 2, 7)));
        tray.Add(new Bonus(15));

        List<DiceResult> results = tray.RollTray();
        Assert.Equal(3, results.Count);
        Assert.Equal(5, results[0].Base);
        Assert.Equal(19, results[1].Base);
        Assert.Equal(-4, results[1].Bonus);
        Assert.Equal(15, results[2].Bonus);

        DiceResult separate = tray.RollSeparate();
        Assert.Equal(5 + 19, separate.Base);
        Assert.Equal(-4 + 15, separate.Bonus);
        Assert.Equal(5 + 19 - 4 + 15, tray.Roll());
    }
}

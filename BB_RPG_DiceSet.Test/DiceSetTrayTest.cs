using BB_RPG_DiceSet.Test.Samples;

namespace BB_RPG_DiceSet.Test;

public class DiceSetTrayTest
{
    public static TheoryData<int[], string[], int, int, int> TrayItems => new()
    {
        // die sides, dice set notations, bonus, expected min, expected max
        { [4], [], 2, 3, 6 },
        { [], ["2d6"], -3, -1, 9 },
        { [4], ["2d6"], -3, 0, 13 },
    };

    [Theory]
    [MemberData(nameof(TrayItems))]
    public void GivenTrayItems_WhenMinAndMaxComputed_ThenTheyAreTheSumOfTheItems(int[] dieSides, string[] diceSets, int bonus, int expectedMin, int expectedMax)
    {
        // Given
        var tray = new DiceSetTray();
        foreach (int sides in dieSides)
        {
            tray.Add(new Die(sides));
        }

        foreach (string notation in diceSets)
        {
            tray.Add(new DiceSet(notation));
        }

        tray.Add(new Bonus(bonus));

        // When
        int min = tray.Min;
        int max = tray.Max;

        // Then
        Assert.Equal(expectedMin, min);
        Assert.Equal(expectedMax, max);
    }

    [Fact]
    public void GivenEmptyTray_ThenItHasNoItemsAndRollsZero()
    {
        var tray = new DiceSetTray();

        Assert.Empty(tray);
        Assert.Equal(0, tray.Min);
        Assert.Equal(0, tray.Max);
        Assert.Equal(new DiceResult(0, 0), tray.RollSeparate());
        Assert.Empty(tray.RollTray());
        Assert.Equal("[]", tray.ToString());
    }

    [Fact]
    public void GivenEmptyTray_WhenItemsAdded_ThenCountIndexerAndEnumerationSeeThem()
    {
        var die = new Die(6);
        var bonus = new Bonus(2);
        var tray = new DiceSetTray();

        tray.Add(die);
        tray.Add(bonus);

        Assert.Equal(2, tray.Count);
        Assert.Same(die, tray[0]);
        Assert.Same(bonus, tray[1]);
        Assert.Equal(new IRollable[] { die, bonus }, tray);

        var seen = new List<IRollable>();
        foreach (IRollable item in tray)
        {
            seen.Add(item);
        }

        Assert.Equal(new IRollable[] { die, bonus }, seen);
    }

    [Fact]
    public void GivenTray_WhenIndexOutOfRange_ThenThrows()
    {
        var tray = new DiceSetTray { new D6() };

        Assert.Throws<ArgumentOutOfRangeException>(() => tray[1]);
    }

    [Fact]
    public void GivenTray_WhenQueriedWithLinq_ThenItWorksOverTheItems()
    {
        var tray = new DiceSetTray { new D6(), new DiceSet("2d8"), new D20(), new Bonus(3) };

        Assert.Equal(6 + 16 + 20 + 3, tray.Select(item => item.Max).Sum());
        Assert.Equal(2, tray.OfType<Die>().Count());
        Assert.Equal(20, tray.Select(item => item.Max).Max());
        Assert.Single(tray.OfType<Bonus>());
    }

    [Fact]
    public void GivenCollectionInitializer_ThenTrayHoldsTheItemsInOrder()
    {
        var tray = new DiceSetTray { new D4(), new DiceSet("2d6"), new Bonus(3) };

        Assert.Equal(3, tray.Count);
        Assert.Equal(1 + 2 + 3, tray.Min);
        Assert.Equal(4 + 12 + 3, tray.Max);
        Assert.Equal("[d4, 2d6, +3]", tray.ToString());
    }

    [Fact]
    public void GivenTray_WhenAddRangeCalled_ThenAllItemsAreInTheTray()
    {
        var tray = new DiceSetTray { new Die(4) };

        tray.AddRange([new DiceSet("2d6"), new Bonus(3)]);

        Assert.Equal(3, tray.Count);
        Assert.Equal(1 + 2 + 3, tray.Min);
        Assert.Equal(4 + 12 + 3, tray.Max);
    }

    [Fact]
    public void GivenTray_WhenItemRemoved_ThenItIsNoLongerRolled()
    {
        var bonus = new Bonus(5);
        var tray = new DiceSetTray { new Bonus(1), bonus };

        Assert.True(tray.Remove(bonus));
        Assert.False(tray.Remove(bonus));

        Assert.Single(tray);
        Assert.Equal(1, tray.Roll());
    }

    [Fact]
    public void GivenTray_WhenCleared_ThenItIsEmpty()
    {
        var tray = new DiceSetTray { new D6(), new Bonus(2) };

        tray.Clear();

        Assert.Empty(tray);
        Assert.Equal(0, tray.Roll());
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
    public void GivenNullItemOrNullCollection_ThenThrowsArgumentNullException()
    {
        var tray = new DiceSetTray();

        Assert.Throws<ArgumentNullException>(() => tray.Add(null!));
        Assert.Throws<ArgumentNullException>(() => tray.AddRange(null!));
        Assert.Throws<ArgumentNullException>(() => tray.AddRange([new D6(), null!]));
        Assert.Throws<ArgumentNullException>(() => _ = new DiceSetTray(null!));
    }

    [Fact]
    public void GivenTray_WhenAddedToItself_ThenThrowsArgumentException()
    {
        var tray = new DiceSetTray { new D6() };

        var exception = Assert.Throws<ArgumentException>(() => tray.Add(tray));

        Assert.Equal("item", exception.ParamName);
        Assert.Single(tray);
    }

    [Fact]
    public void GivenNestedTrays_WhenOuterAddedToInner_ThenThrowsArgumentException()
    {
        var inner = new DiceSetTray { new D6() };
        var middle = new DiceSetTray { inner };
        var outer = new DiceSetTray { middle };

        Assert.Throws<ArgumentException>(() => inner.Add(outer));
        Assert.Throws<ArgumentException>(() => inner.AddRange([new Bonus(1), middle]));
        Assert.Throws<ArgumentException>(() => middle.Add(outer));

        // The same tray twice side by side is not a cycle
        outer.Add(inner);
        Assert.Equal(2, outer.Count);
    }

    [Fact]
    public void GivenNestedTrayWithFedRandom_WhenRolled_ThenResultsAreExact()
    {
        var inner = new DiceSetTray { new D6(new SequenceRandom(4)), new Bonus(2) };
        var outer = new DiceSetTray { new D20(new SequenceRandom(17)), inner, new Bonus(-1) };

        Assert.Equal(1 + 1 + 2 - 1, outer.Min);
        Assert.Equal(20 + 6 + 2 - 1, outer.Max);

        IReadOnlyList<DiceResult> results = outer.RollTray();
        Assert.Equal([new DiceResult(17, 0), new DiceResult(4, 2), new DiceResult(0, -1)], results);

        Assert.Equal(new DiceResult(17 + 4, 2 - 1), outer.RollSeparate());
        Assert.Equal(17 + 4 + 2 - 1, outer.Roll());
        Assert.Equal("[d20, [d6, +2], -1]", outer.ToString());
    }

    [Fact]
    public void GivenTrayWithFedRandom_WhenRolled_ThenResultsAreTheSumOfTheItems()
    {
        var tray = new DiceSetTray
        {
            new D6(new SequenceRandom(5)),
            new DiceSet("3d10-4", new SequenceRandom(10, 2, 7)),
            new Bonus(15),
        };

        IReadOnlyList<DiceResult> results = tray.RollTray();
        Assert.Equal(3, results.Count);
        Assert.Equal(new DiceResult(5, 0), results[0]);
        Assert.Equal(new DiceResult(19, -4), results[1]);
        Assert.Equal(new DiceResult(0, 15), results[2]);

        DiceResult separate = tray.RollSeparate();
        Assert.Equal(5 + 19, separate.Base);
        Assert.Equal(-4 + 15, separate.Bonus);
        Assert.Equal(5 + 19 - 4 + 15, tray.Roll());
        Assert.Equal("[d6, 3d10-4, +15]", tray.ToString());
    }

    [Fact]
    public void GivenTrayWithDiceAndBonuses_WhenRolled_ThenResultsMatchTheItems()
    {
        // Regression test from 1.2.2: every item added to the tray is rolled
        var tray = new DiceSetTray();
        tray.Add(new Die(6));
        tray.Add(new DiceSet("3d10-4"));
        tray.Add(new Bonus(15));

        for (int i = 0; i < 1_000; i++)
        {
            Assert.InRange(tray.Roll(), tray.Min, tray.Max);

            DiceResult separate = tray.RollSeparate();
            Assert.InRange(separate.Base, 1 + 3, 6 + 30);
            Assert.Equal(-4 + 15, separate.Bonus);

            Assert.Equal(3, tray.RollTray().Count);
        }
    }

    [Fact]
    public void GivenTrayAsRollable_WhenUsedWithAdvantage_ThenReturnsTheHigherTotal()
    {
        var tray = new DiceSetTray { new D20(new SequenceRandom(8, 15)), new Bonus(2) };
        IRollable rollable = tray;

        DiceResult result = new AdvantageModifier().Modify(rollable);

        Assert.Equal(new DiceResult(15, 2), result);
    }

    [Fact]
    public void GivenTray_ThenLabelDefaultsToTrayAndCanBeSet()
    {
        var tray = new DiceSetTray();

        Assert.Equal("Tray", tray.Label);

        tray.Label = "Fireball damage";
        Assert.Equal("Fireball damage", tray.Label);
    }
}

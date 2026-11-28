using FluentAssertions;

namespace BB_RPG_DiceSet.Test
{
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

            tray.Count.Should().Be(2);
            tray.Should().Equal(die, bonus);
            tray.ToList().Should().HaveCount(2);
        }

        [Fact]
        public void GivenTrayFromSingleItem_ThenCountIsOne()
        {
            var die = new Die(6);

            var tray = new DiceSetTray(die);

            tray.Count.Should().Be(1);
            tray[0].Should().BeSameAs(die);
        }

        [Fact]
        public void GivenTray_WhenAddRangeCalled_ThenAllItemsAreInTheTray()
        {
            var tray = new DiceSetTray(new Die(4));

            tray.AddRange(new List<IRollable> { new DiceSet("2d6"), new Bonus(3) });

            tray.Count.Should().Be(3);
            tray.Min().Should().Be(1 + 2 + 3);
            tray.Max().Should().Be(4 + 12 + 3);
        }

        [Fact]
        public void GivenTrayUsedAsList_WhenItemAddedThroughBaseReference_ThenTrayRollsIt()
        {
            var tray = new DiceSetTray();
            List<IRollable> asList = tray;

            // List<T>.Add, not the DiceSetTray.Add that hides it
            asList.Add(new Bonus(5));

            tray.Count.Should().Be(1);
            tray.Roll().Should().Be(5);
            tray.RollTray().Should().HaveCount(1);
            tray.Min().Should().Be(5);
            tray.Max().Should().Be(5);
        }

        [Fact]
        public void GivenTrayFromList_WhenCallerChangesTheirList_ThenTrayIsNotAffected()
        {
            var source = new List<IRollable> { new Bonus(1), new Bonus(2) };
            var tray = new DiceSetTray(source);

            source.Add(new Bonus(100));
            tray.Add(new Bonus(10));

            tray.Count.Should().Be(3);
            tray.Roll().Should().Be(13);
            source.Should().HaveCount(3);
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
                tray.Roll().Should().BeInRange(tray.Min(), tray.Max());

                DiceResult separate = tray.RollSeparate();
                separate.Base.Should().BeInRange(1 + 3, 6 + 30);
                separate.Bonus.Should().Be(-4 + 15);

                tray.RollTray().Should().HaveCount(3);
            }
        }

        private List<IRollable> CreateRollableCollectionFromInlineData(object[] rollableData)
        {
            List<IRollable> rollables = new List<IRollable>();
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
    }
}
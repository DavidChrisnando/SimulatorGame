using System.Collections.Generic;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Which parts of the village are open, and the garden on the path behind the hotel.</summary>
    public sealed class VillageRuleTests
    {
        private const int Morning = 9 * 60 + 30;

        private EconomyValues values;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.GardenPortions = 2;
            values.GardenDays = 3;
        }

        /// <summary>An open hotel that sells breakfast.</summary>
        private HotelGame Open(int stars, int day = 2, int foods = 5, int harvestDay = 0, int minuteOfDay = Morning)
        {
            var game = new HotelGame(values, () => 0.3);
            game.AddTestMoney(5000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(6);
            Assert.IsTrue(game.BuyBreakfastDisplay());
            SaveData save = game.ToSave();
            save.stars = stars;
            save.foods = foods;
            save.harvestDay = harvestDay;
            return At(save, day, minuteOfDay);
        }

        private HotelGame At(SaveData save, int day, int minuteOfDay = Morning)
        {
            save.minute = GameClock.StartOfDay(day) + minuteOfDay;
            save.plannedDay = day;
            save.visitors.Clear();
            Assert.IsNull(save.FindProblem());
            return new HotelGame(values, () => 0.3, save);
        }

        [Test]
        public void ThePathOpensWithTheFirstStarAndTheRestIsStillToCome()
        {
            HotelGame game = Open(0);
            Assert.IsTrue(game.IsAreaOpen(VillageArea.Street));
            Assert.IsFalse(game.IsAreaOpen(VillageArea.PathBehind));
            Assert.AreEqual(VillageArea.PathBehind, game.NextArea);
            Assert.IsFalse(game.IsGardenerThere);
            Assert.IsFalse(game.Harvest());

            game = Open(3);
            Assert.IsTrue(game.IsAreaOpen(VillageArea.PathBehind));
            Assert.IsNull(game.NextArea);
            Assert.IsFalse(game.IsAreaOpen(VillageArea.Fields), "Nothing opens that isn't there.");
            Assert.IsFalse(HotelGame.IsMade(VillageArea.Fields));
        }

        [Test]
        public void ChildrenPlayOnTheSquareUntilDarkAndTheCartsStayLonger()
        {
            Assert.IsFalse(Open(0).IsAreaOpen(VillageArea.Square));
            Assert.IsFalse(Open(0).AreChildrenOnSquare);
            foreach ((int minute, bool children, bool carts) in new[] { (8 * 60 - 1, false, false), (8 * 60, true, true), (18 * 60 - 1, true, true), (18 * 60, false, true), (21 * 60, false, false) })
            {
                HotelGame game = Open(1, minuteOfDay: minute);
                Assert.AreEqual(children, game.AreChildrenOnSquare, "The children at minute " + minute);
                Assert.AreEqual(carts, game.AreSquareCartsOpen, "The carts at minute " + minute);
            }
        }

        [Test]
        public void TheMarketOpensWithTheFirstStarAndIsBusyInTheMorning()
        {
            Assert.IsFalse(Open(0).IsAreaOpen(VillageArea.Market));
            Assert.AreEqual(0f, Open(0).MarketCrowd);
            Assert.IsTrue(Open(1).IsAreaOpen(VillageArea.Market));
            foreach ((int minute, float crowd) in new[] { (4 * 60 + 59, 0f), (5 * 60, 1f), (8 * 60 + 59, 1f), (9 * 60, 0.5f), (12 * 60 - 1, 0.5f), (12 * 60, 0.1f), (17 * 60 - 1, 0.1f), (17 * 60, 0f), (20 * 60, 0f) })
            {
                Assert.AreEqual(crowd, Open(1, minuteOfDay: minute).MarketCrowd, "At minute " + minute);
                Assert.AreEqual(crowd > 0f, Open(1, minuteOfDay: minute).IsMarketOpen, "The sellers at minute " + minute);
            }
            Assert.IsTrue(Open(1, minuteOfDay: 21 * 60 - 1).AreMarketWarungsOpen);
            Assert.IsFalse(Open(1, minuteOfDay: 21 * 60).AreMarketWarungsOpen);
            Assert.IsFalse(Open(0).AreMarketWarungsOpen);
        }

        [Test]
        public void AHarvestBringsFoodAndNoMoneyAndGrowsBackInThreeDays()
        {
            HotelGame game = Open(1);
            long balance = game.Wallet.Balance;
            var told = new List<int>();
            game.Harvested += told.Add;
            Assert.AreEqual(3, game.GardenStage);
            Assert.IsTrue(game.Harvest());
            Assert.AreEqual(7, game.Stock.AmountOf(StockItem.Food));
            Assert.AreEqual(balance, game.Wallet.Balance);
            CollectionAssert.AreEqual(new[] { 2 }, told);
            Assert.IsFalse(game.CanHarvest);
            Assert.AreEqual(1, game.GardenStage);
            Assert.AreEqual(3, game.DaysUntilHarvest);

            game = At(game.ToSave(), 4);
            Assert.AreEqual(2, game.GardenStage);
            Assert.AreEqual(1, game.DaysUntilHarvest);
            Assert.IsFalse(game.CanHarvest);
            Assert.IsTrue(At(game.ToSave(), 5).CanHarvest);
        }

        [Test]
        public void AFullStorageLeavesTheGardenRipe()
        {
            Assert.AreEqual(1, Open(1, foods: values.SmallStorage - 1).HarvestPortions);
            HotelGame game = Open(1, foods: values.SmallStorage);
            Assert.IsFalse(game.Harvest());
            Assert.AreEqual(3, game.GardenStage);
        }

        [Test]
        public void NobodyHarvestsAtNight()
        {
            Assert.IsFalse(Open(1, minuteOfDay: 5 * 60).CanHarvest);
            Assert.IsFalse(Open(1, minuteOfDay: 18 * 60).CanHarvest);
            Assert.IsTrue(Open(1, minuteOfDay: 17 * 60).CanHarvest);
        }
    }
}

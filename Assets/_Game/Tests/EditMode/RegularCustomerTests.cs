using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class RegularCustomerTests
    {
        private const int BuSri = 0;
        private const int Wholesaler = 1;

        private EconomyValues values;
        private HotelGame game;

        /// <summary>A hotel with two rooms and a breakfast display at level 4, on day 2 at 12.00.</summary>
        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(5000000);
            game.TidyLand();
            for (int i = 0; i < 4; i++)
            {
                if (i == 1) game.OpenBusiness();
                Room room = game.Rooms[i == 0 ? 0 : 1];
                game.StartBuilding(room);
                game.FinishBuilding(room);
            }
            game.AddTestStays(8);
            game.BuyBreakfastDisplay();
        }

        private void ReachLevelFour()
        {
            game.AddTestStays(4);
            Assert.AreEqual(4, game.Level);
        }

        private void GoTo(int day, int hour) => game.PassTime(GameClock.StartOfDay(day) + hour * 60 - game.Clock.Minute);

        [Test]
        public void ItIsOfferedFromLevelFour()
        {
            Assert.IsFalse(game.BecomeRegular(BuSri));
            ReachLevelFour();
            Assert.IsFalse(game.BecomeRegular(2), "There is no third supplier.");
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.BecomeRegular(BuSri));
            Assert.AreEqual(before, game.Wallet.Balance, "It is free.");
        }

        [Test]
        public void TheWholesalerIsCheaperForRegulars()
        {
            ReachLevelFour();
            Assert.AreEqual(12000, game.Stock.OrderCost(StockItem.Soap, Wholesaler));
            long gain = game.CookedBreakfastGain;
            game.BecomeRegular(Wholesaler);
            Assert.AreEqual(9600, game.Stock.OrderCost(StockItem.Soap, Wholesaler));
            Assert.AreEqual(4000, game.Stock.OrderCost(StockItem.Soap, BuSri), "Only one supplier gives something.");
            Assert.AreEqual(gain + 1100, game.CookedBreakfastGain);
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, Wholesaler));
            Assert.AreEqual(before - 9600, game.Wallet.Balance);
        }

        [Test]
        public void BuSriIsFasterAndAsksLessForBreakfast()
        {
            ReachLevelFour();
            Assert.AreEqual(6000, game.BreakfastGain);
            game.BecomeRegular(BuSri);
            Assert.AreEqual(7000, game.BreakfastGain);
            Assert.AreEqual(game.Clock.Minute + 20, game.Stock.DueAt(BuSri, game.Clock.Minute));
            GoTo(2, 12);
            int sold = game.Mornings[game.Mornings.Count - 1].buyers;
            Assert.Greater(sold, 0);
            Assert.AreEqual(sold * 8000, game.SummaryOf(2).FoodCost);
        }

        [Test]
        public void TheChoiceStaysForAWeekAndIsSaved()
        {
            ReachLevelFour();
            game.BecomeRegular(BuSri);
            Assert.AreEqual(8, game.RegularUntil);
            game = new HotelGame(values, () => 0.5, game.ToSave());
            Assert.AreEqual(BuSri, game.Stock.Regular);
            GoTo(7, 12);
            Assert.IsFalse(game.BecomeRegular(Wholesaler));
            GoTo(8, 1);
            Assert.IsFalse(game.BecomeRegular(BuSri), "Already a regular there.");
            Assert.IsTrue(game.BecomeRegular(Wholesaler));
        }

        [Test]
        public void OlderSavesHaveNoRegularSupplier()
        {
            game = new HotelGame(values, () => 0.5, new SaveData { rooms = game.ToSave().rooms, minute = game.Clock.Minute, balance = 1000 });
            Assert.AreEqual(-1, game.Stock.Regular);
        }
    }
}

using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class AdTests
    {
        private EconomyValues values;
        private HotelGame game;

        /// <summary>A hotel that already uses the storage, on day 1, without visitors.</summary>
        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.InterestPercent = 100; // The bank is an easy way to earn an exact amount.
            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(5000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(8);
        }

        private void GoTo(int day, int hour) => game.PassTime(GameClock.StartOfDay(day) + hour * 60 - game.Clock.Minute);

        [Test]
        public void TheBonusIsHalfOfTheProfitOncePerDay()
        {
            game.Deposit();
            GoTo(4, 0); // Day 3 earned 100.000.
            Assert.AreEqual(100000, game.SummaryOf(3).Profit);
            Assert.AreEqual(50000, game.AdBonus);
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.ClaimAdBonus());
            Assert.AreEqual(before + 50000, game.Wallet.Balance);
            Assert.AreEqual(0, game.AdBonus);
            Assert.IsFalse(game.ClaimAdBonus());

            game = new HotelGame(values, () => 0.5, game.ToSave());
            Assert.IsFalse(game.ClaimAdBonus(), "Loading the game doesn't bring the offer back.");
            Assert.AreEqual(50000, game.SummaryOf(4).AdBonus);
            Assert.AreEqual(100000, game.SummaryOf(4).Profit, "The bonus is not profit, so it can't grow by itself.");
        }

        [Test]
        public void TheBonusHasALimitAndNeedsProfit()
        {
            GoTo(2, 0);
            Assert.AreEqual(0, game.AdBonus);
            for (int i = 0; i < 5; i++) game.Deposit();
            GoTo(5, 0); // Day 4 got the interest for day 3.
            Assert.AreEqual(100000, game.AdBonus, "Half of 500.000 is more than the limit.");
        }

        [Test]
        public void AnAdFinishesDeliveriesThreeTimesADay()
        {
            GoTo(2, 12);
            Assert.IsFalse(game.CanSpeedUp, "There is nothing to wait for.");
            for (int left = 3; left > 0; left--)
            {
                Assert.AreEqual(left, game.AdSpeedUpsLeft);
                int before = game.Stock.AmountOf(StockItem.Soap);
                Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 0));
                Assert.IsTrue(game.SpeedUp());
                Assert.AreEqual(before + 2, game.Stock.AmountOf(StockItem.Soap));
                Assert.AreEqual(0, game.Stock.OnTheWay(StockItem.Soap));
            }
            game.OrderSupplies(StockItem.Paper, 0);
            game = new HotelGame(values, () => 0.5, game.ToSave());
            Assert.IsFalse(game.SpeedUp(), "Loading the game doesn't bring more.");
            GoTo(3, 0);
            Assert.AreEqual(3, game.AdSpeedUpsLeft);
        }

        [Test]
        public void AnAdFinishesTheLaundry()
        {
            GoTo(2, 12);
            SaveData save = game.ToSave();
            save.dirtySheets = 3;
            game = new HotelGame(values, () => 0.5, save);
            game.StartWashing();
            for (int i = 0; i < 60 && !game.Laundry.IsRunning; i++) game.PassTime(1);
            Assert.AreEqual(3, game.Laundry.InMachine);
            int before = game.Stock.AmountOf(StockItem.Sheet);
            Assert.IsTrue(game.SpeedUp());
            Assert.AreEqual(before + 3, game.Stock.AmountOf(StockItem.Sheet));
        }

        [Test]
        public void WithoutAdsThereAreNoOffers()
        {
            values.OffersAds = false;
            game.Deposit();
            game.OrderSupplies(StockItem.Soap, 0);
            Assert.IsFalse(game.CanSpeedUp);
            GoTo(4, 0);
            Assert.AreEqual(0, game.AdBonus);
        }
    }
}

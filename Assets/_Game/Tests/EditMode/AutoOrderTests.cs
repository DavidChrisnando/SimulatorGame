using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class AutoOrderTests
    {
        private EconomyValues values;
        private HotelGame game;

        /// <summary>A hotel with two rooms at level 4.</summary>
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
            Assert.IsFalse(game.SetAutoOrder(true), "Not from the start.");
            game.AddTestStays(12);
        }

        private void Reload(Action<SaveData> change)
        {
            SaveData save = game.ToSave();
            change(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private void GoTo(int day, int hour) => game.PassTime(GameClock.StartOfDay(day) + hour * 60 - game.Clock.Minute);

        [Test]
        public void NothingIsOrderedUntilThePlayerTurnsItOn()
        {
            Reload(save => save.sheets = save.soaps = save.papers = 0);
            GoTo(2, 21);
            Assert.IsEmpty(game.Stock.Orders);
        }

        [Test]
        public void OnlyWhatIsNearlyGoneIsOrderedAndOnlyOnce()
        {
            Reload(save =>
            {
                save.sheets = 5;
                save.soaps = 1;
                save.papers = 5;
            });
            Assert.IsTrue(game.SetAutoOrder(true));
            Assert.IsFalse(game.SetAutoOrder(true));
            Reload(save => { });
            Assert.IsTrue(game.OrdersAutomatically);
            int orders = 0;
            long cost = 0, before = game.Wallet.Balance;
            game.SuppliesAutoOrdered += (count, paid) => { orders += count; cost += paid; };
            GoTo(1, 21);
            SupplyOrder order = game.Stock.Orders.Single();
            Assert.AreEqual(StockItem.Soap, order.item, "No breakfast and no terrace, so no food and no drinks.");
            Assert.AreEqual(1, orders);
            Assert.AreEqual(before - cost, game.Wallet.Balance);
            Assert.AreEqual(game.Stock.LowestPriceOf(StockItem.Soap) * order.quantity, cost);
            GoTo(4, 21);
            Assert.AreEqual(1, game.Stock.Orders.Count);
            Assert.AreEqual(1 + order.quantity, game.Stock.AmountOf(StockItem.Soap));
        }

        [Test]
        public void FoodAndDrinksAreOrderedOnceTheyAreSold()
        {
            Assert.IsTrue(game.BuyBreakfastDisplay());
            Assert.IsTrue(game.BuyCanopy());
            game.SetAutoOrder(true);
            Reload(save => save.foods = save.drinks = 0);
            GoTo(1, 21);
            CollectionAssert.IsSubsetOf(new[] { StockItem.Food, StockItem.Drink }, game.Stock.Orders.Select(order => order.item).ToList());
            GoTo(12, 12);
            foreach (StockItem item in Enum.GetValues(typeof(StockItem))) Assert.LessOrEqual(game.Stock.AmountOf(item) + game.Stock.OnTheWay(item), game.StorageSpace);
        }

        [Test]
        public void TheWagesOfTomorrowAreNotSpent()
        {
            game.SetAutoOrder(true);
            game.HireCleaner();
            Reload(save =>
            {
                save.soaps = 0;
                save.sheets = save.papers = 5;
                long keep = values.CleanerWage + 1000;
                save.transactions.Add(new Transaction { id = save.transactions.Max(item => item.id) + 1, minute = save.minute, amount = keep - save.balance, kind = TransactionKind.TestMoney });
                save.balance = keep;
                save.cleanerPaidDay = 1; // So the wage of today is no question.
            });
            int waits = 0;
            game.AutoOrderWaits += () => waits++;
            GoTo(1, 21);
            Assert.IsEmpty(game.Stock.Orders);
            Assert.AreEqual(1, waits);
        }
    }
}

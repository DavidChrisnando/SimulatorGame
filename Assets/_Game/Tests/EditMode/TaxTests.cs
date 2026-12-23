using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class TaxTests
    {
        private EconomyValues values;
        private HotelGame game;
        private List<int> news;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.ReviewsBeforeRatingCounts = 1000; // A good rating would bring visitors.
        }

        /// <summary>An open hotel on day 1. Nobody comes by themselves.</summary>
        private void OpenHotel(bool withRoomTwo = true)
        {
            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(5000000);
            game.TidyLand();
            for (int i = 0; i < (withRoomTwo ? 4 : 1); i++)
            {
                if (i == 1) game.OpenBusiness();
                Room room = game.Rooms[i == 0 ? 0 : 1];
                game.StartBuilding(room);
                game.FinishBuilding(room);
            }
            game.OpenBusiness();
            game.AddTestStays(5);
            Listen();
        }

        private void Listen()
        {
            news = new List<int>();
            game.TaxAnnounced += news.Add;
        }

        private void GoTo(int day, int hour) => game.PassTime(GameClock.StartOfDay(day) + hour * 60 - game.Clock.Minute);

        /// <summary>Continues the game as if a room was paid on this day, and with this much money left.</summary>
        private void AddRoomPayment(int day, long amount, long balance)
        {
            SaveData save = game.ToSave();
            int id = save.transactions.Max(item => item.id);
            save.transactions.Add(new Transaction { id = id + 1, minute = GameClock.StartOfDay(day), amount = amount, kind = TransactionKind.RoomPayment, roomNumber = 1 });
            long now = save.transactions.Sum(item => item.amount);
            save.transactions.Add(new Transaction { id = id + 2, minute = save.minute, amount = balance - now, kind = TransactionKind.TestMoney });
            save.balance = balance;
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            Listen();
        }

        private long TaxOn(int day) => game.SummaryOf(day).TaxCost;

        [Test]
        public void ItStartsOnAMondayTwoWeeksAfterRoomTwo()
        {
            OpenHotel();
            GoTo(2, 0);
            Assert.AreEqual(22, game.FirstTaxDay);
            Assert.AreEqual("Senin", new[] { "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu", "Minggu" }[(game.FirstTaxDay - 1) % 7]);
            GoTo(21, 23);
            CollectionAssert.AreEqual(new[] { 7, 1 }, news);
            Assert.IsFalse(game.Wallet.Transactions.Any(item => item.kind == TransactionKind.Tax));
        }

        [Test]
        public void ItTakesFivePercentOfTheRoomsOfTheWeekBefore()
        {
            OpenHotel();
            GoTo(21, 12);
            AddRoomPayment(14, 9000000, 1000000); // Eight days before the tax, so it doesn't count.
            AddRoomPayment(15, 500000, 1000000);
            AddRoomPayment(21, 250000, 1000000);
            long paid = 0;
            game.TaxPaid += amount => paid = amount;
            GoTo(22, 12);
            Assert.AreEqual(37000, paid, "5% of 750.000, in whole thousands.");
            Assert.AreEqual(37000, TaxOn(22));
            Assert.AreEqual(-37000, game.SummaryOf(22).Profit);
            Assert.AreEqual(963000, game.Wallet.Balance);

            game = new HotelGame(values, () => 0.5, game.ToSave());
            GoTo(28, 12);
            Assert.AreEqual(963000, game.Wallet.Balance, "Once a week, also after loading.");
        }

        [Test]
        public void ItNeverTakesMoreThanThereIs()
        {
            OpenHotel();
            GoTo(21, 12);
            AddRoomPayment(20, 1000000, 12000);
            GoTo(22, 12);
            Assert.AreEqual(0, game.Wallet.Balance);
            GoTo(23, 12);
            Assert.AreEqual(0, game.Wallet.Balance, "Nothing is owed afterwards.");
        }

        [Test]
        public void LewatiStopsForTheNewsAndCanGoOn()
        {
            OpenHotel();
            foreach (int day in new[] { 15, 21 })
            {
                GoTo(day, 9);
                Assert.IsTrue(game.StartSkipping());
                game.PassTime(300);
                Assert.AreEqual(GameClock.StartOfDay(day) + 9 * 60 + 30, game.Clock.Minute, "It stops at the news.");
                Assert.IsFalse(game.IsSkipping);
                Assert.IsTrue(game.CanSkip, "So the button is there again.");
            }
        }

        [Test]
        public void WithOneRoomThereIsNoTax()
        {
            OpenHotel(false);
            GoTo(40, 12);
            Assert.AreEqual(0, game.FirstTaxDay);
            Assert.IsEmpty(news);
        }

        [Test]
        public void OneNumberTurnsItOff()
        {
            values.TaxPercent = 0;
            OpenHotel();
            GoTo(21, 12);
            AddRoomPayment(20, 1000000, 1000000);
            GoTo(30, 12);
            Assert.IsEmpty(news);
            Assert.AreEqual(1000000, game.Wallet.Balance);
        }

        [Test]
        public void AnOlderSaveWithRoomTwoHearsAboutItFirst()
        {
            OpenHotel();
            GoTo(50, 12);
            SaveData save = game.ToSave();
            save.firstTaxDay = 0;
            game = new HotelGame(values, () => 0.5, save);
            Listen();
            GoTo(51, 0);
            Assert.GreaterOrEqual(game.FirstTaxDay, 65);
            GoTo(game.FirstTaxDay, 0);
            CollectionAssert.AreEqual(new[] { 7, 1 }, news);
        }
    }
}

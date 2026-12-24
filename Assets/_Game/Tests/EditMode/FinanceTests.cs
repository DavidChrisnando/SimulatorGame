using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The numbers on the finance page: a week added up, the wages of a day and the tax that is coming.</summary>
    public sealed class FinanceTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.Helpers = new[] { new HelperValues { role = HelperRole.Receptionist, wage = 25000, roomsNeeded = 2 } };
            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(5000000);
            game.TidyLand();
            Build(1);
            game.OpenBusiness();
        }

        private void Build(int number)
        {
            Room room = game.Rooms[number - 1];
            while (Loop.Goes(!room.IsBuilt))
            {
                Assert.IsTrue(game.StartBuilding(room));
                game.FinishBuilding(room);
            }
        }

        private void GoTo(int day, int hour, int minute = 0) => game.PassTime(GameClock.StartOfDay(day) + hour * 60 + minute - game.Clock.Minute);

        private void Add(int day, long amount, TransactionKind kind)
        {
            SaveData save = game.ToSave();
            save.transactions.Add(new Transaction { id = save.transactions.Max(item => item.id) + 1, minute = GameClock.StartOfDay(day), amount = amount, kind = kind });
            save.balance += amount;
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        [Test]
        public void AWeekIsTheSumOfItsDays()
        {
            GoTo(10, 12);
            Add(3, 1000000, TransactionKind.RoomPayment); // Eight days ago, so not in this week.
            Add(4, 100000, TransactionKind.RoomPayment);
            Add(5, -15000, TransactionKind.Wage);
            Add(6, -8000, TransactionKind.Supplies);
            Add(8, 5000, TransactionKind.Tip);
            Add(8, -350000, TransactionKind.Mattress);
            Add(10, -4000, TransactionKind.Tax);
            DaySummary week = game.LastDays(7);
            Assert.AreEqual(105000, week.Income);
            Assert.AreEqual(15000, week.WageCost);
            Assert.AreEqual(12000, week.OtherCosts);
            Assert.AreEqual(78000, week.Profit, "A mattress is a purchase, not a loss.");
            Assert.AreEqual(week.Income - week.WageCost - week.OtherCosts, week.Profit);
            Assert.AreEqual(week.Profit, Enumerable.Range(4, 7).Sum(day => game.SummaryOf(day).Profit));
        }

        [Test]
        public void InTheFirstDaysTheWeekIsShorter()
        {
            GoTo(2, 12);
            Add(1, 75000, TransactionKind.RoomPayment);
            Assert.AreEqual(75000, game.LastDays(7).Profit);
        }

        [Test]
        public void WagesAreThoseOfEveryoneWhoIsHired()
        {
            Build(2);
            game.AddTestStays(12);
            Assert.AreEqual(0, game.DailyWages);
            Assert.IsTrue(game.HireCleaner());
            Assert.IsTrue(game.Hire(HelperRole.Receptionist));
            Assert.AreEqual(game.CleanerWage + 25000, game.DailyWages);
            game.DismissCleaner();
            Assert.AreEqual(25000, game.DailyWages);
        }

        [Test]
        public void TheExpectedTaxIsWhatIsPaidOnThatDay()
        {
            Assert.AreEqual(0, game.NextTaxDay, "No tax before Kamar 2.");
            Build(2);
            GoTo(2, 1);
            int first = game.FirstTaxDay;
            Assert.Greater(first, 8);
            Assert.AreEqual(first, game.NextTaxDay);
            Assert.AreEqual(0, game.ExpectedTax);

            GoTo(first - 2, 12);
            Add(first - 3, 1000000, TransactionKind.RoomPayment);
            Assert.AreEqual(1000000 * values.TaxPercent / 100, game.ExpectedTax);
            GoTo(first, 9);
            Assert.AreEqual(first, game.NextTaxDay);
            long expected = game.ExpectedTax, paid = 0;
            game.TaxPaid += amount => paid = amount;
            GoTo(first, 10, 30);
            Assert.AreEqual(expected, paid);
            Assert.AreEqual(first + 7, game.NextTaxDay);
            Assert.AreEqual(0, game.ExpectedTax);
        }

        [Test]
        public void WithoutATaxNothingIsExpected()
        {
            values.TaxPercent = 0;
            Build(2);
            GoTo(20, 12);
            Assert.AreEqual(0, game.NextTaxDay);
            Assert.AreEqual(0, game.ExpectedTax);
        }
    }
}

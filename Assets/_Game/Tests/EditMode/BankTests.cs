using System;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class BankTests
    {
        private EconomyValues values;
        private HotelGame game;

        /// <summary>A hotel at level 3 on day 1, without visitors.</summary>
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
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
        }

        private void ReachLevelThree() => game.AddTestStays(8);

        private void GoTo(int day, int hour) => game.PassTime(GameClock.StartOfDay(day) + hour * 60 - game.Clock.Minute);

        private void SaveTimes(int times)
        {
            for (int i = 0; i < times; i++) Assert.IsTrue(game.Deposit());
        }

        [Test]
        public void TheBankOpensAtLevelThree()
        {
            Assert.IsFalse(game.Deposit());
            ReachLevelThree();
            Assert.AreEqual(3, game.Level);
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.Deposit());
            Assert.AreEqual(100000, game.Savings);
            Assert.AreEqual(before - 100000, game.Wallet.Balance);
        }

        [Test]
        public void OnlyWholeDaysEarnInterest()
        {
            ReachLevelThree();
            SaveTimes(5);
            Assert.AreEqual(0, game.NextInterest);
            GoTo(2, 12);
            Assert.AreEqual(0, game.SummaryOf(2).Interest, "Day 1 wasn't a whole day.");
            Assert.AreEqual(5000, game.NextInterest);

            game.Withdraw(false);
            SaveTimes(1);
            Assert.AreEqual(4000, game.NextInterest, "Putting it back doesn't make it a whole day.");
            long before = game.Wallet.Balance;
            GoTo(3, 12);
            Assert.AreEqual(4000, game.SummaryOf(3).Interest);
            Assert.AreEqual(before + 4000, game.Wallet.Balance);
        }

        [Test]
        public void MovingMoneyIsNoProfitAndNoPurchase()
        {
            ReachLevelThree();
            DaySummary before = game.SummaryOf(1);
            SaveTimes(3);
            game.Withdraw(false);
            DaySummary after = game.SummaryOf(1);
            Assert.AreEqual(before.Profit, after.Profit);
            Assert.AreEqual(before.Purchases, after.Purchases);
        }

        [Test]
        public void TheBankTakesNoMoreThanItsLimit()
        {
            ReachLevelThree();
            SaveTimes(20);
            Assert.IsFalse(game.Deposit());
            Assert.AreEqual(2000000, game.Savings);
        }

        [Test]
        public void EverythingCanBeTakenOutOnce()
        {
            ReachLevelThree();
            long before = game.Wallet.Balance;
            SaveTimes(7);
            Assert.IsTrue(game.Withdraw(true));
            Assert.IsFalse(game.Withdraw(true));
            Assert.IsFalse(game.Withdraw(false));
            Assert.AreEqual(before, game.Wallet.Balance);
        }

        [Test]
        public void SavingsAreKeptInTheSave()
        {
            ReachLevelThree();
            SaveTimes(4);
            GoTo(2, 12);
            SaveData save = game.ToSave();
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            Assert.AreEqual(400000, game.Savings);
            Assert.AreEqual(4000, game.NextInterest);
        }
    }
}

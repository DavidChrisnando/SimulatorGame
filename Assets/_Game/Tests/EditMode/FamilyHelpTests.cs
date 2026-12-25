using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>"Bantuan keluarga": an older game with one room gets the money that new games have more, once.</summary>
    public sealed class FamilyHelpTests
    {
        private const long Help = 950000;

        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.FamilyHelp = Help;
            game = new HotelGame(values, () => 0.5);
            game.TidyLand();
            Build(game.Rooms[0]);
            game.OpenBusiness();
        }

        private void Build(Room room)
        {
            while (Loop.Goes(!room.IsBuilt))
            {
                Assert.IsTrue(game.StartBuilding(room));
                game.FinishBuilding(room);
            }
        }

        /// <summary>Changes the first receipt, so this much was left after Kamar 1.</summary>
        private void BeginWith(long leftAfterFirstRoom)
        {
            SaveData save = game.ToSave();
            long change = leftAfterFirstRoom - (values.StartingCash - values.FirstRoomCost);
            save.transactions.First(item => item.kind == TransactionKind.OpeningBalance).amount += change;
            save.balance += change;
            Reload(save);
        }

        private void Reload(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        [Test]
        public void AnOlderGameGetsTheMoneyOnce()
        {
            BeginWith(50000);
            Assert.IsTrue(game.IsFamilyHelpWaiting);
            Assert.IsTrue(game.ReceiveFamilyHelp());
            Assert.AreEqual(50000 + Help, game.Wallet.Balance);
            Assert.AreEqual(TransactionKind.FamilyHelp, game.Wallet.Transactions.Last().kind);
            Assert.IsFalse(game.ReceiveFamilyHelp());
            Reload(game.ToSave());
            Assert.IsFalse(game.IsFamilyHelpWaiting);
            Assert.AreEqual(50000 + Help, game.Wallet.Balance);
        }

        [Test]
        public void TheMoneyIsNoIncome()
        {
            BeginWith(50000);
            game.ReceiveFamilyHelp();
            var day = new DaySummary(game.Clock.Day, game.Wallet.Transactions, game.Stays, Array.Empty<MissedGuest>());
            Assert.AreEqual(0, day.Income);
        }

        [Test]
        public void ANewGameGetsNothing()
        {
            Assert.IsFalse(game.IsFamilyHelpWaiting);
            Reload(game.ToSave());
            Assert.IsFalse(game.ReceiveFamilyHelp());
            Assert.AreEqual(values.StartingCash - values.FirstRoomCost, game.Wallet.Balance);
        }

        [Test]
        public void MoreThanTheDifferenceIsNeverGiven()
        {
            BeginWith(50001);
            Assert.IsFalse(game.IsFamilyHelpWaiting);
        }

        [Test]
        public void AHotelWithTwoRoomsDoesNotNeedIt()
        {
            BeginWith(50000);
            game.AddTestMoney(10000000);
            Assert.IsTrue(game.IsFamilyHelpWaiting);
            Build(game.Rooms[1]);
            Assert.IsFalse(game.IsFamilyHelpWaiting);
        }

        [Test]
        public void WithoutReceiptsNobodyKnowsHowTheGameBegan()
        {
            SaveData save = game.ToSave();
            save.transactions.Clear();
            save.balance = 10000;
            Reload(save);
            Assert.IsFalse(game.IsFamilyHelpWaiting);
        }
    }
}

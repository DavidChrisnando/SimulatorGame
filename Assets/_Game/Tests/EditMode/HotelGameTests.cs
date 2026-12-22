using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class HotelGameTests
    {
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            game = new HotelGame(new EconomyValues
            {
                StartingCash = 100000,
                RoomPrice = 75000,
                UpgradeCost = 150000,
                RoomPriceAfterUpgrade = 90000
            });
        }

        private void GuestComesToDesk()
        {
            Assert.IsTrue(game.GuestArrives());
            Assert.IsTrue(game.GuestReachesReception());
        }

        private void GuestStaysAndChecksOut()
        {
            Assert.IsTrue(game.GuestReachesRoom());
            Assert.AreEqual(RoomState.Occupied, game.Room);
            Assert.IsTrue(game.GuestFinishesStay());
            Assert.IsFalse(game.CompleteCheckout(), "The guest must walk back to the desk first.");
            Assert.IsTrue(game.GuestReachesReception());
            Assert.IsTrue(game.CompleteCheckout());
        }

        [Test]
        public void WholeCycleEndsWithTheUpgradeAndAHigherPrice()
        {
            Assert.IsFalse(game.BuyUpgrade(), "The upgrade must be too expensive before the first guest.");

            GuestComesToDesk();
            Assert.IsTrue(game.AcceptBooking());
            Assert.AreEqual(175000, game.Wallet.Balance);
            Assert.AreEqual(RoomState.Reserved, game.Room);

            GuestStaysAndChecksOut();
            Assert.AreEqual(RoomState.Dirty, game.Room);
            Assert.IsTrue(game.CleanRoom());
            Assert.AreEqual(RoomState.Ready, game.Room);

            Assert.IsTrue(game.BuyUpgrade());
            Assert.AreEqual(25000, game.Wallet.Balance);
            Assert.IsFalse(game.BuyUpgrade(), "The upgrade can be bought only once.");

            GuestComesToDesk();
            Assert.IsTrue(game.AcceptBooking());
            Assert.AreEqual(115000, game.Wallet.Balance);
        }

        [Test]
        public void ADirtyRoomCannotBeBookedUntilItIsClean()
        {
            GuestComesToDesk();
            game.AcceptBooking();
            GuestStaysAndChecksOut();

            GuestComesToDesk();
            Assert.IsFalse(game.AcceptBooking());
            Assert.AreEqual(175000, game.Wallet.Balance);

            Assert.IsTrue(game.CleanRoom());
            Assert.IsTrue(game.AcceptBooking());
        }

        [Test]
        public void ARejectedGuestLeavesWithoutPaying()
        {
            GuestComesToDesk();
            Assert.IsTrue(game.RejectBooking());
            Assert.AreEqual(GuestState.Gone, game.Guest);
            Assert.AreEqual(RoomState.Ready, game.Room);
            Assert.AreEqual(100000, game.Wallet.Balance);
            Assert.IsTrue(game.GuestArrives(), "Another guest can come afterwards.");
        }

        [Test]
        public void ActionsAtTheWrongTimeChangeNothing()
        {
            int changes = 0;
            game.Changed += () => changes++;

            Assert.IsFalse(game.AcceptBooking());
            Assert.IsFalse(game.RejectBooking());
            Assert.IsFalse(game.CleanRoom());
            Assert.IsFalse(game.CompleteCheckout());
            Assert.IsFalse(game.GuestReachesRoom());
            Assert.AreEqual(0, changes);
        }

        [Test]
        public void WalletEntriesAddUpToTheBalance()
        {
            var wallet = new Wallet(1000);
            wallet.Earn(500, "Test");
            Assert.IsFalse(wallet.TrySpend(2000, "Test"));
            Assert.IsTrue(wallet.TrySpend(300, "Test"));
            Assert.AreEqual(1200, wallet.Balance);
            Assert.AreEqual(wallet.Balance, wallet.Entries.Sum(entry => entry.Amount));
        }

        [TestCase(0, "Rp0")]
        [TestCase(500, "Rp500")]
        [TestCase(75000, "Rp75.000")]
        [TestCase(1500000, "Rp1.500.000")]
        [TestCase(-25000, "-Rp25.000")]
        public void RupiahUsesDots(long amount, string expected)
        {
            Assert.AreEqual(expected, Rupiah.Format(amount));
        }
    }
}

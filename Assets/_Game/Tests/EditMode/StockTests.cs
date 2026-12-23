using System;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class StockTests
    {
        private EconomyValues values;
        private HotelGame game;

        private Room Room1 => game.Rooms[0];

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            game = new HotelGame(values, () => 0.99);
            game.TidyLand();
            game.StartBuilding(Room1);
            game.FinishBuilding(Room1);
            game.OpenBusiness();
        }

        private Stay ServeOneGuest(System.Action clean = null)
        {
            Guest guest = game.GuestArrives();
            game.GuestReachesTable(guest);
            // Guests bargain when the rating is poor.
            if (guest.Bargains) game.AnswerBargain(BargainAnswer.GiveDiscount);
            else game.AnswerQuestion();
            game.AssignRoom(Room1);
            Assert.IsTrue(game.CollectPayment());
            game.GuestReachesRoom(guest);
            Assert.IsTrue(game.GuestFinishesStay(guest));
            game.GuestIsGone(guest);
            if (clean != null) clean();
            else Assert.IsTrue(game.CleanRoom(Room1));
            return guest.Stay;
        }

        private void ServeGuests(int count)
        {
            for (int i = 0; i < count; i++) ServeOneGuest();
        }

        private int Sheets => game.Stock.AmountOf(StockItem.Sheet);

        /// <summary>The owner cleans for as long as it takes, and then the bed is left.</summary>
        private void CleanAndMakeBed()
        {
            int asked = 0;
            void Count(Room room) => asked++;
            game.BedNeedsSheet += Count;
            Assert.IsFalse(game.TidySheet(Room1), "The room is cleaned first.");
            Assert.IsTrue(game.StartCleaning(Room1));
            for (int i = 0; i < 100 && game.IsOwnerWorking; i++) game.PassTime(1);
            game.BedNeedsSheet -= Count;
            Assert.AreEqual(1, asked);
            Assert.AreEqual(RoomState.Dirty, Room1.State);
            Assert.IsFalse(game.StartCleaning(Room1), "There is nothing left to clean.");
            game = new HotelGame(values, () => 0.99, game.ToSave());
            Assert.IsTrue(game.TidySheet(Room1));
            Assert.AreEqual(RoomState.Ready, Room1.State);
        }

        [Test]
        public void TheBedIsMadeAfterCleaning()
        {
            values.BedsAreMadeByHand = true;
            game = new HotelGame(values, () => 0.99, game.ToSave());
            Assert.IsFalse(game.TidySheet(Room1), "The room is clean.");
            for (int i = 0; i < 3; i++)
            {
                Assert.IsFalse(game.CanFinishSheetQuickly);
                ServeOneGuest(CleanAndMakeBed);
            }
            Assert.AreEqual(30, game.XpOf(Worker.Owner, Skill.Cleaning), "Each room teaches once.");
            int before = Sheets, dirty = game.Laundry.Dirty;
            ServeOneGuest(CleanAndMakeBed);
            Assert.AreEqual(before - 1, Sheets);
            Assert.AreEqual(dirty + 1, game.Laundry.Dirty);

            SaveData save = game.ToSave();
            Assert.AreEqual(4, save.tidySheets);
            save.workers[0].xp[0] = 249;
            Assert.IsFalse(new HotelGame(values, () => 0.5, save).CanFinishSheetQuickly);
            save.workers[0].xp[0] = 250; // Level 4.
            Assert.IsTrue(new HotelGame(values, () => 0.5, save).CanFinishSheetQuickly);
            Assert.IsNull(save.FindProblem());
        }

        [Test]
        public void WithoutAFreshSheetThereIsNoBedToMake()
        {
            values.BedsAreMadeByHand = true;
            game = new HotelGame(values, () => 0.99, game.ToSave());
            ServeGuests(7);
            Assert.AreEqual(0, Sheets);
            ServeOneGuest(() =>
            {
                Assert.IsTrue(game.StartCleaning(Room1));
                for (int i = 0; i < 100 && game.IsOwnerWorking; i++) game.PassTime(1);
                Assert.AreEqual(RoomState.Ready, Room1.State);
            });
            Assert.IsTrue(Room1.HasOldSheets);
            Assert.AreEqual(0, game.TidySheets);
        }

        [Test]
        public void BoxesWaitAtTheGateUntilTheOwnerFetchesThem()
        {
            values.MinutesToFetchBoxes = 120;
            game.AddTestMoney(1000000);
            ServeGuests(4);
            int before = game.Stock.AmountOf(StockItem.Soap);
            int deliveries = 0, arrivals = 0;
            game.SuppliesDelivered += supplier => deliveries++;
            game.SuppliesArrived += order => arrivals++;
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 0));
            Assert.AreEqual(game.Clock.Minute + 60, game.Stock.NextDueAt);
            Assert.IsFalse(game.FetchBoxes());
            game.PassTime(61);
            Assert.IsTrue(game.Stock.HasBoxesAtGate);
            Assert.AreEqual(before, game.Stock.AmountOf(StockItem.Soap));
            Assert.AreEqual(2, game.Stock.OnTheWay(StockItem.Soap), "It still counts for the space.");
            game = new HotelGame(values, () => 0.99, game.ToSave());
            game.SuppliesArrived += order => arrivals++;
            Assert.IsTrue(game.FetchBoxes());
            Assert.IsFalse(game.FetchBoxes());
            Assert.AreEqual(before + 2, game.Stock.AmountOf(StockItem.Soap));
            Assert.AreEqual(0, game.Stock.OnTheWay(StockItem.Soap));

            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 0));
            game.PassTime(179);
            Assert.AreEqual(before + 2, game.Stock.AmountOf(StockItem.Soap));
            game.PassTime(2);
            Assert.AreEqual(before + 4, game.Stock.AmountOf(StockItem.Soap), "Nobody fetched them, so they came in by themselves.");
            Assert.AreEqual(1, deliveries);
            Assert.AreEqual(2, arrivals);
        }

        [Test]
        public void LevelsCountWhatAlreadyHappened()
        {
            var reached = new System.Collections.Generic.List<int>();
            game.LevelReached += reached.Add;
            Assert.AreEqual(1, game.Level);
            ServeGuests(2);
            Assert.AreEqual(1, game.Level);
            ServeOneGuest();
            Assert.AreEqual(2, game.Level);
            ServeGuests(6);
            Assert.AreEqual(2, game.Level, "Nobody got a towel yet.");
            CollectionAssert.AreEqual(new[] { 2 }, reached);

            // An older save has no level in it, only the stays.
            SaveData save = game.ToSave();
            save.stays[0].towelAskedAt = save.stays[0].towelGivenAt = save.stays[0].leftAt;
            game = new HotelGame(TestValues.LikeTheGame(), () => 0.99, save);
            game.LevelReached += reached.Add;
            Assert.AreEqual(3, game.Level);
            ServeOneGuest();
            Assert.AreEqual(3, game.Level);
            CollectionAssert.AreEqual(new[] { 2 }, reached, "Reaching it was not news any more.");
        }

        [Test]
        public void TheFirstStaysNeedNoStock()
        {
            ServeGuests(3);
            Assert.IsFalse(game.UsesStock);
            Assert.IsFalse(game.OrderSupplies(StockItem.Sheet, 0));
            Assert.AreEqual(4, Sheets);
            ServeOneGuest();
            Assert.IsTrue(game.UsesStock);
            Assert.AreEqual(3, Sheets);
            Assert.IsFalse(game.IsStockLow);
            ServeGuests(2);
            Assert.IsTrue(game.IsStockLow, "One soap is left.");
            Assert.AreEqual(3, game.Laundry.Dirty);
        }

        [Test]
        public void WithoutStockTheHotelKeepsRunningButGuestsNotice()
        {
            ServeGuests(7);
            Assert.AreEqual(0, Sheets);
            Assert.IsFalse(Room1.HasOldSheets);
            Assert.AreEqual(3, ServeOneGuest().stars);
            Assert.IsTrue(Room1.HasOldSheets);
            Stay stay = ServeOneGuest();
            Assert.AreEqual(2, stay.stars);
            Assert.AreEqual(Complaint.OldSheets, stay.complaint);
            Assert.AreEqual(0, Sheets);
        }

        [Test]
        public void AnEmptyWalletCanStillServeGuests()
        {
            var save = new SaveData { ownsPlot = true, isOpen = true, hadPayingGuest = true, hasStock = true };
            save.rooms.Add(new RoomSave { state = RoomState.Dirty });
            game = new HotelGame(TestValues.LikeTheGame(), () => 0.99, save);
            Assert.AreEqual(0, game.Wallet.Balance);
            Assert.IsTrue(game.CleanRoom(Room1));
            ServeGuests(5);
            Assert.IsTrue(game.UsesStock);
            Assert.AreEqual(0, Sheets);
            Assert.AreEqual(5 * 75000, game.Wallet.Balance);
        }

        [Test]
        public void TheTwoSuppliersDifferInPriceSizeAndTime()
        {
            ServeGuests(4);
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.OrderSupplies(StockItem.Sheet, 0));
            Assert.AreEqual(before - 60000, game.Wallet.Balance);
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 1));
            Assert.AreEqual(before - 72000, game.Wallet.Balance);

            SupplyOrder near = game.Stock.Orders[0];
            SupplyOrder market = game.Stock.Orders[1];
            Assert.AreEqual(2, near.quantity);
            Assert.AreEqual(game.Clock.Minute + 60, near.dueAt);
            Assert.AreEqual(10, market.quantity);
            Assert.AreEqual(GameClock.StartOfDay(2) + 10 * 60, market.dueAt);
            Assert.AreEqual(72000, game.SummaryOf(1).SupplyCost);
            Assert.IsFalse(game.OrderSupplies(StockItem.Soap, 5), "There is no such supplier.");
        }

        [Test]
        public void ADeliveryEntersTheStockOnceAlsoWhileSkippingAndReloading()
        {
            ServeGuests(4);
            int arrivals = 0;
            game.SuppliesArrived += order => arrivals++;
            game.OrderSupplies(StockItem.Sheet, 0);
            game.PassTime(59);
            Assert.AreEqual(3, Sheets);
            Assert.AreEqual(2, game.Stock.OnTheWay(StockItem.Sheet));

            game = new HotelGame(values, () => 0.99, game.ToSave());
            game.SuppliesArrived += order => arrivals++;
            Assert.IsTrue(game.StartSkipping());
            game.PassTime(5);
            Assert.AreEqual(5, Sheets);
            Assert.AreEqual(0, game.Stock.OnTheWay(StockItem.Sheet));

            game = new HotelGame(values, () => 0.99, game.ToSave());
            game.PassTime(3 * GameClock.MinutesPerDay);
            Assert.AreEqual(5, Sheets);
            Assert.AreEqual(1, arrivals);
        }

        [Test]
        public void OlderSavesStartWithTheFirstStock()
        {
            ServeGuests(6);
            SaveData old = game.ToSave();
            old.hasStock = false;
            old.sheets = old.soaps = 0;
            game = new HotelGame(values, () => 0.99, old);
            Assert.AreEqual(4, Sheets);
        }
    }
}

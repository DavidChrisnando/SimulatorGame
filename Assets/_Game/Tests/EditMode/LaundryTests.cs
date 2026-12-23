using System;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class LaundryTests
    {
        private EconomyValues values;
        private HotelGame game;

        private int Clean => game.Stock.AmountOf(StockItem.Sheet);
        private int Soap => game.Stock.AmountOf(StockItem.Soap);

        /// <summary>A hotel with one room on day 2 at 12.00, that already uses the storage.</summary>
        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(1000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);
            game.PassTime(GameClock.StartOfDay(2) + 12 * 60 - game.Clock.Minute);
        }

        private void Reload(Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private void Wait(double seconds)
        {
            for (int i = 0; i < 20; i++) game.PassTime(seconds / 20 * values.MinutesPerSecond);
        }

        private void DirtyTheRoomAndClean(int times)
        {
            for (int i = 0; i < times; i++)
            {
                Reload(save => save.rooms[0].state = RoomState.Dirty);
                Assert.IsTrue(game.CleanRoom(game.Rooms[0]));
            }
        }

        [Test]
        public void EveryCleanedRoomGivesOneDirtySheet()
        {
            DirtyTheRoomAndClean(4);
            Assert.AreEqual(0, Clean);
            Assert.AreEqual(4, game.Laundry.Dirty);
            DirtyTheRoomAndClean(1);
            Assert.IsTrue(game.Rooms[0].HasOldSheets, "Without a clean sheet the old one stays on the bed.");
            Assert.AreEqual(4, game.Laundry.Dirty);
            Assert.AreEqual(4, game.SheetsOwned);
        }

        [Test]
        public void SortingTheLaundryLoadsTheMachineAtOnceWithTheSameResult()
        {
            Reload(save => save.dirtySheets = 3);
            int soap = Soap;
            game.StartWashing();
            Assert.IsTrue(game.LoadMachineNow(), "It also finishes a load that was started normally.");
            Assert.IsFalse(game.LoadMachineNow());
            Assert.AreEqual(3, game.Laundry.InMachine);
            Assert.AreEqual(soap - 1, Soap);
            Assert.AreEqual(10, game.XpOf(Worker.Owner, Skill.Laundry));
            Assert.IsFalse(game.IsOwnerWorking);
        }

        [Test]
        public void TheOwnerLoadsTheMachineAndThenItRunsByItself()
        {
            int washed = 0;
            Reload(save => { save.sheets = 0; save.dirtySheets = 5; });
            game.LaundryDone += sheets => washed += sheets;
            Assert.IsTrue(game.ShouldWash);
            Assert.IsTrue(game.StartWashing());
            Assert.IsFalse(game.StartWashing());
            Assert.IsNull(game.OwnerRoom);
            Assert.AreEqual(3, Soap);
            Wait(3);
            game.PauseOwnerWork();
            Reload();
            game.LaundryDone += sheets => washed += sheets;
            Assert.AreEqual(3, game.WashingSecondsLeft, 0.1);
            Assert.IsTrue(game.StartWashing());
            Assert.AreEqual(3, Soap, "One load takes one soap, also when the work was interrupted.");
            Wait(3.2);
            Assert.IsFalse(game.IsOwnerWorking);
            Assert.AreEqual(4, game.Laundry.InMachine);
            Assert.AreEqual(1, game.Laundry.Dirty);
            Assert.AreEqual(10, game.XpOf(Worker.Owner, Skill.Laundry));
            Assert.IsFalse(game.CanWash, "The machine is busy.");

            game.PassTime(10);
            Reload();
            game.LaundryDone += sheets => washed += sheets;
            Assert.AreEqual(0, Clean);
            game.PassTime(25);
            Assert.AreEqual(4, Clean);
            Assert.AreEqual(4, washed);
            Assert.IsFalse(game.Laundry.IsRunning);
            Assert.AreEqual(1, game.Laundry.LoadsWashed);
            game.PassTime(100);
            Assert.AreEqual(4, Clean, "Once is enough.");
        }

        [Test]
        public void WashingNeedsSoap()
        {
            Reload(save => { save.sheets = 0; save.dirtySheets = 2; save.soaps = 0; });
            Assert.IsFalse(game.StartWashing());
            Assert.IsFalse(game.HasSoapToWash);
            Assert.IsTrue(game.IsStockLow);
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 0));
            game.PassTime(61);
            Assert.IsTrue(game.StartWashing());
        }

        [Test]
        public void SariFillsTheMachineBeforeSheGoesHome()
        {
            int times = 0;
            Reload(save => { save.cleanerHired = true; save.cleanerPaidDay = 2; save.sheets = 1; save.dirtySheets = 3; });
            game.CleanerWashed += () => times++;
            game.PassTime(4 * 60 + 5);
            Assert.AreEqual(1, times);
            Assert.AreEqual(3, game.Laundry.InMachine);
            Assert.AreEqual(3, Soap);
            game.PassTime(30);
            Assert.AreEqual(4, Clean);
        }

        [Test]
        public void TheStorageHasALimitThatCanGrow()
        {
            Reload(save => save.soaps = 6);
            Assert.IsFalse(game.OrderSupplies(StockItem.Soap, 1), "Six and ten don't fit in fifteen.");
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 0));
            long before = game.Wallet.Balance;
            Assert.IsTrue(game.BuyStorage());
            Assert.IsFalse(game.BuyStorage());
            Assert.AreEqual(before - 250000, game.Wallet.Balance);
            Assert.AreEqual(250000, game.SummaryOf(2).Purchases);
            Reload();
            Assert.IsTrue(game.HasBigStorage);
            Assert.AreEqual(8, game.MachineSize);
            Assert.IsTrue(game.OrderSupplies(StockItem.Soap, 1));
        }

        [Test]
        public void OwnDrinksAreSoldBeforeTheOnesOfTheWarung()
        {
            values.FewestDrinkers = values.MostDrinkers = 6;
            Reload(save => { save.hasCanopy = true; save.drinks = 4; });
            game.PassTime(12 * 60 - 5);
            Assert.AreEqual(0, game.Stock.AmountOf(StockItem.Drink));
            DaySummary day = game.SummaryOf(2);
            Assert.AreEqual(day.FoodSales / 5000 - 4, day.FoodCost / 2000);
        }

        [Test]
        public void SavesFromBeforeTheLaundryStillLoad()
        {
            Reload(save => { save.hasLaundry = false; save.hasBreakfastDisplay = true; });
            Assert.AreEqual(4, Clean);
            Assert.AreEqual(0, game.Laundry.Dirty);
            Assert.AreEqual(5, game.Stock.AmountOf(StockItem.Food));
            Assert.IsFalse(game.HasBigStorage);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Level 4 and Sari: what she costs, when she cleans, and that she never makes anything worse for the player.</summary>
    public sealed class CleanerTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.Jobs = TestValues.JobsWithSlowCleaning;
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0; // Each test decides who comes.
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
        }

        /// <summary>A hotel with two rooms at level 4, on day 2 at 12.00.</summary>
        private void OpenHotel()
        {
            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(2000000);
            game.TidyLand();
            for (int i = 0; i < 4; i++)
            {
                Room room = game.Rooms[i == 0 ? 0 : 1];
                game.StartBuilding(room);
                game.FinishBuilding(room);
            }
            game.OpenBusiness();
            for (int i = 0; i < 3; i++)
            {
                game.StartBuilding(game.Rooms[1]);
                game.FinishBuilding(game.Rooms[1]);
            }
            game.AddTestStays(12);
            PassUntil(2, 12);
        }

        [Test]
        public void WithOneRoomThereIsNoOrderToChoose()
        {
            OpenHotel();
            Assert.IsTrue(game.CanChooseCleanersOrder);
            game = new HotelGame(values, () => 0.5);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            Assert.IsFalse(game.CanChooseCleanersOrder);
        }

        private void PassUntil(int day, int hour, int minute = 0)
        {
            game.PassTime(GameClock.StartOfDay(day) + hour * 60 + minute - game.Clock.Minute);
        }

        /// <summary>Continues the same game with one or two dirty rooms, and other changes.</summary>
        private void Reload(int dirtyRooms, Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            for (int i = 0; i < dirtyRooms; i++) save.rooms[i].state = RoomState.Dirty;
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private List<Transaction> Wages => game.Wallet.Transactions.Where(item => item.kind == TransactionKind.Wage).ToList();

        [Test]
        public void LevelFourNeedsTwelveStaysAndASecondRoomOrTwentyBreakfasts()
        {
            OpenHotel();
            Assert.AreEqual(4, game.Level);
            Reload(0, save => save.rooms[1].state = RoomState.NotBuilt);
            Assert.AreEqual(3, game.Level);
            Assert.IsFalse(game.HireCleaner());

            Reload(0, save =>
            {
                save.transactions.Add(new Transaction { id = save.transactions.Count + 1, minute = 1, amount = 20 * 15000, kind = TransactionKind.BreakfastSales });
                save.balance += 20 * 15000;
            });
            Assert.AreEqual(20, game.BreakfastsSold);
            Assert.AreEqual(4, game.Level);
        }

        [Test]
        public void AfterANoSheStaysAwayForAWeekButCanStillBeHired()
        {
            OpenHotel();
            Assert.IsTrue(game.IsCleanerLookingForWork);
            bool wentHome = false;
            game.CleanerDeclined += () => wentHome = true;
            int day = game.Clock.Day;
            Assert.IsTrue(game.DeclineCleaner());
            Assert.IsTrue(wentHome);
            Assert.IsFalse(game.DeclineCleaner(), "One no is enough.");
            Reload(0);
            Assert.IsFalse(game.IsCleanerLookingForWork, "The answer is saved.");
            Assert.IsTrue(game.CanHireCleaner);

            PassUntil(day + Cleaner.DaysUntilSheAsksAgain - 1, 12);
            Assert.IsFalse(game.IsCleanerLookingForWork);
            PassUntil(day + Cleaner.DaysUntilSheAsksAgain, 8);
            Assert.IsTrue(game.IsCleanerLookingForWork);

            Assert.IsTrue(game.HireCleaner());
            Assert.IsFalse(game.IsCleanerLookingForWork);
            Assert.IsTrue(game.DismissCleaner());
            Assert.IsFalse(game.IsCleanerLookingForWork, "She doesn't ask again right after the player ended her work.");
        }

        [Test]
        public void SheStartsTheNextMorningAndIsPaidOnceADay()
        {
            OpenHotel();
            Assert.AreEqual(3, game.CleanerStartDay);
            Assert.IsTrue(game.HireCleaner());
            Assert.IsFalse(game.HireCleaner());
            Reload(1);
            PassUntil(3, 7, 59);
            Assert.IsEmpty(Wages);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State, "She only cleans on days that are paid.");

            PassUntil(3, 8);
            Reload(0);
            Assert.AreEqual(1, game.Cleaner.RoomNumber);
            Assert.IsTrue(game.IsCleanerOnTheWay);
            PassUntil(3, 8, 16);
            Assert.AreEqual(0, game.CleaningProgress(game.Rooms[0]), "The work starts at the door, not at the gate.");
            Assert.AreEqual("08.32", GameClock.FormatTime(game.CleanerDoneAt));
            PassUntil(3, 8, 24);
            Assert.AreEqual(0.5, game.CleaningProgress(game.Rooms[0]), 0.001);
            PassUntil(3, 8, 31);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State);
            Reload(0);
            PassUntil(3, 8, 32);
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
            Assert.AreEqual(1, game.Cleaner.RoomsCleaned);
            PassUntil(5, 7);
            Assert.AreEqual(2, Wages.Count);
            Assert.AreEqual(-30000, Wages.Sum(item => item.amount));
            Assert.AreEqual(15000, game.SummaryOf(4).WageCost);
            Assert.AreEqual(-15000, game.SummaryOf(4).MoneyChange);
        }

        [Test]
        public void SheUsesTheSameSheetsAndWaitsWithoutThem()
        {
            OpenHotel();
            game.HireCleaner();
            Reload(2, save => { save.sheets = 1; save.soaps = 1; });
            int asked = 0;
            game.CleanerNeedsStock += () => asked++;
            PassUntil(3, 9);
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
            Assert.IsFalse(game.Rooms[0].HasOldSheets);
            Assert.AreEqual(0, game.Stock.AmountOf(StockItem.Sheet));
            Assert.AreEqual(RoomState.Dirty, game.Rooms[1].State);
            Assert.IsFalse(game.WillCleanerClean);
            PassUntil(3, 15);
            Assert.AreEqual(1, asked, "She asks once a day.");
            PassUntil(4, 0);
            Assert.AreEqual(1, game.Cleaner.RoomsCleaned);
            Assert.AreEqual(1, game.Cleaner.RoomsLeft);
            Assert.AreEqual(3, game.Cleaner.PaidDay);

            PassUntil(4, 9);
            game.OrderSupplies(StockItem.Sheet, 0);
            game.OrderSupplies(StockItem.Soap, 0);
            PassUntil(4, 10, 27);
            Assert.AreEqual(RoomState.Ready, game.Rooms[1].State);
        }

        [Test]
        public void TheOwnerMayCleanTheRoomSheIsIn()
        {
            OpenHotel();
            game.HireCleaner();
            Reload(2);
            PassUntil(3, 8, 10);
            Assert.AreEqual(1, game.Cleaner.RoomNumber);
            int sheets = game.Stock.AmountOf(StockItem.Sheet);
            Assert.IsTrue(game.CleanRoom(game.Rooms[0]));
            Assert.AreEqual(0, game.Cleaner.RoomNumber);
            // The rest of her walk from the gate (6), the walk to the next room (5) and the work (16), from 08.11 on.
            PassUntil(3, 8, 36);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[1].State);
            PassUntil(3, 8, 38);
            Assert.AreEqual(RoomState.Ready, game.Rooms[1].State);
            Assert.AreEqual(1, game.Cleaner.RoomsCleaned, "The owner's room isn't hers.");
            Assert.AreEqual(sheets - 1, game.Stock.AmountOf(StockItem.Sheet), "She had already taken the sheet for the first room.");
        }

        /// <summary>Both rooms are dirty. Kamar 2 has waited longer.</summary>
        private void MakeBothDirty()
        {
            Reload(2, save =>
            {
                long now = save.minute;
                int number = save.stays[save.stays.Count - 1].number;
                save.stays.Add(new Stay { number = number + 1, roomNumber = 2, stars = 4, arrivedAt = now - 90, paidAt = now - 80, checkOutAt = now - 60, leftAt = now - 60 });
                save.stays.Add(new Stay { number = number + 2, roomNumber = 1, stars = 4, arrivedAt = now - 90, paidAt = now - 80, checkOutAt = now - 30, leftAt = now - 30 });
            });
        }

        [Test]
        public void SheStartsWithTheRoomThatWaitedLongestOrThePlayersChoice()
        {
            OpenHotel();
            game.HireCleaner();
            PassUntil(3, 7);
            MakeBothDirty();
            PassUntil(3, 8, 1);
            Assert.AreEqual(2, game.Cleaner.RoomNumber);
        }

        [Test]
        public void ThePlayersChoiceComesFirstAndIsSaved()
        {
            OpenHotel();
            game.HireCleaner();
            PassUntil(3, 7);
            Assert.IsFalse(game.PutRoomFirst(3));
            Assert.IsFalse(game.PutRoomFirst(-1));
            Assert.IsTrue(game.PutRoomFirst(1));
            MakeBothDirty();
            Assert.AreEqual(1, game.Cleaner.FirstRoom);
            PassUntil(3, 8, 1);
            Assert.AreEqual(1, game.Cleaner.RoomNumber);
            Assert.IsTrue(game.PutRoomFirst(0));
            Assert.AreEqual(1, game.Cleaner.RoomNumber, "She finishes what she started.");
        }

        [Test]
        public void ANewChoiceMovesHerAtOnceAndNothingIsLostOrPaidTwice()
        {
            OpenHotel();
            game.HireCleaner();
            PassUntil(3, 7);
            MakeBothDirty();
            int sheets = game.Stock.AmountOf(StockItem.Sheet);
            PassUntil(3, 8, 24);
            Assert.AreEqual(0.5, game.CleaningProgress(game.Rooms[1]), 0.001);
            Assert.IsTrue(game.PutRoomFirst(1));
            Assert.AreEqual(1, game.Cleaner.RoomNumber);
            Assert.AreEqual(0.5, game.CleaningProgress(game.Rooms[1]), 0.001);
            Reload(0);
            // The walk between the rooms (5) and the work (16), and then the walk back and the other half.
            PassUntil(3, 8, 44);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State);
            PassUntil(3, 8, 45);
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
            PassUntil(3, 8, 57);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[1].State);
            PassUntil(3, 8, 59);
            Assert.AreEqual(RoomState.Ready, game.Rooms[1].State);
            Assert.AreEqual(2, game.Cleaner.RoomsCleaned);
            Assert.AreEqual(20, game.XpOf(Worker.Sari, Skill.Cleaning));
            Assert.AreEqual(sheets - 2, game.Stock.AmountOf(StockItem.Sheet));
            Assert.AreEqual(1, Wages.Count);
        }

        [Test]
        public void SheStaysWhenTheOtherRoomHasNoSheetOrIsTheOwners()
        {
            OpenHotel();
            game.HireCleaner();
            PassUntil(3, 7);
            MakeBothDirty();
            Reload(0, save => { save.sheets = 1; save.soaps = 1; });
            PassUntil(3, 8, 24);
            Assert.IsTrue(game.PutRoomFirst(1));
            Assert.AreEqual(2, game.Cleaner.RoomNumber, "There is no sheet for Kamar 1.");
            game.PutRoomFirst(0);
            game.StartCleaning(game.Rooms[0]);
            Assert.IsTrue(game.PutRoomFirst(1));
            Assert.AreEqual(2, game.Cleaner.RoomNumber);
            Assert.AreEqual(game.Rooms[0], game.OwnerRoom);
        }

        [Test]
        public void SheDoesNotMoveToARoomSheCannotFinishToday()
        {
            OpenHotel();
            game.HireCleaner();
            PassUntil(3, 15, 25);
            MakeBothDirty();
            PassUntil(3, 15, 40);
            Assert.AreEqual(2, game.Cleaner.RoomNumber);
            game.PutRoomFirst(1);
            Assert.AreEqual(2, game.Cleaner.RoomNumber);
            PassUntil(3, 15, 59);
            Assert.AreEqual(RoomState.Ready, game.Rooms[1].State);
        }

        [Test]
        public void WithoutMoneySheStaysHomeAndNothingIsOwed()
        {
            OpenHotel();
            game.HireCleaner();
            Reload(1, save =>
            {
                save.transactions.Add(new Transaction { id = save.transactions.Count + 1, minute = save.minute, amount = 14999 - save.balance, kind = TransactionKind.TestMoney });
                save.balance = 14999;
            });
            int days = 0;
            game.CleanerStayedHome += () => days++;
            Assert.IsFalse(game.WillCleanerClean, "The player has to clean, so they are told.");
            PassUntil(3, 12);
            Assert.AreEqual(1, days);
            Assert.AreEqual(3, game.Cleaner.AbsentDay);
            Assert.AreEqual(14999, game.Wallet.Balance);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State);
            game.AddTestMoney(100000);
            PassUntil(4, 12);
            Assert.AreEqual(1, Wages.Count, "One day costs one wage.");
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
        }

        [Test]
        public void EndingTheWorkCostsNothingMore()
        {
            OpenHotel();
            game.HireCleaner();
            PassUntil(3, 9);
            Assert.IsTrue(game.DismissCleaner());
            Assert.IsTrue(game.IsCleanerAtWork, "Today is paid.");
            Assert.AreEqual(3, game.CleanerStartDay);
            Assert.IsTrue(game.HireCleaner());
            Assert.AreEqual(1, Wages.Count, "Changing your mind on the same day is free.");
            Assert.IsTrue(game.DismissCleaner());
            PassUntil(6, 9);
            Assert.AreEqual(1, Wages.Count);
            Assert.IsFalse(game.IsCleanerAtWork);
        }

        [Test]
        public void AVisitorWaitsWhileSheCleansInsteadOfLeaving()
        {
            OpenHotel();
            game.HireCleaner();
            PassUntil(3, 1);
            // A visitor at 08.05, while both rooms are dirty.
            Reload(2, save =>
            {
                save.plannedDay = 3;
                save.visitors.Clear();
                save.visitors.Add(GameClock.StartOfDay(3) + 8 * 60 + 5);
            });
            PassUntil(3, 8, 15);
            Assert.IsFalse(game.IsGuestDue);
            PassUntil(3, 8, 45);
            Assert.IsTrue(game.IsGuestDue);
            Assert.IsEmpty(game.Missed);
        }

        [Test]
        public void SheStopsAtFourAndNeverStartsWhatSheCannotFinish()
        {
            OpenHotel();
            game.HireCleaner();
            PassUntil(3, 15, 35);
            Reload(1);
            PassUntil(3, 15, 50);
            Assert.AreEqual(0, game.Cleaner.RoomNumber);
            Assert.IsFalse(game.WillCleanerClean);
            PassUntil(3, 20);
            Assert.AreEqual(RoomState.Dirty, game.Rooms[0].State);
            Assert.AreEqual(0, game.Cleaner.RoomsLeft, "This room isn't waiting for sheets.");
        }

        [Test]
        public void TheFastTimeGoesOnWhenSheWillClean()
        {
            OpenHotel();
            Reload(2);
            Assert.IsFalse(game.StartSkipping(), "Both rooms are dirty and only the player can clean.");
            game.HireCleaner();
            PassUntil(3, 8);
            Assert.IsTrue(game.StartSkipping());
            PassUntil(3, 9);
            Assert.IsTrue(game.IsSkipping);
            Assert.IsTrue(game.Rooms[0].State == RoomState.Ready);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The playtest checks of the design brief: work that takes time, and the experience it gives, exactly once.</summary>
    public sealed class SkillTests
    {
        private EconomyValues values;
        private HotelGame game;

        private Room Room1 => game.Rooms[0];
        private Room Room2 => game.Rooms[1];
        private int CleaningXp(Worker worker) => game.XpOf(worker, Skill.Cleaning);

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.Jobs = TestValues.JobsWithSlowCleaning;
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            game = null;
            Load(DirtyHotel(2, 5));
        }

        /// <summary>Two dirty rooms and nobody in.</summary>
        private static SaveData DirtyHotel(int day, int hour)
        {
            var save = new SaveData
            {
                minute = GameClock.StartOfDay(day) + hour * 60, balance = 1000000, ownsPlot = true, isOpen = true, hadPayingGuest = true,
                demandSeed = 5, plannedDay = day, hasEarlyGuests = true, hasStock = true, sheets = 4, soaps = 4
            };
            for (int i = 1; i <= 12; i++) save.stays.Add(new Stay { number = i, roomNumber = 1, paidAt = i, leftAt = i + 1, stars = 5, towelGivenAt = 1, towelDueAt = 1, towelAskedAt = 1 });
            for (int i = 0; i < 2; i++) save.rooms.Add(new RoomSave { state = RoomState.Dirty });
            return save;
        }

        private void Load(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
        }

        private void Reload(Action<SaveData> change = null)
        {
            SaveData save = game.ToSave();
            change?.Invoke(save);
            Load(save);
        }

        private static void MakeDirty(SaveData save)
        {
            foreach (RoomSave room in save.rooms.Take(2)) room.state = RoomState.Dirty;
            save.sheets = save.soaps = 4;
        }

        /// <summary>Real seconds at normal speed, in small steps like the frames of the game.</summary>
        private void Wait(double seconds)
        {
            for (int i = 0; i < 20; i++) game.PassTime(seconds / 20 * values.MinutesPerSecond);
        }

        [Test]
        public void ThreeCleaningsTakeEightSecondsAndTheFourthSeven()
        {
            foreach (int seconds in new[] { 8, 8, 8, 7 })
            {
                Reload(MakeDirty);
                Assert.AreEqual(seconds, game.CleaningSecondsLeft(Room1), 0.001);
                Assert.IsTrue(game.StartCleaning(Room1));
                Wait(seconds - 0.1);
                Assert.AreEqual(RoomState.Dirty, Room1.State);
                Wait(0.11);
                Assert.AreEqual(RoomState.Ready, Room1.State);
                Assert.IsFalse(game.IsOwnerWorking);
            }
            Assert.AreEqual(40, CleaningXp(Worker.Owner));
            Assert.AreEqual(2, game.SkillLevel(Worker.Owner, Skill.Cleaning));
            Assert.AreEqual(1, game.SkillLevel(Worker.Owner, Skill.Repair));
            Assert.AreEqual(20, game.SecondsAtLevel(JobKind.StandardRepair, game.SkillLevel(Worker.Owner, Skill.Repair)), "Repairs stay as slow as before.");
            Assert.AreEqual(0, CleaningXp(Worker.Sari));
        }

        [Test]
        public void CleaningGetsFasterFromSevenSecondsToThree()
        {
            values.Jobs = TestValues.Jobs;
            Reload();
            Assert.AreEqual(7, game.CleaningSecondsLeft(Room1), 0.001);
            CollectionAssert.AreEqual(new[] { 7, 6, 5, 4, 3 }, Enumerable.Range(1, 5).Select(level => game.SecondsAtLevel(JobKind.CleanRoom, level)));
        }

        [Test]
        public void HalfTheWorkIsStillThereAfterLoading()
        {
            game.StartCleaning(Room1);
            Wait(4);
            Reload();
            Assert.IsFalse(game.IsOwnerWorking, "The owner has to walk back to the door first.");
            Assert.AreEqual(0.5, game.CleaningProgress(Room1), 0.001);
            Assert.AreEqual(4, game.CleaningSecondsLeft(Room1), 0.001);
            Assert.AreEqual(0, CleaningXp(Worker.Owner));
            Wait(10);
            Assert.AreEqual(RoomState.Dirty, Room1.State);
            game.StartCleaning(Room1);
            Wait(4.01);
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.AreEqual(10, CleaningXp(Worker.Owner));
            Assert.AreEqual(3, game.Stock.AmountOf(StockItem.Sheet), "One room uses one sheet, also when the work was interrupted.");
        }

        [Test]
        public void AfterFinishingNothingIsGivenTwice()
        {
            var gains = new List<SkillGain>();
            game.SkillGained += gains.Add;
            game.StartCleaning(Room1);
            Assert.IsFalse(game.StartCleaning(Room1), "A second tap changes nothing.");
            Assert.AreEqual(3, game.Stock.AmountOf(StockItem.Sheet));
            Wait(20);
            Assert.AreEqual(1, gains.Count);
            Assert.IsFalse(game.StartCleaning(Room1));
            Assert.IsFalse(game.CleanRoom(Room1));
            Reload();
            Wait(20);
            Assert.AreEqual(10, CleaningXp(Worker.Owner));
            Assert.AreEqual(3, game.Stock.AmountOf(StockItem.Sheet));
        }

        [Test]
        public void PausingAndTappingGiveNoExperience()
        {
            for (int i = 0; i < 5; i++)
            {
                game.StartCleaning(Room1);
                Wait(1);
                Assert.IsTrue(game.PauseOwnerWork());
                Assert.IsFalse(game.PauseOwnerWork());
                Wait(3);
            }
            Assert.AreEqual(5 / 8.0, game.CleaningProgress(Room1), 0.001);
            Assert.AreEqual(0, CleaningXp(Worker.Owner));
            Assert.AreEqual(3, game.Stock.AmountOf(StockItem.Sheet));
        }

        [Test]
        public void TheOwnerHasOneJobAtATime()
        {
            game.StartCleaning(Room1);
            Wait(2);
            game.StartCleaning(Room2);
            Assert.AreEqual(Room2, game.OwnerRoom);
            Wait(8.01);
            Assert.AreEqual(RoomState.Ready, Room2.State);
            Assert.AreEqual(0.25, game.CleaningProgress(Room1), 0.001);
            Assert.IsFalse(game.IsOwnerWorking);
        }

        [Test]
        public void SariFinishesWhatTheOwnerStartedAndTheyShare()
        {
            Load(DirtyHotel(3, 7));
            game.HireCleaner();
            Reload(save => save.rooms[1].state = RoomState.Ready);
            game.StartCleaning(Room1);
            Wait(4);
            game.PauseOwnerWork();
            game.PassTime(GameClock.StartOfDay(3) + 8 * 60 - game.Clock.Minute);
            Assert.AreEqual(1, game.Cleaner.RoomNumber);
            Assert.AreEqual(GameClock.StartOfDay(3) + 8 * 60 + 24, game.CleanerDoneAt, "She walks for 16 minutes and does half the work in 8.");
            game.PassTime(16 + 4);
            Reload(); // She goes on after loading.
            Assert.AreEqual(1, game.Cleaner.RoomNumber);
            game.PassTime(4);
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.AreEqual(5, CleaningXp(Worker.Owner));
            Assert.AreEqual(5, CleaningXp(Worker.Sari));
            Assert.AreEqual(3, game.Stock.AmountOf(StockItem.Sheet), "They used one sheet together.");
            Assert.AreEqual(1, game.Cleaner.RoomsCleaned);
        }

        [Test]
        public void TheOwnerCanTakeOverFromSariAndSheMovesOn()
        {
            Load(DirtyHotel(3, 7));
            game.HireCleaner();
            game.PassTime(60 + 16 + 4);
            Assert.AreEqual(1, game.Cleaner.RoomNumber);
            Assert.IsTrue(game.StartCleaning(Room1));
            game.PassTime(1);
            Assert.AreEqual(2, game.Cleaner.RoomNumber, "Two workers are never in the same room.");
            Assert.AreEqual(Room1, game.OwnerRoom);
            game.PassTime(5 + 16); // She walks to the next door first.
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.AreEqual(RoomState.Ready, Room2.State);
            Assert.AreEqual(20, CleaningXp(Worker.Owner) + CleaningXp(Worker.Sari));
            Assert.AreEqual(12, CleaningXp(Worker.Sari), "All of Kamar 2 and a quarter of Kamar 1.");
            Assert.AreEqual(2, game.Stock.AmountOf(StockItem.Sheet));
        }

        [Test]
        public void WithoutStockItTakesLongerAndIsDecidedAtTheStart()
        {
            Reload(save => save.sheets = 0);
            Assert.AreEqual(12, game.CleaningSecondsLeft(Room1), 0.001);
            game.StartCleaning(Room1);
            Wait(11.9);
            Assert.AreEqual(RoomState.Dirty, Room1.State);
            Wait(0.2);
            Assert.IsTrue(Room1.HasOldSheets);
            Assert.AreEqual(4, game.Stock.AmountOf(StockItem.Soap));
        }

        [Test]
        public void LewatiWaitsWhileTheOwnerWorks()
        {
            Reload(save => save.rooms[1].state = RoomState.Ready);
            Assert.IsTrue(game.StartSkipping());
            game.StartCleaning(Room1);
            Assert.IsFalse(game.IsSkipping);
            Assert.IsFalse(game.StartSkipping());
            game.PauseOwnerWork();
            Assert.IsTrue(game.StartSkipping());
        }

        [Test]
        public void AVisitorWaitsWhileTheOwnerCleans()
        {
            Load(DirtyHotel(2, 10));
            Reload(save => save.visitors.Add(save.minute + 3));
            game.StartCleaning(Room1);
            game.PassTime(20);
            Assert.IsTrue(game.IsGuestDue);
            Assert.IsEmpty(game.Missed);
        }

        [Test]
        public void AStandardRepairCanBeHandedOverHalfway()
        {
            JobTime repair = values.Jobs.Single(job => job.kind == JobKind.StandardRepair);
            var job = new Job { kind = JobKind.StandardRepair, roomNumber = 1 };
            job.Start(Worker.Owner);
            for (int i = 0; i < 10; i++) job.Work(1, repair.seconds[0]);
            job = job.Copy(); // What a saved game keeps.
            Assert.AreEqual(0.5, job.done, 0.0001);
            job.Start(Worker.Sari);
            for (int i = 0; i < 3; i++) job.Work(1, repair.seconds[4]);
            Assert.IsFalse(job.IsDone);
            job.Work(1, repair.seconds[4]);
            Assert.IsTrue(job.IsDone, "At level 5 the other half takes four seconds.");
            CollectionAssert.AreEqual(new[] { 10, 10 }, job.Divide(repair.xp));
        }

        [TestCase(0.29, 2, 8)]
        [TestCase(0.55, 5, 5)]
        [TestCase(0.999, 9, 1)]
        public void PointsLeftOverGoToTheOneWhoFinishes(double ownerPart, int owner, int sari)
        {
            var job = new Job();
            job.Start(Worker.Owner);
            job.Work(ownerPart, 1);
            job.Start(Worker.Sari);
            job.Work(1, 1);
            CollectionAssert.AreEqual(new[] { owner, sari }, job.Divide(10));
        }

        [Test]
        public void LevelsStartAtTheRightExperienceAndEndAtFive()
        {
            foreach (var (xp, level) in new[] { (0, 1), (29, 1), (30, 2), (99, 2), (100, 3), (250, 4), (499, 4), (500, 5) })
            {
                Reload(save => save.workers[0].xp[0] = xp);
                Assert.AreEqual(level, game.SkillLevel(Worker.Owner, Skill.Cleaning), "At " + xp);
            }
            game.CleanRoom(Room1);
            Assert.AreEqual(500, CleaningXp(Worker.Owner));
        }

        [Test]
        public void OldSavesStartWithoutExperience()
        {
            SaveData old = DirtyHotel(3, 9);
            old.cleanerHired = true;
            old.cleanerPaidDay = 3;
            old.cleanerRoom = 1; // Before the skills, a save only said where she was.
            Load(old);
            Assert.AreEqual(0, CleaningXp(Worker.Owner));
            game.PassTime(1);
            Assert.AreEqual(1, game.Cleaner.RoomNumber);
            game.PassTime(5 + 16);
            Assert.AreEqual(RoomState.Ready, Room1.State);
            Assert.AreEqual(10, CleaningXp(Worker.Sari));
        }

        [Test]
        public void ADamagedJobIsNoticed()
        {
            game.StartCleaning(Room1);
            Wait(4);
            SaveData save = game.ToSave();
            Assert.IsNull(save.FindProblem());
            save.jobs[0].done = 0.9;
            Assert.IsNotNull(save.FindProblem(), "The parts don't add up any more.");
        }
    }
}

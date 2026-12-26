using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>What the staff do besides their main work: the leaves in the yard and the towels.</summary>
    public sealed class ChoreTests
    {
        private EconomyValues values;
        private HotelGame game;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0; // Each test decides who comes.
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.InvitesPerDay = 3;
            values.Helpers = new[] { new HelperValues { role = HelperRole.Receptionist, wage = 25000, roomsNeeded = 2 } };
            game = new HotelGame(values, () => 0.5);
            game.AddTestMoney(5000000);
            game.TidyLand();
            Build(1);
            game.OpenBusiness();
            Build(2);
            game.AddTestStays(12);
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

        private void PassUntil(int day, int hour, int minute = 0) => game.PassTime(GameClock.StartOfDay(day) + hour * 60 + minute - game.Clock.Minute);

        /// <summary>Sari at this level of cleaning, on day 3 at 07.00, with leaves in the yard.</summary>
        private void HireSari(int level)
        {
            PassUntil(3, 7);
            Assert.IsTrue(game.HireCleaner());
            SaveData save = game.ToSave();
            save.workers.RemoveAll(item => item.worker == Worker.Sari);
            var skills = new WorkerSkills { worker = Worker.Sari };
            skills.xp[(int)Skill.Cleaning] = game.XpForLevel(level);
            save.workers.Add(skills);
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            Assert.AreEqual(level, game.SkillLevel(Worker.Sari, Skill.Cleaning));
        }

        /// <summary>A guest in Kamar 1 who asks for a towel at this time today.</summary>
        private Guest GuestAsksAt(int hour, int minute = 0)
        {
            Guest guest = game.GuestArrives();
            int bells = 0;
            game.GuestCameToTable += () => bells++;
            Assert.IsTrue(game.GuestReachesTable(guest));
            Assert.IsFalse(game.GuestReachesTable(guest));
            Assert.AreEqual(1, bells);
            game.AnswerQuestion();
            Assert.IsTrue(game.AssignRoom(game.Rooms[0]));
            Assert.IsTrue(game.CollectPayment());
            Assert.IsTrue(game.GuestReachesRoom(guest));
            guest.Stay.towelAskedAt = GameClock.StartOfDay(game.Clock.Day) + hour * 60 + minute;
            guest.Stay.towelDueAt = guest.Stay.towelAskedAt + values.MinutesToBringTowel;
            guest.Stay.checkOutAt = GameClock.StartOfDay(game.Clock.Day + 1) + 12 * 60;
            return guest;
        }

        [Test]
        public void SariSweepsFromLevelTwoWhenNoRoomNeedsHer()
        {
            HireSari(1);
            PassUntil(3, 12);
            Assert.IsTrue(game.HasLeaves(0) && game.HasLeaves(1) && game.HasLeaves(2), "Not yet at level 1.");
            Assert.AreEqual(-1, game.PileOfCleaner);

            PassUntil(4, 7);
            HireAgain(2);
            int swept = 0;
            game.CleanerSwept += () => swept++;
            PassUntil(4, 8, 5);
            Assert.AreEqual(0, game.PileOfCleaner);
            PassUntil(4, 8, 45);
            Assert.IsFalse(game.HasLeaves(0));
            Assert.AreEqual(1, game.PileOfCleaner);
            PassUntil(4, 9, 25);
            Assert.IsTrue(game.IsYardTidy);
            Assert.AreEqual(-1, game.PileOfCleaner);
            Assert.AreEqual(1, swept);
        }

        private void HireAgain(int level)
        {
            SaveData save = game.ToSave();
            save.workers.First(item => item.worker == Worker.Sari).xp[(int)Skill.Cleaning] = game.XpForLevel(level);
            game = new HotelGame(values, () => 0.5, save);
        }

        [Test]
        public void ADirtyRoomComesBeforeTheLeaves()
        {
            HireSari(2);
            SaveData save = game.ToSave();
            save.rooms[0].state = RoomState.Dirty;
            game = new HotelGame(values, () => 0.5, save);
            PassUntil(3, 8, 10);
            Assert.IsTrue(game.IsCleanerCleaning);
            Assert.AreEqual(-1, game.PileOfCleaner);
            PassUntil(3, 12);
            Assert.AreEqual(RoomState.Ready, game.Rooms[0].State);
            Assert.IsTrue(game.IsYardTidy);
        }

        [Test]
        public void SariBringsTowelsFromLevelThree()
        {
            HireSari(3);
            PassUntil(3, 9);
            Guest guest = GuestAsksAt(10);
            var brought = new List<HelperRole?>();
            game.TowelBrought += (who, role) => brought.Add(role);
            PassUntil(3, 9, 30);
            Assert.IsTrue(game.StartSkipping());
            PassUntil(3, 10);
            Assert.IsTrue(game.IsSkipping, "The player doesn't have to do anything.");
            Assert.IsTrue(game.WillStaffBringTowel(guest));
            Assert.IsFalse(game.Tasks().Any(task => task.Kind == TaskKind.Towel));
            PassUntil(3, 10, 25);
            Assert.AreEqual(TowelState.OnTime, guest.Stay.Towel);
            CollectionAssert.AreEqual(new HelperRole?[] { null }, brought);
        }

        [Test]
        public void AtLevelTwoTheOwnerStillBringsTheTowel()
        {
            HireSari(2);
            PassUntil(3, 9);
            Guest guest = GuestAsksAt(10);
            PassUntil(3, 9, 30);
            game.StartSkipping();
            game.PassTime(60);
            Assert.IsFalse(game.IsSkipping);
            Assert.IsFalse(game.WillStaffBringTowel(guest));
            Assert.IsTrue(game.Tasks().Any(task => task.Kind == TaskKind.Towel));
            PassUntil(3, 10, 40);
            Assert.AreEqual(TowelState.Waiting, guest.Stay.Towel);
        }

        [Test]
        public void TheReceptionistBringsTowelsUntilEight()
        {
            Assert.IsTrue(game.Hire(HelperRole.Receptionist));
            PassUntil(3, 9);
            Guest guest = GuestAsksAt(18);
            var brought = new List<HelperRole?>();
            game.TowelBrought += (who, role) => brought.Add(role);
            PassUntil(3, 18, 10);
            Assert.IsTrue(game.WillStaffBringTowel(guest));
            game = new HotelGame(values, () => 0.5, game.ToSave());
            guest = game.Guests.Single();
            game.TowelBrought += (who, role) => brought.Add(role);
            PassUntil(3, 18, 30);
            Assert.AreEqual(TowelState.OnTime, guest.Stay.Towel);
            CollectionAssert.AreEqual(new HelperRole?[] { HelperRole.Receptionist }, brought);
        }

        [Test]
        public void SomeoneWhoLeavesTooSoonIsLeftToTheOwner()
        {
            Assert.IsTrue(game.Hire(HelperRole.Receptionist));
            PassUntil(3, 9);
            Guest guest = GuestAsksAt(15);
            guest.Stay.checkOutAt = guest.Stay.towelAskedAt + 20;
            PassUntil(3, 15, 5);
            Assert.IsTrue(game.IsWaitingForTowel(guest));
            Assert.IsFalse(game.WillStaffBringTowel(guest));
            Assert.IsTrue(game.Tasks().Any(task => task.Kind == TaskKind.Towel), "The owner reads about it in time.");
            Assert.IsFalse(game.CanSkip, "Lewati would miss it.");
        }

        [Test]
        public void TheReceptionistKeepsAPromiseOnTheLastDay()
        {
            Assert.IsTrue(game.Hire(HelperRole.Receptionist));
            PassUntil(3, 9);
            Guest guest = GuestAsksAt(10);
            PassUntil(3, 10, 5);
            Assert.IsTrue(game.WillStaffBringTowel(guest));
            Assert.IsTrue(game.Dismiss(HelperRole.Receptionist));
            Assert.IsTrue(game.WillStaffBringTowel(guest), "Today is paid.");
            PassUntil(3, 10, 30);
            Assert.AreEqual(TowelState.OnTime, guest.Stay.Towel);
        }

        [Test]
        public void ShortlyBeforeTheEndOfWorkTheOwnerIsAsked()
        {
            Assert.IsTrue(game.Hire(HelperRole.Receptionist));
            PassUntil(3, 9);
            Guest guest = GuestAsksAt(19, 45);
            PassUntil(3, 19, 50);
            Assert.IsTrue(game.IsWaitingForTowel(guest));
            Assert.IsFalse(game.WillStaffBringTowel(guest), "20.10 is after work.");
            PassUntil(3, 20, 15);
            Assert.AreEqual(TowelState.Waiting, guest.Stay.Towel);
            Assert.IsTrue(game.BringTowel(game.Rooms[0]));
        }
    }
}

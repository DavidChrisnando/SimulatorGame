using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Sweeping, inviting people from the street, and nights that pass by themselves.</summary>
    public sealed class YardTests
    {
        private EconomyValues values;
        private HotelGame game;
        private double luck;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.InvitesPerDay = 2;
            values.InviteChance = 0.5;
            values.InviteChanceWhenTidy = 0.9;
            values.StaysBeforeStock = 100;
            luck = 0.7;
            game = new HotelGame(values, () => luck);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
        }

        private void PassUntil(int day, int hour)
        {
            while (Loop.Goes(game.Clock.Minute < GameClock.StartOfDay(day) + hour * 60)) game.PassTime(1);
        }

        /// <summary>Continues at this time, on a day without visitors.</summary>
        private void ContinueAt(int day, int hour, bool isDirty = false)
        {
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(day) + hour * 60;
            save.plannedDay = day;
            save.visitors.Clear();
            if (isDirty) save.rooms[0].state = RoomState.Dirty;
            game = new HotelGame(values, () => luck, save);
        }

        [Test]
        public void LeavesFallEveryMorningAndCanBeSwept()
        {
            game.AddTestStays(2);
            int firstTimes = 0, tidied = 0;
            ContinueAt(2, 5);
            game.LeavesFell += () => firstTimes++;
            game.YardTidied += () => tidied++;
            Assert.IsFalse(game.HasLeaves(0));
            PassUntil(2, 7);
            Assert.IsTrue(game.HasLeaves(0) && game.HasLeaves(1) && game.HasLeaves(2));
            Assert.IsTrue(game.Sweep(0));
            Assert.IsFalse(game.Sweep(0));
            game = new HotelGame(values, () => luck, game.ToSave());
            game.YardTidied += () => tidied++;
            Assert.IsFalse(game.HasLeaves(0));
            Assert.IsTrue(game.Sweep(1));
            Assert.IsFalse(game.IsYardTidy);
            Assert.IsTrue(game.Sweep(2));
            Assert.IsTrue(game.IsYardTidy);
            Assert.AreEqual(1, firstTimes);
            Assert.AreEqual(1, tidied);
            PassUntil(3, 7);
            Assert.IsFalse(game.IsYardTidy);
        }

        [Test]
        public void PeopleComeMoreEasilyToATidyYard()
        {
            game.AddTestStays(2);
            ContinueAt(2, 5);
            PassUntil(2, 9);
            Assert.IsTrue(game.CanInvite);
            Assert.IsFalse(game.Invite(), "With leaves everywhere the chance is 50%.");
            for (int i = 0; i < HotelGame.LeafPiles; i++) game.Sweep(i);
            Assert.IsTrue(game.Invite());
            Assert.IsTrue(game.IsGuestDue);
            Assert.IsFalse(game.CanInvite);
            Assert.IsNotNull(game.GuestArrives());
            Assert.AreEqual(1, game.InvitedGuests);
        }

        [Test]
        public void TheNumberOfInvitationsIsLimitedAndSaved()
        {
            game.AddTestStays(2);
            ContinueAt(2, 9);
            Assert.IsFalse(game.Invite());
            game = new HotelGame(values, () => luck, game.ToSave());
            Assert.IsFalse(game.Invite());
            Assert.IsFalse(game.CanInvite);
            ContinueAt(3, 9);
            Assert.IsTrue(game.CanInvite);
        }

        [Test]
        public void NobodyIsInvitedToAFullHotelOrAtNight()
        {
            Assert.IsFalse(game.CanInvite, "The first guests come by themselves.");
            game.AddTestStays(2);
            ContinueAt(2, 21);
            Assert.IsFalse(game.CanInvite);
            ContinueAt(3, 9, true);
            Assert.IsFalse(game.CanInvite);
        }

        [Test]
        public void AQuietNightPassesByItself()
        {
            values.NightsAreQuick = true;
            game.AddTestStays(2);
            ContinueAt(2, 21);
            PassUntil(2, 22);
            Assert.IsTrue(game.IsSkipping && game.IsQuickNight);
            PassUntil(3, 0);
            Assert.IsFalse(game.IsSkipping, "The wrap-up of the day comes first.");
            game.PassTime(1);
            Assert.IsTrue(game.IsSkipping);
            PassUntil(3, 6);
            Assert.IsFalse(game.IsSkipping, "The morning has its own work.");
        }

        [Test]
        public void ADirtyRoomKeepsTheNightAtItsNormalSpeed()
        {
            values.NightsAreQuick = true;
            game.AddTestStays(2);
            ContinueAt(2, 21, true);
            PassUntil(2, 23);
            Assert.IsFalse(game.IsSkipping);
            game.CleanRoom(game.Rooms[0]);
            game.PassTime(1);
            Assert.IsTrue(game.IsSkipping);
        }
    }
}

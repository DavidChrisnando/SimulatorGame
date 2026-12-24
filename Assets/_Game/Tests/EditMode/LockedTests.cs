using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The list of what is still locked. It must agree with what the rules really open.</summary>
    public sealed class LockedTests
    {
        private EconomyValues values;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.Helpers = new[]
            {
                new HelperValues { role = HelperRole.Receptionist, wage = 25000, roomsNeeded = 2 },
                new HelperValues { role = HelperRole.Technician, wage = 30000, roomsNeeded = 3 }
            };
            values.RoomExtras = new[]
            {
                new RoomExtraValues { kind = RoomExtras.Bathroom, cost = 900000, starsNeeded = 1 },
                new RoomExtraValues { kind = RoomExtras.PremiumBed, cost = 1500000, starsNeeded = 2 }
            };
        }

        private HotelGame Game(int rooms = 1, int stars = 0, bool sari = false)
        {
            long now = 9 * GameClock.MinutesPerDay + 10 * 60;
            var save = new SaveData { minute = now, balance = 100000, ownsPlot = true, isOpen = true, hadPayingGuest = true, plannedDay = 10, stars = stars };
            for (int i = 1; i <= rooms; i++) save.rooms.Add(new RoomSave { state = RoomState.Ready });
            save.cleanerHired = sari;
            save.hasWestLand = rooms > 3;
            Assert.IsNull(save.FindProblem());
            return new HotelGame(values, () => 0.5, save);
        }

        private static List<LockedKind> Kinds(HotelGame game) => game.LockedThings().Select(thing => thing.Kind).ToList();

        [Test]
        public void ANewHotelSeesTheBankAndSariWithTheirLevels()
        {
            HotelGame game = Game();
            Assert.AreEqual(1, game.Level);
            LockedThing bank = game.LockedThings().Single(thing => thing.Kind == LockedKind.Bank);
            Assert.AreEqual(LockedNeed.Level, bank.Need);
            Assert.AreEqual(1, bank.Has);
            Assert.AreEqual(LevelGoal.BankLevel, bank.Needed);
            CollectionAssert.Contains(Kinds(game), LockedKind.Sari);
            CollectionAssert.DoesNotContain(Kinds(game), LockedKind.SariSweeps, "She doesn't work here yet.");
        }

        [Test]
        public void WithSariThePlayerSeesWhatSheCanLearn()
        {
            HotelGame game = Game(2, 0, true);
            LockedThing sweeps = game.LockedThings().Single(thing => thing.Kind == LockedKind.SariSweeps);
            Assert.AreEqual(LockedNeed.SariSkill, sweeps.Need);
            Assert.AreEqual(HotelGame.LevelForSweeping, sweeps.Needed);
            CollectionAssert.Contains(Kinds(game), LockedKind.SariBringsTowels);
        }

        [Test]
        public void AStarTakesItsThingsOffTheList()
        {
            CollectionAssert.IsSubsetOf(new[] { LockedKind.Bathroom, LockedKind.PremiumBed }, Kinds(Game(2)));
            List<LockedKind> after = Kinds(Game(2, 1));
            CollectionAssert.DoesNotContain(after, LockedKind.Bathroom);
            CollectionAssert.DoesNotContain(after, LockedKind.Room3);
            CollectionAssert.Contains(after, LockedKind.PremiumBed);
        }

        [Test]
        public void WhatTheListCallsOpenIsReallyOpen()
        {
            for (int rooms = 1; rooms <= 4; rooms++)
            {
                HotelGame game = Game(rooms, rooms > 2 ? 1 : 0);
                List<LockedKind> locked = Kinds(game);
                Assert.AreEqual(!game.HasBank, locked.Contains(LockedKind.Bank));
                Assert.AreEqual(!game.HasTeam, locked.Contains(LockedKind.Sari));
                Assert.AreEqual(!game.CanHire(HelperRole.Receptionist), locked.Contains(LockedKind.Receptionist));
                Assert.AreEqual(!game.CanHire(HelperRole.Technician), locked.Contains(LockedKind.Technician));
            }
        }
    }
}

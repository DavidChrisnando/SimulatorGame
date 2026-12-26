using System.Linq;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>Rain on some days, and the stranger who waits under the hotel's roof until it is dry.</summary>
    public sealed class RainTests
    {
        private EconomyValues values;
        private double chance;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.StaysBeforeStock = values.StaysBeforeToilet = 100;
            values.InvitesPerDay = 1;
            values.InviteChanceInRain = 0.5;
            values.RainChance = 1;
            chance = 0.3;
        }

        private HotelGame Open(int stays = 2)
        {
            var game = new HotelGame(values, () => chance);
            game.AddTestMoney(5000000);
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(stays);
            return game;
        }

        private HotelGame At(HotelGame game, int day, int minuteOfDay)
        {
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(day) + minuteOfDay;
            save.plannedDay = day;
            save.visitors.Clear();
            Assert.IsNull(save.FindProblem());
            return new HotelGame(values, () => chance, save);
        }

        private void PassMinutes(HotelGame game, int minutes)
        {
            for (int i = 0; i < minutes; i++) game.PassTime(1);
        }

        /// <summary>Continues on day 3 when the stranger stands there.</summary>
        private HotelGame WithStranger(int stays = 2)
        {
            HotelGame game = At(Open(stays), 3, 13 * 60);
            for (int i = 0; i < 8 * 60 && !game.IsRaining; i++) PassMinutes(game, 1);
            Assert.IsTrue(game.IsRaining);
            PassMinutes(game, 5);
            return game;
        }

        [Test]
        public void ItRainsOnceADayBetweenHalfPastOneAndNine()
        {
            HotelGame game = At(Open(), 3, 0);
            int started = 0, stopped = 0, wet = 0;
            game.RainStarted += () => started++;
            game.RainStopped += () => stopped++;
            for (int i = 0; i < GameClock.MinutesPerDay - 1; i++)
            {
                PassMinutes(game, 1);
                Assert.AreEqual(game.IsRaining, game.RainStrength > 0);
                Assert.LessOrEqual(game.RainStrength, 1);
                if (!game.IsRaining) continue;
                wet++;
                Assert.IsTrue(game.Clock.MinuteOfDay >= 13 * 60 + 30 && game.Clock.MinuteOfDay < 21 * 60);
            }
            Assert.AreEqual(1, started);
            Assert.AreEqual(1, stopped);
            Assert.IsTrue(wet >= 80 && wet <= 120, wet + " minutes");
        }

        [Test]
        public void TheFirstDaysAndADryGameHaveNoRain()
        {
            for (int day = 1; day <= 2; day++) AssertDry(At(Open(), day, 13 * 60));
            values.RainChance = 0;
            AssertDry(At(Open(), 4, 13 * 60));
        }

        private void AssertDry(HotelGame game)
        {
            game.RainStarted += () => Assert.Fail("It rains.");
            PassMinutes(game, 8 * 60);
        }

        [Test]
        public void SomeDaysAreDryAndSomeAreWetAndLoadingChangesNothing()
        {
            values.RainChance = 0.35;
            HotelGame game = Open();
            bool[] rain = Enumerable.Range(3, 100).Select(day => RainsOn(game, day)).ToArray();
            Assert.IsTrue(rain.Count(wet => wet) > 20 && rain.Count(wet => wet) < 50, rain.Count(wet => wet) + " days of 100");
            CollectionAssert.AreEqual(rain, Enumerable.Range(3, 100).Select(day => RainsOn(game, day)).ToArray());
        }

        private bool RainsOn(HotelGame game, int day) => Enumerable.Range(0, 9).Any(i => At(game, day, 13 * 60 + 30 + i * 50).IsRaining);

        [Test]
        public void TheStrangerTakesTheFreeRoom()
        {
            HotelGame game = WithStranger();
            Assert.IsTrue(game.CanTalkToStranger);
            Assert.IsTrue(game.IsFirstStranger);
            Assert.IsTrue(game.TalkToStranger());
            Assert.IsFalse(game.IsFirstStranger);
            Assert.IsTrue(game.IsGuestDue);
            Assert.AreEqual(1, game.InvitedGuests);
            Assert.IsFalse(game.CanTalkToStranger, "Only once.");
            Assert.IsFalse(game.TalkToStranger());
            Assert.IsFalse(At(game, 3, game.Clock.MinuteOfDay).HasShelteringStranger, "Loading doesn't bring a second one.");
        }

        [Test]
        public void SomeStrangersOnlyWaitForTheRainToStop()
        {
            chance = 0.6;
            HotelGame game = WithStranger();
            Assert.IsFalse(game.TalkToStranger());
            Assert.IsFalse(game.IsGuestDue);
            Assert.IsTrue(game.HasShelteringStranger, "Nobody has to go out into the rain.");
            Assert.IsFalse(game.CanTalkToStranger);
            Assert.IsTrue(game.CanInvite, "It doesn't count as an invitation.");
            Assert.IsFalse(At(game, 3, game.Clock.MinuteOfDay).CanTalkToStranger, "Loading doesn't give a second chance.");
            PassMinutes(game, 120);
            Assert.IsFalse(game.HasShelteringStranger);
        }

        [Test]
        public void WithoutAFreeRoomTheyAreOnlyThankful()
        {
            HotelGame game = WithStranger();
            SaveData save = game.ToSave();
            save.rooms[0].state = RoomState.Dirty;
            game = new HotelGame(values, () => chance, save);
            Assert.IsTrue(game.CanTalkToStranger);
            Assert.IsFalse(game.TalkToStranger());
            Assert.IsFalse(game.IsGuestDue);
        }

        [Test]
        public void ANewHotelHasNoStrangers()
        {
            Assert.IsFalse(WithStranger(1).HasShelteringStranger);
        }
    }
}

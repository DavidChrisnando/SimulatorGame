using System.Collections.Generic;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The exercise on Sunday morning and the music on Friday evening, which are only for fun.</summary>
    public sealed class GatheringTests
    {
        private const int Friday = 5;
        private const int Sunday = 7;

        private EconomyValues values;

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.VisitorsOnWeekday = values.VisitorsAtWeekend = 0;
            values.ExtraVisitorChance = 0;
            values.DaysBetweenEvents = 0;
            values.StaysBeforeStock = values.StaysBeforeToilet = 100;
            values.StreetGathers = true;
        }

        private HotelGame Open(int stays = 4)
        {
            var game = new HotelGame(values, () => 0.3);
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
            return new HotelGame(values, () => 0.3, save);
        }

        [Test]
        public void TheStreetGathersTwiceAWeek()
        {
            var told = new List<string>();
            for (int day = 1; day <= 7; day++)
            {
                HotelGame game = At(Open(), day, 0);
                int today = day;
                game.GatheringStarted += kind => told.Add($"{today} {kind} {GameClock.FormatTime(game.Clock.Minute)}");
                game.GatheringEnded += kind => told.Add($"{today} no {kind} {GameClock.FormatTime(game.Clock.Minute)}");
                for (int i = 0; i < GameClock.MinutesPerDay - 1; i++) game.PassTime(1);
            }
            CollectionAssert.AreEqual(new[]
            {
                "5 Music " + GameClock.FormatTime(19 * 60 + 10), "5 no Music " + GameClock.FormatTime(20 * 60 + 40),
                "7 Exercise " + GameClock.FormatTime(6 * 60 + 10), "7 no Exercise " + GameClock.FormatTime(7 * 60 + 40)
            }, told);
        }

        [Test]
        public void PeopleSetOutBeforeItStarts()
        {
            int leave = HotelGame.ExerciseStarts - HotelGame.MinutesToGather;
            Assert.AreEqual(Gathering.None, At(Open(), Sunday, leave - 1).GatheringAhead);
            HotelGame game = At(Open(), Sunday, leave);
            Assert.AreEqual(Gathering.Exercise, game.GatheringAhead);
            Assert.AreEqual(Gathering.None, game.GatheringNow);
            Assert.AreEqual(Gathering.Exercise, At(Open(), Sunday, HotelGame.ExerciseEnds - 1).GatheringAhead);
            Assert.AreEqual(Gathering.None, At(Open(), Sunday, HotelGame.ExerciseEnds).GatheringAhead);
        }

        [Test]
        public void NobodyComesToANewHotelOrDuringTheCelebrationOrWhenSwitchedOff()
        {
            Assert.AreEqual(Gathering.None, At(Open(1), Friday, 19 * 60 + 30).GatheringNow);
            Assert.AreEqual(Gathering.Music, At(Open(), Friday, 19 * 60 + 30).GatheringNow);
            values.FirstEventDay = Friday;
            values.DaysBetweenEvents = 14;
            Assert.AreEqual(Gathering.None, At(Open(), Friday, 19 * 60 + 30).GatheringNow);
            values.DaysBetweenEvents = 0;
            values.StreetGathers = false;
            Assert.AreEqual(Gathering.None, At(Open(), Friday, 19 * 60 + 30).GatheringNow);
        }

        [Test]
        public void RainSendsEverybodyHomeButAnEarlierShowerDoesNot()
        {
            values.RainChance = 1;
            int calledOff = 0, whole = 0;
            for (int friday = Friday; friday < Friday + 7 * 60; friday += 7)
            {
                HotelGame game = At(Open(), friday, 13 * 60);
                bool isOver = false, wasWetBefore = false, wasWetDuring = false;
                int minutes = 0;
                game.GatheringEnded += _ => isOver = true;
                while (game.Clock.MinuteOfDay < 21 * 60)
                {
                    game.PassTime(1);
                    bool isTime = game.Clock.MinuteOfDay >= HotelGame.MusicStarts && game.Clock.MinuteOfDay < HotelGame.MusicEnds;
                    if (game.IsRaining && !isTime && game.Clock.MinuteOfDay < HotelGame.MusicStarts) wasWetBefore = true;
                    if (game.IsRaining && isTime) wasWetDuring = true;
                    if (game.GatheringNow == Gathering.None) continue;
                    minutes++;
                    Assert.IsFalse(game.IsRaining);
                    Assert.IsFalse(isOver, "They don't come back.");
                }
                if (wasWetDuring) calledOff++;
                else if (wasWetBefore) whole++;
                if (!wasWetDuring) Assert.AreEqual(HotelGame.MusicEnds - HotelGame.MusicStarts, minutes, "Day " + friday);
                else Assert.Less(minutes, HotelGame.MusicEnds - HotelGame.MusicStarts);
            }
            Assert.Greater(calledOff, 0);
            Assert.Greater(whole, 0);
        }

        [Test]
        public void JoiningCountsOnceADayAndIsSaved()
        {
            HotelGame game = At(Open(), Sunday, 7 * 60);
            long money = game.Wallet.Balance;
            Assert.IsTrue(game.JoinGathering());
            Assert.IsFalse(game.JoinGathering());
            Assert.AreEqual(1, game.GatheringsJoined);
            Assert.AreEqual(money, game.Wallet.Balance);

            game = At(game, Sunday, 7 * 60 + 10);
            Assert.AreEqual(1, game.GatheringsJoined);
            Assert.IsFalse(game.JoinGathering());
            game = At(game, Friday + 7, 20 * 60);
            Assert.IsTrue(game.JoinGathering());
            Assert.AreEqual(2, game.GatheringsJoined);
            Assert.IsFalse(At(game, Friday + 7, 21 * 60).JoinGathering(), "It is over.");
        }

        [Test]
        public void OlderSavesHaveNeverJoinedAndNegativeNumbersAreDamage()
        {
            SaveData save = Open().ToSave();
            Assert.AreEqual(0, save.gatheringsJoined);
            Assert.AreEqual(0, new HotelGame(values, () => 0.3, save).GatheringsJoined);
            save.gatheringsJoined = -1;
            Assert.IsNotNull(save.FindProblem());
        }

        [Test]
        public void ItDoesNotStopLewati()
        {
            HotelGame game = At(Open(), Friday, 19 * 60);
            Assert.IsTrue(game.StartSkipping());
            while (game.Clock.MinuteOfDay < HotelGame.MusicEnds + 5)
            {
                game.PassTime(1);
                Assert.IsTrue(game.IsSkipping, "At " + game.Clock.MinuteOfDay);
            }
        }
    }
}

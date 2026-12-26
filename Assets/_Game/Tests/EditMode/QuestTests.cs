using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using HotelJuragan.Core;
using NUnit.Framework;

namespace HotelJuragan.Tests
{
    /// <summary>The stories of the neighbours: their order, their steps, saving, and that they change nothing else.</summary>
    public sealed class QuestTests
    {
        private EconomyValues values;
        private HotelGame game;
        private readonly List<QuestGiver> offers = new List<QuestGiver>();
        private readonly List<int> finished = new List<int>();

        [SetUp]
        public void SetUp()
        {
            values = TestValues.LikeTheGame();
            values.NeighboursHaveQuests = true;
            values.WarungOrdersPerDay = 3;
            offers.Clear();
            finished.Clear();
        }

        private void Open(int day, int hour, int stays = 3)
        {
            var save = new SaveData { minute = GameClock.StartOfDay(day) + hour * 60, balance = 100000, ownsPlot = true, isOpen = true, hadPayingGuest = true, plannedDay = day, demandSeed = 5 };
            for (int i = 1; i <= stays; i++)
            {
                save.stays.Add(new Stay { number = i, guestNumber = i, roomNumber = 1, stars = 4, arrivedAt = 1, paidAt = 2, checkOutAt = 3, leftAt = 3, roomPrice = 75000 });
            }
            save.rooms.Add(new RoomSave { state = RoomState.Dirty });
            Use(save);
        }

        private void Use(SaveData save)
        {
            Assert.IsNull(save.FindProblem());
            game = new HotelGame(values, () => 0.5, save);
            game.QuestOffered += offers.Add;
            game.QuestFinished += finished.Add;
        }

        private void PassUntil(int day, int hour, int minute = 0)
        {
            while (Loop.Goes(game.Clock.Minute < GameClock.StartOfDay(day) + hour * 60 + minute)) game.PassTime(1);
        }

        private bool DoStep()
        {
            QuestStep step = game.QuestStep;
            return step.IsTalk ? game.TalkAboutQuest(step.Person) : game.DoQuestAt(step.Place);
        }

        /// <summary>At ten in the morning everybody is there.</summary>
        private void WaitUntilReady()
        {
            while (Loop.Goes(!game.IsQuestStepReady || game.Clock.MinuteOfDay < 600 || game.Clock.MinuteOfDay > 960)) PassUntil(game.Clock.MinuteOfDay < 600 ? game.Clock.Day : game.Clock.Day + 1, 10);
        }

        [Test]
        public void EveryStoryCanBeFinishedAndSavedInEveryStep()
        {
            Open(3, 10);
            long money = game.Wallet.Balance;
            int soap = game.Stock.AmountOf(StockItem.Soap), paper = game.Stock.AmountOf(StockItem.Paper);
            for (int number = 1; number <= Quest.All.Count; number++)
            {
                Quest quest = Quest.All[number - 1];
                Assert.IsTrue(quest.Steps[0].IsTalk, "It starts with a yes.");
                for (int step = 0; step < quest.Steps.Count; step++)
                {
                    WaitUntilReady();
                    Assert.AreEqual(number, game.QuestNumber);
                    Assert.AreEqual(step, game.QuestSteps);
                    Assert.IsTrue(DoStep(), $"Step {step + 1} of story {number}");
                    Use(game.ToSave());
                }
                Assert.AreEqual(number, game.QuestsDone);
            }
            Assert.AreEqual(0, game.QuestNumber);
            Assert.IsNull(game.QuestStep);
            Assert.IsFalse(game.IsQuestStepReady);
            Assert.IsTrue(game.HasRecipe && game.HasRadio && game.HasStreetPhoto);
            Assert.AreEqual(4, game.FlowerStage);
            Assert.AreEqual(money, game.Wallet.Balance, "Neighbours don't pay for a favour.");
            Assert.AreEqual(soap, game.Stock.AmountOf(StockItem.Soap));
            Assert.AreEqual(paper, game.Stock.AmountOf(StockItem.Paper));
            PassUntil(game.Clock.Day + 3, 12);
            Assert.IsFalse(game.PostponeQuest());
        }

        [Test]
        public void NoStepCanBeSkipped()
        {
            Open(3, 10);
            foreach (QuestPlace place in System.Enum.GetValues(typeof(QuestPlace))) Assert.IsFalse(game.DoQuestAt(place), place.ToString());
            Assert.IsFalse(game.TalkAboutQuest(QuestGiver.PakRt));
            Assert.IsTrue(game.TalkAboutQuest(QuestGiver.BuSri));
            Assert.IsFalse(game.TalkAboutQuest(QuestGiver.BuSri), "The notebook has to be found first.");
            Assert.IsFalse(game.DoQuestAt(QuestPlace.Flowers));
            Assert.IsTrue(game.DoQuestAt(QuestPlace.Notebook));
            Assert.IsFalse(game.DoQuestAt(QuestPlace.Notebook));
            Assert.IsTrue(game.TalkAboutQuest(QuestGiver.BuSri));
            CollectionAssert.AreEqual(new[] { 1 }, finished);
        }

        [Test]
        public void TheFirstStoryWaitsForTheThirdStayAndIsToldOnce()
        {
            Open(3, 8, 2);
            PassUntil(3, 12);
            Assert.IsFalse(game.IsQuestStepReady);
            Assert.IsEmpty(offers);
            game.AddTestStays(1);
            PassUntil(3, 12, 1);
            CollectionAssert.AreEqual(new[] { QuestGiver.BuSri }, offers);
            Use(game.ToSave());
            PassUntil(5, 12);
            Assert.AreEqual(1, offers.Count, "Nobody asks again and again.");
            Assert.IsTrue(game.CanTalkAboutQuest(QuestGiver.BuSri), "She still wants to tell it.");
        }

        [Test]
        public void OneWholeDayLiesBetweenTwoStories()
        {
            Open(3, 10);
            Assert.IsTrue(DoStep() && DoStep() && DoStep());
            PassUntil(4, 12);
            Assert.IsFalse(game.IsQuestStepReady);
            PassUntil(5, 7, 59);
            Assert.IsFalse(game.CanTalkAboutQuest(QuestGiver.PakRt), "He comes at eight.");
            PassUntil(5, 9);
            Assert.IsTrue(game.CanTalkAboutQuest(QuestGiver.PakRt));
            CollectionAssert.AreEqual(new[] { QuestGiver.PakRt }, offers);
            PassUntil(5, 17, 30);
            Assert.IsFalse(game.CanTalkAboutQuest(QuestGiver.PakRt), "He goes home before his evening round.");
        }

        [Test]
        public void SomeoneWhoSaysLaterIsAskedAnotherDay()
        {
            Open(3, 10);
            Assert.IsTrue(game.PostponeQuest());
            Assert.IsFalse(game.CanTalkAboutQuest(QuestGiver.BuSri));
            Use(game.ToSave());
            Assert.IsFalse(game.IsQuestStepReady);
            PassUntil(4, 10);
            Assert.IsTrue(game.TalkAboutQuest(QuestGiver.BuSri));
            Assert.IsFalse(game.PostponeQuest(), "What has begun simply waits.");
            PassUntil(20, 10);
            Assert.IsTrue(game.DoQuestAt(QuestPlace.Notebook), "It is never too late.");
        }

        [Test]
        public void TheFlowersGrowWithOneWateringADay()
        {
            Open(9, 10);
            SaveData save = game.ToSave();
            save.questsDone = 1;
            save.questDay = 3;
            Use(save);
            Assert.AreEqual(0, game.FlowerStage);
            Assert.IsTrue(DoStep());
            Assert.AreEqual(0, game.FlowerStage);
            Assert.IsTrue(DoStep());
            Assert.AreEqual(1, game.FlowerStage);
            for (int stage = 2; stage <= 4; stage++)
            {
                Assert.IsFalse(DoStep(), "Not twice on one day.");
                PassUntil(game.Clock.Day + 1, 10);
                Assert.IsTrue(DoStep());
                Assert.AreEqual(stage, game.FlowerStage);
            }
            CollectionAssert.AreEqual(new[] { 2 }, finished);
        }

        [Test]
        public void TheNotebookLiesInTheSamePlaceAfterLoading()
        {
            Open(3, 10);
            int place = game.NotebookPlace(3);
            Use(game.ToSave());
            Assert.AreEqual(place, game.NotebookPlace(3));
            var places = new HashSet<int>();
            for (int seed = 1; seed < 60; seed++)
            {
                SaveData save = game.ToSave();
                save.demandSeed = seed;
                places.Add(new HotelGame(values, () => 0.5, save).NotebookPlace(3));
            }
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, places);
        }

        [Test]
        public void TheyCanBeSwitchedOff()
        {
            values.NeighboursHaveQuests = false;
            Open(3, 8);
            PassUntil(6, 12);
            Assert.IsEmpty(offers);
            Assert.IsFalse(game.IsQuestStepReady);
            Assert.IsFalse(game.TalkAboutQuest(QuestGiver.BuSri));
        }

        [Test]
        public void ImpossibleStoriesAreNoticedAndOldSavesHaveNone()
        {
            var old = new SaveData { rooms = { new RoomSave() } };
            Assert.IsNull(old.FindProblem());
            Assert.IsNotNull(Broken(save => save.questSteps = -1));
            Assert.IsNotNull(Broken(save => save.questsDone = Quest.All.Count + 1));
            Assert.IsNotNull(Broken(save => save.questSteps = Quest.All[0].Steps.Count));
            Assert.IsNotNull(Broken(save =>
            {
                save.questsDone = Quest.All.Count;
                save.questSteps = 1;
            }));
            Assert.IsNotNull(Broken(save =>
            {
                save.questDay = 0;
                save.questSteps = 1;
            }));
        }

        private static string Broken(System.Action<SaveData> change)
        {
            var save = new SaveData { rooms = { new RoomSave() }, questDay = 3 };
            change(save);
            return save.FindProblem();
        }

        [Test]
        public void EveryStepHasItsWords()
        {
            var texts = new GameTexts(File.ReadAllText(Path.GetFullPath(Path.Combine(FolderOfThisFile(), "..", "..", "Data", "Texts.txt"))));
            for (int number = 1; number <= Quest.All.Count; number++)
            {
                Has(texts, $"quest.{number}.title");
                Has(texts, $"quest.{number}.kept");
                for (int step = 1; step <= Quest.All[number - 1].Steps.Count; step++)
                {
                    Has(texts, $"quest.{number}.step.{step}");
                    Assert.LessOrEqual(texts.Get($"quest.{number}.step.{step}").Length, 45, "It is one row on the phone.");
                    if (Quest.All[number - 1].Steps[step - 1].IsTalk)
                    {
                        int parts = texts.CountLines($"quest.{number}.say.{step}");
                        Assert.Greater(parts, 0, $"quest.{number}.say.{step}");
                        Has(texts, $"quest.{number}.answer.{step}");
                        for (int part = 1; part <= parts; part++) Assert.LessOrEqual(texts.Get($"quest.{number}.say.{step}.{part}").Length, 120, "It fits in the bubble.");
                    }
                    else
                    {
                        Has(texts, $"quest.{number}.action.{step}");
                        Has(texts, $"quest.{number}.done.{step}");
                    }
                }
            }
        }

        private static void Has(GameTexts texts, string id) => Assert.IsTrue(texts.Has(id), id);

        private static string FolderOfThisFile([CallerFilePath] string path = "") => Path.GetDirectoryName(path);
    }
}

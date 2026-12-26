#if UNITY_EDITOR // TestScene only works in the Editor.
using System;
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>The stories of the neighbours in the real scene: the talks, the places, and what stays at the hotel.</summary>
    public sealed class QuestLookTest
    {
        private HotelDirector director;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheOwnerFindsTheNotebookOfBuSri()
        {
            yield return OpenHotel();
            yield return Continue(3, 10, _ => { });
            HotelGame game = director.Game;
            Assert.IsNull(GameObject.Find("Story notebook"), "Nothing lies there before she tells it.");
            var panel = Object.FindFirstObjectByType<ChoicePanel>();
            Object.FindFirstObjectByType<WarungSpot>().Act();
            Assert.AreEqual(Words("quest.busri.listen"), WordsOfChoice(1));
            yield return Choose(panel, 0);
            Assert.AreEqual(Words("quest.next"), WordsOfChoice(1));
            yield return Choose(panel, 0);
            Assert.IsFalse(game.IsQuestStarted);
            Assert.AreEqual(Words("quest.1.answer.1"), WordsOfChoice(1));
            Assert.AreEqual(Words("quest.later"), WordsOfChoice(2));
            yield return Choose(panel, 0);
            Assert.IsFalse(panel.IsOpen);
            Assert.IsTrue(game.IsQuestStarted);

            QuestSpot notebook = SpotAt("Story notebook spot");
            Assert.IsNotNull(GameObject.Find("Story notebook"));
            var arrow = Object.FindFirstObjectByType<GoalArrow>();
            Assert.IsNull(arrow.Target, "The player has to look for it.");
            yield return WalkTo(new Vector3(notebook.transform.position.x, 0f, 2.6f), 0.3f);
            var interactor = Object.FindFirstObjectByType<OwnerInteractor>();
            yield return WaitFor(() => interactor.Current == notebook, 5f, "the button at the notebook");
            Assert.AreEqual(Words("quest.1.action.2"), notebook.ActionLabel);
            interactor.PressButton();
            yield return null;
            yield return null;
            interactor.ReleaseButton();
            Assert.AreEqual(Words("quest.1.done.2"), notebook.InfoBody);
            Assert.AreEqual("", notebook.ActionLabel);
            Assert.IsNull(GameObject.Find("Story notebook"));
            Assert.AreEqual("Warung spot", arrow.Target.name);

            Assert.IsNull(GameObject.Find("Story recipe"));
            Object.FindFirstObjectByType<WarungSpot>().Act();
            yield return Choose(panel, 0);
            yield return Choose(panel, 0);
            yield return Choose(panel, 0);
            Assert.IsFalse(panel.IsOpen);
            Assert.AreEqual(1, game.QuestsDone);
            Assert.IsNotNull(GameObject.Find("Story recipe"), "It stands at the reception.");
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator PakRtComesWithHisStoryAndGoesHomeAfterwards()
        {
            yield return OpenHotel();
            yield return Continue(9, 10, save =>
            {
                save.questsDone = 1;
                save.questDay = 5;
            });
            var pakRt = Object.FindFirstObjectByType<PakRtSpot>();
            yield return WaitFor(() => pakRt.ActionLabel != "", 15f, "Pak RT to reach the gate");
            yield return new WaitForSeconds(10f);
            Assert.AreNotEqual("", pakRt.ActionLabel, "He waits longer than with news.");
            var panel = Object.FindFirstObjectByType<ChoicePanel>();
            pakRt.Act();
            yield return Choose(panel, 0);
            Assert.AreEqual(Words("quest.2.answer.1"), WordsOfChoice(1));
            yield return Choose(panel, 1); // Later.
            Assert.IsFalse(director.Game.IsQuestStarted);
            yield return WaitFor(() => pakRt.ActionLabel == "", 5f, "Pak RT to go home");

            yield return Continue(10, 10, _ => { });
            pakRt = Object.FindFirstObjectByType<PakRtSpot>();
            panel = Object.FindFirstObjectByType<ChoicePanel>();
            yield return WaitFor(() => pakRt.ActionLabel != "", 15f, "Pak RT to come again");
            pakRt.Act();
            yield return Choose(panel, 0);
            yield return Choose(panel, 0);
            Assert.IsTrue(director.Game.IsQuestStarted);
            Assert.AreEqual("Story flowers spot", Object.FindFirstObjectByType<GoalArrow>().Target.name);
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheFlowersGrowInFrontOfTheFence()
        {
            yield return OpenHotel();
            for (int step = 1; step <= 4; step++)
            {
                int now = step;
                yield return Continue(9 + step, 10, save =>
                {
                    save.questsDone = 1;
                    save.questSteps = now;
                    save.questDay = 8 + now;
                });
                QuestSpot spot = SpotAt("Story flowers spot");
                for (int stage = 1; stage <= 4; stage++) Assert.AreEqual(stage == now - 1, GameObject.Find("Story bougainvillea " + stage) != null, $"Stage {stage} before step {now + 1}");
                Assert.IsNotNull(GameObject.Find("Story flowers mark"));
                spot.Act();
                Assert.IsNotNull(GameObject.Find("Story bougainvillea " + now));
                Assert.IsNull(GameObject.Find("Story flowers mark"), "Enough for today.");
                Assert.AreEqual(Words("quest.2.done." + (now + 1)), spot.InfoBody);
            }
            Assert.AreEqual(2, director.Game.QuestsDone);
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheOwnerReachesEveryPlaceAndNothingIsSolid()
        {
            yield return OpenHotel();
            yield return Continue(20, 10, save =>
            {
                save.stars = 3;
                save.hasUpstairs = save.hasLaundry = save.hasToilet = save.hasBreakfastDisplay = save.hasCanopy = true;
                save.restaurantLevel = 3;
                save.decor = Enumerable.Repeat(2, Enum.GetValues(typeof(DecorSlot)).Length).ToList();
                save.questsDone = Quest.All.Count;
                save.questDay = 15;
            });
            foreach (string kept in new[] { "Story recipe", "Story photo", "Story old radio", "Story bougainvillea 4" }) Assert.IsNotNull(GameObject.Find(kept), kept);
            Assert.IsEmpty(GameObject.Find("Stories").GetComponentsInChildren<Collider>(true));
            Vector3 table = GameObject.Find("Point table").transform.position;
            var way = new NavMeshPath();
            foreach (string place in new[] { "Story hiding place 1", "Story hiding place 2", "Story hiding place 3", "Story flowers spot", "Story radio spot", "Story hotel photo spot", "Story gateway photo spot" })
            {
                Vector3 point = GameObject.Find(place).transform.position;
                Assert.IsTrue(NavMesh.SamplePosition(point, out NavMeshHit hit, 0.8f, NavMesh.AllAreas), place);
                NavMesh.CalculatePath(table, hit.position, NavMesh.AllAreas, way);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, place);
            }
            Assert.IsEmpty(Object.FindObjectsByType<QuestSpot>(FindObjectsSortMode.None).Where(spot => spot.ActionLabel != "" || spot.InfoTitle != ""), "All stories are over.");

            var phone = Object.FindFirstObjectByType<PhoneScreen>();
            phone.Open();
            phone.OpenApp(PhonePage.Quests);
            string rows = string.Join("\n", Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Select(text => text.text));
            StringAssert.Contains(Words("quest.title"), rows);
            StringAssert.Contains(Words("quest.4.title"), rows);
            StringAssert.Contains(Words("quest.4.kept"), rows);
            phone.Close();
        }

        private string Words(string id) => director.Texts.Get(id);

        private static string WordsOfChoice(int number) => GameObject.Find("Choice " + number).GetComponentInChildren<Text>().text;

        private static QuestSpot SpotAt(string name) => GameObject.Find(name).GetComponent<QuestSpot>();

        private static IEnumerator Choose(ChoicePanel panel, int index)
        {
            Assert.IsTrue(panel.IsOpen);
            panel.Choose(index);
            yield return null;
        }

        private IEnumerator OpenHotel()
        {
            TestScene.HasQuests = true;
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);
        }

        /// <summary>Closes the game and continues it at this hour of a day on which nobody comes by themselves.</summary>
        private IEnumerator Continue(int day, int hour, Action<SaveData> change)
        {
            yield return null; // Saving happens at the end of the frame.
            director = Object.FindFirstObjectByType<HotelDirector>();
            SaveData save = director.Game.ToSave();
            save.minute = GameClock.StartOfDay(day) + hour * 60;
            save.plannedDay = day;
            save.visitors.Clear();
            change(save);
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
            yield return null;
            yield return null; // By now the walkable area knows everything.
            director = Object.FindFirstObjectByType<HotelDirector>();
        }

        private IEnumerator WalkTo(Vector3 target, float distance)
        {
            OwnerController owner = director.Owner;
            yield return WaitFor(() =>
            {
                Vector3 offset = target - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                bool arrived = direction.magnitude < distance;
                owner.TouchMove = arrived ? Vector2.zero : direction.normalized;
                return arrived;
            }, 20f, "the owner to reach " + target);
        }

        private static IEnumerator WaitFor(Func<bool> condition, float seconds, string what)
        {
            float giveUpAt = Time.time + seconds;
            while (!condition())
            {
                Assert.Less(Time.time, giveUpAt, "Waited too long for " + what);
                yield return null;
            }
        }
    }
}
#endif

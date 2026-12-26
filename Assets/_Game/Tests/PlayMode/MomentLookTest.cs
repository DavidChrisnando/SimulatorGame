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
    /// <summary>The owner rests on the daybed and washes their hands, gets up again on free ground, and nobody's way is blocked.</summary>
    public sealed class MomentLookTest
    {
        private HotelDirector director;
        private RestSpot rest;
        private WashSpot wash;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheOwnerRestsOnTheDaybedUntilThePlayerMoves()
        {
            yield return OpenHotel();
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-0.6f, 0f, 6.5f));
            yield return WalkTo(rest.transform.position);
            OwnerController owner = director.Owner;
            var interactor = Object.FindFirstObjectByType<OwnerInteractor>();
            yield return WaitFor(() => interactor.Current == rest, 5f, "the button of the daybed");
            Assert.AreEqual(director.Texts.Get("action.rest"), rest.ActionLabel);
            var panel = Object.FindFirstObjectByType<ChoicePanel>();
            var moves = new[] { PersonMove.Sit, PersonMove.Sleep, PersonMove.Sing, PersonMove.Dance, PersonMove.Exercise };
            for (int i = 0; i < moves.Length; i++)
            {
                rest.Act();
                Assert.IsTrue(panel.IsOpen);
                Assert.AreEqual(director.Texts.Get("rest.choice." + (i + 1)), GameObject.Find("Choice " + (i + 1)).GetComponentInChildren<Text>().text);
                panel.Choose(i);
                Assert.IsFalse(panel.IsOpen);
                Assert.AreEqual((Moment)i, rest.Now);
                Vector3 place = owner.transform.position;
                long minute = director.Game.Clock.Minute;
                yield return new WaitForSeconds(1.5f);
                Assert.AreEqual(place, owner.transform.position, moves[i] + ": the owner stays there.");
                Assert.AreEqual(moves[i], WalkMotion.Of(owner).Playing);
                Assert.AreSame(rest, interactor.Current);
                Assert.AreEqual(director.Texts.Get("action.rest_end"), rest.ActionLabel);
                Assert.Greater(director.Game.Clock.Minute, minute, "The clock goes on.");
                if (moves[i] == PersonMove.Sleep) Assert.AreEqual(0.45f, place.y, 0.01f, "On the bed.");

                if (i % 2 == 0) rest.Act();
                else
                {
                    owner.TouchMove = Vector2.right;
                    yield return new WaitForSeconds(0.3f);
                    owner.TouchMove = Vector2.zero;
                }
                yield return null;
                Assert.IsNull(rest.Now);
                Assert.IsFalse(owner.IsSettled);
                yield return new WaitForSeconds(0.3f);
                Assert.AreEqual(PersonMove.None, WalkMotion.Of(owner).Playing);
                Assert.Less(owner.transform.position.y, 0.2f, "On the ground again.");
                Assert.IsTrue(NavMesh.SamplePosition(owner.transform.position, out _, 0.4f, NavMesh.AllAreas), "Beside the bed.");
                if (i % 2 == 1) yield return WalkTo(rest.transform.position);
            }
            Assert.AreEqual(director.Texts.Get("rest.tried_all"), rest.InfoBody);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheTapRunsWhileTheOwnerWashesTheirHands()
        {
            yield return OpenHotel();
            Assert.IsNull(GameObject.Find("Yard tap water"));
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-0.6f, 0f, 6.5f));
            yield return WalkTo(new Vector3(-5.2f, 0f, 7.2f));
            yield return WalkTo(wash.transform.position);
            var interactor = Object.FindFirstObjectByType<OwnerInteractor>();
            yield return WaitFor(() => interactor.Current == wash, 5f, "the button of the tap");
            wash.Act();
            yield return null;
            Assert.IsNotNull(GameObject.Find("Yard tap water"));
            Assert.AreEqual(PersonMove.Wash, WalkMotion.Of(director.Owner).Playing);
            Assert.IsTrue(director.Game.HasTried(Moment.WashHands));
            Assert.IsFalse(wash.CanAct);
            yield return new WaitForSeconds(3.3f);
            Assert.IsNull(GameObject.Find("Yard tap water"));
            Assert.AreEqual(director.Texts.Get("wash.done"), wash.InfoBody);
            Assert.IsTrue(wash.CanAct);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheOwnerSingsAndDancesToMusic()
        {
            yield return OpenHotel();
            var sounds = Object.FindFirstObjectByType<GameSounds>();
            yield return WalkTo(new Vector3(0f, 0f, 3f));
            yield return WalkTo(new Vector3(-0.6f, 0f, 6.5f));
            yield return WalkTo(rest.transform.position);
            Assert.IsNull(sounds.MusicNow);
            rest.Begin(Moment.Sing);
            yield return WaitFor(() => sounds.MusicNow == SoundKind.Song, 5f, "the song");
            rest.Act();
            yield return WaitFor(() => sounds.MusicNow == null, 5f, "the end of the song");
            rest.Begin(Moment.Dance);
            yield return WaitFor(() => sounds.MusicNow == SoundKind.Dance, 5f, "the music to dance to");
            Object.FindFirstObjectByType<TitleScreen>().Open();
            for (float until = Time.realtimeSinceStartup + 5f; sounds.MusicNow != null && Time.realtimeSinceStartup < until;) yield return null;
            Assert.IsNull(sounds.MusicNow, "The pause screen is quiet.");
            Time.timeScale = 1f;
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheyAreThereFromTheFirstRoomOnAndBlockNobody()
        {
            yield return TestScene.LoadNewGame();
            Assert.IsNull(GameObject.Find("Daybed"));
            Assert.IsNull(GameObject.Find("Yard tap"));
            yield return OpenHotel(save =>
            {
                save.stars = 3;
                save.hasUpstairs = save.hasWestLand = save.hasLaundry = save.hasToilet = save.hasBreakfastDisplay = save.hasCanopy = true;
                save.restaurantLevel = 3;
                save.decor = Enumerable.Repeat(2, Enum.GetValues(typeof(DecorSlot)).Length).ToList();
            });
            Assert.IsNotNull(GameObject.Find("Daybed"));
            Assert.IsNotNull(GameObject.Find("Yard tap"));
            Vector3 table = GameObject.Find("Point table").transform.position;
            var way = new NavMeshPath();
            foreach (string name in new[] { "Point door 1", "Point door 2", "Point door 3", "Point toilet", "Point yard 1", "Point yard 2", "Point Sari waiting", "Point Sari room 1", "Point Sari room 3" })
            {
                NavMesh.CalculatePath(table, GameObject.Find(name).transform.position, NavMesh.AllAreas, way);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, name);
            }
            foreach (ActionSpot spot in new ActionSpot[] { rest, wash })
            {
                Assert.IsTrue(NavMesh.SamplePosition(spot.transform.position, out NavMeshHit place, 0.3f, NavMesh.AllAreas), spot.name);
                NavMesh.CalculatePath(table, place.position, NavMesh.AllAreas, way);
                Assert.AreEqual(NavMeshPathStatus.PathComplete, way.status, spot.name);
            }
        }

        private IEnumerator OpenHotel(Action<SaveData> change = null)
        {
            yield return TestScene.LoadNewGame();
            director = Object.FindFirstObjectByType<HotelDirector>();
            HotelGame game = director.Game;
            game.TidyLand();
            game.StartBuilding(game.Rooms[0]);
            game.FinishBuilding(game.Rooms[0]);
            game.OpenBusiness();
            game.AddTestStays(4);
            yield return null; // Saving happens at the end of the frame.
            SaveData save = game.ToSave();
            save.minute = GameClock.StartOfDay(2) + 9 * 60;
            save.plannedDay = 2; // Nobody comes by themselves.
            save.visitors.Clear();
            change?.Invoke(save);
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
            yield return null;
            yield return null; // By now the walkable area knows everything.
            director = Object.FindFirstObjectByType<HotelDirector>();
            rest = Object.FindFirstObjectByType<RestSpot>();
            wash = Object.FindFirstObjectByType<WashSpot>();
        }

        private IEnumerator WalkTo(Vector3 target)
        {
            OwnerController owner = director.Owner;
            yield return WaitFor(() =>
            {
                Vector3 offset = target - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                bool arrived = direction.magnitude < 0.25f;
                owner.TouchMove = arrived ? Vector2.zero : direction.normalized;
                return arrived;
            }, 15f, "the owner to reach " + target);
            yield return null; // Gives the interactor a frame to notice where the owner is.
            yield return null;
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

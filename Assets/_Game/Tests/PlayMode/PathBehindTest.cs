#if UNITY_EDITOR // TestScene only works in the Editor.
using System;
using System.Collections;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>The path behind the hotel with its barriers and its garden, the clinic beside it, and the market at the end of the street.</summary>
    public sealed class PathBehindTest
    {
        private HotelDirector director;
        private OwnerController owner;

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator BothBarriersStopTheOwnerUntilTheFirstStar()
        {
            yield return Open(0);
            foreach (float x in new[] { -23f, 23f })
            {
                owner.MoveTo(new Vector3(x, 0f, 2f), Quaternion.identity);
                yield return Push(new Vector2(0f, 1f), 1.5f);
                Assert.Greater(owner.transform.position.z, 3.2f, "They walked up to it.");
                Assert.Less(owner.transform.position.z, 4f, "The barrier is closed.");
                Assert.AreEqual(director.Texts.Get("village.area.1"), owner.GetComponent<OwnerInteractor>().Current.InfoTitle);
            }
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheOwnerWalksRoundTheHotelAndStaysInSight()
        {
            yield return Open(1);
            owner.MoveTo(new Vector3(-23f, 0f, 2f), Quaternion.identity);
            var camera = Object.FindFirstObjectByType<FollowCamera>();
            foreach (Vector3 place in new[] { new Vector3(-23f, 0f, 19f), new Vector3(0f, 0f, 19f), new Vector3(23f, 0f, 19f), new Vector3(23f, 0f, 2f) })
            {
                camera.FaceNorth();
                yield return WalkTo(place);
                foreach (float turn in new[] { 0f, 90f, 90f, 90f })
                {
                    camera.Rotate(turn);
                    yield return null;
                    yield return null;
                    AssertInSight(camera);
                }
            }
            camera.FaceNorth(); // The joystick follows the camera.
            owner.MoveTo(new Vector3(0f, 0f, 19f), Quaternion.identity);
            yield return Push(new Vector2(0f, 1f), 1f);
            Assert.Greater(owner.transform.position.z, 19.5f, "They walked north.");
            Assert.Less(owner.transform.position.z, 20.5f, "Nobody walks into the houses.");
            yield return null;
            Assert.IsTrue(director.IsOwnerOutside);
            Assert.IsNotNull(GameObject.Find("Home button"), "The way back is one tap.");
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheEndOfTheStreetIsClosedUntilTheFirstStar()
        {
            yield return Open(0);
            owner.MoveTo(new Vector3(27f, 0f, 2.6f), Quaternion.identity);
            yield return Push(new Vector2(1f, 0f), 1.5f);
            Assert.Greater(owner.transform.position.x, 28.5f, "They walked up to it.");
            Assert.Less(owner.transform.position.x, 29.4f, "The market is closed.");
            Assert.AreEqual(director.Texts.Get("village.area.4"), owner.GetComponent<OwnerInteractor>().Current.InfoTitle);
        }

        [UnityTest]
        [Timeout(180000)]
        public IEnumerator TheOwnerWalksOverTheMarketAndStaysInSight()
        {
            yield return Open(1); // At 09.30, when half of the people are still there.
            Assert.IsNotNull(GameObject.Find("Market hall"), "The market is missing. Run Build Neighbourhood.");
            Assert.IsNotNull(GameObject.Find("Market seller 1"));
            Assert.IsNotNull(GameObject.Find("Market buyer 3"));
            Assert.IsNull(GameObject.Find("Market buyer 4"), "They went home at 09.00.");
            Assert.IsNull(GameObject.Find("Market covers"), "The goods are for sale.");
            owner.MoveTo(new Vector3(27f, 0f, 2.5f), Quaternion.identity);
            var camera = Object.FindFirstObjectByType<FollowCamera>();
            foreach (Vector3 place in new[]
            {
                new Vector3(45f, 0f, 2.3f), new Vector3(51f, 0f, 2.3f), new Vector3(50.3f, 0f, 5f), new Vector3(50.3f, 0f, 13f),
                new Vector3(47.9f, 0f, 14.9f), new Vector3(47.9f, 0f, 18.5f), new Vector3(57f, 0f, 18.7f), new Vector3(47.9f, 0f, 18.5f), new Vector3(47.9f, 0f, 14.9f), new Vector3(50.3f, 0f, 13.7f), new Vector3(59f, 0f, 13.7f),
                new Vector3(63.4f, 0f, 13.2f), new Vector3(63.6f, 0f, 5f), new Vector3(57f, 0f, 5f)
            })
            {
                camera.FaceNorth();
                yield return WalkTo(place);
                foreach (float turn in new[] { 0f, 90f, 90f, 90f })
                {
                    camera.Rotate(turn);
                    yield return null;
                    yield return null;
                    AssertInSight(camera);
                    foreach (string stall in new[] { "Market hall model", "Market stall 1 model", "Market stall 4 model", "Market fish model" })
                    {
                        var part = GameObject.Find(stall).GetComponent<Renderer>();
                        Assert.IsTrue(part.enabled && part.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly, stall + " disappeared at " + place);
                    }
                }
            }
            camera.FaceNorth();
            yield return Push(new Vector2(0f, -1f), 4f);
            Assert.Greater(owner.transform.position.z, -2.7f, "The road has an edge there too.");
            Assert.IsTrue(director.IsOwnerOutside);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheGardenGivesFoodForBreakfast()
        {
            yield return Open(1);
            HotelGame game = director.Game;
            owner.MoveTo(new Vector3(-22f, 0f, 12.6f), Quaternion.Euler(0f, 90f, 0f));
            yield return null;
            yield return null;
            var interactor = owner.GetComponent<OwnerInteractor>();
            Assert.IsInstanceOf<GardenSpot>(interactor.Current);
            Assert.IsNotNull(GameObject.Find("Gardener"));
            int before = game.Stock.AmountOf(StockItem.Food);
            interactor.Current.Act();
            var harvest = Object.FindFirstObjectByType<GardenGame>();
            Assert.IsTrue(harvest.IsOpen);
            for (int piece = 0; piece < 4; piece++)
            {
                harvest.TapPiece(piece);
                harvest.TapPlace(harvest.PlaceFor(piece));
            }
            Assert.AreEqual(before + 2, game.Stock.AmountOf(StockItem.Food));
            yield return WaitFor(() => !harvest.IsOpen, 3f, "the game to close");
            Assert.IsTrue(owner.ControlsEnabled);
            Assert.AreEqual("", interactor.Current.ActionLabel, "It has to grow first.");
            Assert.IsNotNull(GameObject.Find("Garden rows 1"));
            Assert.IsNull(GameObject.Find("Garden rows 3"));
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheClinicHelpsForFreeAndLosesNoTime()
        {
            yield return Open(0);
            HotelGame game = director.Game;
            owner.MoveTo(new Vector3(-10f, 0f, 0f), Quaternion.identity);
            yield return null;
            long balance = game.Wallet.Balance;
            double minute = game.Clock.Minute;
            var visit = Object.FindFirstObjectByType<ClinicVisit>();
            owner.GetComponent<OwnerBump>().Hit(owner.transform.position + Vector3.right, Vector3.forward);
            Assert.IsTrue(visit.IsBusy, "A hit brings the owner to the clinic.");
            visit.Recover(); // Twice does nothing more.
            var panel = Object.FindFirstObjectByType<ChoicePanel>();
            yield return WaitFor(() => panel.IsOpen, 8f, "the midwife");
            Assert.Less(Vector3.Distance(owner.transform.position, ClinicVisit.WakesAt), 0.15f, "Nothing solid pushed them away.");
            foreach (Collider solid in Physics.OverlapCapsule(ClinicVisit.WakesAt + Vector3.up * 0.4f, ClinicVisit.WakesAt + Vector3.up * 1.4f, 0.3f, ~0, QueryTriggerInteraction.Ignore))
            {
                Assert.IsTrue(solid.transform.IsChildOf(owner.transform), solid.name + " stands where the owner wakes up.");
            }
            Assert.IsFalse(director.IsOwnerOutside, "The clock keeps its usual speed.");
            Assert.IsNotNull(GameObject.Find("Midwife"));
            Assert.IsNull(GameObject.Find("Clinic dark"));
            var gateway = GameObject.Find("Gapura east").GetComponent<HideWhenBlocking>();
            yield return null;
            Assert.IsTrue(gateway.IsHidden, "Its post would cover the sign of the clinic.");
            Assert.LessOrEqual(game.Clock.Minute - minute, 1, "The clock stood still.");
            Assert.AreEqual(balance, game.Wallet.Balance);
            yield return new WaitForSecondsRealtime(0.5f);
            panel.Choose(0);
            yield return null;
            yield return null;
            Assert.IsTrue(owner.ControlsEnabled);
            owner.MoveTo(new Vector3(16f, 0f, 0f), Quaternion.identity);
            for (int i = 0; i < 90 && gateway.IsHidden; i++) yield return null; // The camera follows softly.
            Assert.IsFalse(gateway.IsHidden, "It is back as soon as the owner walks.");
        }

        /// <summary>Everything solid between the owner and the camera hides, so nothing covers them for long.</summary>
        private void AssertInSight(FollowCamera camera)
        {
            Vector3 head = owner.transform.position + Vector3.up * 1.4f;
            Vector3 way = camera.transform.position - head;
            foreach (RaycastHit hit in Physics.RaycastAll(head, way.normalized, way.magnitude))
            {
                foreach (Renderer part in hit.collider.GetComponents<Renderer>())
                {
                    bool isDrawn = part.enabled && !part.forceRenderingOff && part.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                    Assert.IsFalse(isDrawn, part.name + " covers the owner at " + owner.transform.position);
                }
                var house = hit.collider.GetComponentInParent<HideWhenBlocking>();
                if (house != null) Assert.IsTrue(house.IsHidden, house.name + " covers the owner.");
            }
        }

        private IEnumerator Open(int stars)
        {
            yield return TestScene.LoadNewGame();
            FindParts();
            HotelGame game = director.Game;
            game.AddTestMoney(5000000);
            game.TidyLand();
            while (!game.Rooms[0].IsBuilt)
            {
                Assert.IsTrue(game.StartBuilding(game.Rooms[0]));
                game.FinishBuilding(game.Rooms[0]);
            }
            game.OpenBusiness();
            game.AddTestStays(6);
            Assert.IsTrue(game.BuyBreakfastDisplay());
            yield return null; // Saving happens at the end of the frame.
            SaveData save = game.ToSave();
            save.stars = stars;
            save.plannedDay = 2;
            save.visitors.Clear();
            save.minute = GameClock.StartOfDay(2) + 9 * 60 + 30;
            Assert.IsNull(save.FindProblem());
            director.enabled = false; // So it can't write over this save.
            SaveFile.Write(save);
            yield return TestScene.LoadAgain();
            FindParts();
            Object.FindFirstObjectByType<TitleScreen>().PressUpper();
            yield return null;
        }

        private void FindParts()
        {
            director = Object.FindFirstObjectByType<HotelDirector>();
            owner = director.Owner;
        }

        private IEnumerator Push(Vector2 direction, float seconds)
        {
            owner.TouchMove = direction;
            yield return new WaitForSeconds(seconds);
            owner.TouchMove = Vector2.zero;
            yield return null;
        }

        private IEnumerator WalkTo(Vector3 target)
        {
            yield return WaitFor(() =>
            {
                Vector3 offset = target - owner.transform.position;
                var direction = new Vector2(offset.x, offset.z);
                bool arrived = direction.magnitude < 0.3f;
                owner.TouchMove = arrived ? Vector2.zero : direction.normalized;
                return arrived;
            }, 20f, "the owner to reach " + target);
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

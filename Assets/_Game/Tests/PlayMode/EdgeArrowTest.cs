#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System.Collections;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>The arrow at the edge of the screen that points to a place out of view.</summary>
    public sealed class EdgeArrowTest
    {
        [TestCase(0.5f, 0.5f, 10f, false)]
        [TestCase(1.2f, 0.5f, 10f, true)]
        [TestCase(0.5f, -0.1f, 10f, true)]
        [TestCase(0.5f, 0.5f, -3f, true)] // Behind the camera, where the other two numbers mean nothing.
        public void ItKnowsWhatIsOutOfView(float x, float y, float z, bool expected)
        {
            Assert.AreEqual(expected, ScreenEdge.IsOutOfView(new Vector3(x, y, z), false));
            Assert.AreEqual(expected, ScreenEdge.IsOutOfView(new Vector3(x, y, z), true));
        }

        [Test]
        public void ItDoesNotFlickerAtTheEdge()
        {
            var atTheEdge = new Vector3(0.97f, 0.5f, 10f);
            Assert.IsTrue(ScreenEdge.IsOutOfView(atTheEdge, true));
            Assert.IsFalse(ScreenEdge.IsOutOfView(atTheEdge, false));
        }

        [Test]
        public void ItPointsTheRightWayAlsoBehindTheCamera()
        {
            Assert.Greater(ScreenEdge.DirectionTo(new Vector3(5f, 0f, 10f)).x, 0.99f);
            Assert.Greater(ScreenEdge.DirectionTo(new Vector3(5f, 0f, -10f)).x, 0.99f);
            Assert.Less(ScreenEdge.DirectionTo(new Vector3(0f, -4f, -1f)).y, -0.99f);
            Assert.AreEqual(1f, ScreenEdge.DirectionTo(Vector3.zero).magnitude, 0.001f);
        }

        [Test]
        public void ItStopsAtTheEdgeOrBeforeAButton()
        {
            var middle = new Vector2(500f, 300f);
            var area = new Rect(0f, 0f, 1000f, 600f);
            var button = new[] { new Rect(800f, 200f, 200f, 200f) };
            Assert.AreEqual(450f, ScreenEdge.Reach(middle, Vector2.right, area, button, 0, 50f), 0.01f);
            Assert.AreEqual(250f, ScreenEdge.Reach(middle, Vector2.right, area, button, 1, 50f), 0.01f);
            Assert.AreEqual(450f, ScreenEdge.Reach(middle, Vector2.left, area, button, 1, 50f), 0.01f);
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator ItShowsTheWayToARoomBehindTheCamera()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = Object.FindFirstObjectByType<HotelDirector>().Game;
            var followCamera = Object.FindFirstObjectByType<FollowCamera>();
            var owner = Object.FindFirstObjectByType<OwnerController>();
            var edgeArrow = Object.FindFirstObjectByType<EdgeArrow>();
            game.TidyLand();
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(edgeArrow.IsShown, "Kamar 1 is in view from the street.");

            for (int turn = 0; turn < 24; turn++)
            {
                followCamera.Rotate(15f);
                yield return new WaitForSeconds(0.4f); // The arrow glides to its new place.
                if (turn == 11) Assert.IsTrue(edgeArrow.IsShown, "The camera looks south, away from Kamar 1.");
                if (edgeArrow.IsShown) CheckThatNothingIsCovered(turn);
            }
            Assert.IsFalse(edgeArrow.IsShown, "The camera looks north again.");

            followCamera.Rotate(180f);
            yield return new WaitForSeconds(0.4f);
            Assert.IsTrue(edgeArrow.IsShown);
            Object.FindFirstObjectByType<TitleScreen>().Open();
            yield return null;
            Assert.IsFalse(owner.ControlsEnabled);
            Assert.IsFalse(edgeArrow.IsShown, "It hides behind every panel.");
        }

        private static void CheckThatNothingIsCovered(int turn)
        {
            Rect arrow = BoxOf(GameObject.Find("Edge arrow"));
            Rect safe = BoxOf(GameObject.Find("Safe area"));
            Assert.IsTrue(safe.Contains(arrow.min) && safe.Contains(arrow.max), "It left the screen at turn " + turn);
            string[] names = { "Money card", "Clock card", "Goal strip", "Rooms card", "Pause button", "North button", "Skip button", "Speed button", "Order tiles", "Order note", "Joystick",
                "Speech strip", "Info panel", "Action button", "Phone button" };
            foreach (GameObject item in names.Select(GameObject.Find).Where(item => item != null))
            {
                Assert.IsFalse(BoxOf(item).Overlaps(arrow), "It covers " + item.name + " at turn " + turn);
            }
        }

        private static Rect BoxOf(GameObject item)
        {
            var corners = new Vector3[4];
            ((RectTransform)item.transform).GetWorldCorners(corners);
            Vector2 low = corners.Aggregate(Vector3.Min);
            Vector2 high = corners.Aggregate(Vector3.Max);
            return new Rect(low, high - low);
        }

        [TearDown]
        public void TearDown() => TestScene.CleanUp();
    }
}
#endif

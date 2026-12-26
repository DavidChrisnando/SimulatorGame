#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System;
using System.Collections;
using System.Collections.Generic;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using HotelJuragan.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace HotelJuragan.Tests
{
    /// <summary>The small movements of the screen never get in the way, and everything ends exactly as it was.</summary>
    public sealed class ScreenMotionTest
    {
        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator APanelOpensSoftlyAndCanBeUsedSoon()
        {
            yield return TestScene.LoadNewGame();
            Time.timeScale = 0f; // Also while the game stands still.
            var panel = UnityEngine.Object.FindFirstObjectByType<ChoicePanel>();
            int answers = 0;
            void Ask() => panel.Talk("Sari", Portrait.Sari, "Halo", "Halo", new Choice("Ya", () => answers++));

            Ask();
            Transform frame = GameObject.Find("Choice panel").transform;
            var fade = frame.GetComponent<CanvasGroup>();
            Assert.Less(frame.localScale.x, 1f);
            Assert.Greater(frame.localScale.x, 0.9f);
            Assert.Greater(fade.alpha, 0f);
            yield return null; // Unity can only find a tap on something that was drawn once.
            Tap("Choice 1");
            Assert.AreEqual(0, answers, "The second half of a double tap on the action button doesn't answer.");
            Assert.IsTrue(panel.IsOpen);
            panel.Choose(0);
            Assert.AreEqual(1, answers);
            Assert.IsFalse(panel.IsOpen);
            Assert.AreEqual(Vector3.one, frame.localScale, "Closed halfway.");
            Assert.AreEqual(1f, fade.alpha);

            yield return null;
            Ask();
            Assert.Less(frame.localScale.x, 1f, "It moves again the next time.");
            Transform bubble = GameObject.Find("Talk bubble").transform;
            // Equals, because == also accepts what is only nearly the same.
            yield return WaitUntil(() => frame.localScale.Equals(Vector3.one) && fade.alpha == 1f && bubble.localScale.Equals(Vector3.one), "the panel to be open");

            panel.Show("Halo", "", new Choice("Ya", Ask));
            panel.Choose(0);
            Assert.IsTrue(panel.IsOpen);
            Assert.AreEqual(Vector3.one, frame.localScale, "The next question doesn't blink.");
            Assert.AreEqual(1f, fade.alpha);
            yield return new WaitForSecondsRealtime(0.4f);
            Tap("Choice 1");
            Assert.AreEqual(2, answers, "A moment later a tap counts.");
        }

        [UnityTest]
        [Timeout(60000)]
        public IEnumerator AButtonPressesInAndTheMoneyCounts()
        {
            yield return TestScene.LoadNewGame();
            HotelGame game = UnityEngine.Object.FindFirstObjectByType<HotelDirector>().Game;
            Time.timeScale = 0f;

            GameObject button = GameObject.Find("Pause button");
            Transform card = GameObject.Find("Pause button card").transform;
            var tap = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(button, tap, ExecuteEvents.pointerDownHandler);
            yield return WaitUntil(() => card.localScale.x < 0.95f, "the button to press in");
            Assert.AreEqual(Vector3.one, button.transform.localScale, "The place for the finger stays as large.");
            ExecuteEvents.Execute(button, tap, ExecuteEvents.pointerUpHandler);
            yield return WaitUntil(() => card.localScale == Vector3.one, "the button to come back");

            var words = GameObject.Find("Safe area").transform.Find("Money").GetComponent<Text>();
            Color usual = words.color;
            foreach (long change in new[] { 5000000L, -5500000L })
            {
                string before = words.text;
                game.AddTestMoney(change);
                yield return null;
                yield return WaitUntil(() => words.text != before, "the money to change");
                string end = Rupiah.Format(game.Wallet.Balance);
                Assert.AreNotEqual(end, words.text, "It counts instead of jumping.");
                yield return WaitUntil(() => words.text == end && words.transform.localScale == Vector3.one, "the money to be right");
                Assert.AreEqual(usual, words.color);
            }
        }

        private static void Tap(string name)
        {
            var place = (RectTransform)GameObject.Find(name).transform;
            var tap = new PointerEventData(EventSystem.current)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, place.TransformPoint(place.rect.center))
            };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(tap, hits);
            Assert.IsNotEmpty(hits, name);
            Assert.AreEqual(place.gameObject, hits[0].gameObject.GetComponentInParent<Button>().gameObject);
            ExecuteEvents.Execute(place.gameObject, tap, ExecuteEvents.pointerClickHandler);
        }

        private static IEnumerator WaitUntil(Func<bool> isDone, string what)
        {
            for (float time = 0f; !isDone(); time += Time.unscaledDeltaTime)
            {
                Assert.Less(time, 4f, "Waited too long for " + what);
                yield return null;
            }
        }
    }
}
#endif

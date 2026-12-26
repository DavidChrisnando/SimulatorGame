#if UNITY_EDITOR // TestScene only works in the Editor.
using System;
using System.Collections;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace HotelJuragan.Tests
{
    /// <summary>People move their legs while they walk, and only then. The drawing itself has to be looked at.</summary>
    public sealed class WalkLookTest
    {
        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator TheOwnerWalksAndComesToRest()
        {
            yield return TestScene.LoadNewGame();
            OwnerController owner = Object.FindFirstObjectByType<HotelDirector>().Owner;
            WalkMotion motion = owner.GetComponentInChildren<WalkMotion>();
            Assert.IsNotNull(motion, "Build Neighbourhood adds it.");
            Assert.IsFalse(ShaderUtil.ShaderHasError(motion.GetComponent<Renderer>().sharedMaterial.shader), "The shader has a mistake.");
            Transform hands = GameObject.Find("Owner hands").transform;
            Vector3 place = motion.transform.localPosition, handsPlace = hands.localPosition;
            Quaternion turn = motion.transform.localRotation;
            yield return WaitFor(() => motion.Shown != 0, "the owner to be in the picture");
            yield return WaitFor(() => motion.Swing == 0f, "the owner to stand");
            uint standing = motion.Shown;

            Vector3 start = owner.transform.position;
            owner.TouchMove = Vector2.right;
            yield return WaitFor(() => motion.Swing > 0.5f, "the legs to swing");
            float step = motion.Step;
            yield return WaitFor(() => Mathf.Abs(motion.Step - step) > 0.2f, "the next step");
            Assert.AreNotEqual(standing, motion.Shown);
            Assert.Greater(Vector3.Distance(start, owner.transform.position), 0.3f);
            Assert.AreEqual(place, motion.transform.localPosition, "Only the picture moves, never the object.");
            Assert.AreEqual(turn, motion.transform.localRotation);

            Time.timeScale = 0f;
            yield return null;
            uint paused = motion.Shown;
            for (int i = 0; i < 10; i++) yield return null;
            Assert.AreEqual(paused, motion.Shown, "In a paused game everybody stands still.");
            Time.timeScale = 1f;

            owner.TouchMove = Vector2.zero;
            yield return WaitFor(() => motion.Shown == standing, "the owner to stand exactly as before");
            Assert.AreEqual(0f, motion.Swing);
            Assert.AreEqual(handsPlace, hands.localPosition);
        }

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator AGuestOnASeatDoesNotStep()
        {
            yield return TestScene.LoadNewGame();
            var director = Object.FindFirstObjectByType<HotelDirector>();
            var seat = new GameObject("Seat for this test").transform;
            seat.position = director.Owner.transform.position + new Vector3(1.5f, 0f, 0f);
            GuestActor guest = director.TakeActor(null, true);
            guest.StartVisit(true);
            guest.Appear(seat);
            WalkMotion motion = guest.GetComponentInChildren<WalkMotion>();
            Assert.IsNotNull(motion, "Build Neighbourhood adds it.");
            yield return WaitFor(() => motion.Shown != 0 && motion.Style == WalkStyle.BagAtHip, "the guest to be in the picture");

            guest.SitDown(seat);
            Assert.AreEqual(WalkStyle.Sits, motion.Style);
            for (int i = 0; i < 20; i++)
            {
                motion.transform.position += Vector3.right * 0.02f;
                yield return null;
                Assert.AreEqual(0f, motion.Swing);
            }

            guest.StandUp();
            Assert.AreEqual(WalkStyle.BagAtHip, motion.Style);
            guest.StartCoroutine(guest.WalkTo(GameObject.Find("Point street west").transform));
            yield return WaitFor(() => motion.Swing > 0.2f, "the guest to walk");
            guest.EndVisit();

            foreach (GuestLook look in Object.FindObjectsByType<GuestLook>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Assert.IsNotNull(look.GetComponent<WalkMotion>(), look.name);
            }
        }

        private static IEnumerator WaitFor(Func<bool> condition, string what)
        {
            float giveUpAt = Time.realtimeSinceStartup + 30f;
            while (!condition())
            {
                Assert.Less(Time.realtimeSinceStartup, giveUpAt, "Waited too long for " + what);
                yield return null;
            }
        }
    }
}
#endif

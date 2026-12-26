#if UNITY_EDITOR // Opening a scene by its path only works in the Editor.
using System.Collections;
using HotelJuragan.Gameplay;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HotelJuragan.Tests
{
    /// <summary>Walks the owner around the real scene using the same input as the on-screen joystick.</summary>
    public sealed class OwnerWalkTest
    {
        private OwnerController owner;
        private FollowCamera followCamera;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return TestScene.LoadNewGame();
            owner = Object.FindFirstObjectByType<OwnerController>();
            followCamera = Object.FindFirstObjectByType<FollowCamera>();
        }

        [TearDown]
        public void TearDown() => TestScene.CleanUp();

        private IEnumerator Walk(Vector2 direction, float seconds)
        {
            owner.TouchMove = direction;
            yield return new WaitForSeconds(seconds);
            owner.TouchMove = Vector2.zero;
        }

        [UnityTest]
        public IEnumerator UpWalksThroughTheGateOntoThePlot()
        {
            yield return Walk(Vector2.up, 2f);
            Assert.Greater(owner.transform.position.z, 6f);
            Assert.AreEqual(0f, owner.transform.position.x, 0.2f);
        }

        [UnityTest]
        public IEnumerator UpFollowsTheCameraDirection()
        {
            followCamera.Rotate(90f);
            yield return Walk(Vector2.up, 1f);
            Assert.Greater(owner.transform.position.x, 3f);
            Assert.AreEqual(0f, owner.transform.position.z, 0.2f);
        }

        [UnityTest]
        public IEnumerator InvisibleWallsKeepTheOwnerInside()
        {
            yield return Walk(Vector2.right, 9f);
            Assert.Less(owner.transform.position.x, 29.3f);
            Assert.Greater(owner.transform.position.x, 27.5f, "Past the gateway, up to the workshop.");
            yield return Walk(Vector2.down, 1.5f);
            Assert.Greater(owner.transform.position.z, -2.6f);
        }

        [UnityTest]
        public IEnumerator CameraStaysBehindAndZoomStopsAtItsLimit()
        {
            followCamera.ZoomBy(100f);
            yield return Walk(Vector2.up, 1f);
            yield return new WaitForSeconds(1f);
            Vector3 fromOwner = followCamera.transform.position - owner.transform.position;
            Assert.Less(fromOwner.z, -10f);
            Assert.Less(fromOwner.magnitude, 24f);
        }
    }
}
#endif

using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>How the owner walks and how the camera follows. Changes made while playing work at once and stay.</summary>
    [CreateAssetMenu(menuName = "Hotel Juragan/Walk And Camera Config")]
    public sealed class WalkAndCameraConfig : ScriptableObject
    {
        [Header("Walking")]
        public float walkSpeed = 4f;
        public float turnDegreesPerSecond = 720f;

        [Header("Camera")]
        [Range(20f, 80f)] public float fieldOfView = 40f;
        public float startDistance = 11f;
        public float closestDistance = 7f;
        public float farthestDistance = 22f;
        [Tooltip("Left to right is the distance in metres. Up is the angle: 0 looks straight ahead and 90 looks straight down.")]
        public AnimationCurve downwardAngle = new AnimationCurve(
            new Keyframe(7f, 28f, 2.5f, 2.5f),
            new Keyframe(11f, 38f, 2f, 2f),
            new Keyframe(22f, 55f, 1.5f, 1.5f));
        [Tooltip("The camera looks at a point this far above the owner's feet.")]
        public float targetHeight = 1.2f;
        public float smoothSeconds = 0.15f;

        [Header("Camera controls")]
        public float metresPerWheelStep = 1.5f;
        public float degreesPerMousePixel = 0.25f;
        [Tooltip("How far the camera turns when a finger crosses the whole screen.")]
        public float degreesPerScreenWidth = 180f;
    }
}

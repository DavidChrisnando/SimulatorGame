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
        [Tooltip("0 looks straight ahead and 90 looks straight down.")]
        [Range(20f, 80f)] public float downwardAngle = 45f;
        public float startDistance = 14f;
        public float closestDistance = 8f;
        public float farthestDistance = 22f;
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

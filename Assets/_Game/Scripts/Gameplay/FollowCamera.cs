using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HotelJuragan.Gameplay
{
    /// <summary>Follows the owner from above, and hides anything that gets between them and the camera.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        private const float ViewLineRadius = 0.4f;
        // A quarter of the screen's height, for each metre between the camera and the owner.
        private const float RoomForPanel = 0.18f;

        [SerializeField] private WalkAndCameraConfig config;
        [SerializeField] private Transform target;

        private readonly RaycastHit[] hits = new RaycastHit[16];
        private readonly HashSet<HideWhenBlocking> hidden = new HashSet<HideWhenBlocking>();
        private readonly HashSet<HideWhenBlocking> blocking = new HashSet<HideWhenBlocking>();
        private Camera view;
        private Vector3 focus;
        private Vector3 focusSpeed;
        private float wantedDistance;
        private float distance;
        private float distanceSpeed;

        /// <summary>True while a panel covers the bottom of the screen. The picture then moves up, so the people stay visible.</summary>
        public bool PanelIsOpen { get; set; }

        /// <summary>The camera's direction in degrees. 0 looks north and 90 looks east.</summary>
        public float Turn { get; private set; }

        public void Rotate(float degrees) => Turn = Mathf.Repeat(Turn + degrees, 360f);

        /// <summary>Turns the camera for a finger that moved across this part of the screen's width.</summary>
        public void RotateByDrag(float screenWidths) => Rotate(screenWidths * config.degreesPerScreenWidth);

        public void FaceNorth() => Turn = 0f;

        /// <summary>Above 1 moves away and below 1 moves closer.</summary>
        public void ZoomBy(float factor) => SetDistance(wantedDistance * factor);

        private void SetDistance(float metres)
        {
            wantedDistance = Mathf.Clamp(metres, config.closestDistance, config.farthestDistance);
        }

        private void Awake()
        {
            view = GetComponent<Camera>();
            SetDistance(config.startDistance);
            distance = wantedDistance;
            focus = FocusPoint();
        }

        private Vector3 FocusPoint() => target.position + Vector3.up * config.targetHeight;

        // Runs after the owner has moved, so the picture doesn't shake.
        private void LateUpdate()
        {
            Quaternion angle = Quaternion.Euler(config.downwardAngle.Evaluate(distance), Turn, 0f);
            // While the game is paused no time passes, and smoothing can't work with that.
            if (Time.deltaTime > 0f)
            {
                ReadMouse();
                Vector3 wantedFocus = FocusPoint();
                if (PanelIsOpen) wantedFocus -= angle * Vector3.up * (distance * RoomForPanel);
                focus = Vector3.SmoothDamp(focus, wantedFocus, ref focusSpeed, config.smoothSeconds);
                distance = Mathf.SmoothDamp(distance, wantedDistance, ref distanceSpeed, config.smoothSeconds);
                angle = Quaternion.Euler(config.downwardAngle.Evaluate(distance), Turn, 0f);
            }
            transform.SetPositionAndRotation(focus - angle * Vector3.forward * distance, angle);
            view.fieldOfView = config.fieldOfView;

            HideBlockingObjects();
        }

        private void ReadMouse()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;
            // Mice and trackpads report very different amounts, so one frame never counts as more than one step.
            float wheel = Mathf.Clamp(mouse.scroll.ReadValue().y, -1f, 1f);
            if (wheel != 0f) SetDistance(wantedDistance - wheel * config.metresPerWheelStep);
            if (mouse.rightButton.isPressed) Rotate(mouse.delta.ReadValue().x * config.degreesPerMousePixel);
        }

        private void HideBlockingObjects()
        {
            blocking.Clear();
            Vector3 from = FocusPoint();
            Vector3 toCamera = transform.position - from;
            int count = Physics.SphereCastNonAlloc(from, ViewLineRadius, toCamera.normalized, hits, toCamera.magnitude);
            for (int i = 0; i < count; i++)
            {
                var item = hits[i].collider.GetComponentInParent<HideWhenBlocking>();
                if (item != null) blocking.Add(item);
            }

            foreach (HideWhenBlocking item in hidden)
            {
                if (item != null && !blocking.Contains(item)) item.SetBlocksCamera(false);
            }
            foreach (HideWhenBlocking item in blocking)
            {
                if (!hidden.Contains(item)) item.SetBlocksCamera(true);
            }
            hidden.Clear();
            hidden.UnionWith(blocking);
        }
    }
}

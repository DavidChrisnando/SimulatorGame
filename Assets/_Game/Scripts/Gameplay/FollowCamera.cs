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
        // A speech bubble stands above the people, and the panel with the answers at their right.
        private const float RoomForBubble = 0.15f;
        private const float RoomForPanel = 0.22f;
        private const float DistanceForSign = 13f;
        // The goal stands at the top of the screen, so the picture is this much lower. The hotel's name at the gate is below it then.
        private const float RoomForGoal = 0.07f;

        // A short look at something else, only while the owner stands still.
        private const float GlanceSeconds = 4f;
        private const float GlanceSmoothing = 0.4f;
        private const float StandsStillFor = 0.4f;
        private const float SmallestStep = 0.001f;
        private const float InView = 2.8f; // Metres from the middle of the picture, where something is clearly visible.
        private const float LongestGlance = 6f; // Metres. More would lose the owner.

        [SerializeField] private WalkAndCameraConfig config;
        [SerializeField] private Transform target;
        [Tooltip("The hotel's sign at the gate. It stays visible while the player chooses its look.")]
        [SerializeField] private HideWhenBlocking businessSign;

        private readonly RaycastHit[] hits = new RaycastHit[32];
        private readonly HashSet<HideWhenBlocking> hidden = new HashSet<HideWhenBlocking>();
        private readonly HashSet<HideWhenBlocking> blocking = new HashSet<HideWhenBlocking>();
        private Camera view;
        private Vector3 focus;
        private Vector3 focusSpeed;
        private float wantedDistance;
        private float distance;
        private float distanceSpeed;
        private OwnerController owner;
        private Vector3 lastPlace;
        private float movedAt;
        private Transform glanceAt;
        private float glanceUntil;
        private Vector3 glance;
        private Vector3 glanceSpeed;

        /// <summary>True while a panel covers the right side of the screen. The picture then moves to the left, so the people stay visible.</summary>
        public bool PanelIsOpen { get; set; }

        /// <summary>True while that panel is about the sign at the gate, which then has to be in the picture together with the owner.</summary>
        public bool ShowsSign { get; set; }

        /// <summary>Something that hides although it doesn't cover the owner, because it covers what the player should see now. Usually null.</summary>
        public HideWhenBlocking AlsoHides { get; set; }

        /// <summary>Where the hotel's name hangs at the gate, or null until the neighbourhood is built again.</summary>
        public Transform BusinessSign => businessSign != null ? businessSign.transform : null;

        /// <summary>
        /// Looks towards something for a few seconds, without losing the owner. It stops as soon as the owner walks or a
        /// screen opens. Returns false, and does nothing, if one of those is happening now.
        /// </summary>
        public bool Glance(Transform at)
        {
            if (!CanGlance) return false;
            glanceAt = at;
            glanceUntil = Time.time + GlanceSeconds;
            return true;
        }

        public bool IsGlancing => glanceAt != null;

        private bool CanGlance => owner.ControlsEnabled && !PanelIsOpen && Time.time - movedAt > StandsStillFor;

        /// <summary>How far the picture moves away from the owner now.</summary>
        private Vector3 GlanceOffset()
        {
            Vector3 step = target.position - lastPlace;
            step.y = 0f; // Standing on the ground can shake a little.
            if (step.magnitude > SmallestStep) movedAt = Time.time;
            lastPlace = target.position;
            if (glanceAt != null && (Time.time > glanceUntil || !CanGlance || !glanceAt.gameObject.activeInHierarchy)) glanceAt = null;

            Vector3 wanted = Vector3.zero;
            if (glanceAt != null)
            {
                Vector3 way = glanceAt.position - target.position;
                way.y = 0f;
                wanted = way.normalized * Mathf.Clamp(way.magnitude - InView, 0f, LongestGlance);
            }
            glance = Vector3.SmoothDamp(glance, wanted, ref glanceSpeed, GlanceSmoothing);
            return glance;
        }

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
            owner = target.GetComponent<OwnerController>();
            lastPlace = target.position;
            SetDistance(config.startDistance);
            distance = wantedDistance;
            focus = FocusPoint() + AboveOwner(Quaternion.Euler(config.downwardAngle.Evaluate(distance), Turn, 0f));
        }

        /// <summary>Shows the owner at once, after they were put somewhere far away.</summary>
        public void JumpToOwner()
        {
            glanceAt = null;
            glance = glanceSpeed = focusSpeed = Vector3.zero;
            lastPlace = target.position;
            focus = FocusPoint() + AboveOwner(Quaternion.Euler(config.downwardAngle.Evaluate(distance), Turn, 0f));
        }

        /// <summary>How far the middle of the picture is from the owner: above them, and at their right while a panel covers that side.</summary>
        private Vector3 AboveOwner(Quaternion angle) => angle * new Vector3(PanelIsOpen ? RoomForPanel : 0f, PanelIsOpen && !ShowsSign ? RoomForBubble : RoomForGoal) * distance;

        private Vector3 FocusPoint() => target.position + Vector3.up * config.targetHeight;

        // Runs after the owner has moved, so the picture doesn't shake.
        private void LateUpdate()
        {
            Quaternion angle = Quaternion.Euler(config.downwardAngle.Evaluate(distance), Turn, 0f);
            // While the game is paused no time passes, and smoothing can't work with that.
            if (Time.deltaTime > 0f)
            {
                ReadMouse();
                Vector3 wantedFocus = FocusPoint() + GlanceOffset() + AboveOwner(angle);
                focus = Vector3.SmoothDamp(focus, wantedFocus, ref focusSpeed, config.smoothSeconds);
                float metres = PanelIsOpen && ShowsSign ? Mathf.Max(wantedDistance, DistanceForSign) : wantedDistance;
                distance = Mathf.SmoothDamp(distance, metres, ref distanceSpeed, config.smoothSeconds);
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

        /// <summary>
        /// The line to the camera is as thick as a person, so it also touches what the owner merely stands next to. That covers nobody
        /// unless it is between them and the camera too, for the middle of the owner or for one of their sides.
        /// </summary>
        private static bool IsOnlyBeside(RaycastHit hit, Vector3 from, Vector3 toCamera)
        {
            if (hit.distance > 0f) return false;
            if (hit.collider.Raycast(new Ray(from, toCamera), out _, toCamera.magnitude)) return false;
            // From the camera, because a line that starts inside something doesn't find it.
            Vector3 side = Vector3.Cross(Vector3.up, toCamera).normalized * ViewLineRadius;
            Vector3 eye = from + toCamera;
            return !hit.collider.Raycast(new Ray(eye + side, -toCamera), out _, toCamera.magnitude)
                && !hit.collider.Raycast(new Ray(eye - side, -toCamera), out _, toCamera.magnitude);
        }

        private void HideBlockingObjects()
        {
            blocking.Clear();
            Vector3 from = FocusPoint();
            Vector3 toCamera = transform.position - from;
            int count = Physics.SphereCastNonAlloc(from, ViewLineRadius, toCamera.normalized, hits, toCamera.magnitude);
            for (int i = 0; i < count; i++)
            {
                if (IsOnlyBeside(hits[i], from, toCamera)) continue;
                var item = hits[i].collider.GetComponentInParent<HideWhenBlocking>();
                if (item != null && !(ShowsSign && item == businessSign)) blocking.Add(item);
                var floor = hits[i].collider.GetComponentInParent<FloorView>();
                if (floor != null) floor.CoversOwner();
            }

            if (AlsoHides != null) blocking.Add(AlsoHides);

            foreach (HideWhenBlocking item in hidden)
            {
                if (item != null && !blocking.Contains(item)) item.SetBlocksCamera(false);
            }
            foreach (HideWhenBlocking item in blocking)
            {
                if (!hidden.Contains(item)) item.SetBlocksCamera(true);
            }
            hidden.Clear();
            foreach (HideWhenBlocking item in blocking) hidden.Add(item); // UnionWith would make a little garbage in every frame.
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HotelJuragan.Gameplay
{
    /// <summary>Walks the hotel owner. "Up" always means away from the camera, for keyboard and touch.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class OwnerController : MonoBehaviour
    {
        [SerializeField] private WalkAndCameraConfig config;
        [SerializeField] private FollowCamera followCamera;

        private const float ArrivalDistance = 0.15f;
        private const float LongestWalk = 6f; // Seconds. Something is in the way after that.

        private readonly Queue<Vector3> places = new Queue<Vector3>();
        private readonly HashSet<object> blockers = new HashSet<object>();
        private readonly HashSet<object> walkStoppers = new HashSet<object>();
        private CharacterController body;
        private InputAction moveAction;
        private Vector3 startPosition;
        private float fallSpeed;
        private float stopsWalkingAt;
        private bool walksBehindScreens;
        private Vector3 risesAt;
        private Vector3 pushWay;
        private float pushSeconds;
        private float pushedFor;
        private float unsteadyUntil;

        /// <summary>Set by the on-screen joystick, from -1 to 1 on each axis.</summary>
        public Vector2 TouchMove { get; set; }

        /// <summary>False while a conversation, the phone or a menu is open. The owner then does nothing new, but may still walk with the phone.</summary>
        public bool ControlsEnabled => blockers.Count == 0;

        /// <summary>
        /// False while something is open that needs the player's whole attention. The game clock also stands still then. The phone doesn't
        /// count: the owner walks, and goes on with their work, while they look at it.
        /// </summary>
        public bool CanWalk => walkStoppers.Count == 0;

        /// <summary>Each screen blocks and releases the controls for itself, so closing one never releases another's.</summary>
        public void SetBlocked(object screen, bool blocked, bool walkingGoesOn = false)
        {
            if (blocked) blockers.Add(screen);
            else blockers.Remove(screen);
            if (blocked && !walkingGoesOn) walkStoppers.Add(screen);
            else walkStoppers.Remove(screen);
        }

        private void Awake()
        {
            body = GetComponent<CharacterController>();
            startPosition = transform.position;
            moveAction = new InputAction("Move", InputActionType.Value);
            AddMoveKeys("w", "s", "a", "d");
            AddMoveKeys("upArrow", "downArrow", "leftArrow", "rightArrow");
        }

        private void AddMoveKeys(string up, string down, string left, string right)
        {
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/" + up)
                .With("Down", "<Keyboard>/" + down)
                .With("Left", "<Keyboard>/" + left)
                .With("Right", "<Keyboard>/" + right);
        }

        private void OnEnable() => moveAction.Enable();

        private void OnDisable() => moveAction.Disable();

        private void OnDestroy() => moveAction.Dispose();

        /// <summary>Walks to these places by itself, until the player moves the owner or a screen other than the phone opens.</summary>
        /// <param name="behindScreens">An open screen doesn't stop this walk.</param>
        public void WalkAlong(IEnumerable<Vector3> way, bool behindScreens = false)
        {
            walksBehindScreens = behindScreens;
            places.Clear();
            foreach (Vector3 place in way) places.Enqueue(place);
            stopsWalkingAt = Time.time + LongestWalk;
        }

        /// <summary>The direction to the next place, or nothing.</summary>
        private Vector3 DirectionOfWay(bool playerMoves)
        {
            if (playerMoves || (!CanWalk && !walksBehindScreens) || Time.time > stopsWalkingAt) places.Clear();
            while (places.Count > 0)
            {
                Vector3 offset = places.Peek() - transform.position;
                offset.y = 0f;
                if (offset.magnitude > ArrivalDistance) return offset.normalized;
                places.Dequeue();
            }
            return Vector3.zero;
        }

        /// <summary>The owner stays in a place where nobody can walk, such as on a bed, until the player moves them.</summary>
        public bool IsSettled { get; private set; }

        // Where the owner stands, or for someone who is settled, the free ground where they get up. What is in reach is measured from here.
        public Vector3 GroundPlace => IsSettled ? risesAt : transform.position;

        // True while the player moves the owner, or the owner walks somewhere alone.
        public bool IsWalking { get; private set; }

        /// <summary>Puts the owner somewhere, also on or in something solid.</summary>
        /// <param name="standsUpAt">Free ground close by.</param>
        public void Settle(Vector3 place, Quaternion facing, Vector3 standsUpAt)
        {
            places.Clear();
            pushedFor = pushSeconds;
            risesAt = standsUpAt;
            IsSettled = true;
            body.enabled = false; // Otherwise it would ignore the new place, and be pushed out of solid things.
            transform.SetPositionAndRotation(place, facing);
        }

        public void StandUp()
        {
            if (!IsSettled) return;
            IsSettled = false;
            transform.position = risesAt;
            body.enabled = true;
            fallSpeed = 0f;
        }

        /// <summary>Puts the owner on free ground somewhere else at once.</summary>
        public void MoveTo(Vector3 place, Quaternion facing)
        {
            places.Clear();
            pushedFor = pushSeconds;
            unsteadyUntil = 0f;
            IsSettled = false;
            body.enabled = false; // Otherwise it would ignore the new place.
            transform.SetPositionAndRotation(place, facing);
            body.enabled = true;
            fallSpeed = 0f;
        }

        /// <summary>True while something moves the owner aside.</summary>
        public bool IsPushed => pushedFor < pushSeconds;

        /// <summary>Moves the owner smoothly aside, fast at first. Walls and vehicles still stop them.</summary>
        /// <param name="way">In metres.</param>
        /// <param name="unsteadySeconds">So long the player can't steer.</param>
        public void Push(Vector3 way, float seconds, float unsteadySeconds)
        {
            if (IsSettled) return;
            pushWay = way;
            pushSeconds = seconds;
            pushedFor = 0f;
            if (unsteadySeconds <= 0f) return;
            unsteadyUntil = Time.time + unsteadySeconds;
            places.Clear();
        }

        /// <summary>How far the push moves the owner in this frame.</summary>
        private Vector3 PushStep()
        {
            if (!IsPushed) return Vector3.zero;
            float before = 1f - pushedFor / pushSeconds;
            pushedFor = Mathf.Min(pushedFor + Time.deltaTime, pushSeconds);
            float after = 1f - pushedFor / pushSeconds;
            return pushWay * (before * before - after * after);
        }

        /// <summary>Turns to something at once, for example to pet the cat.</summary>
        public void Face(Vector3 point)
        {
            Vector3 way = point - transform.position;
            way.y = 0f;
            if (way.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(way);
        }

        private void Update()
        {
            Vector2 input = CanWalk && Time.time >= unsteadyUntil
                ? Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>() + TouchMove, 1f)
                : Vector2.zero;
            Vector3 direction = Quaternion.Euler(0f, followCamera.Turn, 0f) * new Vector3(input.x, 0f, input.y);
            direction += DirectionOfWay(input != Vector2.zero);
            IsWalking = direction.sqrMagnitude > 0.001f;
            if (IsSettled)
            {
                if (!IsWalking) return;
                StandUp();
            }

            if (IsWalking)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(direction), config.turnDegreesPerSecond * Time.deltaTime);
            }

            // As fast as walking, so the owner stays on the stairs while going down.
            fallSpeed = body.isGrounded ? -config.walkSpeed : fallSpeed + Physics.gravity.y * Time.deltaTime;
            body.Move((direction * config.walkSpeed + Vector3.up * fallSpeed) * Time.deltaTime + PushStep());

            if (transform.position.y < -5f) ReturnToStart();
        }

        private void ReturnToStart()
        {
            // A CharacterController ignores position changes while it is enabled.
            body.enabled = false;
            transform.position = startPosition;
            body.enabled = true;
            fallSpeed = 0f;
        }
    }
}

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

        private readonly HashSet<object> blockers = new HashSet<object>();
        private readonly HashSet<object> workStoppers = new HashSet<object>();
        private CharacterController body;
        private InputAction moveAction;
        private Vector3 startPosition;
        private float fallSpeed;

        /// <summary>Set by the on-screen joystick, from -1 to 1 on each axis.</summary>
        public Vector2 TouchMove { get; set; }

        /// <summary>False while a conversation, the phone or a menu is open. The game clock also stands still then.</summary>
        public bool ControlsEnabled => blockers.Count == 0;

        /// <summary>False while something is open that also stops the owner's work. The phone doesn't: the owner can look at it meanwhile.</summary>
        public bool CanKeepWorking => workStoppers.Count == 0;

        /// <summary>Each screen blocks and releases the controls for itself, so closing one never releases another's.</summary>
        public void SetBlocked(object screen, bool blocked, bool workGoesOn = false)
        {
            if (blocked) blockers.Add(screen);
            else blockers.Remove(screen);
            if (blocked && !workGoesOn) workStoppers.Add(screen);
            else workStoppers.Remove(screen);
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

        private void Update()
        {
            Vector2 input = ControlsEnabled
                ? Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>() + TouchMove, 1f)
                : Vector2.zero;
            Vector3 direction = Quaternion.Euler(0f, followCamera.Turn, 0f) * new Vector3(input.x, 0f, input.y);

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(direction), config.turnDegreesPerSecond * Time.deltaTime);
            }

            // The small downward push keeps the owner on the ground on steps.
            fallSpeed = body.isGrounded ? -1f : fallSpeed + Physics.gravity.y * Time.deltaTime;
            body.Move((direction * config.walkSpeed + Vector3.up * fallSpeed) * Time.deltaTime);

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

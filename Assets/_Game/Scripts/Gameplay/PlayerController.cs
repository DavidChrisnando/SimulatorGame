using UnityEngine;
using UnityEngine.InputSystem;

namespace HotelJuragan.Gameplay
{
    /// <summary>First-person walking and looking. Keyboard, mouse and touch all end up here.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private Transform view;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private float walkSpeed = 3.5f;
        [SerializeField] private float mouseDegreesPerPixel = 0.1f;

        private CharacterController body;
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction interactAction;
        private Vector3 startPosition;
        private float pitch;
        private float fallSpeed;
        private bool controlsEnabled = true;

        /// <summary>Set every frame by the on-screen joystick, from -1 to 1 on each axis.</summary>
        public Vector2 TouchMove { get; set; }

        /// <summary>True on phones, where there is no mouse pointer to hide.</summary>
        public bool UsesTouch { get; set; }

        /// <summary>Turned off while a menu is open.</summary>
        public bool ControlsEnabled
        {
            get => controlsEnabled;
            set
            {
                controlsEnabled = value;
                TouchMove = Vector2.zero;
                UpdateCursor();
            }
        }

        /// <summary>Turns the view. Positive X looks right and positive Y looks up.</summary>
        public void Look(Vector2 degrees)
        {
            if (!controlsEnabled) return;
            transform.Rotate(0f, degrees.x, 0f);
            pitch = Mathf.Clamp(pitch - degrees.y, -80f, 80f);
            view.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void Awake()
        {
            body = GetComponent<CharacterController>();
            startPosition = transform.position;

            moveAction = new InputAction("Move", InputActionType.Value);
            AddMoveKeys("w", "s", "a", "d");
            AddMoveKeys("upArrow", "downArrow", "leftArrow", "rightArrow");
            lookAction = new InputAction("Look", InputActionType.Value, "<Mouse>/delta");
            interactAction = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");
        }

        private void AddMoveKeys(string up, string down, string left, string right)
        {
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/" + up)
                .With("Down", "<Keyboard>/" + down)
                .With("Left", "<Keyboard>/" + left)
                .With("Right", "<Keyboard>/" + right);
        }

        private void OnEnable()
        {
            moveAction.Enable();
            lookAction.Enable();
            interactAction.Enable();
        }

        private void OnDisable()
        {
            moveAction.Disable();
            lookAction.Disable();
            interactAction.Disable();
        }

        private void OnDestroy()
        {
            moveAction.Dispose();
            lookAction.Dispose();
            interactAction.Dispose();
        }

        private void Start()
        {
            UpdateCursor();
        }

        private void Update()
        {
            if (controlsEnabled)
            {
                // Pressing Esc in the Editor frees the mouse. Clicking the game takes it back.
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) UpdateCursor();
                if (!UsesTouch) Look(lookAction.ReadValue<Vector2>() * mouseDegreesPerPixel);
                if (interactAction.WasPressedThisFrame()) interactor.TryInteract();
            }
            Walk();
        }

        private void Walk()
        {
            Vector2 input = controlsEnabled ? moveAction.ReadValue<Vector2>() + TouchMove : Vector2.zero;
            input = Vector2.ClampMagnitude(input, 1f);
            Vector3 movement = (transform.right * input.x + transform.forward * input.y) * walkSpeed;

            // The small downward push keeps the player on the ground on steps.
            fallSpeed = body.isGrounded ? -1f : fallSpeed + Physics.gravity.y * Time.deltaTime;
            movement.y = fallSpeed;
            body.Move(movement * Time.deltaTime);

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

        private void UpdateCursor()
        {
            bool hide = controlsEnabled && !UsesTouch;
            Cursor.lockState = hide ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !hide;
        }
    }
}

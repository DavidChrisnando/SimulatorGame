using UnityEngine;
using UnityEngine.InputSystem;

namespace HotelJuragan.Gameplay
{
    /// <summary>Finds what the owner is standing next to, and uses it when the player presses or holds E or the action button.</summary>
    [RequireComponent(typeof(OwnerController))]
    public sealed class OwnerInteractor : MonoBehaviour
    {
        private OwnerController owner;
        private InputAction actAction;
        private bool buttonHeld;
        private bool buttonPressed;
        private bool holdStarted;
        private bool holdsByItself;

        /// <summary>The spot the owner is standing at, or null.</summary>
        public ActionSpot Current { get; private set; }

        /// <summary>From 0 to 1 while the player holds the button for something that takes time.</summary>
        public float HoldProgress { get; private set; }

        /// <summary>The on-screen action button went down.</summary>
        public void PressButton()
        {
            buttonHeld = true;
            buttonPressed = true;
        }

        public void ReleaseButton() => buttonHeld = false;

        /// <summary>Does the work here as if the player holds the button. Walking away stops it.</summary>
        public void HoldByItself()
        {
            buttonPressed = true;
            holdsByItself = true;
        }

        private void Awake()
        {
            owner = GetComponent<OwnerController>();
            actAction = new InputAction("Act", InputActionType.Button, "<Keyboard>/e");
        }

        private void OnEnable() => actAction.Enable();

        private void OnDisable() => actAction.Disable();

        private void OnDestroy() => actAction.Dispose();

        private void Update()
        {
            ActionSpot spot = owner.ControlsEnabled ? ActionSpot.Closest(transform.position) : null;
            bool pressed = actAction.WasPressedThisFrame() || buttonPressed;
            bool held = actAction.IsPressed() || buttonHeld || holdsByItself;
            buttonPressed = false;

            bool walkedAway = spot == null || (Current != null && spot != Current);
            if (walkedAway || !held) StopHolding();
            Current = spot;
            if (spot == null || spot.ActionLabel == "" || !spot.CanAct) return;

            if (spot.HoldSeconds <= 0f)
            {
                if (pressed) spot.Act();
                return;
            }

            // Each hold needs a new press, so finishing one task never starts the next by accident.
            if (pressed) holdStarted = true;
            if (!holdStarted) return;
            HoldProgress += Time.deltaTime / spot.HoldSeconds;
            if (HoldProgress < 1f) return;
            StopHolding();
            spot.Act();
        }

        private void StopHolding()
        {
            holdStarted = false;
            holdsByItself = false;
            HoldProgress = 0f;
        }
    }
}

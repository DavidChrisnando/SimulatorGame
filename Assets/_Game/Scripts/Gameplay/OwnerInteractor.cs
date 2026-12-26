using UnityEngine;
using UnityEngine.InputSystem;

namespace HotelJuragan.Gameplay
{
    /// <summary>Finds what the owner is standing next to, and uses it when the player presses or holds E or the action button.</summary>
    [RequireComponent(typeof(OwnerController))]
    public sealed class OwnerInteractor : MonoBehaviour
    {
        // The second press must not be part of the same quick double tap, and must come while the question is fresh.
        private const float ShortestThought = 0.4f;
        private const float LongestThought = 5f;

        private OwnerController owner;
        private InputAction actAction;
        private bool buttonHeld;
        private bool buttonPressed;
        private bool holdStarted;
        private WalkMotion moving; // The owner's model while it shows the work of a held button.
        private ActionSpot workplace;
        private string askedAbout = "";
        private float askedAt;

        /// <summary>The spot the owner is standing at, or null.</summary>
        public ActionSpot Current { get; private set; }

        /// <summary>True after the first press on something that costs money. The next press buys it.</summary>
        public bool IsAskingAgain => askedAbout != "";

        /// <summary>From 0 to 1 while the player holds the button for something that takes time.</summary>
        public float HoldProgress { get; private set; }

        /// <summary>True while the player holds the button, or the owner does work that goes on by itself.</summary>
        public bool IsBusy => HoldProgress > 0f || workplace != null;

        /// <summary>The on-screen action button went down.</summary>
        public void PressButton()
        {
            buttonHeld = true;
            buttonPressed = true;
        }

        public void ReleaseButton() => buttonHeld = false;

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
            StopWorkWhenFar();
            ActionSpot spot = owner.ControlsEnabled ? ActionSpot.Closest(transform.position, Current) : null;
            // Someone who walks past doesn't interrupt a job that is nearly done.
            if (spot != null && spot.IsCompany && HoldProgress > 0f && Current != null && Current.WaitsForCompany && Current.ActionLabel != "" && Current.IsInReachOf(transform.position)) spot = Current;
            bool pressed = actAction.WasPressedThisFrame() || buttonPressed;
            bool held = actAction.IsPressed() || buttonHeld;
            buttonPressed = false;

            bool walkedAway = spot == null || (Current != null && spot != Current);
            if (walkedAway || !held) StopHolding();
            Current = spot;
            bool canAct = spot != null && spot.ActionLabel != "" && spot.CanAct;
            if (walkedAway || !canAct || spot.ActionLabel != askedAbout || Time.time > askedAt + LongestThought) askedAbout = "";
            if (!canAct) return;

            if (spot.HoldSeconds <= 0f)
            {
                if (pressed && (!spot.IsPurchase || IsPurchaseConfirmed(spot))) spot.Act();
                return;
            }

            // Each hold needs a new press, so finishing one task never starts the next by accident.
            if (pressed) holdStarted = true;
            if (!holdStarted) return;
            if (HoldProgress == 0f) ShowWork(spot);
            HoldProgress += Time.deltaTime / spot.HoldSeconds;
            if (HoldProgress < 1f) return;
            StopHolding();
            spot.Act();
        }

        // Work that goes on by itself needs the owner close by, but not the button.
        private void StopWorkWhenFar()
        {
            if (workplace != null && !workplace.IsOwnerWorkingHere) workplace = null;
            if (workplace == null && Current != null && Current.IsOwnerWorkingHere) workplace = Current;
            if (workplace != null && !workplace.IsInReachOf(transform.position)) workplace.StopWork();
        }

        private bool IsPurchaseConfirmed(ActionSpot spot)
        {
            if (IsAskingAgain)
            {
                if (Time.time < askedAt + ShortestThought) return false;
                askedAbout = "";
                return true;
            }
            askedAbout = spot.ActionLabel;
            askedAt = Time.time;
            return false;
        }

        private void StopHolding()
        {
            holdStarted = false;
            HoldProgress = 0f;
            if (moving == null) return;
            moving.Stop();
            moving = null;
        }

        private void ShowWork(ActionSpot spot)
        {
            if (spot.HoldMove == PersonMove.None) return;
            owner.Face(spot.transform.position);
            moving = WalkMotion.Of(owner);
            if (moving != null) moving.Play(spot.HoldMove);
        }
    }
}

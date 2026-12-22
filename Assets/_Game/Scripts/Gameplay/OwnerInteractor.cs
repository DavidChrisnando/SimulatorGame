using UnityEngine;
using UnityEngine.InputSystem;

namespace HotelJuragan.Gameplay
{
    /// <summary>Finds what the owner is standing next to, and uses it when the player presses E or the action button.</summary>
    [RequireComponent(typeof(OwnerController))]
    public sealed class OwnerInteractor : MonoBehaviour
    {
        private OwnerController owner;
        private InputAction actAction;

        /// <summary>The spot the owner is standing at, or null.</summary>
        public ActionSpot Current { get; private set; }

        public void TryAct()
        {
            if (Current != null && Current.ActionLabel != "" && Current.CanAct) Current.Act();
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
            Current = owner.ControlsEnabled ? ActionSpot.Closest(transform.position) : null;
            if (actAction.WasPressedThisFrame()) TryAct();
        }
    }
}

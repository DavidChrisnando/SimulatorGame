using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Sits on the camera and finds what the player is looking at.</summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private float reach = 3f;

        /// <summary>What the player is looking at, or null.</summary>
        public Interactable Current { get; private set; }

        public void TryInteract()
        {
            if (Current != null && Current.CanInteract) Current.Interact();
        }

        private void Update()
        {
            var ray = new Ray(transform.position, transform.forward);
            bool found = Physics.Raycast(ray, out RaycastHit hit, reach, ~0, QueryTriggerInteraction.Collide);
            Current = found ? hit.collider.GetComponentInParent<Interactable>() : null;
        }
    }
}

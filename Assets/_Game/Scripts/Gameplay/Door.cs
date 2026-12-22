using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>A door the player can open and close. It also opens by itself for the guest.</summary>
    public sealed class Door : Interactable
    {
        private const float GuestOpenDistance = 1.4f;
        private const float GuestCloseDistance = 2f;

        [SerializeField] private Transform hinge;
        [SerializeField] private Transform guest;
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float degreesPerSecond = 220f;

        private bool isOpen;
        private bool openedByGuest;

        public override string Prompt => isOpen ? "Tutup pintu" : "Buka pintu";

        public override void Interact()
        {
            isOpen = !isOpen;
            openedByGuest = false;
        }

        private void Update()
        {
            OpenForGuest();
            Quaternion target = Quaternion.Euler(0f, isOpen ? openAngle : 0f, 0f);
            hinge.localRotation = Quaternion.RotateTowards(hinge.localRotation, target, degreesPerSecond * Time.deltaTime);
        }

        private void OpenForGuest()
        {
            if (!guest.gameObject.activeInHierarchy) return;

            float distance = Vector3.Distance(guest.position, transform.position);
            if (distance < GuestOpenDistance && !isOpen)
            {
                isOpen = true;
                openedByGuest = true;
            }
            else if (distance > GuestCloseDistance && openedByGuest)
            {
                isOpen = false;
                openedByGuest = false;
            }
        }
    }
}

using System.Linq;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Sits on the camera. While the walls, front and roof of every room are there, nobody can see inside, so the camera skips
    /// beds, furniture and guests. As soon as a part of one room hides, everything inside is drawn again in the same frame.
    /// Build Neighbourhood decides what is inside. To compare the speed, switch this component off.
    /// </summary>
    [DefaultExecutionOrder(100)] // After FollowCamera has decided what hides in this frame.
    [RequireComponent(typeof(Camera))]
    public sealed class ClosedRooms : MonoBehaviour
    {
        /// <summary>The layer "Room inside" in the project settings. It only changes what the camera draws, not what is solid.</summary>
        public const int Layer = 6;

        private Camera view;
        // A row of rooms and the camera both hide rooms through these, so nothing else has to be asked. The upper floor needs no
        // extra check: when it goes out of sight, everything inside its rooms goes with it.
        private HideWhenBlocking[] shells = new HideWhenBlocking[0];

        /// <summary>True if the camera draws what is inside.</summary>
        public bool ShowsInside => (view.cullingMask & 1 << Layer) != 0;

        private void Awake() => view = GetComponent<Camera>();

        private void Start()
        {
            shells = FindObjectsByType<RoomView>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .SelectMany(room => room.GetComponentsInChildren<HideWhenBlocking>(true)).ToArray();
        }

        private void LateUpdate() => Show(IsAnyOpen());

        private void OnDisable() => Show(true);

        private bool IsAnyOpen()
        {
            foreach (HideWhenBlocking shell in shells)
            {
                if (shell.IsHidden) return true;
            }
            return false;
        }

        private void Show(bool inside)
        {
            if (view == null || inside == ShowsInside) return;
            view.cullingMask ^= 1 << Layer;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Sits on everything of one upper floor. While the owner is below it and it would cover them, the whole floor is out of
    /// sight, with the people on it. It stays solid, so nobody falls. Rooms on it still hide their own walls and fronts.
    /// </summary>
    public sealed class FloorView : MonoBehaviour
    {
        private const float KeepsCovering = 0.1f; // Seconds. The camera looks once per frame, so one missed frame changes nothing.
        private const float UpTheStairs = 0.4f; // In metres. This far below the floor someone still belongs to it.

        private static readonly List<FloorView> All = new List<FloorView>();

        [SerializeField] private Transform owner;
        [Tooltip("The terrace below. While the owner stands there, the rooms on the ground are open.")]
        [SerializeField] private RoomRow below;
        [Tooltip("The terrace below the longer floor. It only counts once that floor is there.")]
        [SerializeField] private RoomRow belowWest;
        [SerializeField] private GameObject longFloor;

        private Renderer[] renderers;
        private Canvas[] signs;
        private float coversUntil = -1f;

        public bool IsHidden { get; private set; }

        /// <summary>True for a place on a floor that is out of sight now.</summary>
        public static bool Hides(Vector3 position)
        {
            foreach (FloorView floor in All)
            {
                if (floor.IsHidden && position.y > floor.transform.position.y - UpTheStairs) return true;
            }
            return false;
        }

        /// <summary>The camera calls this in every frame in which the floor is between it and the owner.</summary>
        public void CoversOwner() => coversUntil = Time.time + KeepsCovering;

        private bool IsOpenBelowLongFloor => longFloor != null && longFloor.activeSelf && belowWest.IsOpen;

        private void OnEnable() => All.Add(this);

        private void OnDisable() => All.Remove(this);

        private void Update()
        {
            bool isBelow = Floors.Of(owner.position) < Floors.Of(transform.position);
            bool hide = isBelow && (below.IsOpen || IsOpenBelowLongFloor || Time.time < coversUntil);
            if (hide == IsHidden) return;
            IsHidden = hide;
            if (renderers == null)
            {
                renderers = GetComponentsInChildren<Renderer>(true);
                signs = GetComponentsInChildren<Canvas>(true);
            }
            // This switch is separate from the ones that rooms use, so they never undo each other.
            foreach (Renderer item in renderers) item.forceRenderingOff = hide;
            foreach (Canvas sign in signs) sign.enabled = !hide;
        }
    }
}

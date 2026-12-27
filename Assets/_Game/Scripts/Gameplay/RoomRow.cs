using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Sits in the middle of a terrace, downstairs or upstairs. While the owner stands there, the roofs and
    /// front walls of the whole row hide, like a doll's house. The shared bathroom uses it for its roof.
    /// </summary>
    public sealed class RoomRow : MonoBehaviour
    {
        [SerializeField] private Transform owner;
        [Tooltip("Size of the terrace in metres: along the street, and towards the rooms.")]
        [SerializeField] private Vector2 terraceSize = new Vector2(9f, 3f);
        [SerializeField] private HideWhenBlocking[] fronts;

        /// <summary>True while the fronts are hidden, so everyone can see into the rooms.</summary>
        public bool IsOpen { get; private set; }

        /// <summary>True if the front of this room is one of those that hide here.</summary>
        public bool Has(Transform room) => System.Array.Exists(fronts, front => front != null && front.transform.IsChildOf(room));

        private OwnerController walker;

        private void Update()
        {
            if (walker == null) walker = owner.GetComponent<OwnerController>();
            // Someone who cleans inside a room still counts as standing at its door, so the player can watch.
            Vector3 place = walker != null ? walker.GroundPlace : owner.position;
            Vector3 offset = place - transform.position;
            bool inside = Floors.Of(place) == Floors.Of(transform.position) && Mathf.Abs(offset.x) < terraceSize.x * 0.5f && Mathf.Abs(offset.z) < terraceSize.y * 0.5f;
            if (inside == IsOpen) return;
            IsOpen = inside;
            foreach (HideWhenBlocking front in fronts) front.SetOpenedUp(IsOpen);
        }
    }
}

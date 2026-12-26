using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// On a vehicle: it looks old until the hotel has its first star. It chooses only when the vehicle is switched on, which happens where
    /// nobody sees it, so none changes on the way. Its solid box and its driving stay the same. Without the old mesh it looks as usual.
    /// </summary>
    [RequireComponent(typeof(MeshFilter))]
    public sealed class EarlyMesh : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [Tooltip("Before the first star. The one in the Mesh Filter is for afterwards, and both use its material.")]
        [SerializeField] private Mesh early;

        private MeshFilter filter;
        private Mesh usual;

        /// <summary>True while it drives past in its old look.</summary>
        public bool IsWorn { get; private set; }

        private void OnEnable()
        {
            if (early == null || director == null || director.Game == null) return;
            if (filter == null)
            {
                filter = GetComponent<MeshFilter>();
                usual = filter.sharedMesh;
            }
            IsWorn = EarlyLooks.IsEarly(director.Game);
            filter.sharedMesh = IsWorn ? early : usual;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// A place that stays dry in the rain. Put this object just below a roof: no drop falls under it, and the ground there
    /// isn't wet. It counts while it is switched on, so it comes together with the building it belongs to.
    /// </summary>
    public sealed class RainCover : MonoBehaviour
    {
        /// <summary>All that are switched on in the scene.</summary>
        public static readonly List<RainCover> All = new List<RainCover>();

        /// <summary>True after something was built or removed. RainLook then draws its map again, and sets it back.</summary>
        public static bool HaveChanged { get; set; }

        [Tooltip("In metres from west to east and from south to north.")]
        [SerializeField] private Vector2 size = new Vector2(4f, 4f);

        public float Height => transform.position.y;

        /// <summary>What it covers, seen from above.</summary>
        public Rect Area
        {
            get
            {
                Vector3 corner = transform.TransformVector(new Vector3(size.x * 0.5f, 0f, size.y * 0.5f));
                var half = new Vector2(Mathf.Abs(corner.x), Mathf.Abs(corner.z));
                return new Rect(new Vector2(transform.position.x, transform.position.z) - half, half * 2f);
            }
        }

        private void OnEnable()
        {
            All.Add(this);
            HaveChanged = true;
        }

        private void OnDisable()
        {
            All.Remove(this);
            HaveChanged = true;
        }

        private void OnDrawGizmosSelected()
        {
            Rect area = Area;
            Gizmos.color = new Color(0.4f, 0.7f, 1f);
            Gizmos.DrawWireCube(new Vector3(area.center.x, Height, area.center.y), new Vector3(area.width, 0.02f, area.height));
        }
    }
}

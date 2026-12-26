using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The place where a lamp shines from. It lights walls, the ground and people around it while its lamp is on, without a
    /// real light, which a phone couldn't draw this many of. Move this object to move the light. LampLights shows the nearest ones.
    /// </summary>
    public sealed class LampLight : MonoBehaviour
    {
        public enum Shines
        {
            /// <summary>Only while the player can see the lamp, so its light hides together with the wall it hangs on.</summary>
            WhileLampShows,
            /// <summary>Only while the front of the room is hidden: the light inside, like in a doll's house.</summary>
            WhileFrontIsOpen,
            /// <summary>Also while the lamp itself is out of sight, such as on the sign that hides near the camera.</summary>
            Always
        }

        /// <summary>All that are switched on in the scene.</summary>
        public static readonly List<LampLight> All = new List<LampLight>();

        private Vector3? glass;
        private bool hasLooked;

        /// <summary>True after a lamp was switched on or off. LampLights then looks at them at once, and sets it back.</summary>
        public static bool HaveChanged { get; set; }

        [SerializeField] private NightLamps lamps;
        [SerializeField] private Color colour = new Color(1f, 0.66f, 0.3f);
        [Tooltip("How far the light reaches. It gets weaker towards the end.")]
        [SerializeField, Range(1f, 8f)] private float metres = 4.6f;
        [SerializeField, Range(0f, 3f)] private float strength = 1f;
        [SerializeField] private Shines shines;

        public Color Colour => colour;

        public float Metres => metres;

        public float Strength => strength;

        /// <summary>From 0 to 1. LampLights uses it to let a light come and go softly.</summary>
        public float Shown { get; set; }

        /// <summary>Where the lamp itself hangs, for the halo around it. Null for a light without a lamp in sight, such as inside a room.</summary>
        public Vector3? Glass
        {
            get
            {
                if (hasLooked || lamps == null) return glass;
                hasLooked = true; // Lamps don't move.
                if (shines == Shines.WhileLampShows) glass = lamps.GlassNear(transform.position);
                return glass;
            }
        }

        /// <summary>True if this should light its surroundings now.</summary>
        public bool IsOn
        {
            get
            {
                if (lamps == null || !lamps.IsLit) return false;
                switch (shines)
                {
                    case Shines.WhileLampShows: return lamps.IsInView;
                    case Shines.WhileFrontIsOpen: return lamps.IsBehindOpenFront;
                    default: return true;
                }
            }
        }

        private void OnEnable()
        {
            Shown = 0f;
            All.Add(this);
            HaveChanged = true;
        }

        private void OnDisable()
        {
            All.Remove(this);
            HaveChanged = true;
        }
    }
}

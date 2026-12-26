using HotelJuragan.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Makes the lamps under this object look lit from evening to morning, and by day while it rains. It only swaps their material for one that
    /// ignores the darkness, because real lights are expensive on a phone. A lamp can also have painted patches of light, and
    /// a LampLight that lights what is around it.
    /// </summary>
    public sealed class NightLamps : MonoBehaviour
    {
        private const int OnFromHour = 18;
        private const int OffFromHour = 6;
        private const double FromRain = 0.35; // When it rains this hard, someone turns on the light.
        private const int StaysOnFromHour = 17; // After a shower late in the afternoon they don't go out for the last half hour.

        [SerializeField] private HotelDirector director;
        [SerializeField] private Material off;
        [SerializeField] private Material lit;
        [Tooltip("Patches of light on the wall and the ground, which are only there while the lamps are lit. May stay empty.")]
        [SerializeField] private GameObject[] glow = new GameObject[0];

        [Tooltip("The hour in the evening when they go out, such as 23 for the windows of people who go to bed. 0 leaves them on until morning.")]
        [SerializeField, Range(0, 23)] private int bedtime;

        private Renderer[] lamps;
        private Renderer bulb; // One of the lamps, to know whether the player can see them.
        private bool isLit;

        /// <summary>True while they are on.</summary>
        public bool IsLit => isLit && isActiveAndEnabled;

        /// <summary>False while they are hidden together with the wall they hang on, or with their whole floor.</summary>
        public bool IsInView => bulb != null && !bulb.forceRenderingOff && !IsHidden;

        /// <summary>True while the front of their room is hidden, so everyone can see inside.</summary>
        public bool IsBehindOpenFront => bulb != null && !bulb.forceRenderingOff && IsHidden;

        // The two ways in which HideWhenBlocking hides something.
        private bool IsHidden => !bulb.enabled || bulb.shadowCastingMode == ShadowCastingMode.ShadowsOnly;

        /// <summary>The middle of the glass closest to this place, or null if none hangs within a metre and a half of it.</summary>
        public Vector3? GlassNear(Vector3 place)
        {
            Vector3? best = null;
            float closest = 1.5f * 1.5f;
            if (lamps == null) return null;
            foreach (Renderer lamp in lamps)
            {
                if (lamp == null || !System.Array.Exists(lamp.sharedMaterials, material => material == off || material == lit)) continue;
                Vector3 middle = lamp.bounds.center;
                float away = (middle - place).sqrMagnitude;
                if (away >= closest) continue;
                closest = away;
                best = middle;
            }
            return best;
        }

        private void Start()
        {
            lamps = GetComponentsInChildren<Renderer>(true);
            bulb = System.Array.Find(lamps, lamp => System.Array.IndexOf(lamp.sharedMaterials, off) >= 0);
            Switch(IsLitNow());
        }

        private void Update()
        {
            if (IsLitNow() != isLit) Switch(!isLit);
        }

        private bool IsLitNow()
        {
            if (director.Game.Trouble.Kind == TroubleKind.Power) return false;
            if (director.Game.RainStrength > FromRain) return true;
            int hour = director.Game.Clock.MinuteOfDay / 60;
            if (isLit && hour >= StaysOnFromHour && hour < OnFromHour) return true;
            if (bedtime > OnFromHour) return hour >= OnFromHour && hour < bedtime;
            return hour >= OnFromHour || hour < OffFromHour;
        }

        private void Switch(bool on)
        {
            isLit = on;
            LampLight.HaveChanged = true;
            foreach (Renderer lamp in lamps)
            {
                // Only the glass of a lamp shines, not its frame.
                Material[] materials = lamp.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    if (materials[i] == off || materials[i] == lit) materials[i] = on ? lit : off;
                }
                lamp.sharedMaterials = materials;
            }
            // The whole object and not its renderer, because HideWhenBlocking switches renderers on again.
            foreach (GameObject patch in glow)
            {
                if (patch != null) patch.SetActive(on);
            }
        }
    }
}

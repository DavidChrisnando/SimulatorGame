using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Tells the shader Cozy Lit about the lamps closest to the owner. More than this would be too slow for a cheap phone, and
    /// the others are far away. One more place is a pale light around the owner at night, so nobody loses them in the dark.
    /// </summary>
    public sealed class LampLights : MonoBehaviour
    {
        /// <summary>The same as COZY_LAMPS in CozyLight.hlsl.</summary>
        public const int Places = 12;

        private const int LampPlaces = Places - 1;
        private const float ChangePerSecond = 2.5f;
        // In square metres. A lamp keeps its place until another one is clearly closer, so they don't take turns.
        private const float Loyalty = 4f;

        // Which lamps are closest changes slowly, so it is worked out a few times a second. Their light still fades in every frame.
        private const float SecondsBetweenChoices = 0.2f;

        private const float OwnerMetres = 3.4f;
        private const float OwnerStrength = 0.36f;
        private const float OwnerFrom = 0.45f; // Not at 18.00, when it is still light.
        private static readonly Vector3 AboveOwner = new Vector3(0f, 1.6f, -0.5f);
        private static readonly Color OwnerColour = new Color(0.8f, 0.84f, 1f);

        private static readonly int XId = Shader.PropertyToID("_CozyLampX");
        private static readonly int YId = Shader.PropertyToID("_CozyLampY");
        private static readonly int ZId = Shader.PropertyToID("_CozyLampZ");
        private static readonly int ReachId = Shader.PropertyToID("_CozyLampReach");
        private static readonly int RedId = Shader.PropertyToID("_CozyLampRed");
        private static readonly int GreenId = Shader.PropertyToID("_CozyLampGreen");
        private static readonly int BlueId = Shader.PropertyToID("_CozyLampBlue");
        private static readonly int MiddleId = Shader.PropertyToID("_CozyBoxMiddle");
        private static readonly int SizeId = Shader.PropertyToID("_CozyBoxSize");
        private static readonly int OnId = Shader.PropertyToID("_CozyLampsOn");

        private static readonly int HaloId = Shader.PropertyToID("_CozyHalo");
        private static readonly int HaloLightId = Shader.PropertyToID("_CozyHaloLight");
        private const float HaloMetres = 0.55f;
        private const float HaloStrength = 0.3f;

        [SerializeField] private DayLight dayLight;
        [SerializeField] private Transform owner;

        /// <summary>One light as the shader gets it.</summary>
        private struct Shine
        {
            public Vector3 Place;
            public float Metres;
            public Color Light;
        }

        private readonly LampLight[] shown = new LampLight[LampPlaces];
        private readonly bool[] stays = new bool[LampPlaces];
        // Every lamp that is on, and how far away it is in square metres, when they were chosen last.
        private readonly List<LampLight> lit = new List<LampLight>();
        private readonly List<float> away = new List<float>();
        private float nextChoice;

        private readonly Shine[] shines = new Shine[Places];
        private int shineCount;
        // The shader works on four lamps at once, so each list holds one number of every lamp.
        private readonly Vector4[] x = new Vector4[Places / 4];
        private readonly Vector4[] y = new Vector4[Places / 4];
        private readonly Vector4[] z = new Vector4[Places / 4];
        private readonly Vector4[] reach = new Vector4[Places / 4];
        private readonly Vector4[] red = new Vector4[Places / 4];
        private readonly Vector4[] green = new Vector4[Places / 4];
        private readonly Vector4[] blue = new Vector4[Places / 4];
        private readonly Vector4[] middle = new Vector4[Places / 4];
        private readonly Vector4[] size = new Vector4[Places / 4];
        private readonly Vector4[] halo = new Vector4[Places];
        private readonly Vector4[] haloLight = new Vector4[Places];
        private bool isOff; // The shader knows already that there is nothing to light.

        /// <summary>How many lamps light something now, without the pale light around the owner.</summary>
        public int Count { get; private set; }

        /// <summary>True if this lamp lights something now.</summary>
        public bool Shows(LampLight lamp) => lamp != null && lamp.Shown > 0f && System.Array.IndexOf(shown, lamp) >= 0;

        private void OnDisable() => SwitchOff();

        // After the owner and the camera, and after whatever hides walls.
        private void LateUpdate()
        {
            float strength = dayLight.LampStrength;
            if (strength <= 0f)
            {
                if (!isOff) SwitchOff(); // By day there is nothing else to do.
                return;
            }
            if (LampLight.HaveChanged || Time.unscaledTime >= nextChoice) Choose();
            Fade();
            Collect(strength);
            Send();
        }

        private void SwitchOff()
        {
            for (int i = 0; i < shown.Length; i++)
            {
                if (shown[i] != null) shown[i].Shown = 0f;
                shown[i] = null;
            }
            Count = 0;
            nextChoice = 0f; // In the evening they are chosen at once.
            isOff = true;
            Shader.SetGlobalFloat(OnId, 0f);
            System.Array.Clear(halo, 0, halo.Length);
            Shader.SetGlobalVectorArray(HaloId, halo);
        }

        /// <summary>Finds the lamps that are on, which of those with a place keep it, and gives free places to the closest others.</summary>
        private void Choose()
        {
            LampLight.HaveChanged = false;
            nextChoice = Time.unscaledTime + SecondsBetweenChoices;
            lit.Clear();
            away.Clear();
            Vector3 from = owner.position;
            foreach (LampLight lamp in LampLight.All)
            {
                if (!lamp.IsOn) continue;
                lit.Add(lamp);
                away.Add((lamp.transform.position - from).sqrMagnitude); // Square metres are enough to compare them.
            }

            for (int i = 0; i < shown.Length; i++)
            {
                int index = shown[i] == null ? -1 : lit.IndexOf(shown[i]);
                stays[i] = index >= 0 && CountCloserThan(away[index] - Loyalty) < LampPlaces;
            }
            for (int i = 0; i < shown.Length; i++)
            {
                if (shown[i] != null) continue;
                LampLight best = ClosestWithoutPlace();
                if (best == null) return;
                best.Shown = 0f;
                shown[i] = best;
                stays[i] = true;
            }
        }

        private int CountCloserThan(float squareMetres)
        {
            int closer = 0;
            foreach (float other in away)
            {
                if (other < squareMetres) closer++;
            }
            return closer;
        }

        private LampLight ClosestWithoutPlace()
        {
            int best = -1;
            for (int i = 0; i < lit.Count; i++)
            {
                if ((best < 0 || away[i] < away[best]) && System.Array.IndexOf(shown, lit[i]) < 0) best = i;
            }
            return best < 0 ? null : lit[best];
        }

        /// <summary>Lamps come softly. Those that went out or are too far away now give up their place, but softly too.</summary>
        private void Fade()
        {
            float step = ChangePerSecond * Time.deltaTime;
            for (int i = 0; i < shown.Length; i++)
            {
                LampLight lamp = shown[i];
                if (lamp == null) continue;
                bool isThere = lamp.isActiveAndEnabled;
                bool keeps = isThere && stays[i] && lamp.IsOn; // A wall can hide at any moment, together with its lamp.
                lamp.Shown = isThere ? Mathf.MoveTowards(lamp.Shown, keeps ? 1f : 0f, step) : 0f;
                if (keeps || lamp.Shown > 0f) continue;
                shown[i] = null;
                nextChoice = 0f; // Someone else can have this place in the next frame.
            }
        }

        private void Collect(float strength)
        {
            shineCount = 0;
            for (int i = 0; i < shown.Length; i++)
            {
                LampLight lamp = shown[i];
                halo[i] = Vector4.zero;
                if (lamp == null || lamp.Shown <= 0f) continue;
                Vector3 place = lamp.transform.position;
                Color light = lamp.Colour.linear * (lamp.Strength * lamp.Shown * strength * Flicker(place));
                Add(place, lamp.Metres, light);
                if (!(lamp.Glass is Vector3 glass)) continue;
                halo[i] = new Vector4(glass.x, glass.y, glass.z, HaloMetres);
                haloLight[i] = light * HaloStrength;
            }
            Count = shineCount;
            float aroundOwner = OwnerStrength * Mathf.Max(0f, strength - OwnerFrom);
            if (aroundOwner > 0f) Add(owner.position + AboveOwner, OwnerMetres, OwnerColour.linear * aroundOwner);
        }

        /// <summary>The same as CozyFlicker in CozyLight.hlsl: an old lamp is never quite still. It is hardly visible.</summary>
        private static float Flicker(Vector3 place)
        {
            float own = place.x * 1.7f + place.z * 2.3f, seconds = Time.timeSinceLevelLoad;
            return 1f + 0.03f * Mathf.Sin(seconds * 2.1f + own) + 0.018f * Mathf.Sin(seconds * 5.7f + own * 3f);
        }

        /// <summary>From west to east, so each group of four lies together and the shader can skip it further away.</summary>
        private void Add(Vector3 place, float metres, Color light)
        {
            int i = shineCount++;
            for (; i > 0 && shines[i - 1].Place.x > place.x; i--) shines[i] = shines[i - 1];
            shines[i] = new Shine { Place = place, Metres = metres, Light = light };
        }

        private void Send()
        {
            isOff = shineCount == 0;
            Shader.SetGlobalVectorArray(HaloId, halo);
            Shader.SetGlobalVectorArray(HaloLightId, haloLight);
            Shader.SetGlobalFloat(OnId, isOff ? 0f : 1f);
            if (isOff) return;
            for (int four = 0; four < Places / 4; four++) FillGroup(four);
            Shader.SetGlobalVectorArray(XId, x);
            Shader.SetGlobalVectorArray(YId, y);
            Shader.SetGlobalVectorArray(ZId, z);
            Shader.SetGlobalVectorArray(ReachId, reach);
            Shader.SetGlobalVectorArray(RedId, red);
            Shader.SetGlobalVectorArray(GreenId, green);
            Shader.SetGlobalVectorArray(BlueId, blue);
            Shader.SetGlobalVectorArray(MiddleId, middle);
            Shader.SetGlobalVectorArray(SizeId, size);
        }

        private void FillGroup(int four)
        {
            Vector3 lowest = Vector3.positiveInfinity;
            Vector3 highest = Vector3.negativeInfinity;
            for (int one = 0; one < 4; one++)
            {
                int i = four * 4 + one;
                Shine shine = i < shineCount ? shines[i] : default; // An empty place has no colour.
                x[four][one] = shine.Place.x;
                y[four][one] = shine.Place.y;
                z[four][one] = shine.Place.z;
                red[four][one] = shine.Light.r;
                green[four][one] = shine.Light.g;
                blue[four][one] = shine.Light.b;
                if (i >= shineCount) continue;
                reach[four][one] = 1f / (shine.Metres * shine.Metres);
                Vector3 metres = Vector3.one * shine.Metres;
                lowest = Vector3.Min(lowest, shine.Place - metres);
                highest = Vector3.Max(highest, shine.Place + metres);
            }
            bool isEmpty = four * 4 >= shineCount;
            middle[four] = isEmpty ? Vector3.zero : (lowest + highest) * 0.5f;
            size[four] = isEmpty ? Vector3.zero : (highest - lowest) * 0.5f;
        }
    }
}

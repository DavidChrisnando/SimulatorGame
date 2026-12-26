using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Tells the shader Cozy Lit about the lamps closest to the owner. More than this would be too slow for a cheap phone, and
    /// the others are far away. The last place is a pale light around the owner at night, so nobody loses them in the dark.
    /// </summary>
    public sealed class LampLights : MonoBehaviour
    {
        /// <summary>The same as COZY_LAMPS in CozyLight.hlsl.</summary>
        public const int Places = 12;

        private const int LampPlaces = Places - 1;
        private const int OwnerPlace = Places - 1;
        private const float ChangePerSecond = 2.5f;
        // In square metres. A lamp keeps its place until another one is clearly closer, so they don't take turns.
        private const float Loyalty = 4f;

        private const float OwnerMetres = 3.4f;
        private const float OwnerStrength = 0.3f;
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
        private static readonly int OnId = Shader.PropertyToID("_CozyLampsOn");

        [SerializeField] private DayLight dayLight;
        [SerializeField] private Transform owner;

        private readonly LampLight[] shown = new LampLight[LampPlaces];
        // The shader works on four lamps at once, so each list holds one number of every lamp.
        private readonly Vector4[] x = new Vector4[Places / 4];
        private readonly Vector4[] y = new Vector4[Places / 4];
        private readonly Vector4[] z = new Vector4[Places / 4];
        private readonly Vector4[] reach = new Vector4[Places / 4];
        private readonly Vector4[] red = new Vector4[Places / 4];
        private readonly Vector4[] green = new Vector4[Places / 4];
        private readonly Vector4[] blue = new Vector4[Places / 4];

        /// <summary>How many lamps light something now, without the pale light around the owner.</summary>
        public int Count { get; private set; }

        /// <summary>True if this lamp lights something now.</summary>
        public bool Shows(LampLight lamp) => lamp != null && lamp.Shown > 0f && System.Array.IndexOf(shown, lamp) >= 0;

        private void OnDisable() => Shader.SetGlobalFloat(OnId, 0f);

        // After the owner and the camera, and after whatever hides walls.
        private void LateUpdate()
        {
            FadeOut();
            FillPlaces();
            Send();
        }

        /// <summary>Lamps that went out or are too far away now give up their place, but softly.</summary>
        private void FadeOut()
        {
            float step = ChangePerSecond * Time.deltaTime;
            for (int i = 0; i < shown.Length; i++)
            {
                LampLight lamp = shown[i];
                if (lamp == null || !lamp.isActiveAndEnabled)
                {
                    shown[i] = null;
                    continue;
                }
                bool stays = lamp.IsOn && CountCloserThan(lamp) < LampPlaces;
                lamp.Shown = Mathf.MoveTowards(lamp.Shown, stays ? 1f : 0f, step);
                if (!stays && lamp.Shown <= 0f) shown[i] = null;
            }
        }

        private void FillPlaces()
        {
            for (int i = 0; i < shown.Length; i++)
            {
                if (shown[i] != null) continue;
                LampLight best = null;
                foreach (LampLight lamp in LampLight.All)
                {
                    if (!lamp.IsOn || System.Array.IndexOf(shown, lamp) >= 0) continue;
                    if (best == null || Distance(lamp) < Distance(best)) best = lamp;
                }
                if (best == null) return;
                best.Shown = 0f;
                shown[i] = best;
            }
        }

        private int CountCloserThan(LampLight lamp)
        {
            float mine = Distance(lamp) - Loyalty;
            int closer = 0;
            foreach (LampLight other in LampLight.All)
            {
                if (other != lamp && other.IsOn && Distance(other) < mine) closer++;
            }
            return closer;
        }

        /// <summary>In square metres, which is enough to compare them.</summary>
        private float Distance(LampLight lamp) => (lamp.transform.position - owner.position).sqrMagnitude;

        private void Send()
        {
            Count = 0;
            float strength = dayLight.LampStrength;
            for (int i = 0; i < shown.Length; i++)
            {
                LampLight lamp = shown[i];
                if (lamp == null || strength <= 0f)
                {
                    Put(i, Vector3.zero, 1f, Color.black, 0f);
                    continue;
                }
                if (lamp.Shown > 0f) Count++;
                Put(i, lamp.transform.position, lamp.Metres, lamp.Colour, lamp.Strength * lamp.Shown * strength);
            }
            float aroundOwner = OwnerStrength * Mathf.Max(0f, strength - OwnerFrom);
            Put(OwnerPlace, owner.position + AboveOwner, OwnerMetres, OwnerColour, aroundOwner);

            bool isOn = Count > 0 || aroundOwner > 0f;
            Shader.SetGlobalFloat(OnId, isOn ? 1f : 0f);
            if (!isOn) return;
            Shader.SetGlobalVectorArray(XId, x);
            Shader.SetGlobalVectorArray(YId, y);
            Shader.SetGlobalVectorArray(ZId, z);
            Shader.SetGlobalVectorArray(ReachId, reach);
            Shader.SetGlobalVectorArray(RedId, red);
            Shader.SetGlobalVectorArray(GreenId, green);
            Shader.SetGlobalVectorArray(BlueId, blue);
        }

        private void Put(int place, Vector3 position, float metres, Color colour, float strength)
        {
            int four = place / 4;
            int one = place % 4;
            Color light = colour.linear * strength;
            x[four][one] = position.x;
            y[four][one] = position.y;
            z[four][one] = position.z;
            reach[four][one] = 1f / (metres * metres);
            red[four][one] = light.r;
            green[four][one] = light.g;
            blue[four][one] = light.b;
        }
    }
}

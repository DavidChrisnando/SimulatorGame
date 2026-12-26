using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The sky and the haze: golden mist in the morning, clear at noon, peach before the sun sets, and blue at night with a moon and
    /// stars. Far houses and trees get the colour of the sky just above the ground, and whatever the camera looks at stays clear.
    /// </summary>
    public sealed class SkyLook : MonoBehaviour
    {
        /// <summary>The sky at one hour. In between, it changes gradually.</summary>
        private readonly struct Hour
        {
            public readonly float Time;
            public readonly Color Haze; // Far away, and the sky just above the ground.
            public readonly Color Top; // The sky high up.
            public readonly Color Clouds;
            public readonly float Far; // In metres: from here everything has the colour of the haze.
            public readonly float Mist; // How much thicker it is just above the ground.
            public readonly float Stars;

            public Hour(float time, Color haze, Color top, Color clouds, float far, float mist, float stars)
            {
                Time = time;
                Haze = haze;
                Top = top;
                Clouds = clouds;
                Far = far;
                Mist = mist;
                Stars = stars;
            }
        }

        private const float ClearUntil = 21f; // In metres from the middle of the picture. The whole hotel fits in it.
        private const float LongestView = 22f; // A low camera looks at something no further away than this.
        private const float RainFar = 58f; // In heavy rain it is never clearer than this.
        private const float CloudsPerSecond = 0.006f;
        private const float CloudsRepeat = 64f; // The same as in CozySky.hlsl.
        // Shadows of clouds on the ground by day, and waves of wind over the grass. Full turns in a second.
        private const float CloudShadows = 0.22f;
        private const float CloudTurnX = 0.012f;
        private const float CloudTurnZ = 0.0074f;
        private const float WindTurn = 0.17f;
        private const float BrightestLamps = 1.7f; // DayLight.LampStrength at night.
        private const float Bedtime = 23f; // Like the windows of the kampung.
        private const float GoesOutIn = 0.05f; // In game hours.
        private const float Morning = 6f;
        private const float ShineHeight = 0.26f; // Lower than where the light comes from, or nobody would ever see the moon.
        private const float MoonFrom = 19f; // DayLight changes from the sun to the moon at these hours, while both are out.
        private const float MoonUntil = 5.3f;

        private static readonly Color RainSky = new Color(0.9f, 0.97f, 1.06f);
        private static readonly Color Moon = new Color(0.85f, 0.9f, 1f);

        // The first and last lines must be the same.
        private static readonly Hour[] Hours =
        {
            // Hour, haze, top, clouds, far, mist, stars.
            new Hour(0f, Of(0.2f, 0.25f, 0.38f), Of(0.08f, 0.11f, 0.24f), Of(0.25f, 0.3f, 0.45f), 62f, 0.1f, 1f),
            new Hour(4.4f, Of(0.2f, 0.25f, 0.38f), Of(0.08f, 0.11f, 0.24f), Of(0.25f, 0.3f, 0.45f), 62f, 0.3f, 1f),
            new Hour(5.3f, Of(0.62f, 0.5f, 0.54f), Of(0.25f, 0.31f, 0.5f), Of(0.72f, 0.56f, 0.6f), 58f, 0.6f, 0.2f),
            new Hour(6.4f, Of(0.96f, 0.8f, 0.62f), Of(0.47f, 0.62f, 0.8f), Of(1f, 0.85f, 0.74f), 54f, 0.9f, 0f),
            new Hour(8f, Of(0.94f, 0.87f, 0.74f), Of(0.44f, 0.66f, 0.86f), Of(1f, 0.95f, 0.87f), 60f, 0.5f, 0f),
            new Hour(10f, Of(0.8f, 0.89f, 0.93f), Of(0.36f, 0.62f, 0.86f), Of(0.98f, 0.98f, 0.97f), 78f, 0f, 0f),
            new Hour(15.5f, Of(0.82f, 0.88f, 0.9f), Of(0.38f, 0.62f, 0.85f), Of(1f, 0.97f, 0.93f), 78f, 0f, 0f),
            new Hour(17.5f, Of(0.98f, 0.8f, 0.6f), Of(0.47f, 0.58f, 0.78f), Of(1f, 0.86f, 0.72f), 64f, 0.2f, 0f),
            new Hour(18.5f, Of(0.96f, 0.66f, 0.48f), Of(0.43f, 0.43f, 0.62f), Of(1f, 0.74f, 0.6f), 60f, 0.2f, 0f),
            new Hour(19.2f, Of(0.6f, 0.43f, 0.52f), Of(0.2f, 0.23f, 0.45f), Of(0.68f, 0.47f, 0.56f), 60f, 0.2f, 0.3f),
            new Hour(20f, Of(0.29f, 0.29f, 0.45f), Of(0.11f, 0.14f, 0.32f), Of(0.36f, 0.35f, 0.52f), 62f, 0.1f, 0.8f),
            new Hour(22f, Of(0.2f, 0.25f, 0.38f), Of(0.08f, 0.11f, 0.24f), Of(0.25f, 0.3f, 0.45f), 62f, 0.1f, 1f),
            new Hour(24f, Of(0.2f, 0.25f, 0.38f), Of(0.08f, 0.11f, 0.24f), Of(0.25f, 0.3f, 0.45f), 62f, 0.1f, 1f)
        };

        private static readonly int HazeId = Shader.PropertyToID("_CozyHaze");
        private static readonly int FromId = Shader.PropertyToID("_CozyHazeFrom");
        private static readonly int TopId = Shader.PropertyToID("_CozySkyTop");
        private static readonly int ShineId = Shader.PropertyToID("_CozyShine");
        private static readonly int CloudsId = Shader.PropertyToID("_CozyClouds");
        private static readonly int WayId = Shader.PropertyToID("_CozyShineWay");
        private static readonly int EveningId = Shader.PropertyToID("_CozyEvening");
        private static readonly int AirId = Shader.PropertyToID("_CozyAir");

        [SerializeField] private DayLight dayLight;
        [SerializeField] private Camera view;
        [Tooltip("The sky while the game runs. Without it the sky stays the one of the scene's own settings.")]
        [SerializeField] private Material sky;

        private Light sun;
        private float far;

        private static Color Of(float red, float green, float blue) => new Color(red, green, blue);

        private void Start()
        {
            sun = dayLight.GetComponent<Light>();
            if (sky != null) RenderSettings.skybox = sky; // Only while playing, so the scene keeps its own.
        }

        private void OnDestroy()
        {
            // These stay after the game stops, and the scene view has no haze.
            Shader.SetGlobalVector(HazeId, Vector4.zero);
            Shader.SetGlobalVector(FromId, Vector4.zero);
            Shader.SetGlobalVector(AirId, Vector4.zero);
        }

        // After the camera and the light have changed.
        private void LateUpdate()
        {
            ShowColours();
            ShowHaze();
            // Light from the windows of the neighbours, until they go to bed.
            float hour = dayLight.Hour;
            float awake = hour < Morning ? 0f : Mathf.Clamp01((Bedtime - hour) / GoesOutIn);
            Shader.SetGlobalVector(EveningId, new Vector4(dayLight.LampStrength / BrightestLamps, awake, 0f, 0f));
        }

        private void ShowColours()
        {
            float hour = dayLight.Hour;
            float rain = dayLight.Rain;
            int next = 1;
            while (next < Hours.Length - 1 && Hours[next].Time < hour) next++;
            ref readonly Hour from = ref Hours[next - 1];
            ref readonly Hour to = ref Hours[next];
            float part = Mathf.InverseLerp(from.Time, to.Time, hour);

            Color haze = UnderClouds(Color.Lerp(from.Haze, to.Haze, part), 0.85f, rain);
            Color top = UnderClouds(Color.Lerp(from.Top, to.Top, part), 1.25f, rain);
            Color clouds = UnderClouds(Color.Lerp(from.Clouds, to.Clouds, part), 0.8f, rain);
            far = Mathf.Lerp(from.Far, to.Far, part);
            far = Mathf.Lerp(far, Mathf.Min(far, RainFar), rain);
            Set(HazeId, haze, Mathf.Lerp(from.Mist, to.Mist, part));
            Set(TopId, top, Mathf.Lerp(from.Stars, to.Stars, part) * (1f - rain));
            Set(CloudsId, clouds, Mathf.Lerp(0.75f, 1f, rain));

            bool isMoon = hour >= MoonFrom || hour < MoonUntil;
            Set(ShineId, (isMoon ? Moon : sun.color) * (Mathf.Min(1f, sun.intensity * (isMoon ? 1.6f : 1f)) * (1f - rain)), isMoon ? 1f : 0f);
            Vector3 way = -dayLight.Direction;
            way.y = 0f;
            way = (way.normalized + Vector3.up * ShineHeight).normalized;
            Shader.SetGlobalVector(WayId, new Vector4(way.x, way.y, way.z, Mathf.Repeat(Time.time * CloudsPerSecond, CloudsRepeat)));
            // Not at night, nor in the rain, when one cloud covers everything.
            float shadows = isMoon ? 0f : CloudShadows * Mathf.Clamp01(sun.intensity) * (1f - rain);
            Shader.SetGlobalVector(AirId, new Vector4(Turned(CloudTurnX), Turned(CloudTurnZ), Turned(WindTurn), shadows));
        }

        private void ShowHaze()
        {
            Transform eye = view.transform;
            Vector3 ahead = eye.forward;
            var flat = new Vector2(ahead.x, ahead.z);
            // How far the middle of the picture is from the camera, measured along the ground.
            float metres = Mathf.Min(LongestView, eye.position.y * flat.magnitude / Mathf.Max(0.05f, -ahead.y));
            Vector2 middle = new Vector2(eye.position.x, eye.position.z) + flat.normalized * metres;
            float grows = 1f / (far * far - ClearUntil * ClearUntil);
            Shader.SetGlobalVector(FromId, new Vector4(middle.x, middle.y, grows, ClearUntil * ClearUntil * grows));
        }

        /// <summary>How far something has turned by now, from 0 to one full turn, so the shader never gets a large number.</summary>
        private static float Turned(float turnsPerSecond) => Mathf.Repeat(Time.time * turnsPerSecond, 1f) * Mathf.PI * 2f;

        /// <summary>In the rain the sky is grey, and lighter above than usual and darker below.</summary>
        private static Color UnderClouds(Color dry, float bright, float rain) => Color.Lerp(dry, RainSky * (dry.grayscale * bright), rain * 0.85f);

        /// <summary>Unity doesn't turn these into the kind of colour that a shader needs.</summary>
        private static void Set(int id, Color colour, float extra)
        {
            colour = colour.linear;
            Shader.SetGlobalVector(id, new Vector4(colour.r, colour.g, colour.b, extra));
        }
    }
}

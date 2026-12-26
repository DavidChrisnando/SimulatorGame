using System;
using System.Collections.Generic;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The sun and the colours of the day. The sun comes from the east in the morning, stands high at noon and is low and
    /// golden from the west before it sets. Then a soft moon takes over. It is never dark, so doors, paths and signs stay easy
    /// to see. In the rain it is softer and greyer. It uses the one light that is already there. Everything with the shader Cozy Lit gets its other colours here too.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class DayLight : MonoBehaviour
    {
        /// <summary>How everything looks at one time of day. In between, it changes gradually.</summary>
        private readonly struct Moment
        {
            public readonly float Hour;
            public readonly float Strength;
            public readonly float Height; // In degrees above the ground. Low makes long shadows.
            public readonly float Turn; // Where the shadows point: 0 is north, below 0 is west and above 0 is east.
            public readonly float Lamps; // How bright lamps are, if they are on.
            public readonly Color Sun;
            public readonly Color Sky; // Light in the shade, on what looks up,
            public readonly Color Side; // on walls,
            public readonly Color Ground; // and on what looks down.
            public readonly Vector3 Dark; // Red, green and blue that dark places get more or less of.
            public readonly Vector3 Bright; // The same for bright places.

            public Moment(float hour, float strength, float height, float turn, float lamps, Color sun, Color sky, Color side, Color ground, Vector3 dark, Vector3 bright)
            {
                Hour = hour;
                Strength = strength;
                Height = height;
                Turn = turn;
                Lamps = lamps;
                Sun = sun;
                Sky = sky;
                Side = side;
                Ground = ground;
                Dark = dark;
                Bright = bright;
            }
        }

        private const float ChangePerSecond = 3f;
        // The sun turns in steps that nobody can see. If it moved in every frame, the edges of all shadows would creep.
        private const float SmallestTurn = 0.4f;
        // More colour than Unity's own shader gives. 0 changes nothing.
        private const float Richness = 0.05f;
        // The side of a wall or a person that looks towards the sun is this much brighter, even in the shade.
        private const float SunnySide = 0.22f;
        // How much darker walls and furniture are just above the floor.
        private const float DarkFeet = 0.38f;
        // The rooms with another floor above them: west of this, and north of this.
        private const float UpstairsEast = 2.1f;
        private const float UpstairsSouth = 9.3f;
        // In the rain the sun hides behind the clouds, and the grey sky lights everything evenly instead. All of these are for heavy rain.
        private const float RainSeconds = 1.5f; // Real seconds from dry to heavy, also while the clock runs fast.
        private const float RainSun = 0.3f; // This much of the sun is left,
        private const float RainShadows = 0.5f; // and this much of its shadows.
        private const float RainSky = 0.2f; // How much brighter the shade gets, so the day is never gloomy.
        private const float RainGrey = 0.6f; // How much of the sky's own colour is lost.
        private const float RainLamps = 0.8f; // Lamps are at least this bright.

        private static readonly Color CloudSun = new Color(0.86f, 0.92f, 1f);
        private static readonly Color CloudShade = new Color(0.92f, 1f, 1.12f);
        private static readonly Color Noon = new Color(0.64f, 0.68f, 0.77f);

        // Except for the two lines at one hour, where the light is out: that is where the sun and the moon change places.
        // The first and last lines must be the same. Sun and shade add up, so more of both turns white sheets into flat white.
        private static readonly Moment[] Moments =
        {
            // Hour, strength, height, turn, lamps, then sun, sky, side, ground, dark, bright.
            Night(0f, 0.55f, 1.7f),
            Night(4.6f, 0.5f, 1.7f),
            Night(5.3f, 0f, 1.2f),
            new Moment(5.3f, 0f, 18f, -60f, 1.2f, Of(1f, 0.6f, 0.4f), Of(0.43f, 0.49f, 0.63f), Of(0.36f, 0.39f, 0.51f), Of(0.26f, 0.28f, 0.38f), By(-0.04f, 0f, 0.05f), By(0.05f, 0f, -0.06f)),
            new Moment(6.5f, 0.9f, 26f, -54f, 0f, Of(1f, 0.74f, 0.5f), Of(0.57f, 0.6f, 0.75f), Of(0.52f, 0.5f, 0.61f), Of(0.49f, 0.42f, 0.42f), By(-0.03f, -0.01f, 0.06f), By(0.04f, 0.01f, -0.03f)),
            new Moment(8f, 1.25f, 36f, -44f, 0f, Of(1f, 0.84f, 0.64f), Of(0.61f, 0.66f, 0.78f), Of(0.56f, 0.55f, 0.63f), Of(0.55f, 0.48f, 0.44f), By(-0.03f, -0.01f, 0.06f), By(0.04f, 0.01f, -0.03f)),
            new Moment(10.5f, 1.22f, 50f, -20f, 0f, Of(1f, 0.95f, 0.84f), Noon, Of(0.61f, 0.59f, 0.59f), Of(0.61f, 0.54f, 0.46f), By(-0.03f, -0.01f, 0.05f), By(0.03f, 0.01f, -0.03f)),
            new Moment(12f, 1.22f, 56f, 14f, 0f, Of(1f, 0.95f, 0.84f), Noon, Of(0.61f, 0.59f, 0.59f), Of(0.61f, 0.54f, 0.46f), By(-0.03f, -0.01f, 0.05f), By(0.03f, 0.01f, -0.03f)),
            new Moment(15.5f, 1.3f, 46f, 34f, 0f, Of(1f, 0.93f, 0.78f), Noon, Of(0.61f, 0.58f, 0.59f), Of(0.61f, 0.53f, 0.45f), By(-0.03f, -0.01f, 0.05f), By(0.03f, 0.01f, -0.03f)),
            new Moment(18f, 1.6f, 30f, 44f, 0.45f, Of(1f, 0.82f, 0.53f), Of(0.64f, 0.61f, 0.7f), Of(0.61f, 0.55f, 0.6f), Of(0.6f, 0.5f, 0.42f), By(-0.02f, 0f, 0.03f), By(0.04f, 0.02f, -0.04f)),
            new Moment(19f, 0f, 18f, 54f, 1.4f, Of(1f, 0.66f, 0.45f), Of(0.5f, 0.51f, 0.6f), Of(0.45f, 0.44f, 0.5f), Of(0.36f, 0.33f, 0.36f), By(-0.02f, 0f, 0.03f), By(0.06f, 0f, -0.06f)),
            Dusk(19f, 0f, 1.4f, Of(0.5f, 0.51f, 0.6f), Of(0.45f, 0.44f, 0.5f), Of(0.36f, 0.33f, 0.36f)),
            Dusk(19.8f, 0.42f, 1.7f, Of(0.48f, 0.5f, 0.58f), Of(0.42f, 0.41f, 0.48f), Of(0.31f, 0.28f, 0.34f)),
            Dusk(21.5f, 0.42f, 1.7f, Of(0.48f, 0.5f, 0.58f), Of(0.42f, 0.41f, 0.48f), Of(0.31f, 0.28f, 0.34f)),
            Night(23f, 0.55f, 1.7f),
            Night(24f, 0.55f, 1.7f)
        };

        private static readonly int SkyId = Shader.PropertyToID("_CozySky");
        private static readonly int SideId = Shader.PropertyToID("_CozySide");
        private static readonly int GroundId = Shader.PropertyToID("_CozyGround");
        private static readonly int DarkId = Shader.PropertyToID("_CozyDark");
        private static readonly int BrightId = Shader.PropertyToID("_CozyBright");
        private static readonly int UpstairsId = Shader.PropertyToID("_CozyUpstairs");

        [SerializeField] private HotelDirector director;
        [SerializeField] private Camera view;
        [Tooltip("For a very slow phone: no light from lamps, no soft marks on the ground and no bright edge around people.")]
        [SerializeField] private bool simple;

        private Light sun;
        private Color daySky;
        private float hour;
        private float usualShadows;

        private float HourNow => director.Game.Clock.MinuteOfDay / 60f;

        /// <summary>How brightly lamps light what is around them now. 0 by day.</summary>
        public float LampStrength { get; private set; }

        /// <summary>The time of day that the light shows, from 0 to 24. It follows the clock softly.</summary>
        public float Hour => hour;

        /// <summary>From 0, dry, to 1, heavy rain. It follows the rules of the game softly.</summary>
        public float Rain { get; private set; }

        /// <summary>True for a very slow phone, which leaves out everything that isn't needed.</summary>
        public bool IsSimple => simple;

        /// <summary>The direction in which the sunlight or the moonlight shines.</summary>
        public Vector3 Direction => transform.forward;

        /// <summary>
        /// Every direction in which the sun or the moon ever shines, in steps of about 2 degrees. Build Neighbourhood leaves out of a
        /// shadow what none of them reaches, so delete the lists with shadows after changing the heights or turns above.
        /// </summary>
        public static IEnumerable<Vector3> Directions()
        {
            for (int i = 1; i < Moments.Length; i++)
            {
                Moment from = Moments[i - 1], to = Moments[i];
                if (from.Strength <= 0f && to.Strength <= 0f) continue; // One of the two lines where the light is out.
                int steps = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(to.Height - from.Height), Math.Abs(to.Turn - from.Turn)) / 2f));
                for (int step = 0; step <= steps; step++)
                {
                    double height = (from.Height + (to.Height - from.Height) * step / steps) * Math.PI / 180, turn = (from.Turn + (to.Turn - from.Turn) * step / steps) * Math.PI / 180;
                    yield return new Vector3((float)(Math.Cos(height) * Math.Sin(turn)), -(float)Math.Sin(height), (float)(Math.Cos(height) * Math.Cos(turn)));
                    if (from.Height == to.Height && from.Turn == to.Turn) break; // The moon stands still.
                }
            }
        }

        private static Color Of(float red, float green, float blue) => new Color(red, green, blue);

        private static Vector3 By(float red, float green, float blue) => new Vector3(red, green, blue);

        /// <summary>Blue, with the moon in the south-east.</summary>
        private static Moment Night(float hour, float strength, float lamps) =>
            new Moment(hour, strength, 50f, -28f, lamps, Of(0.66f, 0.75f, 0.98f), Of(0.45f, 0.5f, 0.61f), Of(0.38f, 0.4f, 0.5f), Of(0.26f, 0.28f, 0.38f), By(-0.03f, 0f, 0.03f), By(0.05f, 0f, -0.06f));

        /// <summary>Early evening: a little lilac in the blue, so the lamps and windows look at home in it.</summary>
        private static Moment Dusk(float hour, float strength, float lamps, Color sky, Color side, Color ground) =>
            new Moment(hour, strength, 50f, -28f, lamps, Of(0.8f, 0.82f, 0.96f), sky, side, ground, By(-0.02f, 0f, 0.02f), By(0.06f, 0f, -0.06f));

        private void Start()
        {
            sun = GetComponent<Light>();
            daySky = view.backgroundColor;
            usualShadows = sun.shadowStrength;
            hour = HourNow;
            Rain = (float)director.Game.RainStrength;
            if (simple) Shader.EnableKeyword("COZY_SIMPLE");
            else Shader.DisableKeyword("COZY_SIMPLE");
            Shader.SetGlobalVector(UpstairsId, new Vector4(UpstairsEast, UpstairsSouth, Floors.Height, 1f / Floors.Height));
            Show();
        }

        private void OnDestroy()
        {
            // These stay after the game stops. Without them the scene view uses the colours of the scene's own settings.
            foreach (int id in new[] { SkyId, SideId, GroundId, DarkId, BrightId }) Shader.SetGlobalVector(id, Vector4.zero);
        }

        private void Update()
        {
            // The clock runs fast while skipping, so the light follows it smoothly, also from 24 to 0 at midnight.
            float behind = Mathf.Repeat(HourNow - hour, 24f);
            float rainNow = (float)director.Game.RainStrength;
            if (behind < 0.001f && Rain == rainNow) return;
            Rain = Mathf.MoveTowards(Rain, rainNow, Time.deltaTime / RainSeconds);
            hour = Mathf.Repeat(hour + behind * Mathf.Min(1f, ChangePerSecond * Time.deltaTime), 24f);
            Show();
        }

        private void Show()
        {
            int next = 1;
            while (next < Moments.Length - 1 && Moments[next].Hour < hour) next++;
            // Only looked at, because copying these large lines in every frame would take longer than using them.
            ref readonly Moment from = ref Moments[next - 1];
            ref readonly Moment to = ref Moments[next];
            float part = Mathf.InverseLerp(from.Hour, to.Hour, hour);

            float strength = Mathf.Lerp(from.Strength, to.Strength, part);
            Quaternion angle = Quaternion.Euler(Mathf.Lerp(from.Height, to.Height, part), Mathf.Lerp(from.Turn, to.Turn, part), 0f);
            if (Quaternion.Angle(transform.rotation, angle) > SmallestTurn) transform.rotation = angle;
            float weak = Mathf.Lerp(1f, RainSun, Rain);
            sun.color = Color.Lerp(Color.Lerp(from.Sun, to.Sun, part), CloudSun, Rain * RainGrey);
            sun.intensity = strength * weak;
            sun.shadowStrength = usualShadows * Mathf.Lerp(1f, RainShadows, Rain);
            LampStrength = Mathf.Max(Mathf.Lerp(from.Lamps, to.Lamps, part), RainLamps * Rain);

            Color sky = UnderClouds(Color.Lerp(from.Sky, to.Sky, part), strength);
            Color side = UnderClouds(Color.Lerp(from.Side, to.Side, part), strength);
            Color ground = UnderClouds(Color.Lerp(from.Ground, to.Ground, part), strength);
            Set(SkyId, sky.linear, 1f);
            // Less while the light is weak, because it comes from the other side after the sun has set.
            Set(SideId, side.linear, SunnySide * Mathf.Min(1f, strength) * weak);
            Set(GroundId, ground.linear, DarkFeet);
            Vector3 dark = Vector3.Lerp(from.Dark, to.Dark, part);
            Shader.SetGlobalVector(DarkId, new Vector4(dark.x, dark.y, dark.z, Richness));
            Shader.SetGlobalVector(BrightId, Vector3.Lerp(from.Bright, to.Bright, part));

            // For anything that still has one of Unity's own shaders.
            RenderSettings.ambientLight = side;
            // Compared with noon, when the sky has the colour that is set on the camera.
            view.backgroundColor = new Color(daySky.r * sky.r / Noon.r, daySky.g * sky.g / Noon.g, daySky.b * sky.b / Noon.b);
        }

        /// <summary>Light in the shade when it rains: greyer and cooler. By day it also gets a part of what the sun loses.</summary>
        private Color UnderClouds(Color dry, float sunStrength)
        {
            if (Rain <= 0f) return dry;
            float brighter = 1f + RainSky * Mathf.Min(1.25f, sunStrength);
            return Color.Lerp(dry, Color.Lerp(dry, CloudShade * dry.grayscale, RainGrey) * brighter, Rain);
        }

        /// <summary>Unity doesn't turn these into the kind of colour that a shader needs, so the caller has to.</summary>
        private static void Set(int id, Color colour, float extra) => Shader.SetGlobalVector(id, new Vector4(colour.r, colour.g, colour.b, extra));
    }
}

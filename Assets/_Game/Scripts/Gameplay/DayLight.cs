using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Colours the sunlight, the shadows and the sky for the time of day: honey before sunset, a warm mauve evening while
    /// people are still up, and a blue night after 23.00. It is never dark, so doors, paths and signs stay easy to see.
    /// It uses the one light that is already there.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class DayLight : MonoBehaviour
    {
        private readonly struct Moment
        {
            public readonly float Hour;
            public readonly float Strength;
            public readonly Color Sun;
            public readonly Color Shadow;

            public Moment(float hour, float strength, Color sun, Color shadow)
            {
                Hour = hour;
                Strength = strength;
                Sun = sun;
                Shadow = shadow;
            }
        }

        private const float ChangePerSecond = 3f;

        private static readonly Color NightSun = new Color(0.62f, 0.7f, 1f);
        private static readonly Color NightShadow = new Color(0.43f, 0.45f, 0.62f);
        // Early evening: reddish grey instead of blue, so the lamps and windows look at home in it.
        private static readonly Color DuskSun = new Color(0.92f, 0.78f, 0.86f);
        private static readonly Color DuskShadow = new Color(0.46f, 0.43f, 0.57f);
        // The shadows are bluish, so the sun has to be clearly warm, or both together look cold on a wall.
        private static readonly Color DaySun = new Color(1f, 0.96f, 0.86f);
        private static readonly Color DayShadow = new Color(0.66f, 0.66f, 0.73f);

        // In between, the light changes gradually. The first and last lines must be the same.
        // Sun and shadow add up: more strength than this turns white sheets and walls into flat white.
        private static readonly Moment[] Moments =
        {
            new Moment(0f, 0.45f, NightSun, NightShadow),
            new Moment(5f, 0.45f, NightSun, NightShadow),
            new Moment(6.5f, 0.85f, new Color(1f, 0.74f, 0.5f), new Color(0.58f, 0.55f, 0.66f)),
            new Moment(9f, 0.95f, DaySun, DayShadow),
            new Moment(16f, 0.95f, DaySun, DayShadow),
            // The lilac shadow also lies on what the sun lights. With less green than this in the sun, a cream wall turns pink.
            new Moment(18f, 1.05f, new Color(1f, 0.87f, 0.46f), new Color(0.6f, 0.54f, 0.68f)),
            new Moment(19.5f, 0.4f, DuskSun, DuskShadow),
            new Moment(21.5f, 0.4f, DuskSun, DuskShadow),
            new Moment(23f, 0.45f, NightSun, NightShadow),
            new Moment(24f, 0.45f, NightSun, NightShadow)
        };

        [SerializeField] private HotelDirector director;
        [SerializeField] private Camera view;

        private Light sun;
        private Color daySky;
        private float hour;

        private float HourNow => director.Game.Clock.MinuteOfDay / 60f;

        private void Start()
        {
            sun = GetComponent<Light>();
            daySky = view.backgroundColor;
            hour = HourNow;
            Show();
        }

        private void Update()
        {
            // The clock runs fast while skipping, so the light follows it smoothly, also from 24 to 0 at midnight.
            float behind = Mathf.Repeat(HourNow - hour, 24f);
            if (behind < 0.001f) return;
            hour = Mathf.Repeat(hour + behind * Mathf.Min(1f, ChangePerSecond * Time.deltaTime), 24f);
            Show();
        }

        private void Show()
        {
            int next = 1;
            while (next < Moments.Length - 1 && Moments[next].Hour < hour) next++;
            Moment from = Moments[next - 1];
            Moment to = Moments[next];
            float part = Mathf.InverseLerp(from.Hour, to.Hour, hour);

            Color shadow = Color.Lerp(from.Shadow, to.Shadow, part);
            sun.color = Color.Lerp(from.Sun, to.Sun, part);
            sun.intensity = Mathf.Lerp(from.Strength, to.Strength, part);
            RenderSettings.ambientLight = shadow;
            // Compared with noon, when the sky has the colour that is set on the camera.
            view.backgroundColor = new Color(daySky.r * shadow.r / DayShadow.r, daySky.g * shadow.g / DayShadow.g, daySky.b * shadow.b / DayShadow.b);
        }
    }
}

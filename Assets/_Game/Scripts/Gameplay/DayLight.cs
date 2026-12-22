using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Colours the sunlight, the shadows and the sky for the time of day. Nights are blue but never dark,
    /// so doors, paths and signs stay easy to see. It uses the one light that is already there.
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

        private static readonly Color NightSun = new Color(0.5f, 0.6f, 1f);
        private static readonly Color NightShadow = new Color(0.36f, 0.4f, 0.56f);
        private static readonly Color DayShadow = new Color(0.55f, 0.55f, 0.58f);

        // In between, the light changes gradually. The first and last lines must be the same.
        private static readonly Moment[] Moments =
        {
            new Moment(0f, 0.45f, NightSun, NightShadow),
            new Moment(5f, 0.45f, NightSun, NightShadow),
            new Moment(6.5f, 0.9f, new Color(1f, 0.78f, 0.55f), new Color(0.52f, 0.49f, 0.52f)),
            new Moment(9f, 1.2f, Color.white, DayShadow),
            new Moment(16f, 1.2f, Color.white, DayShadow),
            new Moment(18f, 0.9f, new Color(1f, 0.81f, 0.7f), new Color(0.545f, 0.505f, 0.535f)),
            new Moment(19.5f, 0.45f, NightSun, NightShadow),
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
            view.backgroundColor = new Color(daySky.r * shadow.r / DayShadow.r, daySky.g * shadow.g / DayShadow.g, daySky.b * shadow.b / DayShadow.b);
        }
    }
}

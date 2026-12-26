using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Decides when the small life around the hotel is there: petals, butterflies and sparrows on dry days, fireflies on dry
    /// evenings, and steam while someone cooks. The shaders move everything, so this only sends them a few numbers.
    /// It uses its own seconds, because the clock runs very fast while the player skips time.
    /// </summary>
    public sealed class SmallLife : MonoBehaviour
    {
        private const float DayFrom = 6.3f; // Hours.
        private const float DayUntil = 17.7f;
        private const float NightFrom = 18.6f;
        private const float NightUntil = 4.8f;
        private const float StallCooksFrom = 10f;
        private const float StallCooksUntil = 21f;
        private const float RainThatHides = 0.1f;
        private const float SecondsToAppear = 3f;

        private const float OwnerScares = 2.6f; // Metres.
        private const float OthersScare = 1.5f;
        private const float FarEnough = 4.5f; // They only land where the owner isn't close.
        private const float FlightSeconds = 1.7f;
        private const float ShortestAway = 5f; // Seconds.
        private const float LongestAway = 12f;
        private const float OutOfSight = 1f; // The flight goes from 0, on the ground, to 1, and from there to 2, which is the ground again.

        // On the verge west of the gate and along the south side of the street. Nobody walks there and no car comes there.
        private static readonly Vector3[] SparrowSpots =
        {
            new Vector3(-4.5f, 0.036f, 3.2f), new Vector3(1.4f, 0.032f, -2.66f), new Vector3(-10.4f, 0.032f, -2.66f), new Vector3(8.6f, 0.032f, -2.66f)
        };

        private static readonly int ShownId = Shader.PropertyToID("_LifeShown");
        private static readonly int SpotId = Shader.PropertyToID("_LifeSpot");
        private static readonly int WayId = Shader.PropertyToID("_LifeWay");

        [SerializeField] private HotelDirector director;
        [SerializeField] private Renderer fireflies;
        [SerializeField] private Renderer daytime;
        [Tooltip("Over the pot of the food stall. Its size grows and shrinks with the steam.")]
        [SerializeField] private Renderer cartSteam;
        [SerializeField] private Renderer warungSteam;

        private float stallCooks;
        private float warungCooks;
        private Vector3 spot;
        private Vector3 way = Vector3.right;
        private float flight = OutOfSight;
        private float backAt;

        /// <summary>How much of the petals and butterflies is there, from 0 to 1.</summary>
        public float Day { get; private set; }

        /// <summary>The same for the fireflies.</summary>
        public float Night { get; private set; }

        /// <summary>True while the sparrows sit on the ground.</summary>
        public bool SparrowsAreHere => flight == 0f;

        public bool SparrowsAreGone => flight == OutOfSight;

        /// <summary>Where the sparrows are now, or were last.</summary>
        public Vector3 SparrowSpot => spot;

        private float Hour => director.Game.Clock.MinuteOfDay / 60f;

        private bool IsDry => director.Game.RainStrength <= RainThatHides;

        private bool IsDay => IsDry && Hour >= DayFrom && Hour < DayUntil;

        private bool IsNight => IsDry && (Hour >= NightFrom || Hour < NightUntil);

        private bool StallCooks => Hour >= StallCooksFrom && Hour < StallCooksUntil;

        private bool WarungCooks => Hour >= HotelGame.WarungOpens / 60f && Hour < HotelGame.WarungCloses / 60f;

        private void Start()
        {
            // The game opens as it is at this hour, without anything growing.
            Move(1f);
            if (IsDay && ChooseSpot()) flight = 0f;
            Send();
        }

        private void OnDisable()
        {
            // These stay after the game stops, and then the scene view would show everything too.
            Shader.SetGlobalVector(ShownId, Vector4.zero);
            Shader.SetGlobalVector(SpotId, new Vector4(0f, 0f, 0f, OutOfSight));
        }

        private void Update()
        {
            Move(Time.deltaTime / SecondsToAppear);
            MoveSparrows();
            Send();
        }

        private void Move(float step)
        {
            Day = Mathf.MoveTowards(Day, IsDay ? 1f : 0f, step);
            Night = Mathf.MoveTowards(Night, IsNight ? 1f : 0f, step);
            stallCooks = Mathf.MoveTowards(stallCooks, StallCooks ? 1f : 0f, step);
            warungCooks = Mathf.MoveTowards(warungCooks, WarungCooks ? 1f : 0f, step);
        }

        private void MoveSparrows()
        {
            if (flight == 0f)
            {
                if (IsDay && !IsScared()) return;
                // Along the street, a little to the south, where no wall is in the way.
                float side = spot.x < director.OwnerPosition.x ? -1f : 1f;
                way = new Vector3(side, 0f, -0.3f).normalized;
            }
            else if (flight == OutOfSight)
            {
                if (Time.time < backAt || !IsDay || !ChooseSpot()) return;
                way = new Vector3(Random.value < 0.5f ? -1f : 1f, 0f, 0.3f).normalized;
            }

            bool leaves = flight < OutOfSight;
            flight += Time.deltaTime / FlightSeconds;
            if (leaves && flight >= OutOfSight)
            {
                flight = OutOfSight;
                backAt = Time.time + Random.Range(ShortestAway, LongestAway);
            }
            else if (flight >= OutOfSight * 2f) flight = 0f;
        }

        private bool IsScared() => IsOwnerWithin(spot, OwnerScares) || director.IsSomeoneNear(spot, OthersScare);

        private bool IsOwnerWithin(Vector3 place, float metres) => (director.OwnerPosition - place).sqrMagnitude < metres * metres;

        /// <summary>The nearest place that is far enough from everyone, so the player can see them.</summary>
        private bool ChooseSpot()
        {
            float nearest = float.MaxValue;
            foreach (Vector3 place in SparrowSpots)
            {
                float away = (director.OwnerPosition - place).sqrMagnitude;
                if (away >= nearest || away < FarEnough * FarEnough || director.IsSomeoneNear(place, OwnerScares)) continue;
                nearest = away;
                spot = place;
            }
            return nearest < float.MaxValue;
        }

        private void Send()
        {
            Shader.SetGlobalVector(ShownId, new Vector4(Day, Night, 0f, 0f));
            Shader.SetGlobalVector(SpotId, new Vector4(spot.x, spot.y, spot.z, flight));
            Shader.SetGlobalVector(WayId, way);
            // What nobody can see isn't drawn at all.
            Show(fireflies, Night > 0f);
            Show(daytime, Day > 0f || !SparrowsAreGone);
            Show(cartSteam, stallCooks);
            Show(warungSteam, warungCooks);
        }

        private static void Show(Renderer item, bool isShown)
        {
            if (item != null && item.enabled != isShown) item.enabled = isShown;
        }

        private static void Show(Renderer steam, float size)
        {
            Show(steam, size > 0f);
            if (steam != null && size > 0f && steam.transform.localScale.x != size) steam.transform.localScale = Vector3.one * size;
        }
    }
}

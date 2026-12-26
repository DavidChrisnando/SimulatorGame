using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Decides when the animals around the hotel are there: doves and swallows that fly off together, an egret behind the hotel,
    /// a flock before sunset, chickens that go under a roof at night and in the rain, dragonflies by day and a gecko at night. The shader
    /// Living Things moves them, so this only sends it a few numbers. It uses its own seconds, like SmallLife.
    /// </summary>
    public sealed class AnimalLife : MonoBehaviour
    {
        /// <summary>Opposite the gate, where the hen walks with her chicks. The place is in AnimalShapes.</summary>
        public static readonly Vector3 HenPlace = new Vector3(-0.1f, 0f, -4.2f);

        /// <summary>Behind the clinic, beside the east lane of the path.</summary>
        public static readonly Vector3 RoosterPlace = new Vector3(18.4f, 0f, 12.3f);

        private const float BirdsFrom = 5.8f; // Hours.
        private const float BirdsUntil = 17.6f;
        private const float ChickensFrom = 5.5f;
        private const float ChickensUntil = 17.9f;
        private const float NightFrom = 18.6f;
        private const float NightUntil = 5f;
        private const float FlockFrom = 17f;
        private const float FlockUntil = 18.1f;
        private const float RainThatHides = 0.1f;

        private const float SecondsToAppear = 3f;
        private const float ChickensRun = 7f; // Seconds to their roof, or back.
        private const float FlockCrosses = 12f;
        private const float FlockHeight = 4.8f; // Metres. Above the gateways, and still in the picture.
        private const float BetweenFlocks = 35f;
        private const float LoudThingScares = 4.5f; // Metres along the street.

        private static readonly int FlightId = Shader.PropertyToID("_AnimalFlight");
        private static readonly int StateId = Shader.PropertyToID("_AnimalState");
        private static readonly int FlockId = Shader.PropertyToID("_AnimalFlock");

        [SerializeField] private HotelDirector director;
        [Tooltip("Birds fly off when something loud passes. May stay empty.")]
        [SerializeField] private TrafficLife traffic;

        /// <summary>Birds that leave and come back together. The journey goes from 0, where they sit, to 1, out of sight, and on to 2.</summary>
        private sealed class Birds
        {
            private const float OutOfSight = 1f;
            private readonly float seconds;
            private readonly float shortestRest;
            private readonly float longestRest;
            private float journey = OutOfSight;
            private float next;

            public Birds(float seconds, float shortestRest, float longestRest)
            {
                this.seconds = seconds;
                this.shortestRest = shortestRest;
                this.longestRest = longestRest;
            }

            public float Journey => journey;
            public bool AreHere => journey == 0f;
            public bool AreGone => journey == OutOfSight;

            public void SitDown()
            {
                journey = 0f;
                next = Random.Range(shortestRest, longestRest);
            }

            public void Pass(float step, bool mayStay, bool isScared)
            {
                if (AreHere)
                {
                    next -= step;
                    if (mayStay && !isScared && next > 0f) return;
                }
                else if (AreGone)
                {
                    next -= step;
                    if (!mayStay || isScared || next > 0f) return;
                }
                bool wasLeaving = journey < OutOfSight;
                journey += step / seconds;
                if (wasLeaving && journey >= OutOfSight)
                {
                    journey = OutOfSight;
                    next = Random.Range(5f, 14f);
                }
                else if (journey >= OutOfSight * 2f) SitDown();
            }
        }

        private readonly Birds doves = new Birds(2.6f, 25f, 60f);
        private readonly Birds swallows = new Birds(2.4f, 15f, 40f);
        private readonly Birds egret = new Birds(4.5f, 50f, 110f);
        private float chickens; // 0 is outside, 1 under the roof and 2 outside again.
        private float dragonflies;
        private float gecko;
        private float flock;
        private float flockPlace;
        private float untilFlock = 3f;

        /// <summary>True while the doves sit on the board of the warung.</summary>
        public bool DovesAreHere => doves.AreHere;

        public bool BirdsAreGone => doves.AreGone && swallows.AreGone && egret.AreGone;

        /// <summary>True while the chickens walk around.</summary>
        public bool ChickensAreOut => chickens == 0f;

        public bool ChickensAreUnderRoof => chickens == 1f;

        /// <summary>From 0 to 1.</summary>
        public float Gecko => gecko;

        private float Hour => director.Game.Clock.MinuteOfDay / 60f;

        private bool IsDry => director.Game.RainStrength <= RainThatHides;

        private bool BirdsMayStay => IsDry && Hour >= BirdsFrom && Hour < BirdsUntil;

        private bool ChickensMayWalk => IsDry && Hour >= ChickensFrom && Hour < ChickensUntil;

        private bool IsNight => Hour >= NightFrom || Hour < NightUntil;

        private void Start()
        {
            // The game opens as it is at this hour.
            if (BirdsMayStay)
            {
                doves.SitDown();
                swallows.SitDown();
                egret.SitDown();
            }
            chickens = ChickensMayWalk ? 0f : 1f;
            dragonflies = BirdsMayStay ? 1f : 0f;
            gecko = IsNight ? 1f : 0f;
            Send();
        }

        private void OnDisable()
        {
            // These stay after the game stops. With 0 the scene view shows where the animals are.
            Shader.SetGlobalVector(FlightId, Vector4.zero);
            Shader.SetGlobalVector(StateId, Vector4.zero);
            Shader.SetGlobalVector(FlockId, Vector4.zero);
        }

        private void Update()
        {
            float step = Time.deltaTime;
            if (step <= 0f) return; // The title or pause screen.
            bool mayStay = BirdsMayStay;
            doves.Pass(step, mayStay, IsLoudNear(-11.5f));
            swallows.Pass(step, mayStay, IsLoudNear(18.4f) || IsLoudNear(-18.4f));
            egret.Pass(step, mayStay, false);

            if (chickens == 1f ? ChickensMayWalk : chickens > 0f || !ChickensMayWalk)
            {
                float before = chickens;
                chickens += step / ChickensRun;
                if (before < 1f && chickens >= 1f) chickens = 1f;
                else if (chickens >= 2f) chickens = 0f;
            }
            dragonflies = Mathf.MoveTowards(dragonflies, mayStay ? 1f : 0f, step / SecondsToAppear);
            gecko = Mathf.MoveTowards(gecko, IsNight ? 1f : 0f, step / SecondsToAppear);
            MoveFlock(step);
            Send();
        }

        private bool IsLoudNear(float x) => traffic != null && traffic.IsLoudNear(x, LoudThingScares);

        private void MoveFlock(float step)
        {
            if (flock > 0f)
            {
                flock += step / FlockCrosses;
                if (flock < 1f) return;
                flock = 0f;
                untilFlock = BetweenFlocks;
                return;
            }
            if (!IsDry || Hour < FlockFrom || Hour >= FlockUntil || director.Game.IsSkipping) return;
            untilFlock -= step;
            if (untilFlock > 0f) return;
            flock = 0.001f;
            // Over the street, where the player sees them best.
            flockPlace = Mathf.Clamp(director.OwnerPosition.z - 0.5f, -3f, 1.5f);
        }

        private void Send()
        {
            Shader.SetGlobalVector(FlightId, new Vector4(doves.Journey, swallows.Journey, egret.Journey, gecko));
            Shader.SetGlobalVector(StateId, new Vector4(chickens, dragonflies, 0f, 0f));
            Shader.SetGlobalVector(FlockId, new Vector4(flock, FlockHeight, flockPlace, 0f));
        }
    }
}

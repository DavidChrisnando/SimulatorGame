using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>What can pass along the street. The vehicles in TrafficLife have the same order.</summary>
    public enum Ride { Motorbike, SecondMotorbike, Car, Becak, FoodCart }

    /// <summary>
    /// Now and then something drives west along the far side of the street: more in the morning and late in the afternoon, little in
    /// the evening and nothing at night. It has no colliders and pushes nobody. It slows down beside people and waits for whoever
    /// stands in its way. Deliveries use the near side, and while one is there nothing new comes.
    /// The shader Living Things turns the wheels and pedals by the place on the street.
    /// </summary>
    public sealed class TrafficLife : MonoBehaviour
    {
        private const int MostAtOnce = 2;
        private const float From = 42f; // Metres along the street, on the road of earth. The owner gets to 29.
        private const float Until = -42f;
        private const float Lane = -1.8f; // People stroll at -0.8.
        private const float RoomForPeople = 0.93f; // Metres from the middle of the lane. Strollers just fit beside it.
        private const float RoomInFront = 0.75f; // Left between a waiting vehicle and a person.
        private const float RoomBetween = 1.4f; // And between two vehicles.
        private const float SlowBeside = 1.9f;
        private const float SpeedBeside = 0.55f; // Of the usual speed, past people.
        private const float Brakes = 3.2f; // Metres per second, each second.
        private const float SpeedsUp = 1.6f;
        private const float LooksEvery = 0.6f; // Metres.
        private const float RingsAfter = 2.5f; // Seconds of waiting.
        private const float RainThatKeepsHome = 0.1f;
        private const float RainThatNeedsLamps = 0.35f;
        private const float SecondsToSwitchLamps = 1.5f;

        // In the order of Ride: metres per second, half of its length, and hours.
        private static readonly float[] Speeds = { 4.3f, 3.9f, 3.4f, 1.9f, 0.95f };
        private static readonly float[] HalfLengths = { 1f, 1f, 1.3f, 1.35f, 1.55f };
        private static readonly float[] FirstHours = { 5.3f, 6f, 6f, 6.5f, 9.5f };
        private static readonly float[] LastHours = { 22.5f, 21.5f, 21.5f, 18f, 20.5f };
        private static readonly float[] Chances = { 0.28f, 0.22f, 0.16f, 0.18f, 0.16f };

        private static readonly int LampsId = Shader.PropertyToID("_TrafficLamps");

        [SerializeField] private HotelDirector director;
        [Tooltip("In the order of Ride. They face west.")]
        [SerializeField] private Transform[] vehicles = new Transform[0];
        [Tooltip("While one of these is in the street, nothing new comes.")]
        [SerializeField] private Transform[] deliveries = new Transform[0];

        private float[] speeds;
        private float[] waited;
        private float untilNext;
        private float lamps;
        private Ride last = Ride.FoodCart;

        /// <summary>How many are in the street now.</summary>
        public int Count
        {
            get
            {
                int count = 0;
                for (int i = 0; i < vehicles.Length; i++) if (IsHere(i)) count++;
                return count;
            }
        }

        private float Hour => director.Game.Clock.MinuteOfDay / 60f;

        public bool IsPassing(Ride ride) => (int)ride < vehicles.Length && IsHere((int)ride);

        /// <summary>False also for one that somebody deleted from the scene.</summary>
        private bool IsHere(int i) => vehicles[i] != null && vehicles[i].gameObject.activeSelf;

        public Vector3 PlaceOf(Ride ride) => vehicles[(int)ride].position;

        /// <summary>From 0, while it stands, to 1.</summary>
        public float SpeedOf(Ride ride) => speeds == null ? 0f : speeds[(int)ride] / Speeds[(int)ride];

        /// <summary>True while it has waited a moment for someone who stands in its way.</summary>
        public bool IsAskingToPass(Ride ride) => IsPassing(ride) && waited != null && waited[(int)ride] > RingsAfter;

        /// <summary>True while an engine is this close to a place along the street.</summary>
        public bool IsLoudNear(float x, float metres)
        {
            for (int i = 0; i <= (int)Ride.Car && i < vehicles.Length; i++)
            {
                if (IsHere(i) && Mathf.Abs(vehicles[i].position.x - x) < metres) return true;
            }
            return false;
        }

        /// <summary>How many real seconds usually pass until the next one, or 0 if nothing comes at this hour.</summary>
        public static float Pause(float hour)
        {
            if (hour < 5.3f || hour >= 22.5f) return 0f;
            if (hour < 6f) return 60f;
            if (hour < 9f) return 16f;
            if (hour < 15.5f) return 38f;
            if (hour < 18f) return 17f;
            return hour < 21f ? 45f : 90f;
        }

        private void Awake()
        {
            speeds = new float[vehicles.Length];
            waited = new float[vehicles.Length];
            foreach (Transform vehicle in vehicles) if (vehicle != null) vehicle.gameObject.SetActive(false);
        }

        private void Start()
        {
            untilNext = Random.Range(4f, 10f);
            lamps = NeedLamps ? 1f : 0f;
            SendLamps();
        }

        private void OnDisable() => Shader.SetGlobalVector(LampsId, Vector4.zero);

        private bool NeedLamps => Hour >= 17.6f || Hour < 6f || director.Game.RainStrength > RainThatNeedsLamps;

        private void Update()
        {
            float step = Time.deltaTime;
            if (step <= 0f) return; // The title or pause screen.
            float wanted = NeedLamps ? 1f : 0f;
            if (lamps != wanted)
            {
                lamps = Mathf.MoveTowards(lamps, wanted, step / SecondsToSwitchLamps);
                SendLamps();
            }
            for (int i = 0; i < vehicles.Length; i++)
            {
                if (IsHere(i)) Drive(i, step);
            }
            WaitForNext(step);
        }

        private void SendLamps() => Shader.SetGlobalVector(LampsId, new Vector4(lamps, 0f, 0f, 0f));

        private void WaitForNext(float step)
        {
            float pause = Pause(Hour);
            if (pause <= 0f || director.Game.IsSkipping) return;
            bool isRaining = director.Game.RainStrength > RainThatKeepsHome;
            untilNext -= step;
            if (untilNext > 0f || Count >= MostAtOnce || HasDelivery() || !IsClear(From)) return;
            untilNext = pause * Random.Range(0.6f, 1.5f) * (isRaining ? 2f : 1f);
            Ride ride = Choose(isRaining); // The last one again means none.
            if (ride != last) Send(ride);
        }

        private Ride Choose(bool isRaining)
        {
            float hour = Hour, sum = 0f;
            for (int i = 0; i < vehicles.Length; i++) sum += Chance(i, hour, isRaining);
            float chosen = Random.value * sum;
            for (int i = 0; i < vehicles.Length; i++)
            {
                float chance = Chance(i, hour, isRaining);
                if (chance > 0f && chosen <= chance) return (Ride)i;
                chosen -= chance;
            }
            return last;
        }

        /// <summary>Never the same one twice. In the rain only those with an engine come.</summary>
        private float Chance(int i, float hour, bool isRaining)
        {
            if (vehicles[i] == null || (Ride)i == last || hour < FirstHours[i] || hour >= LastHours[i] || isRaining && i > (int)Ride.Car) return 0f;
            return Chances[i];
        }

        /// <summary>Lets this one come now, from the east.</summary>
        public void Send(Ride ride)
        {
            int i = (int)ride;
            last = ride;
            speeds[i] = Speeds[i];
            waited[i] = 0f;
            vehicles[i].position = new Vector3(From, vehicles[i].position.y, Lane);
            vehicles[i].gameObject.SetActive(true);
        }

        private bool HasDelivery()
        {
            foreach (Transform delivery in deliveries) if (delivery != null && delivery.gameObject.activeInHierarchy) return true;
            return false;
        }

        private bool IsClear(float x)
        {
            for (int i = 0; i < vehicles.Length; i++)
            {
                if (IsHere(i) && Mathf.Abs(vehicles[i].position.x - x) < 7f) return false;
            }
            return true;
        }

        private void Drive(int i, float step)
        {
            Transform vehicle = vehicles[i];
            float x = vehicle.position.x;
            float free = FreeRoad(i, x, out bool isSomeoneBeside);
            // As fast as it may still be and stop in time.
            float wanted = Mathf.Min(isSomeoneBeside ? Speeds[i] * SpeedBeside : Speeds[i], Mathf.Sqrt(2f * Brakes * Mathf.Max(0f, free)));
            speeds[i] = wanted < speeds[i] ? Mathf.Max(wanted, speeds[i] - Brakes * 1.5f * step) : Mathf.MoveTowards(speeds[i], wanted, SpeedsUp * step);
            if (free <= 0f) speeds[i] = 0f; // Someone ran in front of it.
            waited[i] = speeds[i] < 0.05f ? waited[i] + step : 0f;
            x -= Mathf.Min(speeds[i] * step, Mathf.Max(0f, free));
            vehicle.position = new Vector3(x, vehicle.position.y, Lane);
            if (x <= Until) vehicle.gameObject.SetActive(false);
        }

        /// <summary>How many metres it can go on before it has to stand. 0 if someone is in front of it or against its side.</summary>
        private float FreeRoad(int i, float x, out bool isSomeoneBeside)
        {
            float half = HalfLengths[i], looks = Speeds[i] * Speeds[i] / (2f * Brakes) + 1f;
            float free = looks;
            isSomeoneBeside = false;
            // Most of the time nobody is near, and then this is all.
            if (director.IsSomeoneNear(new Vector3(x - looks * 0.5f, 0f, Lane), half + looks * 0.5f + SlowBeside))
            {
                for (float ahead = -half; ahead < half + looks + RoomInFront; ahead += LooksEvery)
                {
                    var place = new Vector3(x - ahead, 0f, Lane);
                    if (!isSomeoneBeside && director.IsSomeoneNear(place, SlowBeside)) isSomeoneBeside = true;
                    if (!director.IsSomeoneNear(place, RoomForPeople)) continue;
                    free = Mathf.Max(0f, ahead - half - RoomInFront);
                    break;
                }
            }
            for (int other = 0; other < vehicles.Length; other++)
            {
                if (other == i || !IsHere(other)) continue;
                float gap = x - vehicles[other].position.x;
                if (gap <= 0f) continue;
                free = Mathf.Min(free, Mathf.Max(0f, gap - half - HalfLengths[other] - RoomBetween));
            }
            return free;
        }
    }
}

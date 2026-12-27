using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>What can pass along the street. The vehicles in TrafficLife have the same order.</summary>
    public enum Ride { Motorbike, SecondMotorbike, Car, Becak, FoodCart }

    /// <summary>
    /// Now and then something drives west along the far side of the street: more in the morning and late in the afternoon, little in
    /// the evening and nothing at night. The vehicles are solid for the owner. They slow down beside people and wait for whoever stands
    /// in their way, see StreetVehicle. Deliveries use the near side, and while one is there nothing new comes.
    /// The shader Living Things turns the wheels and pedals by the place on the street.
    /// </summary>
    public sealed class TrafficLife : MonoBehaviour
    {
        private const int MostAtOnce = 2;
        private const float From = 42f; // Metres along the street, on the road of earth.
        private const float FromBehindMarket = 80f; // For an owner who is on the way to the market, where 42 is in the picture.
        private const float OnTheWayToMarket = 22f;
        private const float Until = -42f;
        private const float Lane = -1.8f;
        private const float RoomBetween = 1.4f; // Metres between two vehicles that wait behind each other.
        private const float TouchesAt = 0.2f;
        private const float RingsAfter = 2.5f; // Seconds of waiting.
        private const float RainThatKeepsHome = 0.1f;
        private const float RainThatNeedsLamps = 0.35f;
        private const float SecondsToSwitchLamps = 1.5f;

        // In the order of Ride: metres per second, length, height and width of what is solid, and hours. All of them are taller than
        // they look, so nobody climbs on one.
        private static readonly float[] Speeds = { 4.3f, 3.9f, 3.4f, 1.9f, 0.95f };
        private static readonly Vector3[] Sizes =
        {
            new Vector3(2f, 1.8f, 0.7f), new Vector3(2f, 1.8f, 0.7f), new Vector3(2.6f, 1.8f, 1.28f), new Vector3(2.7f, 1.8f, 1.2f), new Vector3(3.1f, 2.1f, 1f)
        };
        private static readonly float[] FirstHours = { 5.3f, 6f, 6f, 6.5f, 9.5f };
        private static readonly float[] LastHours = { 22.5f, 21.5f, 21.5f, 18f, 20.5f };
        private static readonly float[] Chances = { 0.28f, 0.22f, 0.16f, 0.18f, 0.16f };
        private static readonly float[] EarlyChances = { 0.22f, 0.16f, 0.12f, 0.29f, 0.21f }; // Before the first star: a quiet, older kampung.

        private static readonly int LampsId = Shader.PropertyToID("_TrafficLamps");

        [SerializeField] private HotelDirector director;
        [Tooltip("In the order of Ride. They face west.")]
        [SerializeField] private Transform[] vehicles = new Transform[0];
        [Tooltip("While one of these is in the street, nothing new comes.")]
        [SerializeField] private Transform[] deliveries = new Transform[0];
        [Tooltip("Who walks in the street and isn't a guest, such as Sari.")]
        [SerializeField] private Transform[] others = new Transform[0];

        private StreetVehicle[] driving;
        private bool[] isOut;
        private float[] places; // Along the street, of those that are out.
        private int outCount;
        private float untilNext;
        private float lamps;
        private Ride last = Ride.FoodCart;

        /// <summary>How many are in the street now.</summary>
        public int Count
        {
            get
            {
                if (outCount == 0) return 0;
                int count = 0;
                for (int i = 0; i < vehicles.Length; i++) if (IsHere(i)) count++;
                return count;
            }
        }

        /// <summary>Length, height and width. Build Neighbourhood gives the vehicle a collider of this size.</summary>
        public static Vector3 SizeOf(Ride ride) => Sizes[(int)ride];

        private float Hour => director.Game.Clock.MinuteOfDay / 60f;

        private float ComesFrom => director.OwnerPosition.x > OnTheWayToMarket ? FromBehindMarket : From;

        public bool IsPassing(Ride ride) => (int)ride < vehicles.Length && IsHere((int)ride);

        /// <summary>False also for one that somebody deleted from the scene.</summary>
        private bool IsHere(int i) => isOut != null && isOut[i] && vehicles[i] != null;

        public Vector3 PlaceOf(Ride ride) => vehicles[(int)ride].position;

        /// <summary>From 0, while it stands, to 1.</summary>
        public float SpeedOf(Ride ride) => IsPassing(ride) && driving != null ? driving[(int)ride].Speed / Speeds[(int)ride] : 0f;

        /// <summary>True while it has waited a moment for someone who stands in its way.</summary>
        public bool IsAskingToPass(Ride ride) => IsPassing(ride) && driving != null && driving[(int)ride].Waited > RingsAfter;

        /// <summary>True while an engine is this close to a place along the street.</summary>
        public bool IsLoudNear(float x, float metres)
        {
            for (int i = 0; outCount > 0 && i <= (int)Ride.Car && i < vehicles.Length; i++)
            {
                if (IsHere(i) && HasEngine((Ride)i) && Mathf.Abs(places[i] - x) < metres) return true;
            }
            return false;
        }

        /// <summary>False for what someone pedals or pushes. Before the first star a bicycle comes instead of the second motorbike.</summary>
        public bool HasEngine(Ride ride)
        {
            if (ride == Ride.SecondMotorbike && vehicles[(int)ride].TryGetComponent(out EarlyMesh look) && look.IsWorn) return false;
            return ride <= Ride.Car;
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
            isOut = new bool[vehicles.Length];
            places = new float[vehicles.Length];
            foreach (Transform vehicle in vehicles) if (vehicle != null) vehicle.gameObject.SetActive(false);
        }

        private void Start()
        {
            driving = new StreetVehicle[vehicles.Length];
            for (int i = 0; i < vehicles.Length; i++)
            {
                // The becak and the food cart are slow enough to stop at once. South of the lane is a wall, so the owner is always pushed north.
                if (vehicles[i] != null) driving[i] = new StreetVehicle(vehicles[i], Sizes[i], i <= (int)Ride.Car, 1f, director, others);
            }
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
            for (int i = 0; outCount > 0 && i < vehicles.Length; i++)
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
            if (untilNext > 0f || Count >= MostAtOnce || HasDelivery() || !IsClear(ComesFrom)) return;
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

        /// <summary>The look of the next one. HasEngine is about the last one, because a vehicle changes its look only when it is sent.</summary>
        private bool WillHaveEngine(int i)
        {
            if ((Ride)i == Ride.SecondMotorbike && EarlyLooks.IsEarly(director.Game) && vehicles[i].TryGetComponent(out EarlyMesh _)) return false;
            return i <= (int)Ride.Car;
        }

        /// <summary>Never the same one twice. In the rain only those with an engine come.</summary>
        private float Chance(int i, float hour, bool isRaining)
        {
            if (vehicles[i] == null || (Ride)i == last || hour < FirstHours[i] || hour >= LastHours[i] || isRaining && !WillHaveEngine(i)) return 0f;
            return EarlyLooks.IsEarly(director.Game) ? EarlyChances[i] : Chances[i];
        }

        /// <summary>Lets this one come now, from the east.</summary>
        public void Send(Ride ride)
        {
            int i = (int)ride;
            last = ride;
            driving[i].Begin(Speeds[i]);
            vehicles[i].position = new Vector3(places[i] = ComesFrom, vehicles[i].position.y, Lane);
            vehicles[i].gameObject.SetActive(true);
            if (!isOut[i]) outCount++;
            isOut[i] = true;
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
                if (IsHere(i) && Mathf.Abs(places[i] - x) < 7f) return false;
            }
            return true;
        }

        private void Drive(int i, float step)
        {
            float ahead = float.MaxValue; // Metres to the vehicle in front of it.
            for (int other = 0; outCount > 1 && other < vehicles.Length; other++)
            {
                if (other == i || !IsHere(other) || places[other] >= places[i]) continue;
                ahead = Mathf.Min(ahead, places[i] - places[other] - (Sizes[i].x + Sizes[other].x) * 0.5f);
            }
            places[i] -= driving[i].Drive(step, -1f, Speeds[i], ahead - RoomBetween, float.MaxValue, ahead - TouchesAt);
            driving[i].MoveTo(new Vector3(places[i], vehicles[i].position.y, Lane));
            if (places[i] > Until) return;
            vehicles[i].gameObject.SetActive(false);
            isOut[i] = false;
            outCount--;
        }
    }
}

using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Knows how busy the street is, for the people who walk there: if someone may use the road, if a vehicle comes, and if the
    /// player can see a place.
    /// </summary>
    public sealed class QuietStreet : MonoBehaviour
    {
        // On the clock of the game. From 21.00 hardly anything drives, see TrafficLife.Pause.
        private const int LateFrom = 21 * 60;
        private const int LateUntil = 6 * 60;
        private const float QuietAfter = 20f; // Real seconds without a vehicle.
        private const float RoadChance = 0.25f; // For each walk, while it is quiet.
        private const float RoadChanceWhenLate = 0.7f;

        private const float ClosestStanding = 3f; // Metres to a vehicle that stands, which must have room to start.
        private const float MetresOfDriving = 12f; // Metres more to one at full speed. Crossing the road takes under four seconds.
        private const float BesideDelivery = 9f;

        private const float ScreenMargin = 0.06f; // Of the picture's size.
        private const float TooFarToNotice = 30f; // Metres from the camera.
        private const float Height = 1.8f;

        private static readonly string[] DeliveryNames = { "Delivery motorbike", "Delivery truck", "Delivery car" };

        [SerializeField] private HotelDirector director;

        private readonly Transform[] deliveries = new Transform[DeliveryNames.Length];
        private TrafficLife traffic;
        private Camera view;
        private float lastVehicleAt = float.NegativeInfinity;

        /// <summary>The one in the scene, or null. Without it people simply stay on the pavement.</summary>
        public static QuietStreet Here { get; private set; }

        private void Awake() => Here = this;

        private void OnDestroy()
        {
            if (Here == this) Here = null;
        }

        private void Start()
        {
            view = Camera.main;
            traffic = FindFirstObjectByType<TrafficLife>();
            var drivers = FindFirstObjectByType<DeliveryView>();
            for (int i = 0; i < deliveries.Length && drivers != null; i++) deliveries[i] = drivers.transform.Find(DeliveryNames[i]);
            lastVehicleAt = Time.time; // Nobody knows yet how busy it is.
        }

        private void Update()
        {
            if (traffic != null && traffic.Count > 0) lastVehicleAt = Time.time;
        }

        public bool IsLate => director.Game.Clock.MinuteOfDay >= LateFrom || director.Game.Clock.MinuteOfDay < LateUntil;

        /// <summary>True when people may walk on the road: nothing is there now, and it is late or nothing came for a while.</summary>
        public bool IsQuiet => (traffic == null || traffic.Count == 0) && !HasDelivery && (IsLate || Time.time - lastVehicleAt > QuietAfter);

        /// <summary>Each person decides it once for each walk.</summary>
        public bool InvitesToRoad() => IsQuiet && Random.value < (IsLate ? RoadChanceWhenLate : RoadChance);

        private bool HasDelivery
        {
            get
            {
                foreach (Transform delivery in deliveries) if (delivery != null && delivery.gameObject.activeSelf) return true;
                return false;
            }
        }

        /// <summary>True while a vehicle comes to this place, or is just passing it.</summary>
        public bool IsVehicleNear(Vector3 place)
        {
            for (Ride ride = Ride.Motorbike; traffic != null && ride <= Ride.FoodCart; ride++)
            {
                if (!traffic.IsPassing(ride)) continue;
                float ahead = traffic.PlaceOf(ride).x - place.x; // They all drive west.
                if (ahead > -ClosestStanding && ahead < ClosestStanding + MetresOfDriving * traffic.SpeedOf(ride)) return true;
            }
            foreach (Transform delivery in deliveries)
            {
                if (delivery != null && delivery.gameObject.activeSelf && Mathf.Abs(delivery.position.x - place.x) < BesideDelivery) return true;
            }
            return false;
        }

        /// <summary>True if the player could see someone appear or vanish at this place.</summary>
        public bool IsSeen(Vector3 place) => view != null && (IsInPicture(place) || IsInPicture(place + Vector3.up * Height));

        private bool IsInPicture(Vector3 point)
        {
            Vector3 at = view.WorldToViewportPoint(point);
            return at.z > 0f && at.z < TooFarToNotice && at.x > -ScreenMargin && at.x < 1f + ScreenMargin && at.y > -ScreenMargin && at.y < 1f + ScreenMargin;
        }
    }
}

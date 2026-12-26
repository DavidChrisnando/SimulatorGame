using System.Linq;
using HotelJuragan.Core;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The vehicles that bring orders. One drives up so that it reaches the gate when the order is due, and leaves when the
    /// boxes are out. It only follows the rules: when someone holds it up, or with Lewati, the boxes are there before the vehicle.
    /// It is solid for the owner, waits for people and rings. If the owner still stands there, it makes room for itself gently.
    /// </summary>
    public sealed class DeliveryView : MonoBehaviour
    {
        private const float MinutesOfDriving = 14f;
        private const float SecondsAtGate = 3f;
        private const float SecondsToStop = 1.1f; // What the brakes cost on the way to the gate.
        private const float Slowest = 2.2f; // Metres per second.
        private const float Fastest = 6.5f; // When it is late.
        private const float FastestWithLewati = 14f;
        private const float LeavesWith = 4.5f;
        private const float RingsAfter = 2.5f; // Seconds of waiting.
        private const float NudgesAfter = 6f;
        private const float SecondsBetweenNudges = 4f;
        private const float LongestWait = 20f; // For guests. They walk on much sooner, so this only keeps it from being stuck for ever.
        private const float LongestWaitWithLewati = 2f;
        private const float SecondsToPass = 6f;
        private const float WalkingPace = 1f;
        private const float OwnerIsClear = 3.5f; // Metres from where it appears.
        private const float Nearly = 0.03f;
        private const float ShownFrom = 9f; // Metres before the gate.
        private const float FarthestOwner = 10f;

        // Length, height and width of what is solid, in the order of the suppliers.
        private static readonly Vector3[] Sizes = { new Vector3(2f, 1.8f, 0.7f), new Vector3(3.7f, 1.9f, 1.5f), new Vector3(2.6f, 1.8f, 1.28f) };

        [SerializeField] private HotelDirector director;
        [Tooltip("In the same order as the suppliers: motorbike, truck, car.")]
        [SerializeField] private Transform[] vehicles;
        [SerializeField] private Transform start;
        [SerializeField] private Transform gate;
        [SerializeField] private Transform end;
        [Tooltip("Who walks in the street and isn't a guest, such as Sari.")]
        [SerializeField] private Transform[] others = new Transform[0];

        private SupplyOrder order;
        private Transform vehicle;
        private StreetVehicle[] driving;
        private NavMeshObstacle[] parked; // Guests walk around it while it stands at the gate.
        private int index;
        private float nudgeAt; // Seconds of waiting.
        private float passesUntil;
        private float leaveAt;
        private bool hasStopped;
        private bool isLeaving;
        private bool wasShown;
        private FollowCamera followCamera;

        private HotelGame Game => director.Game;

        /// <summary>Length, height and width. Build Neighbourhood gives the vehicle a collider of this size.</summary>
        public static Vector3 SizeOf(int supplier) => Sizes[supplier];

        /// <summary>The vehicle in the street now, or null.</summary>
        public Transform Current => vehicle;

        /// <summary>True while it has waited a moment for someone who stands in its way.</summary>
        public bool IsAskingToPass => vehicle != null && !IsAtGate && driving[index].Waited > RingsAfter;

        private bool IsAtGate => hasStopped && !isLeaving;

        private void Start()
        {
            driving = new StreetVehicle[vehicles.Length];
            parked = new NavMeshObstacle[vehicles.Length];
            for (int i = 0; i < vehicles.Length; i++)
            {
                vehicles[i].gameObject.SetActive(false);
                driving[i] = new StreetVehicle(vehicles[i], Sizes[Mathf.Min(i, Sizes.Length - 1)], true, 0f, director, others);
                parked[i] = vehicles[i].GetComponent<NavMeshObstacle>();
            }
            followCamera = Camera.main.GetComponent<FollowCamera>();
        }

        private void Update()
        {
            if (vehicle == null)
            {
                LookForOrder();
                return;
            }
            float step = Time.deltaTime;
            if (step <= 0f) return; // The title or pause screen.
            ShowToOwner();
            if (!IsAtGate) Drive(step);
            else if (order.IsUnderway) leaveAt = Time.time + SecondsAtGate; // It was a moment too early.
            else if (Time.time >= leaveAt)
            {
                isLeaving = true;
                SetParked(false);
            }
        }

        private void Drive(float step)
        {
            StreetVehicle driver = driving[index];
            Vector3 place = vehicle.position, target = (isLeaving ? end : gate).position;
            float left = Vector3.Distance(place, target);
            if (driver.Waited > (Game.IsSkipping ? LongestWaitWithLewati : LongestWait) && !driver.IsOwnerInWay) passesUntil = Time.time + SecondsToPass;
            bool passes = Time.time < passesUntil;
            float most = passes ? WalkingPace : Game.IsSkipping ? FastestWithLewati : isLeaving ? LeavesWith : SpeedInTime(left);
            float driven = driver.Drive(step, target.x < place.x ? -1f : 1f, most, float.MaxValue, isLeaving ? float.MaxValue : left, float.MaxValue, passes);
            AskOwnerToMove(driver);
            if (left - driven > Nearly)
            {
                if (driven > 0f) driver.MoveTo(Vector3.MoveTowards(place, target, driven));
                return;
            }
            driver.MoveTo(target);
            if (isLeaving)
            {
                vehicle.gameObject.SetActive(false);
                vehicle = null;
                return;
            }
            // The time at the gate starts when it stops there.
            hasStopped = true;
            leaveAt = Time.time + SecondsAtGate;
            SetParked(true);
        }

        /// <summary>So that it stands at the gate when the boxes come out. Faster if somebody held it up, but only as fast as is safe.</summary>
        private float SpeedInTime(float metres)
        {
            float seconds = order.IsUnderway ? (order.dueAt - Game.Clock.Minute) / director.MinutesPerSecond - SecondsToStop : 0f;
            return Mathf.Clamp(metres / Mathf.Max(0.1f, seconds), Slowest, Fastest);
        }

        /// <summary>First it only rings (see GameSounds). Then it pushes the owner aside as slowly as one walks past someone.</summary>
        private void AskOwnerToMove(StreetVehicle driver)
        {
            if (driver.Waited <= 0f) nudgeAt = NudgesAfter;
            if (!driver.IsOwnerInWay || driver.Waited < nudgeAt) return;
            nudgeAt = driver.Waited + SecondsBetweenNudges;
            driver.Nudge();
        }

        private void SetParked(bool value)
        {
            if (parked[index] != null) parked[index].enabled = value;
        }

        /// <summary>From the yard the street is below the screen, so the camera looks at the vehicle for a moment.</summary>
        private void ShowToOwner()
        {
            if (wasShown || isLeaving || Game.IsSkipping || Vector3.Distance(vehicle.position, gate.position) > ShownFrom) return;
            if (Vector3.Distance(director.OwnerPosition, gate.position) > FarthestOwner) return;
            wasShown = followCamera.Glance(vehicle);
        }

        private void LookForOrder()
        {
            long soon = Game.Clock.Minute + (long)MinutesOfDriving;
            // Nothing drives while there is nothing on the way, which is most of the time.
            if (Game.Stock.Orders.Count == 0 || !HasOrderBefore(soon)) return;
            // Nobody is there usually. The boxes come in time, also if the owner stays in its place and it never appears.
            if (Vector3.Distance(director.OwnerPosition, start.position) < OwnerIsClear) return;
            order = Game.Stock.Orders.Where(item => item.IsUnderway && item.dueAt <= soon).OrderBy(item => item.dueAt).First();
            index = Mathf.Min(order.supplier, vehicles.Length - 1);
            vehicle = vehicles[index];
            vehicle.position = start.position;
            SetParked(false);
            vehicle.gameObject.SetActive(true);
            // The models face west.
            vehicle.rotation = Quaternion.Euler(0f, gate.position.x > start.position.x ? 180f : 0f, 0f);
            hasStopped = isLeaving = wasShown = false;
            passesUntil = 0f;
            driving[index].Begin(SpeedInTime(Vector3.Distance(start.position, gate.position)));
        }

        private bool HasOrderBefore(long minute)
        {
            foreach (SupplyOrder item in Game.Stock.Orders)
            {
                if (item.IsUnderway && item.dueAt <= minute) return true;
            }
            return false;
        }
    }
}

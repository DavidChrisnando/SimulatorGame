using System.Linq;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The vehicles that bring orders. One drives up so that it reaches the gate when the order is due, and leaves when the
    /// boxes are out. It only follows the rules, so with Lewati the boxes can be there before the vehicle.
    /// </summary>
    public sealed class DeliveryView : MonoBehaviour
    {
        private const float MinutesOfDriving = 9f;
        private const float SecondsAtGate = 3f;
        private const float FastestDrive = 0.5f; // Seconds, when the order is nearly due already.
        private const float LooksAhead = 2.8f; // Metres from the middle of the vehicle.
        private const float RoomForPeople = 1.2f;
        private const float LongestWait = 3f; // Seconds. Nobody is solid, so nothing can get stuck.
        private const float ShownFrom = 9f; // Metres before the gate.
        private const float FarthestOwner = 10f;

        [SerializeField] private HotelDirector director;
        [Tooltip("In the same order as the suppliers: motorbike, truck, car.")]
        [SerializeField] private Transform[] vehicles;
        [SerializeField] private Transform start;
        [SerializeField] private Transform gate;
        [SerializeField] private Transform end;

        private SupplyOrder order;
        private Transform vehicle;
        private float speed;
        private float leaveAt;
        private bool hasStopped;
        private bool isLeaving;
        private float waitedSince = -1f;
        private bool wasShown;
        private FollowCamera followCamera;

        private HotelGame Game => director.Game;

        private void Start()
        {
            foreach (Transform item in vehicles) item.gameObject.SetActive(false);
            followCamera = Camera.main.GetComponent<FollowCamera>();
        }

        private void Update()
        {
            if (vehicle == null)
            {
                LookForOrder();
                return;
            }
            Vector3 target = (isLeaving ? end : gate).position;
            ShowToOwner();
            if (vehicle.position != target)
            {
                Vector3 way = (target - vehicle.position).normalized;
                if (MustWaitFor(vehicle.position + way * LooksAhead)) return;
                vehicle.position = Vector3.MoveTowards(vehicle.position, target, speed * Time.deltaTime);
                if (vehicle.position != target) return;
            }
            if (isLeaving)
            {
                vehicle.gameObject.SetActive(false);
                vehicle = null;
            }
            else if (!hasStopped || order.IsUnderway)
            {
                // The time at the gate starts when it stops there, and when the boxes come out if it was a moment too early.
                hasStopped = true;
                leaveAt = Time.time + SecondsAtGate;
            }
            else if (Time.time >= leaveAt) isLeaving = true;
        }

        /// <summary>Lets people cross in front, but not for ever.</summary>
        private bool MustWaitFor(Vector3 ahead)
        {
            if (Game.IsSkipping || !director.IsSomeoneNear(ahead, RoomForPeople))
            {
                waitedSince = -1f;
                return false;
            }
            if (waitedSince < 0f) waitedSince = Time.time;
            return Time.time - waitedSince < LongestWait;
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
            order = Game.Stock.Orders.Where(item => item.IsUnderway && item.dueAt <= soon).OrderBy(item => item.dueAt).First();
            vehicle = vehicles[Mathf.Min(order.supplier, vehicles.Length - 1)];
            vehicle.position = start.position;
            vehicle.gameObject.SetActive(true);
            // The models face west.
            vehicle.rotation = Quaternion.Euler(0f, gate.position.x > start.position.x ? 180f : 0f, 0f);
            hasStopped = isLeaving = wasShown = false;
            waitedSince = -1f;
            float seconds = (order.dueAt - Game.Clock.Minute) / director.MinutesPerSecond;
            speed = Vector3.Distance(start.position, gate.position) / Mathf.Max(FastestDrive, seconds);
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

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
        private bool isLeaving;

        private HotelGame Game => director.Game;

        private void Start()
        {
            foreach (Transform item in vehicles) item.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (vehicle == null)
            {
                LookForOrder();
                return;
            }
            Vector3 target = (isLeaving ? end : gate).position;
            vehicle.position = Vector3.MoveTowards(vehicle.position, target, speed * Time.deltaTime);
            if (vehicle.position != target) return;
            if (isLeaving)
            {
                vehicle.gameObject.SetActive(false);
                vehicle = null;
            }
            else if (order.IsUnderway) leaveAt = Time.time + SecondsAtGate; // A moment too early.
            else if (Time.time >= leaveAt) isLeaving = true;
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
            isLeaving = false;
            leaveAt = Time.time + SecondsAtGate;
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

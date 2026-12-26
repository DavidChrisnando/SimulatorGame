using HotelJuragan.Core;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// One vehicle that drives along the street, for TrafficLife and DeliveryView. It slows down beside people, stops for whoever is
    /// in its way and never drives into anyone. Its brakes are honest, so the owner can still be hit by running in front of it.
    /// The Box Collider inside the vehicle keeps the owner out of it. A collider that moves doesn't push a Character Controller, so
    /// this script also never moves the vehicle into the owner. Guests don't notice colliders. They walk around it because of its
    /// NavMeshObstacle.
    /// </summary>
    internal sealed class StreetVehicle
    {
        // The owner's Character Controller is 0.3 metres wide on each side and keeps another 0.08 free.
        private const float OwnerReach = 0.38f;
        private const float OwnerInLane = 0.33f; // A little less, so someone who walks along the side isn't in the way.
        private const float RoomForPeople = 0.93f; // Metres from the middle of the lane. Strollers just fit beside it.
        private const float StandsBefore = 0.4f; // Metres between a waiting vehicle and the circle around a person.
        private const float GuestCircle = 0.5f;
        private const float GuestInFront = 0.45f; // Metres to the middle of a guest who appears at the last moment. It never gets closer.
        private const float DeadStopWithin = 1f;
        private const float SlowBeside = 1.9f;
        private const float StaysSlowBeside = 2.4f; // More than that, or it would change its mind with every step of a person.
        private const float ShareBeside = 0.55f; // Of the usual speed, past people.
        private const float FastestBeside = 2.4f;
        private const float LooksEvery = 0.6f;
        private const float GoesOnWith = 0.5f; // Metres of free road before a waiting vehicle starts again,
        private const float GoesOnAfter = 0.5f; // for this many seconds.
        private const float HardHit = 1.2f; // Metres per second. Slower than this it only stops.
        private const float AfterHit = 1.4f; // Seconds.
        private const float SpeedAfterHit = 0.45f;
        private const float ThrownForward = 0.5f;
        private const float NudgeSeconds = 1.3f;
        private const float OwnerIsNear = 5f;
        private const float LongestWait = 20f; // Seconds. Guests walk on much sooner. This only keeps it from being stuck for ever.
        private const float LongestWaitWithLewati = 2f;
        private const float SecondsToPass = 6f;
        private const float WalkingPace = 1f;

        private readonly Transform body;
        private readonly HotelDirector director;
        private readonly OwnerBump bump;
        private readonly NavMeshObstacle obstacle;
        private readonly Transform[] others;
        private readonly float half;
        private readonly float halfWidth;
        private readonly bool canHit;
        private readonly float freeSide;

        private float speed;
        private float calm;
        private float recovers;
        private float passes; // Seconds in which it no longer waits for guests.
        private bool isHeldByPeople;
        private bool isSlow;
        private bool isStanding;

        /// <param name="size">Length, height and width of what is solid.</param>
        /// <param name="canHit">False for something slow that can always stop at once.</param>
        /// <param name="freeSide">Where the owner is pushed to: 1 for north, -1 for south, or 0 for the nearest side.</param>
        /// <param name="others">Who walks in the street and isn't a guest.</param>
        public StreetVehicle(Transform body, Vector3 size, bool canHit, float freeSide, HotelDirector director, Transform[] others)
        {
            this.body = body;
            this.canHit = canHit;
            this.freeSide = freeSide;
            this.director = director;
            this.others = others;
            half = size.x * 0.5f;
            halfWidth = size.z * 0.5f;
            bump = director.Owner.GetComponent<OwnerBump>();
            obstacle = body.GetComponent<NavMeshObstacle>();
        }

        public float Speed => speed;

        /// <summary>Seconds that it has been standing now.</summary>
        public float Waited { get; private set; }

        /// <summary>True if it can't go on because of the owner.</summary>
        public bool IsOwnerInWay { get; private set; }

        /// <summary>Starts at the end of the street.</summary>
        public void Begin(float atSpeed)
        {
            speed = atSpeed;
            Waited = calm = recovers = passes = 0f;
            isSlow = isStanding = isHeldByPeople = IsOwnerInWay = false;
        }

        /// <summary>Drives along X for one frame, and tells how many metres.</summary>
        /// <param name="direction">1 for east and -1 for west.</param>
        /// <param name="most">Its usual speed.</param>
        /// <param name="queue">Free road until it is close enough to the vehicle in front of it.</param>
        /// <param name="end">Free road until it has to stop for good.</param>
        /// <param name="touch">Road until it would touch the vehicle in front of it.</param>
        public float Drive(float seconds, float direction, float most, float queue, float end, float touch)
        {
            if (isHeldByPeople && !IsOwnerInWay && Waited > (director.Game.IsSkipping ? LongestWaitWithLewati : LongestWait)) passes = SecondsToPass;
            passes -= seconds;
            if (passes > 0f) most = WalkingPace;
            if (obstacle != null && obstacle.enabled == passes > 0f) obstacle.enabled = passes <= 0f;
            Vector3 place = body.position, owner = director.OwnerPosition;
            float ownerAhead = (owner.x - place.x) * direction, ownerBeside = owner.z - place.z;
            bool isOwnerHere = Mathf.Abs(owner.y - place.y) < 1.5f;
            FreeTheOwner(isOwnerHere, direction, ownerAhead, ownerBeside);

            float people = LookForPeople(place, direction, most, out float guest);
            float contact = float.MaxValue; // Road until it touches the owner.
            IsOwnerInWay = false;
            if (isOwnerHere && ownerAhead > 0f)
            {
                if (Mathf.Abs(ownerBeside) < halfWidth + OwnerInLane)
                {
                    contact = Mathf.Max(0f, ownerAhead - half - OwnerReach);
                    people = Mathf.Min(people, ownerAhead - half - RoomForPeople - StandsBefore);
                }
                IsOwnerInWay = Mathf.Abs(ownerBeside) < WidthForOwner && ownerAhead < half + RoomForPeople + StandsBefore + GoesOnWith + 0.2f;
            }

            isHeldByPeople = people <= GoesOnWith;
            float free = Mathf.Min(people, queue);
            if (isStanding)
            {
                // Someone who takes a small step doesn't make it start and stop again.
                calm = free > GoesOnWith ? calm + seconds : 0f;
                if (calm < GoesOnAfter) free = 0f;
            }
            if (recovers > 0f)
            {
                recovers -= seconds;
                free = 0f;
            }

            float limit = isSlow ? Mathf.Min(most * ShareBeside, FastestBeside) : most;
            float driven = VehicleBrakes.Drive(ref speed, Mathf.Min(free, end), limit, seconds);
            float wall = Mathf.Min(guest, Mathf.Max(0f, touch));
            if (contact < wall && driven > contact)
            {
                driven = contact;
                if (recovers <= 0f) Touch(place, direction, ownerBeside);
            }
            else if (driven > wall)
            {
                driven = wall;
                speed = 0f;
            }

            isStanding = speed <= 0f;
            if (!isStanding) calm = 0f;
            Waited = isStanding ? Waited + seconds : 0f;
            return driven;
        }

        /// <summary>Puts it there. The physics must know at once where it is, or the owner could walk into it until the next step.</summary>
        public void MoveTo(Vector3 place)
        {
            body.position = place;
            if ((place - director.OwnerPosition).sqrMagnitude < OwnerIsNear * OwnerIsNear) Physics.SyncTransforms();
        }

        /// <summary>Slowly moves the owner aside, who stands in the way for too long.</summary>
        public void Nudge()
        {
            if (!director.Owner.ControlsEnabled || director.Owner.IsPushed) return;
            float beside = director.OwnerPosition.z - body.position.z;
            director.Owner.Push(WayOut(beside, WidthForOwner + 0.12f, 0.3f), NudgeSeconds, 0f);
        }

        private float WidthForOwner => Mathf.Max(RoomForPeople, halfWidth + OwnerInLane);

        private Vector3 WayOut(float beside, float width, float least)
        {
            float side = freeSide != 0f ? freeSide : beside < 0f ? -1f : 1f;
            return new Vector3(0f, 0f, side * Mathf.Max(least, width - beside * side));
        }

        private void Touch(Vector3 place, float direction, float ownerBeside)
        {
            bool isHit = canHit && speed > HardHit && !director.Game.IsSkipping && bump != null && bump.CanBeHit;
            if (!isHit)
            {
                speed = 0f;
                return;
            }
            recovers = AfterHit;
            speed *= SpeedAfterHit;
            // So far that they are out of its way too. Beside a narrow motorbike they would still be, and it would never go on.
            float width = Mathf.Max(halfWidth + OwnerReach, RoomForPeople) + 0.12f;
            bump.Hit(place, WayOut(ownerBeside, width, 0.9f) + new Vector3(direction * ThrownForward, 0f, 0f));
        }

        /// <summary>Somebody can be put on the street by the game while a vehicle is there. Then they come out at the nearest side.</summary>
        private void FreeTheOwner(bool isOwnerHere, float direction, float ahead, float beside)
        {
            const float body = OwnerReach - 0.15f;
            if (!isOwnerHere || Mathf.Abs(beside) > halfWidth + body || Mathf.Abs(ahead) > half + body || director.Owner.IsPushed) return;
            director.Owner.Push(WayOut(beside, halfWidth + OwnerReach + 0.05f, 0.1f), 0.25f, 0f);
        }

        /// <summary>Free road until it is close enough to the first person. The owner counts too.</summary>
        /// <param name="guest">Road until it would touch someone who can't be hit.</param>
        private float LookForPeople(Vector3 place, float direction, float most, out float guest)
        {
            float looks = VehicleBrakes.RoadToStop(Mathf.Max(most, speed)) + 1f, free = looks;
            guest = float.MaxValue;
            if (passes > 0f) return free;
            // Most of the time nobody is near, and then this is all.
            float reach = isSlow ? StaysSlowBeside : SlowBeside;
            if (!IsSomeoneNear(PointAhead(place, direction, looks * 0.5f), half + looks * 0.5f + reach))
            {
                isSlow = false;
                return free;
            }
            bool isBeside = false;
            for (float ahead = 0f; ahead < half + looks + StandsBefore; ahead += LooksEvery)
            {
                Vector3 point = PointAhead(place, direction, ahead);
                if (!isBeside && IsSomeoneNear(point, reach)) isBeside = true;
                if (!IsSomeoneNear(point, RoomForPeople)) continue;
                // Where exactly does it begin? Only looking at every few steps, the vehicle would jerk.
                float clear = Mathf.Max(0f, ahead - LooksEvery);
                for (int i = 0; i < 5 && ahead > 0f; i++)
                {
                    float middle = (clear + ahead) * 0.5f;
                    if (IsSomeoneNear(PointAhead(place, direction, middle), RoomForPeople)) ahead = middle;
                    else clear = middle;
                }
                free = ahead - half - StandsBefore;
                if (free < DeadStopWithin) guest = RoadToGuest(place, direction, ahead);
                break;
            }
            isSlow = isBeside;
            return free;
        }

        /// <summary>A dead stop is only for guests. For the owner there is a push.</summary>
        private float RoadToGuest(Vector3 place, float direction, float from)
        {
            for (float ahead = from; ahead < half + DeadStopWithin; ahead += 0.15f)
            {
                // Three small circles beside each other. One large one would only notice someone at a corner when it is too late.
                for (int side = -1; side <= 1; side++)
                {
                    Vector3 point = PointAhead(place, direction, ahead);
                    point.z += side * halfWidth * 0.7f;
                    if ((director.OwnerPosition - point).sqrMagnitude < GuestCircle * GuestCircle || !IsSomeoneNear(point, GuestCircle)) continue;
                    return Mathf.Max(0f, ahead + GuestCircle - GuestInFront - half);
                }
            }
            return float.MaxValue;
        }

        private static Vector3 PointAhead(Vector3 place, float direction, float metres) => new Vector3(place.x + direction * metres, 0f, place.z);

        private bool IsSomeoneNear(Vector3 point, float metres)
        {
            if (director.IsSomeoneNear(point, metres)) return true;
            foreach (Transform other in others)
            {
                if (other != null && other.gameObject.activeInHierarchy && (other.position - point).sqrMagnitude < metres * metres) return true;
            }
            return false;
        }
    }
}

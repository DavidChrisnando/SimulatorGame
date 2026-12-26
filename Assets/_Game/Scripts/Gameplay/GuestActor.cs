using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.Gameplay
{
    /// <summary>A guest's body. It is reused by the next guest after a visit ends.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class GuestActor : MonoBehaviour
    {
        // Longer than any walk in the hotel should take. From one end of the street to the other takes more, see LimitFor.
        private const float WalkTimeLimit = 40f;
        private const float ArrivalDistance = 0.15f;
        private const float HurrySpeed = 3f; // Metres per second.

        // How people behave in the street. The walkable area says what is pavement and what is road, see StreetPlan.
        private const float Shoulders = 0.22f; // Half of them. With this two people fit beside each other on the pavement.
        private const float RoadCost = 8f; // Each metre there counts as this many on the pavement.
        private const float GutterCost = 30f; // One step over it, if there is no bridge near.
        private const float PavementCostOnRoad = 2f; // For someone who likes the quiet road better.
        private const float MiddleOfRoadCost = 5f;
        private const float LongEnoughForRoad = 8f; // Metres.
        private const float SideStep = 0.4f; // Metres per second.
        private const float QuickSideStep = 1.2f;
        private const float LongestStepAside = 3f; // Seconds.
        private const float TurnsSoon = 2f; // Metres before a corner, where nobody keeps to a side any more.
        private const float SeesOwnerAt = 2f;
        private const float RoomForOwner = 0.45f;
        private const float LongestWaitForOwner = 2f;
        private const float LongestWaitAtKerb = 4f;
        private const float LooksForProgress = 2f; // Seconds.
        private const float LeastProgress = 0.3f; // Metres in this time. With less, two people block each other.
        private const float WalksThroughFor = 1.5f; // Seconds.
        private const int StandingPriority = 30; // Lower is more important, so others walk around someone who stands.

        /// <summary>The place of the first shirt for women in the list. The model follows the shirt.</summary>
        public const int FirstWoman = 4;

        [SerializeField] private Renderer shirt;
        [Tooltip("First four for men, then the ones for women.")]
        [SerializeField] private Material[] shirtChoices;

        // Everybody who is visible now, and what else stands on a pavement. Whoever walks there uses the other side.
        private static readonly List<GuestActor> people = new List<GuestActor>();
        private static readonly List<Transform> things = new List<Transform>();

        private NavMeshAgent agent;
        private float standsStillUntil;
        private float usualSpeed;
        private Renderer[] renderers;
        private bool isOutOfSight;
        private GuestLook look;
        private bool prefersRoad;
        private float stepsAsideUntil;
        private float waitedForOwner;
        private float checksProgressAt;
        private Vector3 lastProgress;
        private float walksThroughUntil;

        /// <summary>True for someone who chose the quiet road for this walk.</summary>
        public bool PrefersRoad => prefersRoad;

        /// <summary>True from StartVisit until EndVisit, also while the guest is out of sight in a room.</summary>
        public bool IsTaken { get; private set; }

        public bool IsVisible => gameObject.activeSelf;
        public Material Shirt => shirt.sharedMaterial;

        /// <summary>The place of the shirt in the list, which also tells the face. -1 for another shirt.</summary>
        public int Look => Array.IndexOf(shirtChoices, Shirt);

        public bool IsWoman => Look >= FirstWoman;

        /// <summary>Starts a new visit with a random shirt.</summary>
        public void StartVisit(bool isWoman)
        {
            IsTaken = true;
            Dress(isWoman);
        }

        /// <summary>Picks a random shirt, and with it the body, so nobody called Bu looks like a man.</summary>
        public void Dress(bool isWoman)
        {
            bool hasBoth = shirtChoices.Length > FirstWoman;
            int first = hasBoth && isWoman ? FirstWoman : 0;
            int end = hasBoth && !isWoman ? FirstWoman : shirtChoices.Length;
            if (end > first) shirt.sharedMaterial = shirtChoices[UnityEngine.Random.Range(first, end)];
        }

        /// <summary>One look from the list, for people who stand together and shouldn't be twins.</summary>
        public void DressAs(int number)
        {
            if (number < shirtChoices.Length) shirt.sharedMaterial = shirtChoices[number];
        }

        public void EndVisit()
        {
            Disappear();
            IsTaken = false;
        }

        /// <summary>Shows the guest on a seat, while the body stays where it is. The simple shape can't sit.</summary>
        public void SitDown(Transform seat)
        {
            if (look == null) look = GetComponentInChildren<GuestLook>(true);
            if (look != null && seat != null) look.SitAt(seat);
        }

        public void StandUp()
        {
            if (look != null) look.StandUp();
        }

        /// <summary>For something on a pavement that isn't a guest, such as Pak RT or the boxes. Call it again when it is gone.</summary>
        public static void StandsInStreet(Transform thing, bool isThere)
        {
            for (int i = things.Count - 1; i >= 0; i--)
            {
                if (things[i] == null || things[i] == thing) things.RemoveAt(i); // Also those of a scene that was closed.
            }
            if (isThere) things.Add(thing);
        }

        private void OnEnable() => people.Add(this);

        private void OnDisable() => people.Remove(this);

        public void Appear(Transform place)
        {
            StandUp();
            // At an end of the street they come from where nobody sees them appear.
            bool isStreetEnd = place.TryGetComponent(out StreetEnd end);
            Vector3 point = isStreetEnd ? end.PlaceToAppear() : place.position;
            transform.SetPositionAndRotation(point, isStreetEnd ? Quaternion.LookRotation(-place.forward) : place.rotation);
            gameObject.SetActive(true);
            agent = GetComponent<NavMeshAgent>();
            agent.radius = Shoulders;
            agent.avoidancePriority = StandingPriority;
            agent.Warp(point);
            if (usualSpeed == 0f) usualSpeed = agent.speed;
            WalkNormally();
        }

        /// <summary>Slower than usual, until WalkNormally or the next time this body appears.</summary>
        public void Stroll(float speed) => agent.speed = speed;

        /// <summary>Faster than usual, for someone in the rain. It ends like a stroll.</summary>
        public void Hurry() => agent.speed = HurrySpeed;

        public void WalkNormally() => agent.speed = usualSpeed;

        // For a place where nobody can walk by themselves, such as inside a room. Until ReturnToGround something else moves the body.
        public void LeaveGround() => agent.enabled = false;

        public void ReturnToGround()
        {
            agent.enabled = true;
            agent.Warp(transform.position);
        }

        public void Disappear()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Stops on the way and turns to someone for a moment.</summary>
        public void StandStill(float seconds, Vector3 lookAt)
        {
            standsStillUntil = Time.time + seconds;
            Vector3 way = lookAt - transform.position;
            way.y = 0f;
            if (way.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(way);
        }

        /// <summary>
        /// Walks to the target, then turns to face the same way as the target. Stops halfway once stillWanted says no. In the street
        /// people stay on the pavement, cross a road straight, and keep to the right. See StreetPlan.
        /// </summary>
        public IEnumerator WalkTo(Transform target, Func<bool> stillWanted = null)
        {
            StandUp();
            target.TryGetComponent(out StreetEnd end);
            Vector3 place = target.position;
            float giveUpAt = Time.time + LimitFor(place);
            stepsAsideUntil = waitedForOwner = walksThroughUntil = 0f;
            LookForProgress();
            // Two who meet on a narrow way don't both wait for the other.
            agent.avoidancePriority = UnityEngine.Random.Range(40, 61);
            prefersRoad = ChoosesRoad(place);
            ChooseWay();

            // Someone who has to cross a road goes to the kerb first, waits there for a vehicle, and then goes straight over.
            bool crosses = StreetPlan.MustCross(transform.position, place, out Vector3 kerb, out Vector3 opposite);
            int leg = crosses ? 0 : 2;
            float waitedAtKerb = 0f;
            agent.SetDestination(leg == 0 ? kerb : place);
            agent.isStopped = false;
            yield return null;

            while (true)
            {
                // First of all, because somebody else may lead this body already.
                if (stillWanted != null && !stillWanted()) yield break;
                if (HasArrived(leg == 0 ? kerb : leg == 1 ? opposite : place) || (leg == 2 && end != null && end.HasLeft(transform.position)))
                {
                    if (leg == 2) break;
                    bool mustWait = leg == 0 && waitedAtKerb < LongestWaitAtKerb && QuietStreet.Here != null && QuietStreet.Here.IsVehicleNear(transform.position);
                    if (mustWait)
                    {
                        waitedAtKerb += Time.deltaTime;
                        giveUpAt += Time.deltaTime;
                    }
                    else
                    {
                        leg++;
                        if (leg == 1) AllowRoad();
                        else ChooseWay();
                        agent.SetDestination(leg == 1 ? opposite : place);
                        LookForProgress();
                    }
                }
                agent.isStopped = Time.time < standsStillUntil || MustWaitForOwner();
                if (agent.isStopped)
                {
                    giveUpAt += Time.deltaTime;
                    LookForProgress();
                }
                else
                {
                    KeepToSide();
                    PassOthers();
                }
                if (Time.time > giveUpAt)
                {
                    // Keeps the game playable, but it is a bug in the scene and needs fixing.
                    Debug.LogError($"The guest could not walk to {target.name}. Check for something blocking the way.", target);
                    agent.Warp(place);
                    break;
                }
                yield return null;
            }

            agent.ResetPath();
            agent.avoidancePriority = StandingPriority;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            prefersRoad = false;
            transform.rotation = target.rotation;
        }

        /// <summary>The street is 80 metres long, and someone who strolls needs a minute for that.</summary>
        private float LimitFor(Vector3 place) => Mathf.Max(WalkTimeLimit, 15f + 1.5f * Vector3.Distance(transform.position, place) / agent.speed);

        /// <summary>Only for a walk along the street. Someone who hurries through the rain has no time to look around.</summary>
        private bool ChoosesRoad(Vector3 place)
        {
            return QuietStreet.Here != null && agent.speed < HurrySpeed && Mathf.Abs(place.x - transform.position.x) > LongEnoughForRoad && QuietStreet.Here.InvitesToRoad();
        }

        /// <summary>Tells the agent what each kind of ground is worth. It takes this into account from the next SetDestination.</summary>
        private void ChooseWay()
        {
            agent.SetAreaCost((int)StreetGround.Pavement, prefersRoad ? PavementCostOnRoad : 1f);
            agent.SetAreaCost((int)StreetGround.RoadEdge, prefersRoad ? 1f : RoadCost);
            agent.SetAreaCost((int)StreetGround.Road, prefersRoad ? MiddleOfRoadCost : RoadCost);
            agent.SetAreaCost((int)StreetGround.Gutter, GutterCost);
        }

        /// <summary>For the few steps over a road. Otherwise they would look for a way around it.</summary>
        private void AllowRoad()
        {
            prefersRoad = false;
            agent.SetAreaCost((int)StreetGround.RoadEdge, 1f);
            agent.SetAreaCost((int)StreetGround.Road, 1f);
        }

        /// <summary>Moves a little sideways while walking along a street: to the lane of this direction, away from the owner and whoever stands there, or off the road.</summary>
        private void KeepToSide()
        {
            if (prefersRoad && stepsAsideUntil == 0f && StreetPlan.TryFind(transform.position, out StreetStrip here)
                && QuietStreet.Here != null && QuietStreet.Here.IsVehicleNear(transform.position))
            {
                if (here.Ground == StreetGround.Pavement) StayOffRoad();
                else stepsAsideUntil = Time.time + LongestStepAside;
            }
            if (stepsAsideUntil > 0f)
            {
                StepOffRoad();
                return;
            }
            if (!TryFindLane(out StreetStrip street, out float lane, out float along, out float side)) return;
            float missing = lane - street.Across(transform.position);
            // They are walking around someone.
            if (Mathf.Abs(side) > 0.15f && side > 0f != missing > 0f) return;
            bool avoidsSomeone = lane != street.LaneFor(along);
            MoveAcross(street, missing, avoidsSomeone ? QuickSideStep : SideStep);
        }

        /// <summary>A vehicle comes. They step onto the pavement beside them and stay there for the rest of the way.</summary>
        private void StepOffRoad()
        {
            bool hasPavement = StreetPlan.TryFindPavement(transform.position, out StreetStrip pavement);
            float missing = hasPavement ? pavement.LaneFor(pavement.Along(agent.desiredVelocity)) - pavement.Across(transform.position) : 0f;
            if (Mathf.Abs(missing) > 0.1f && Time.time < stepsAsideUntil)
            {
                MoveAcross(pavement, missing, QuickSideStep);
                return;
            }
            stepsAsideUntil = 0f;
            StayOffRoad();
        }

        private void StayOffRoad()
        {
            prefersRoad = false;
            ChooseWay();
            agent.SetDestination(agent.destination);
        }

        /// <summary>False away from a street, and shortly before a corner.</summary>
        private bool TryFindLane(out StreetStrip street, out float lane, out float along, out float side)
        {
            lane = along = side = 0f;
            Vector3 place = transform.position;
            if (agent.pathPending || !StreetPlan.TryFind(place, out street) || street.LowLane == street.HighLane)
            {
                street = default;
                return false;
            }
            Vector3 speed = agent.desiredVelocity;
            along = street.Along(speed);
            side = street.Across(speed);
            if (Mathf.Abs(along) < 0.3f || Mathf.Abs(along) < 2f * Mathf.Abs(side) || Mathf.Abs(street.Along(agent.steeringTarget - place)) < TurnsSoon) return false;
            lane = street.LaneFor(along);
            foreach (Transform thing in things)
            {
                if (thing != null) lane = LaneBeside(thing.position, street, along, lane);
            }
            foreach (GuestActor other in people)
            {
                if (other != this && other.IsStanding) lane = LaneBeside(other.transform.position, street, along, lane);
            }
            if (WalkMotion.Owner != null) lane = LaneBeside(WalkMotion.Owner.position, street, along, lane); // Last, because the player looks there.
            return true;
        }

        private bool IsStanding => agent != null && agent.enabled && agent.velocity.sqrMagnitude < 0.01f;

        /// <summary>The other lane if someone at this place is in the way.</summary>
        private float LaneBeside(Vector3 place, StreetStrip street, float along, float lane)
        {
            float across = street.Across(place);
            if (Mathf.Abs(across - lane) >= RoomForOwner || !IsAhead(place, street, along)) return lane;
            float other = lane == street.LowLane ? street.HighLane : street.LowLane;
            return Mathf.Abs(across - other) > Mathf.Abs(across - lane) ? other : lane;
        }

        private bool IsAhead(Vector3 place, StreetStrip street, float along)
        {
            Vector3 way = place - transform.position;
            float ahead = street.Along(way) * Mathf.Sign(along);
            return ahead > -0.3f && ahead < SeesOwnerAt && Mathf.Abs(street.Across(way)) < 1f;
        }

        private bool IsOwnerAhead(StreetStrip street, float along, out float across)
        {
            across = 0f;
            Transform owner = WalkMotion.Owner;
            if (owner == null) return false;
            across = street.Across(owner.position);
            return IsAhead(owner.position, street, along);
        }

        /// <summary>If the owner stands in the middle of the pavement, there is no room on any side. They wait a moment, and then squeeze past.</summary>
        private bool MustWaitForOwner()
        {
            if (waitedForOwner >= LongestWaitForOwner || stepsAsideUntil > 0f) return false;
            // A body that stands wants no speed, so the check for a lane says nothing while they wait.
            bool isInWay = waitedForOwner > 0f && agent.isStopped ? IsOwnerClose()
                : IsOwnerClose() && TryFindLane(out StreetStrip street, out float lane, out float along, out _) && IsOwnerAhead(street, along, out float owner) && Mathf.Abs(owner - lane) < RoomForOwner * 0.8f;
            if (!isInWay) return false;
            waitedForOwner += Time.deltaTime;
            return true;
        }

        private bool IsOwnerClose() => WalkMotion.Owner != null && (WalkMotion.Owner.position - transform.position).sqrMagnitude < 0.8f * 0.8f;

        /// <summary>Move never leaves the walkable area, so nobody gets into a fence or a post.</summary>
        private void MoveAcross(StreetStrip street, float missing, float speed)
        {
            float step = Mathf.Clamp(missing, -speed * Time.deltaTime, speed * Time.deltaTime);
            agent.Move(street.Point(0f, step));
        }

        private void LookForProgress()
        {
            checksProgressAt = Time.time + LooksForProgress;
            lastProgress = transform.position;
        }

        /// <summary>Two people who can't get past each other walk through each other after a moment. That looks better than pushing for ever.</summary>
        private void PassOthers()
        {
            if (Time.time >= checksProgressAt)
            {
                if ((transform.position - lastProgress).sqrMagnitude < LeastProgress * LeastProgress) walksThroughUntil = Time.time + WalksThroughFor;
                LookForProgress();
            }
            ObstacleAvoidanceType wanted = Time.time < walksThroughUntil ? ObstacleAvoidanceType.NoObstacleAvoidance : ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            if (agent.obstacleAvoidanceType != wanted) agent.obstacleAvoidanceType = wanted;
        }

        /// <summary>Someone upstairs disappears together with the floor, or they would float above the owner.</summary>
        private void LateUpdate()
        {
            bool hide = FloorView.Hides(transform.position);
            if (hide == isOutOfSight) return;
            isOutOfSight = hide;
            if (renderers == null) renderers = GetComponentsInChildren<Renderer>(true);
            foreach (Renderer item in renderers) item.forceRenderingOff = hide;
        }

        private bool HasArrived(Vector3 target)
        {
            if (agent.pathPending) return false;
            // Measured on the floor plan, because the agent's height can differ slightly. Below the right place on another floor isn't there yet.
            Vector3 offset = target - transform.position;
            if (Mathf.Abs(offset.y) > Floors.Height * 0.5f) return false;
            offset.y = 0f;
            return offset.magnitude <= ArrivalDistance;
        }
    }
}

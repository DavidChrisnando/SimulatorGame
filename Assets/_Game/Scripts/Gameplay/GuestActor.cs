using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.Gameplay
{
    /// <summary>A guest's body. It is reused by the next guest after a visit ends.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class GuestActor : MonoBehaviour
    {
        // Longer than any walk in the hotel should take.
        private const float WalkTimeLimit = 40f;
        private const float ArrivalDistance = 0.15f;
        private const float HurrySpeed = 3f; // Metres per second.

        /// <summary>The place of the first shirt for women in the list. The model follows the shirt.</summary>
        public const int FirstWoman = 4;

        [SerializeField] private Renderer shirt;
        [Tooltip("First four for men, then the ones for women.")]
        [SerializeField] private Material[] shirtChoices;

        private NavMeshAgent agent;
        private float standsStillUntil;
        private float usualSpeed;
        private Renderer[] renderers;
        private bool isOutOfSight;
        private GuestLook look;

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

        public void Appear(Transform place)
        {
            StandUp();
            transform.SetPositionAndRotation(place.position, place.rotation);
            gameObject.SetActive(true);
            agent = GetComponent<NavMeshAgent>();
            agent.Warp(place.position);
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

        /// <summary>Walks to the target, then turns to face the same way as the target. Stops halfway once stillWanted says no.</summary>
        public IEnumerator WalkTo(Transform target, Func<bool> stillWanted = null)
        {
            StandUp();
            float giveUpAt = Time.time + WalkTimeLimit;
            agent.SetDestination(target.position);
            agent.isStopped = false;
            yield return null;

            while (!HasArrived(target.position))
            {
                if (stillWanted != null && !stillWanted()) yield break;
                agent.isStopped = Time.time < standsStillUntil;
                if (agent.isStopped) giveUpAt += Time.deltaTime;
                if (Time.time > giveUpAt)
                {
                    // Keeps the game playable, but it is a bug in the scene and needs fixing.
                    Debug.LogError($"The guest could not walk to {target.name}. Check for something blocking the way.", target);
                    agent.Warp(target.position);
                    break;
                }
                yield return null;
            }

            agent.ResetPath();
            transform.rotation = target.rotation;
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

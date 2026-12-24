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

        [SerializeField] private Renderer shirt;
        [SerializeField] private Material[] shirtChoices;
        [Tooltip("Jiliani's model of one guest. Empty if there is none.")]
        [SerializeField] private GameObject ownModel;
        [Tooltip("Shown for everyone else.")]
        [SerializeField] private GameObject[] simpleShapes = new GameObject[0];
        [Tooltip("The guest.name line in Texts.txt of the guest who has the model.")]
        [SerializeField] private int modelNameLine = 4;

        private NavMeshAgent agent;
        private float standsStillUntil;
        private float usualSpeed;
        private Renderer[] renderers;
        private bool isOutOfSight;

        /// <summary>True from StartVisit until EndVisit, also while the guest is out of sight in a room.</summary>
        public bool IsTaken { get; private set; }

        public bool IsVisible => gameObject.activeSelf;
        public Material Shirt => shirt.sharedMaterial;

        /// <summary>True while this body shows the model instead of the simple shapes.</summary>
        public bool ShowsModel => ownModel != null && ownModel.activeSelf;

        /// <summary>
        /// Starts a new visit with a random shirt, or with the model if this guest has one. The line is 0 for someone in the
        /// street, who has no name yet. They keep the simple shapes when they come along, so nobody changes in front of the player.
        /// </summary>
        public void StartVisit(int nameLine)
        {
            IsTaken = true;
            if (ownModel != null)
            {
                bool hasModel = nameLine == modelNameLine;
                ownModel.SetActive(hasModel);
                foreach (GameObject shape in simpleShapes)
                {
                    if (shape != null) shape.SetActive(!hasModel);
                }
            }
            if (shirtChoices.Length > 0) shirt.sharedMaterial = shirtChoices[UnityEngine.Random.Range(0, shirtChoices.Length)];
        }

        public void EndVisit()
        {
            Disappear();
            IsTaken = false;
        }

        public void Appear(Transform place)
        {
            transform.SetPositionAndRotation(place.position, place.rotation);
            gameObject.SetActive(true);
            agent = GetComponent<NavMeshAgent>();
            agent.Warp(place.position);
            if (usualSpeed == 0f) usualSpeed = agent.speed;
            WalkNormally();
        }

        /// <summary>Slower than usual, until WalkNormally or the next time this body appears.</summary>
        public void Stroll(float speed) => agent.speed = speed;

        public void WalkNormally() => agent.speed = usualSpeed;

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

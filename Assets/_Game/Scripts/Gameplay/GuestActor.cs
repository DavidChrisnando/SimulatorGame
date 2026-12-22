using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace HotelJuragan.Gameplay
{
    /// <summary>The guest's body. One guest object is reused for every visit.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class GuestActor : MonoBehaviour
    {
        // Longer than any walk in the hotel should take.
        private const float WalkTimeLimit = 40f;
        private const float ArrivalDistance = 0.15f;

        private NavMeshAgent agent;

        public void Appear(Vector3 position)
        {
            transform.position = position;
            gameObject.SetActive(true);
            agent = GetComponent<NavMeshAgent>();
            agent.Warp(position);
        }

        public void Disappear()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Walks to the target, then turns to face the same way as the target.</summary>
        public IEnumerator WalkTo(Transform target)
        {
            float giveUpAt = Time.time + WalkTimeLimit;
            agent.SetDestination(target.position);
            yield return null;

            while (!HasArrived(target.position))
            {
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

        private bool HasArrived(Vector3 target)
        {
            if (agent.pathPending) return false;
            // Measured on the floor plan, because the agent's height can differ slightly.
            Vector3 offset = target - transform.position;
            offset.y = 0f;
            return offset.magnitude <= ArrivalDistance;
        }
    }
}

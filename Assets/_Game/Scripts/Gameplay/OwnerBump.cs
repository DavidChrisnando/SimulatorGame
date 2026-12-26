using System;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// A vehicle that couldn't stop in time bumps into the owner: a push out of its way, and a moment to find their feet. It costs
    /// nothing. Whoever wants to do something about it listens to Happened.
    /// </summary>
    [RequireComponent(typeof(OwnerController))]
    public sealed class OwnerBump : MonoBehaviour
    {
        private const float PushSeconds = 0.35f;
        private const float DizzySeconds = 1f;
        private const float QuietFor = 20f; // Seconds after one that counts.

        private OwnerController owner;
        private float quietUntil;

        /// <summary>Once for each hit that counts. The value is where the vehicle was.</summary>
        public event Action<Vector3> Happened;

        private void Awake() => owner = GetComponent<OwnerController>();

        /// <summary>Not while a screen is open, on the daybed, or while the owner is still on the way from the last one.</summary>
        public bool CanBeHit => owner.ControlsEnabled && !owner.IsSettled && !owner.IsPushed;

        /// <param name="way">Where the push goes, in metres.</param>
        public void Hit(Vector3 vehicle, Vector3 way)
        {
            if (!CanBeHit) return;
            owner.Push(way, PushSeconds, DizzySeconds);
            if (Time.time < quietUntil) return;
            quietUntil = Time.time + QuietFor;
            Happened?.Invoke(vehicle);
        }
    }
}

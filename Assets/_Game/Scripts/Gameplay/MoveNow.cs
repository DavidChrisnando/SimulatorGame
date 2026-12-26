using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Small things people do of their own accord while they stand and wait: they look around, stretch, and sometimes wave when the
    /// owner comes along. Only for the look, no rule of the game knows about it. WalkMotion adds it to everybody but the owner.
    /// </summary>
    [RequireComponent(typeof(WalkMotion))]
    public sealed class MoveNow : MonoBehaviour
    {
        private const float SecondsBetweenLooks = 0.4f;
        private const float GreetMetres = 2f;
        private const float FarAgainMetres = 3f;
        private const float GreetChance = 0.6f;
        private const float SecondsOfStanding = 4f; // Before they get bored.

        // Their own dice, so the ones of the game roll the same with and without it.
        private static readonly System.Random Dice = new System.Random();

        private WalkMotion motion;
        private float nextLook;
        private float standsSince;
        private float nextIdle;
        private float nextGreeting;
        private bool ownerWasNear;

        private void Awake() => motion = GetComponent<WalkMotion>();

        private void OnEnable()
        {
            standsSince = Time.time;
            nextLook = Time.time + Between(0f, SecondsBetweenLooks);
            nextIdle = Time.time + Between(8f, 50f);
            ownerWasNear = false;
        }

        private void Update()
        {
            float now = Time.time;
            if (motion.Swing > 0f) standsSince = now;
            if (now < nextLook) return;
            nextLook = now + SecondsBetweenLooks;

            bool comesNear = OwnerComesNear();
            if (motion.Style == WalkStyle.Sits || motion.Swing > 0f || motion.Playing != PersonMove.None) return;
            if (comesNear && now >= nextGreeting)
            {
                nextGreeting = now + Between(60f, 150f);
                if (Dice.NextDouble() < GreetChance) motion.Play(PersonMove.Wave, 1.9f);
            }
            else if (now >= nextIdle && now - standsSince > SecondsOfStanding)
            {
                nextIdle = now + Between(25f, 70f);
                if (Dice.Next(3) == 0) motion.Play(PersonMove.Stretch, 5.6f);
                else motion.Play(PersonMove.LookAround, 6.2f);
            }
        }

        /// <summary>True only at the moment the owner comes close, on the same floor and where they can see it.</summary>
        private bool OwnerComesNear()
        {
            if (WalkMotion.Owner == null) return false;
            Vector3 way = WalkMotion.Owner.position - transform.position;
            float metres = way.magnitude;
            if (metres > FarAgainMetres) ownerWasNear = false;
            if (ownerWasNear || metres > GreetMetres || Mathf.Abs(way.y) > 1f || Vector3.Dot(transform.forward, way) < 0.3f * metres) return false;
            ownerWasNear = true;
            return true;
        }

        private static float Between(float least, float most) => least + (most - least) * (float)Dice.NextDouble();
    }
}

using System.Collections;
using System.Collections.Generic;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// People who walk past the hotel during the day. The owner can invite them in while a room is free (see InviteSpot).
    /// They walk on the pavement and sometimes on a quiet road, see StreetPlan and QuietStreet.
    /// The street gets busier as the hotel gets known. Nobody strolls in the rain. The one who waits for it to stop is in ShelterSpot.
    /// </summary>
    public sealed class StreetLife : MonoBehaviour
    {
        private const int FirstWalk = 7 * 60;
        private const int LastWalk = 21 * 60;

        // Real seconds between two people. Someone comes sooner while the owner can invite them.
        private const float ShortestGap = 5f;
        private const float LongestGap = 12f;
        private const float GapWithoutRoom = 25f;
        private const float StrollSpeed = 1.3f; // Metres per second, so the owner can catch up.

        [SerializeField] private HotelDirector director;
        [Tooltip("Both ends of the street, outside the gateways.")]
        [SerializeField] private Transform[] ends;

        private const float WaveSeconds = 2f;
        private const float WavesAt = 3.5f; // Metres from the owner.
        private const float SecondsBetweenWaves = 25f;
        private const float WaveChance = 0.6f;

        private const int MostWalkers = 3;
        private const int StaysBeforeSecond = 10; // The hotel is known in the neighbourhood by then.

        private readonly List<GuestActor> strollers = new List<GuestActor>();
        private readonly HashSet<GuestActor> passed = new HashSet<GuestActor>(); // Those who came by the owner on this walk.
        private float nextWaveAt;

        private HotelGame Game => director.Game;

        private bool IsQuietStreet => !Game.IsOpen || Game.IsSkipping || Game.IsRaining || Game.Clock.MinuteOfDay < FirstWalk || Game.Clock.MinuteOfDay >= LastWalk;

        /// <summary>How many people can walk past at the same time.</summary>
        private int Walkers => Mathf.Min(MostWalkers, 1 + (Game.Stays.Count >= StaysBeforeSecond ? 1 : 0) + Game.Stars);

        private void Start()
        {
            Game.RainStarted += HurryOn;
            for (int i = 0; i < MostWalkers; i++) StartCoroutine(SendPeople(i));
        }

        private IEnumerator SendPeople(int number)
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(ShortestGap, LongestGap) + (Game.CanInvite ? 0f : GapWithoutRoom));
                if (!IsQuietStreet && number < Walkers) yield return WalkPast();
            }
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.RainStarted -= HurryOn;
        }

        /// <summary>Now and then someone who comes by the owner waves. Each person decides it once.</summary>
        private void Update()
        {
            if (Game.IsRaining || Game.IsSkipping) return;
            foreach (GuestActor stroller in strollers)
            {
                if (passed.Contains(stroller) || Vector3.Distance(stroller.transform.position, director.OwnerPosition) > WavesAt) continue;
                passed.Add(stroller);
                if (Time.time < nextWaveAt || Random.value > WaveChance) continue;
                nextWaveAt = Time.time + SecondsBetweenWaves;
                // Someone the owner can invite already waits, see InviteSpot, and must not go on sooner.
                if (!Game.CanInvite) stroller.StandStill(WaveSeconds, director.OwnerPosition);
                WalkMotion body = WalkMotion.Of(stroller);
                if (body != null) body.Play(PersonMove.Wave, WaveSeconds);
            }
        }

        private void HurryOn()
        {
            foreach (GuestActor stroller in strollers) stroller.Hurry();
        }

        private IEnumerator WalkPast()
        {
            int from = Random.Range(0, ends.Length);
            GuestActor actor = director.TakeActor(null);
            var invitation = actor.GetComponent<InviteSpot>();
            invitation.StartWalk();
            actor.Appear(ends[from]);
            actor.Stroll(StrollSpeed);
            strollers.Add(actor);
            yield return actor.WalkTo(ends[(from + 1) % ends.Length], () => !invitation.IsAccepted);
            strollers.Remove(actor);
            passed.Remove(actor);
            // Someone who comes along is a guest now, and the director takes over the body.
            if (!invitation.IsAccepted) actor.EndVisit();
            invitation.EndWalk();
        }
    }
}

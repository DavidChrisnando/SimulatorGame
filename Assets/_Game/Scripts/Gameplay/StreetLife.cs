using System.Collections;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// People who walk past the hotel during the day. The owner can invite them in while a room is free (see InviteSpot).
    /// Nobody strolls in the rain. The one who waits for it to stop is in ShelterSpot.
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

        private GuestActor stroller; // Null while nobody walks past.

        private HotelGame Game => director.Game;

        private bool IsQuietStreet => !Game.IsOpen || Game.IsSkipping || Game.IsRaining || Game.Clock.MinuteOfDay < FirstWalk || Game.Clock.MinuteOfDay >= LastWalk;

        private IEnumerator Start()
        {
            Game.RainStarted += HurryOn;
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(ShortestGap, LongestGap) + (Game.CanInvite ? 0f : GapWithoutRoom));
                if (!IsQuietStreet) yield return WalkPast();
            }
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.RainStarted -= HurryOn;
        }

        private void HurryOn()
        {
            if (stroller != null) stroller.Hurry();
        }

        private IEnumerator WalkPast()
        {
            int from = Random.Range(0, ends.Length);
            GuestActor actor = director.TakeActor(null);
            var invitation = actor.GetComponent<InviteSpot>();
            invitation.StartWalk();
            actor.Appear(ends[from]);
            actor.Stroll(StrollSpeed);
            stroller = actor;
            yield return actor.WalkTo(ends[(from + 1) % ends.Length], () => !invitation.IsAccepted);
            stroller = null;
            // Someone who comes along is a guest now, and the director takes over the body.
            if (!invitation.IsAccepted) actor.EndVisit();
            invitation.EndWalk();
        }
    }
}

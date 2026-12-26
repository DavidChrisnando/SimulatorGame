using System.Collections;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Sari's body. It only follows what the rules say she is doing, and the rules never wait for it. So while the time
    /// runs fast she can still be walking when a room is already clean.
    /// </summary>
    public sealed class CleanerView : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private GuestActor body;
        [Tooltip("Where she comes from in the morning and goes in the afternoon.")]
        [SerializeField] private Transform home;
        [Tooltip("Where she waits until a room needs cleaning.")]
        [SerializeField] private Transform waitingPlace;
        [Tooltip("In front of Kamar 1, Kamar 2 and so on, a little beside the door.")]
        [SerializeField] private Transform[] roomPlaces;
        [Tooltip("Kamar 1, Kamar 2 and so on. She goes inside to clean them.")]
        [SerializeField] private Transform[] rooms = new Transform[0];
        [Tooltip("Beside the piles of leaves, in the same order.")]
        [SerializeField] private Transform[] leafPlaces = new Transform[0];

        private const float LeastSecondsInside = 7f;

        // Where she stands now, or null on the way and at home.
        private Transform reached;
        private RoomSweeping sweeping; // She is inside a room, or null.
        private float staysUntil; // Once inside she sweeps for a while, also when the room is clean sooner.

        /// <summary>She stands in her corner, so the owner can talk to her.</summary>
        public bool IsWaiting => reached != null && reached == waitingPlace;

        private IEnumerator Start()
        {
            // The ground she walks on is ready after the first frames.
            yield return null;
            yield return null;
            reached = WantedPlace;
            bool isOut = reached != null;
            if (isOut) body.Appear(reached);

            while (true)
            {
                Transform next = WantedPlace;
                if (isOut ? next != null && next == reached : next == null)
                {
                    int room = reached != null ? System.Array.IndexOf(roomPlaces, reached) : -1;
                    if (room >= 0 && room < rooms.Length) CleanInside(rooms[room]);
                    else if (reached != null && System.Array.IndexOf(leafPlaces, reached) >= 0) Sweep();
                    yield return null;
                    continue;
                }
                StopSweeping();
                if (sweeping != null)
                {
                    while (Time.time < staysUntil)
                    {
                        sweeping.Work();
                        yield return null;
                    }
                    while (!sweeping.Leave(reached.position)) yield return null;
                    body.ReturnToGround();
                    sweeping = null;
                }
                if (!isOut) body.Appear(home);
                isOut = true;
                reached = null;
                // When something else needs her on the way, she turns around straight away.
                yield return body.WalkTo(next != null ? next : home, () => WantedPlace == next);
                if (WantedPlace != next) continue;
                reached = next;
                if (next != null) continue;
                body.Disappear();
                isOut = false;
            }
        }

        private void CleanInside(Transform room)
        {
            if (sweeping == null)
            {
                body.LeaveGround();
                staysUntil = Time.time + LeastSecondsInside;
                sweeping = new RoomSweeping(body.transform, room);
            }
            sweeping.Work();
        }

        private void Sweep()
        {
            WalkMotion motion = WalkMotion.Of(body);
            if (motion != null && motion.Playing != PersonMove.Sweep) motion.Play(PersonMove.Sweep);
        }

        private void StopSweeping()
        {
            WalkMotion motion = WalkMotion.Of(body);
            if (motion != null && motion.Playing == PersonMove.Sweep) motion.Stop();
        }

        /// <summary>Null while she is at home.</summary>
        private Transform WantedPlace
        {
            get
            {
                HotelGame game = director.Game;
                int minute = game.Clock.MinuteOfDay;
                if (game.Level < LevelGoal.CleanerLevel || minute < Cleaner.StartsWork || minute >= Cleaner.EndsWork) return null;
                if (game.IsCleanerCleaning) return roomPlaces[game.Cleaner.RoomNumber - 1];
                int pile = game.PileOfCleaner;
                if (pile >= 0 && pile < leafPlaces.Length) return leafPlaces[pile];
                // Before she is hired, she waits for an answer, and goes home after a no. Afterwards she only comes on the days she is paid for.
                return game.IsCleanerAtWork || game.IsCleanerLookingForWork ? waitingPlace : null;
            }
        }
    }
}

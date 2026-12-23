using System.Collections;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// What guests do between moving in and leaving: sleep, walk around in the room, go to the toilet, get some air, have a
    /// coffee at the warung, or go into town. It changes no rules. While the time runs fast everyone stays in.
    /// </summary>
    public sealed class GuestLife : MonoBehaviour
    {
        // On the clock of the game.
        private const int WakesUp = 6 * 60;
        private const int LastOuting = 21 * 60;
        private const int GoesToBed = 22 * 60;
        private const int LastTrip = 15 * 60;
        private const int NapMinutes = 100;
        private const int MinutesNeeded = 40;
        private const int ShortestTrip = 90;
        private const int LongestTrip = 200;

        // Real seconds.
        private const float ShortestTimeIn = 12f;
        private const float LongestTimeIn = 28f;
        private const float SecondsInToilet = 6f;
        private const float ShortestBreak = 8f;
        private const float LongestBreak = 16f;

        private const float ToiletChance = 0.4f;
        private const float TripChance = 0.3f;
        private const float SpeakingChance = 0.4f;

        [SerializeField] private HotelDirector director;
        [Tooltip("The guest inside Kamar 1, Kamar 2 and so on.")]
        [SerializeField] private RoomGuest[] insides;
        [Tooltip("In front of the doors, in the same order.")]
        [SerializeField] private Transform[] doors;
        [SerializeField] private Transform toiletDoor;
        [Tooltip("Where someone stands to get some air.")]
        [SerializeField] private Transform[] airPlaces;
        [SerializeField] private Transform warung;
        [Tooltip("The end of the street, on the way into town.")]
        [SerializeField] private Transform town;

        private bool isToiletTaken;

        private HotelGame Game => director.Game;

        /// <summary>Goes on until the stay is over. Afterwards the body is visible only if the guest was outside.</summary>
        public IEnumerator Live(Guest guest, GuestActor actor)
        {
            RoomGuest inside = insides[guest.Room.Number - 1];
            while (IsStaying(guest))
            {
                bool sleeps = IsAsleep(guest);
                if (sleeps) inside.Sleep();
                else inside.WakeUp(actor.Shirt);
                float inUntil = Time.time + Random.Range(ShortestTimeIn, LongestTimeIn);
                yield return new WaitUntil(() => !IsStaying(guest) || IsAsleep(guest) != sleeps || (!sleeps && Time.time > inUntil && CanGoOut(guest)));
                if (!IsStaying(guest) || sleeps || IsAsleep(guest)) continue;

                inside.Hide();
                yield return GoOut(guest, actor);
                if (IsStaying(guest)) actor.Disappear(); // Back in the room.
            }
            inside.Hide();
        }

        private static bool IsStaying(Guest guest) => guest.State == GuestState.Staying;

        private bool StaysOut(Guest guest) => IsStaying(guest) && !Game.IsSkipping;

        /// <summary>Everyone sleeps at night. Someone who came to rest for a few hours sleeps first.</summary>
        private bool IsAsleep(Guest guest)
        {
            int minute = Game.Clock.MinuteOfDay;
            if (minute >= GoesToBed || minute < WakesUp) return true;
            return guest.Stay.length == StayLength.Rest && Game.Clock.Minute < guest.Stay.paidAt + NapMinutes;
        }

        private bool CanGoOut(Guest guest)
        {
            Stay stay = guest.Stay;
            long soon = Game.Clock.Minute + MinutesNeeded;
            // The towel is handed over at the door, so the guest has to be in.
            bool needsTowel = stay.towelAskedAt > 0 && stay.towelGivenAt == 0 && soon >= stay.towelAskedAt;
            return !Game.IsSkipping && Game.Clock.MinuteOfDay < LastOuting && soon < stay.checkOutAt && !needsTowel;
        }

        private IEnumerator GoOut(Guest guest, GuestActor actor)
        {
            Transform door = doors[guest.Room.Number - 1];
            actor.Appear(door);
            bool canTravel = HotelGame.NightsOf(guest.Stay.length) > 1 && guest.Stay.towelAskedAt < Game.Clock.Minute
                && Game.Clock.MinuteOfDay < LastTrip && Game.Clock.Minute + LongestTrip * 2 < guest.Stay.checkOutAt;
            if (canTravel && Random.value < TripChance) yield return GoIntoTown(guest, actor);
            else if (Random.value < ToiletChance && !isToiletTaken && Game.Toilet.Problem == ToiletProblem.None) yield return UseToilet(guest, actor);
            else yield return TakeABreak(guest, actor);
            if (StaysOut(guest)) yield return actor.WalkTo(door, () => StaysOut(guest));
        }

        private IEnumerator UseToilet(Guest guest, GuestActor actor)
        {
            isToiletTaken = true;
            yield return actor.WalkTo(toiletDoor, () => StaysOut(guest));
            if (StaysOut(guest))
            {
                actor.Disappear();
                yield return Wait(SecondsInToilet, guest);
                actor.Appear(toiletDoor);
            }
            isToiletTaken = false;
        }

        private IEnumerator TakeABreak(Guest guest, GuestActor actor)
        {
            int choice = Random.Range(0, airPlaces.Length + 1);
            bool goesToWarung = choice == airPlaces.Length;
            SaySometimes(guest, goesToWarung ? "say.out_warung" : "say.out_air");
            yield return actor.WalkTo(goesToWarung ? warung : airPlaces[choice], () => StaysOut(guest));
            yield return Wait(Random.Range(ShortestBreak, LongestBreak), guest);
        }

        private IEnumerator GoIntoTown(Guest guest, GuestActor actor)
        {
            SaySometimes(guest, "say.out_town");
            yield return actor.WalkTo(town, () => StaysOut(guest));
            if (!StaysOut(guest)) yield break;
            actor.Disappear();
            long backAt = Game.Clock.Minute + Random.Range(ShortestTrip, LongestTrip);
            yield return new WaitUntil(() => !StaysOut(guest) || Game.Clock.Minute >= backAt);
            actor.Appear(town);
        }

        private IEnumerator Wait(float seconds, Guest guest)
        {
            float until = Time.time + seconds;
            yield return new WaitUntil(() => !StaysOut(guest) || Time.time > until);
        }

        /// <summary>Nobody talks during the first stay, because the player still reads the hints.</summary>
        private void SaySometimes(Guest guest, string id)
        {
            if (Game.Stays.Count > 1 && Random.value < SpeakingChance) director.Say(guest, id);
        }
    }
}

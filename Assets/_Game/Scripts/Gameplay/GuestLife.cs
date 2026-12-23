using System.Collections;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// What guests do between moving in and leaving. Mostly they sleep. In between they are awake in the room for a moment, and
    /// may go to the toilet, get some air, have a coffee at the warung, or go into town. It changes no rules. While the time
    /// runs fast everyone stays in.
    /// </summary>
    public sealed class GuestLife : MonoBehaviour
    {
        // On the clock of the game.
        private const int WakesUp = 6 * 60;
        private const int LastOuting = 21 * 60;
        private const int GoesToBed = 22 * 60;
        private const int LastTrip = 15 * 60;
        private const int UsualSleep = 150;
        private const int TiredSleep = 300;
        private const int MinutesToGetUp = 20;
        private const int ShortestNap = 120;
        private const int LongestNap = 200;
        private const int ShortestTimeAwake = 16;
        private const int LongestTimeAwake = 30;
        private const int MinutesNeeded = 40;
        private const int ShortestTrip = 90;
        private const int LongestTrip = 200;

        // Real seconds.
        private const float SecondsInToilet = 6f;
        private const float ShortestBreak = 8f;
        private const float LongestBreak = 16f;

        private const float ToiletChance = 0.4f;
        private const float TripChance = 0.3f;
        private const float OutingChance = 0.5f; // The first time awake is always followed by one.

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
            RoomGuest inside = InsideOf(guest);
            long sleepsUntil = guest.Stay.paidAt + FirstSleep(guest);
            bool wasOut = false;
            bool HasMoved() => inside != InsideOf(guest); // The player gave this guest another room.
            bool IsAsleep() => IsNight || (Game.Clock.Minute < sleepsUntil && !NeedsOwner(guest));
            while (IsStaying(guest))
            {
                if (HasMoved())
                {
                    if (!actor.IsVisible) actor.Appear(doors[System.Array.IndexOf(insides, inside)]);
                    inside.Hide();
                    inside = InsideOf(guest);
                    yield return actor.WalkTo(DoorOf(guest), () => IsStaying(guest));
                    if (!IsStaying(guest)) break;
                    actor.Disappear();
                    continue;
                }
                if (IsAsleep())
                {
                    inside.Sleep();
                    yield return new WaitUntil(() => !IsStaying(guest) || HasMoved() || !IsAsleep());
                    continue;
                }

                inside.WakeUp(actor.Shirt);
                long awakeUntil = Game.Clock.Minute + Random.Range(ShortestTimeAwake, LongestTimeAwake);
                yield return new WaitUntil(() => !IsStaying(guest) || HasMoved() || IsNight || (Game.Clock.Minute >= awakeUntil && !NeedsOwner(guest)));
                // Someone who only got up for a towel or a repair goes back to bed.
                if (!IsStaying(guest) || HasMoved() || IsNight || Game.Clock.Minute < sleepsUntil) continue;

                if (CanGoOut(guest) && (!wasOut || Random.value < OutingChance))
                {
                    wasOut = true;
                    yield return GoOut(guest, actor, inside);
                    if (IsStaying(guest) && !HasMoved()) actor.Disappear(); // Back in the room.
                }
                sleepsUntil = Game.Clock.Minute + Random.Range(ShortestNap, LongestNap);
            }
            inside.Hide();
        }

        private RoomGuest InsideOf(Guest guest) => insides[guest.Room.Number - 1];

        private Transform DoorOf(Guest guest) => doors[guest.Room.Number - 1];

        private bool IsNight => Game.Clock.MinuteOfDay >= GoesToBed || Game.Clock.MinuteOfDay < WakesUp;

        /// <summary>Everyone goes to bed first. People who came to rest sleep until shortly before they leave.</summary>
        private static int FirstSleep(Guest guest)
        {
            Stay stay = guest.Stay;
            if (stay.length == StayLength.Rest) return (int)(stay.checkOutAt - stay.paidAt) - MinutesToGetUp;
            return guest.IsTired ? TiredSleep : UsualSleep;
        }

        /// <summary>Someone who just asked for a towel or complained about the heat isn't asleep.</summary>
        private bool NeedsOwner(Guest guest) => Game.IsWaitingForTowel(guest) || Game.IsFanBroken(guest.Room);

        private static bool IsStaying(Guest guest) => guest.State == GuestState.Staying;

        private bool StaysOut(Guest guest) => IsStaying(guest) && !Game.IsSkipping;

        private bool CanGoOut(Guest guest)
        {
            Stay stay = guest.Stay;
            long soon = Game.Clock.Minute + MinutesNeeded;
            // The towel is handed over at the door, so the guest has to be in.
            bool needsTowel = stay.towelAskedAt > 0 && stay.towelGivenAt == 0 && soon >= stay.towelAskedAt;
            return !Game.IsSkipping && Game.Clock.MinuteOfDay < LastOuting && soon < stay.checkOutAt && !needsTowel;
        }

        private IEnumerator GoOut(Guest guest, GuestActor actor, RoomGuest inside)
        {
            actor.Appear(DoorOf(guest));
            bool canTravel = HotelGame.NightsOf(guest.Stay.length) > 1 && guest.Stay.towelAskedAt < Game.Clock.Minute
                && Game.Clock.MinuteOfDay < LastTrip && Game.Clock.Minute + LongestTrip * 2 < guest.Stay.checkOutAt;
            if (canTravel && Random.value < TripChance) yield return GoIntoTown(guest, actor, inside);
            else if (!guest.Stay.hadBathroom && Random.value < ToiletChance && !isToiletTaken && Game.Toilet.Problem == ToiletProblem.None) yield return UseToilet(guest, actor, inside);
            else yield return TakeABreak(guest, actor, inside);
            if (StaysOut(guest)) yield return actor.WalkTo(DoorOf(guest), () => StaysOut(guest));
        }

        private IEnumerator UseToilet(Guest guest, GuestActor actor, RoomGuest inside)
        {
            inside.GoOut(Outing.Toilet);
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

        private IEnumerator TakeABreak(Guest guest, GuestActor actor, RoomGuest inside)
        {
            int choice = Random.Range(0, airPlaces.Length + 1);
            bool goesToWarung = choice == airPlaces.Length;
            inside.GoOut(goesToWarung ? Outing.Warung : Outing.Air);
            SayWhere(guest, goesToWarung ? "say.out_warung" : "say.out_air");
            yield return actor.WalkTo(goesToWarung ? warung : airPlaces[choice], () => StaysOut(guest));
            yield return Wait(Random.Range(ShortestBreak, LongestBreak), guest);
        }

        private IEnumerator GoIntoTown(Guest guest, GuestActor actor, RoomGuest inside)
        {
            inside.GoOut(Outing.Town);
            SayWhere(guest, "say.out_town");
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
        private void SayWhere(Guest guest, string id)
        {
            if (Game.Stays.Count > 1) director.Say(guest, id);
        }
    }
}

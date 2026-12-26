using System.Collections;
using System.Collections.Generic;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// What guests do between moving in and leaving. Mostly they sleep. In between they are awake in the room for a moment. Unless the
    /// room has a bathroom, the first way outside after their rest, and on every new day, leads to the shared one. Later they may go
    /// there again, get some air, have a coffee at the warung, or go into town. Someone who would like tea in the evening always comes
    /// outside for it. It changes no rules. While the time runs fast everyone stays in.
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
        private const float SecondsInShower = 9f;
        private const float SecondsAtSink = 3f;
        private const float WaitsAtDoor = 20f; // While the owner is in the bathroom.
        private const float ShortestBreak = 8f;
        private const float LongestBreak = 16f;
        private const float SecondsAfterTea = 12f; // Long enough for a chat.

        // While they stand outside.
        private const float ShortestPause = 1.5f;
        private const float LongestPause = 3.5f;
        private const float MoveSeconds = 4.5f;
        private const float WaveSeconds = 2f;
        private const float SeesOwnerAt = 3.2f; // In metres.
        private static readonly PersonMove[] OutsideMoves = { PersonMove.Stretch, PersonMove.Sing, PersonMove.Drink, PersonMove.Stretch };

        private const float Shoulders = 1f; // In metres.

        private const float ToiletChance = 0.4f;
        private const float ShowerChance = 0.4f; // Of those who go to the bathroom.
        private const float TripChance = 0.3f;
        private const float OutingChance = 0.5f; // The first time awake is always followed by one.

        [SerializeField] private HotelDirector director;
        [Tooltip("The guest inside Kamar 1, Kamar 2 and so on.")]
        [SerializeField] private RoomGuest[] insides;
        [Tooltip("In front of the doors, in the same order.")]
        [SerializeField] private Transform[] doors;
        [SerializeField] private Transform toiletDoor;
        [Tooltip("In front of the sink. Empty for a closed building, where the guest is out of sight inside.")]
        [SerializeField] private Transform toiletInside;
        [Tooltip("Empty for a bathroom without working facilities.")]
        [SerializeField] private BathroomFixtures bathroom;
        [Tooltip("In front of the toilet, and under the shower.")]
        [SerializeField] private Transform toiletPlace;
        [SerializeField] private Transform showerPlace;
        [Tooltip("Where someone stands to get some air.")]
        [SerializeField] private Transform[] airPlaces;
        [SerializeField] private Transform warung;
        [Tooltip("The people in front of the gate, whom a guest can join.")]
        [SerializeField] private StreetGathering gathering;
        [Tooltip("The end of the street, on the way into town.")]
        [SerializeField] private Transform town;

        private readonly Dictionary<Guest, int> freshenedUpOn = new Dictionary<Guest, int>(); // The day of the last visit to the bathroom.
        private bool isToiletTaken;
        private Transform teaPlace; // Where someone waits for tea now, or null.

        private HotelGame Game => director.Game;

        /// <summary>Goes on until the stay is over. Afterwards the body is visible only if the guest was outside.</summary>
        public IEnumerator Live(Guest guest, GuestActor actor)
        {
            RoomGuest inside = InsideOf(guest);
            long sleepsUntil = guest.Stay.paidAt + FirstSleep(guest);
            bool wasOut = false;
            bool HasMoved() => inside != InsideOf(guest); // The player gave this guest another room.
            bool IsAsleep() => !ComesForTea(guest) && (IsNight || (Game.Clock.Minute < sleepsUntil && !NeedsOwner(guest)));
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
                    inside.Sleep(actor.Shirt);
                    yield return new WaitUntil(() => !IsStaying(guest) || HasMoved() || !IsAsleep());
                    continue;
                }

                inside.WakeUp(actor.Shirt);
                long awakeUntil = Game.Clock.Minute + Random.Range(ShortestTimeAwake, LongestTimeAwake);
                yield return new WaitUntil(() => !IsStaying(guest) || HasMoved() || IsNight || ComesForTea(guest)
                    || (Game.Clock.Minute >= awakeUntil && !NeedsOwner(guest) && !WaitsForToilet(guest)));
                // Someone who only got up for a towel or a repair goes back to bed.
                if (!IsStaying(guest) || HasMoved() || IsNight || (Game.Clock.Minute < sleepsUntil && !ComesForTea(guest))) continue;

                if (ComesForTea(guest) || (CanGoOut(guest) && (!wasOut || WantsToFreshenUp(guest) || Random.value < OutingChance)))
                {
                    wasOut = true;
                    yield return GoOut(guest, actor, inside);
                    if (IsStaying(guest) && !HasMoved()) actor.Disappear(); // Back in the room.
                }
                sleepsUntil = Game.Clock.Minute + Random.Range(ShortestNap, LongestNap);
            }
            freshenedUpOn.Remove(guest);
            inside.Hide();
        }

        private bool WantsToFreshenUp(Guest guest) => !guest.Stay.hadBathroom && (!freshenedUpOn.TryGetValue(guest, out int day) || day != Game.Clock.Day);

        /// <summary>Only one person at a time uses the bathroom. The others wait in their rooms.</summary>
        private bool WaitsForToilet(Guest guest) => isToiletTaken && WantsToFreshenUp(guest);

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

        private bool ComesForTea(Guest guest) => Game.GuestWantingTea == guest && !Game.IsSkipping;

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
            if (!ComesForTea(guest)) yield return GoSomewhere(guest, actor, inside);
            if (ComesForTea(guest)) yield return WaitForTea(guest, actor, inside); // Perhaps they were outside already.
            if (StaysOut(guest)) yield return actor.WalkTo(DoorOf(guest), () => StaysOut(guest));
        }

        private IEnumerator GoSomewhere(Guest guest, GuestActor actor, RoomGuest inside)
        {
            bool canTravel = HotelGame.NightsOf(guest.Stay.length) > 1 && guest.Stay.towelAskedAt < Game.Clock.Minute
                && Game.Clock.MinuteOfDay < LastTrip && Game.Clock.Minute + LongestTrip * 2 < guest.Stay.checkOutAt;
            bool canUseToilet = !guest.Stay.hadBathroom && !isToiletTaken && Game.Toilet.Problem == ToiletProblem.None;
            if (canUseToilet && WantsToFreshenUp(guest)) yield return UseToilet(guest, actor, inside);
            else if (gathering != null && gathering.CanGuestJoin)
            {
                inside.GoOut(Outing.Air);
                yield return gathering.Join(actor, () => StaysOut(guest) && !ComesForTea(guest));
            }
            else if (canTravel && Random.value < TripChance) yield return GoIntoTown(guest, actor, inside);
            else if (canUseToilet && Random.value < ToiletChance) yield return UseToilet(guest, actor, inside);
            else yield return TakeABreak(guest, actor, inside);
        }

        private IEnumerator UseToilet(Guest guest, GuestActor actor, RoomGuest inside)
        {
            inside.GoOut(Outing.Toilet);
            isToiletTaken = true;
            yield return actor.WalkTo(toiletDoor, () => StaysOut(guest));
            if (bathroom != null)
            {
                float until = Time.time + WaitsAtDoor;
                yield return new WaitUntil(() => !StaysOut(guest) || !bathroom.IsInside(director.OwnerPosition) || Time.time > until);
                if (StaysOut(guest) && bathroom.IsInside(director.OwnerPosition))
                {
                    isToiletTaken = false; // Tries again later.
                    yield break;
                }
            }
            if (StaysOut(guest) && bathroom != null)
            {
                bathroom.LetIn(actor.transform);
                if (Random.value < ShowerChance) yield return UseFixture(guest, actor, BathroomUse.Shower, showerPlace, SecondsInShower);
                else yield return UseFixture(guest, actor, BathroomUse.Toilet, toiletPlace, SecondsInToilet);
                yield return UseFixture(guest, actor, BathroomUse.Sink, toiletInside, SecondsAtSink);
                if (StaysOut(guest)) yield return actor.WalkTo(toiletDoor, () => StaysOut(guest));
                bathroom.LetIn(null);
            }
            else if (StaysOut(guest) && toiletInside != null)
            {
                yield return actor.WalkTo(toiletInside, () => StaysOut(guest));
                if (StaysOut(guest)) yield return Wait(SecondsInToilet, guest);
                if (StaysOut(guest)) yield return actor.WalkTo(toiletDoor, () => StaysOut(guest));
            }
            else if (StaysOut(guest))
            {
                actor.Disappear();
                yield return Wait(SecondsInToilet, guest);
                actor.Appear(toiletDoor);
            }
            isToiletTaken = false;
            if (StaysOut(guest)) freshenedUpOn[guest] = Game.Clock.Day; // Someone who was interrupted tries again later.
        }

        /// <summary>Waits first if the owner is using it.</summary>
        private IEnumerator UseFixture(Guest guest, GuestActor actor, BathroomUse use, Transform place, float seconds)
        {
            if (!StaysOut(guest)) yield break;
            yield return actor.WalkTo(place, () => StaysOut(guest));
            yield return new WaitUntil(() => !StaysOut(guest) || !bathroom.IsUsed(use));
            if (!StaysOut(guest)) yield break;
            bathroom.Use(use, seconds);
            if (use == BathroomUse.Toilet) actor.SitDown(bathroom.Seat);
            yield return Wait(seconds, guest);
            bathroom.Stop(use);
            actor.StandUp();
        }

        private IEnumerator TakeABreak(Guest guest, GuestActor actor, RoomGuest inside)
        {
            int choice = Random.Range(0, airPlaces.Length + 1);
            bool goesToWarung = choice == airPlaces.Length;
            // Two people can't stand in one place, and the one who wants tea waits there for long.
            if (!goesToWarung && airPlaces[choice] == teaPlace) choice = (choice + 1) % airPlaces.Length;
            inside.GoOut(goesToWarung ? Outing.Warung : Outing.Air);
            SayWhere(guest, goesToWarung ? "say.out_warung" : "say.out_air");
            yield return actor.WalkTo(goesToWarung ? warung : airPlaces[choice], () => StaysOut(guest));
            float until = Time.time + Random.Range(ShortestBreak, LongestBreak);
            yield return PassTimeOutside(actor, () => StaysOut(guest) && !ComesForTea(guest) && Time.time <= until);
        }

        /// <summary>Stretches, hums or drinks something now and then, and waves once when the owner comes by.</summary>
        private IEnumerator PassTimeOutside(GuestActor actor, System.Func<bool> goesOn)
        {
            WalkMotion body = WalkMotion.Of(actor);
            float nextMoveAt = Time.time + Random.Range(ShortestPause, LongestPause);
            bool hasWaved = false;
            while (goesOn())
            {
                if (body != null && !hasWaved && Vector3.Distance(actor.transform.position, director.OwnerPosition) < SeesOwnerAt)
                {
                    hasWaved = true;
                    actor.StandStill(0f, director.OwnerPosition); // Only turns to them.
                    body.Play(PersonMove.Wave, WaveSeconds);
                    nextMoveAt = Time.time + WaveSeconds + LongestPause;
                }
                else if (body != null && Time.time > nextMoveAt)
                {
                    body.Play(OutsideMoves[Random.Range(0, OutsideMoves.Length)], MoveSeconds);
                    nextMoveAt = Time.time + MoveSeconds + Random.Range(ShortestPause, LongestPause);
                }
                yield return null;
            }
            if (body != null) body.Stop();
        }

        /// <summary>Stands outside until the tea comes or it gets late, and a little longer. Someone who gets another room goes there first.</summary>
        private IEnumerator WaitForTea(Guest guest, GuestActor actor, RoomGuest inside)
        {
            Room room = guest.Room;
            bool GoesOn() => StaysOut(guest) && guest.Room == room;
            inside.GoOut(Outing.Air);
            teaPlace = FreeAirPlace(actor);
            yield return actor.WalkTo(teaPlace, GoesOn);
            yield return new WaitUntil(() => !GoesOn() || !ComesForTea(guest));
            float until = Time.time + SecondsAfterTea;
            WalkMotion body = WalkMotion.Of(actor);
            if (GoesOn() && guest.Stay.teaGivenAt > 0 && body != null) body.Play(PersonMove.Drink, SecondsAfterTea);
            yield return new WaitUntil(() => !GoesOn() || Time.time > until);
            teaPlace = null;
        }

        /// <summary>The first place where nobody else stands, or where this guest is already.</summary>
        private Transform FreeAirPlace(GuestActor actor)
        {
            foreach (Transform place in airPlaces)
            {
                if (Vector3.Distance(actor.transform.position, place.position) < Shoulders || !director.IsSomeoneNear(place.position, Shoulders)) return place;
            }
            return airPlaces[0];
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

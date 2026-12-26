using System;
using System.Collections;
using HotelJuragan.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// People from the street who come together in front of the gate, for the exercise on Sunday and the music on Friday. They set out
    /// in time to be there when it starts, do it until it is over, and walk on. They can't be invited. While Lewati runs they stay away.
    /// </summary>
    public sealed class StreetGathering : MonoBehaviour
    {
        private const float LongestDelay = 3f; // Seconds between the first and the last who sets out.
        private const float ShortestMove = 5f;
        private const float LongestMove = 9f;
        private const int MinutesToAnnounce = 5;

        [SerializeField] private HotelDirector director;
        [Tooltip("Both ends of the street, the same as in StreetLife.")]
        [SerializeField] private Transform[] ends;
        [SerializeField] private Transform[] exercisePlaces;
        [Tooltip("The first one is for the singer.")]
        [SerializeField] private Transform[] musicPlaces;
        [Tooltip("Where a guest of the hotel joins.")]
        [SerializeField] private Transform guestPlace;
        [SerializeField] private GameObject guitar;

        private int people; // Who is still outside, also on the way back.
        private GuestActor singer;
        private bool isGuestPlaceTaken;

        private HotelGame Game => director.Game;

        /// <summary>What the people do now. Nothing during Lewati.</summary>
        public Gathering Now => Game.IsSkipping ? Gathering.None : Game.GatheringNow;

        // The same, and also while people are on their way to it.
        private Gathering Ahead => Game.IsSkipping ? Gathering.None : Game.GatheringAhead;

        /// <summary>True as soon as someone does it.</summary>
        public bool HasStarted { get; private set; }

        private IEnumerator Start()
        {
            guitar.SetActive(false);
            // By then the walkable area knows everything that is built.
            yield return null;
            yield return null;
            bool isThereAlready = Ahead != Gathering.None; // In a saved game.
            while (true)
            {
                yield return new WaitUntil(() => Ahead != Gathering.None);
                Gathering gathering = Ahead;
                Transform[] places = gathering == Gathering.Music ? musicPlaces : exercisePlaces;
                StartCoroutine(Announce(gathering));
                int firstLook = Random.Range(0, GuestActor.FirstWoman);
                for (int i = 0; i < places.Length; i++)
                {
                    // Men and women by turns, and nobody looks like someone else.
                    int look = i % 2 * GuestActor.FirstWoman + (firstLook + i / 2) % GuestActor.FirstWoman;
                    StartCoroutine(Attend(gathering, places[i], i == 0, isThereAlready, look));
                }
                yield return new WaitUntil(() => people == 0); // They stay until it is over.
                HasStarted = false;
                isThereAlready = false;
            }
        }

        private IEnumerator Announce(Gathering gathering)
        {
            yield return new WaitUntil(() => Now == gathering || Ahead != gathering);
            if (Now != gathering) yield break; // Rain, or Lewati.
            int before = Game.Clock.MinuteOfDay - MinutesToAnnounce;
            // Somebody who loads the game or ends Lewati in the middle of it sees them already.
            if (gathering == Gathering.Exercise && before <= HotelGame.ExerciseStarts) director.Say(null, "gathering.exercise.start");
            if (gathering == Gathering.Music && before <= HotelGame.MusicStarts) director.Say(null, "gathering.music.start");
        }

        private IEnumerator Attend(Gathering gathering, Transform place, bool isFirst, bool isThereAlready, int look)
        {
            people++;
            bool GoesOn() => Ahead == gathering;
            if (!isThereAlready) yield return new WaitForSeconds(Random.Range(0f, LongestDelay));
            if (GoesOn())
            {
                Transform end = ends[Random.Range(0, ends.Length)];
                GuestActor actor = director.TakeActor(null);
                actor.DressAs(look);
                actor.Appear(isThereAlready ? place : end);
                bool sings = gathering == Gathering.Music && isFirst;
                if (sings) singer = actor;
                if (!isThereAlready) yield return actor.WalkTo(place, GoesOn);
                WalkMotion body = WalkMotion.Of(actor);
                yield return new WaitUntil(() => Now == gathering || !GoesOn()); // Everybody begins together.
                if (GoesOn()) HasStarted = true;
                bool claps = Random.value < 0.5f;
                while (GoesOn())
                {
                    PersonMove move = gathering == Gathering.Exercise ? PersonMove.Exercise : sings ? PersonMove.PlayGuitar : claps ? PersonMove.Clap : PersonMove.Dance;
                    claps = !claps;
                    float until = Time.time + Random.Range(ShortestMove, LongestMove);
                    while (GoesOn() && (gathering == Gathering.Exercise || sings || Time.time < until))
                    {
                        GoOnWith(body, move);
                        yield return null;
                    }
                }
                HasStarted = false;
                if (body != null) body.Stop();
                if (Game.IsRaining) actor.Hurry();
                yield return actor.WalkTo(end);
                if (sings) singer = null;
                actor.EndVisit();
            }
            people--;
        }

        /// <summary>Someone who walks past can push them a little. That looks like walking away and ends the movement, so they start again.</summary>
        private static void GoOnWith(WalkMotion body, PersonMove move)
        {
            if (body != null && body.Playing != move) body.Play(move);
        }

        /// <summary>The singer carries the guitar on the whole way.</summary>
        private void LateUpdate()
        {
            if (guitar.activeSelf != (singer != null)) guitar.SetActive(singer != null);
            if (singer != null) guitar.transform.SetPositionAndRotation(singer.transform.position, singer.transform.rotation);
        }

        /// <summary>One guest of the hotel can join as long as they like.</summary>
        public bool CanGuestJoin => HasStarted && Now != Gathering.None && !isGuestPlaceTaken;

        public IEnumerator Join(GuestActor guest, Func<bool> stillWanted)
        {
            isGuestPlaceTaken = true;
            Gathering gathering = Now;
            bool GoesOn() => Now == gathering && stillWanted();
            yield return guest.WalkTo(guestPlace, GoesOn);
            WalkMotion body = WalkMotion.Of(guest);
            while (GoesOn())
            {
                GoOnWith(body, gathering == Gathering.Exercise ? PersonMove.Exercise : PersonMove.Clap);
                yield return null;
            }
            if (body != null) body.Stop();
            isGuestPlaceTaken = false;
        }
    }
}

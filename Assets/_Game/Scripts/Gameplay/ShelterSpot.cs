using System.Collections;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The place under the roof where someone from the street waits for the rain to stop. The owner can greet them once, and
    /// perhaps they take a room. It looks at the yard.
    /// </summary>
    public sealed class ShelterSpot : ActionSpot
    {
        private const float AnswerSeconds = 2.5f;
        private const float SecondsToRead = 4f;

        [Tooltip("Both ends of the street, the same as in StreetLife.")]
        [SerializeField] private Transform[] ends;

        private GuestActor person; // Null while nobody stands here.
        private string answer = "";
        private float answerUntil;

        private HotelGame Game => director.Game;

        private IEnumerator Start()
        {
            // By then the walkable area knows everything that is built.
            yield return null;
            yield return null;
            bool isThereAlready = Game.HasShelteringStranger; // In a saved game.
            while (true)
            {
                yield return new WaitUntil(() => Game.HasShelteringStranger);
                yield return WaitHere(isThereAlready);
                isThereAlready = false;
            }
        }

        private IEnumerator WaitHere(bool isThereAlready)
        {
            Transform end = ends[Random.Range(0, ends.Length)];
            GuestActor actor = director.TakeActor(null);
            actor.Appear(isThereAlready ? transform : end);
            if (!isThereAlready)
            {
                actor.Hurry();
                yield return actor.WalkTo(transform, () => Game.HasShelteringStranger);
                actor.WalkNormally();
            }
            person = actor;
            yield return new WaitUntil(() => person == null || !Game.HasShelteringStranger);
            if (person == null)
            {
                // They are a guest now, and the director has the body. Nobody else comes in this rain.
                yield return new WaitUntil(() => !Game.HasShelteringStranger);
                yield break;
            }
            person = null;
            yield return actor.WalkTo(end);
            actor.EndVisit();
        }

        private bool CanTalk => person != null && Game.CanTalkToStranger;
        private bool IsAnswering => Time.time < answerUntil;

        protected override float Reach => 1.4f; // Not as far as the place where the owner cleans Kamar 1.

        public override string ActionLabel => CanTalk ? director.Texts.Get("action.shelter") : "";

        /// <summary>They wait for the owner right beside the door of Kamar 1, which always has something of its own to offer. Its card would also hide what they say.</summary>
        public override bool IsUrgent => CanTalk || IsAnswering;

        public override bool GivesWay => !CanTalk && !IsAnswering;

        public override string InfoTitle => person != null || IsAnswering ? director.Texts.Get("passerby.name") : "";

        public override string InfoBody => IsAnswering ? answer : director.Texts.Get("shelter.info");

        public override void Act()
        {
            if (!CanTalk) return;
            GuestActor actor = person;
            actor.StandStill(AnswerSeconds, director.OwnerPosition);
            bool comes = Game.TalkToStranger();
            // On the card and not with Say, because those words wait until the owner has left the door.
            answer = "\"" + director.Texts.Get(director.RandomLine(comes ? "shelter.yes" : "shelter.no")) + "\"";
            answerUntil = Time.time + SecondsToRead;
            if (!comes) return;
            person = null;
            director.Bring(actor);
        }
    }
}

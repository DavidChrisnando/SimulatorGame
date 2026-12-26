using System.Collections.Generic;
using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The bamboo daybed in the yard. The owner can sit or lie on it, or sing, dance and exercise beside it, for as long as the
    /// player likes. The clock goes on. People close by clap for a song or a dance.
    /// </summary>
    public sealed class RestSpot : ActionSpot
    {
        private const float HearsFrom = 6f; // Metres.
        private const float FirstApplause = 3f; // Seconds after the beginning.
        private const float ApplauseEvery = 9f;
        private const float ClapSeconds = 3.5f;
        private const float WordsEvery = 45f;
        private const float SecondsToRead = 10f;

        [Tooltip("The daybed itself. It comes together with the reception.")]
        [SerializeField] private GameObject bed;
        [Tooltip("Where the owner sits, on the ground below the edge.")]
        [SerializeField] private Transform seat;
        [Tooltip("Where the owner lies, as high as the bed.")]
        [SerializeField] private Transform pillow;
        [Tooltip("Free ground beside it, facing the street.")]
        [SerializeField] private Transform beside;

        private Moment moment;
        private bool isResting;
        private float applauseAt;
        private float wordsAt;
        private float triedAllUntil;

        private HotelGame Game => director.Game;

        /// <summary>What the owner does here now, or null.</summary>
        public Moment? Now => isResting ? moment : (Moment?)null;

        private void Start()
        {
            Game.Changed += Refresh;
            Game.TriedAllMoments += Remember;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director == null || director.Game == null) return;
            Game.Changed -= Refresh;
            Game.TriedAllMoments -= Remember;
        }

        private void Refresh() => bed.SetActive(Game.Rooms[0].IsBuilt);

        private void Remember() => triedAllUntil = Time.time + SecondsToRead;

        public void Begin(Moment chosen)
        {
            if (!Game.StartMoment(chosen)) return;
            Transform place = chosen == Moment.Sit ? seat : chosen == Moment.Sleep ? pillow : beside;
            director.Owner.Settle(place.position, place.rotation, beside.position);
            moment = chosen;
            isResting = true;
            applauseAt = Time.time + FirstApplause;
            Move();
        }

        private void Update()
        {
            if (!isResting) return;
            if (!director.Owner.IsSettled)
            {
                Finish();
                return;
            }
            Move();
            if ((moment != Moment.Sing && moment != Moment.Dance) || Time.time < applauseAt) return;
            applauseAt = Time.time + ApplauseEvery;
            Applaud();
        }

        private void Finish()
        {
            isResting = false;
            WalkMotion body = WalkMotion.Of(director.Owner);
            if (body != null) body.Stop();
            director.Owner.StandUp();
        }

        /// <summary>Again in each frame, because getting onto the bed can look like walking away.</summary>
        private void Move()
        {
            WalkMotion body = WalkMotion.Of(director.Owner);
            PersonMove move = MoveFor(moment);
            if (body != null && body.Playing != move) body.Play(move);
        }

        private static PersonMove MoveFor(Moment moment)
        {
            switch (moment)
            {
                case Moment.Sit: return PersonMove.Sit;
                case Moment.Sleep: return PersonMove.Sleep;
                case Moment.Sing: return PersonMove.Sing;
                case Moment.Dance: return PersonMove.Dance;
                default: return PersonMove.Exercise;
            }
        }

        private void Applaud()
        {
            List<GuestActor> people = director.PeopleNear(transform.position, HearsFrom);
            Guest speaker = null;
            foreach (GuestActor person in people)
            {
                WalkMotion body = WalkMotion.Of(person);
                Guest guest = person.GetComponent<ChatSpot>().Guest;
                // Someone who comes for a room, sits, or does something else already isn't disturbed.
                if (guest == null || guest.State != GuestState.Staying || body == null || body.Style == WalkStyle.Sits || !IsFree(body.Playing)) continue;
                person.StandStill(ClapSeconds, director.OwnerPosition);
                body.Play(PersonMove.Clap, ClapSeconds);
                speaker = guest;
            }
            if (speaker == null || Time.time < wordsAt) return;
            wordsAt = Time.time + WordsEvery;
            director.Say(speaker, director.RandomLine(moment == Moment.Sing ? "say.heard_song" : "say.saw_dance"));
        }

        /// <summary>Looking around and stretching are only pastimes.</summary>
        private static bool IsFree(PersonMove move) => move == PersonMove.None || move == PersonMove.LookAround || move == PersonMove.Stretch;

        protected override float Reach => 1.3f;

        /// <summary>Everything else in reach is more important.</summary>
        public override bool GivesWay => true;

        /// <summary>The daybed is still there later, and the cat isn't.</summary>
        public override bool WaitsForCompany => !isResting;

        public override string ActionLabel => !Game.IsOpen ? "" : director.Texts.Get(isResting ? "action.rest_end" : "action.rest");

        public override string InfoTitle => Game.IsOpen ? director.Texts.Get("rest.title") : "";

        public override string InfoBody => director.Texts.Get(Time.time < triedAllUntil ? "rest.tried_all" : isResting ? "rest.now." + ((int)moment + 1) : "rest.body");

        public override void Act()
        {
            if (isResting) Finish();
            else director.ChooseMoment(this);
        }
    }
}

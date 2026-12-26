using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The place in front of the gate where the owner can join the people of the street. Walking away ends it.</summary>
    public sealed class GatheringSpot : ActionSpot
    {
        [SerializeField] private StreetGathering gathering;

        private Gathering joined;

        private Gathering Now => gathering.HasStarted ? gathering.Now : Gathering.None;

        private static PersonMove MoveFor(Gathering kind) => kind == Gathering.Music ? PersonMove.Dance : PersonMove.Exercise;

        private WalkMotion Owner => WalkMotion.Of(director.Owner);

        private bool HasJoined => joined != Gathering.None && Owner != null && Owner.Playing == MoveFor(joined);

        private void Update()
        {
            if (joined == Gathering.None || joined == Now) return;
            if (HasJoined) Owner.Stop();
            joined = Gathering.None;
        }

        protected override float Reach => 2.3f;

        /// <summary>A sweet extra, like the cat. Everything else in reach is more important.</summary>
        public override bool GivesWay => true;

        public override string ActionLabel => Now == Gathering.None || HasJoined ? "" : director.Texts.Get(Now == Gathering.Music ? "action.join_music" : "action.join_exercise");

        public override string InfoTitle => Words("title");

        public override string InfoBody => Words("body");

        private string Words(string part) => Now == Gathering.None ? "" : director.Texts.Get((Now == Gathering.Music ? "gathering.music." : "gathering.exercise.") + part);

        public override void Act()
        {
            if (Now == Gathering.None) return;
            joined = Now;
            if (Owner != null) Owner.Play(MoveFor(joined));
            if (director.Game.JoinGathering()) director.Say(null, director.RandomLine(joined == Gathering.Music ? "gathering.music.joined" : "gathering.exercise.joined"));
        }
    }
}

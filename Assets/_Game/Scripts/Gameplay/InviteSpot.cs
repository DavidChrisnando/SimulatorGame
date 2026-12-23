using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Someone in the street who can be asked, once, if they want a room.</summary>
    [RequireComponent(typeof(GuestActor))]
    public sealed class InviteSpot : ActionSpot
    {
        private const float AnswerSeconds = 2.5f;

        private bool walksPast;
        private bool wasAsked;

        public bool IsAccepted { get; private set; }

        public void StartWalk()
        {
            walksPast = true;
            wasAsked = IsAccepted = false;
        }

        public void EndWalk() => walksPast = false;

        public override string ActionLabel => walksPast && !wasAsked && director.Game.CanInvite ? director.Texts.Get("action.invite") : "";

        public override void Act()
        {
            var actor = GetComponent<GuestActor>();
            wasAsked = true;
            actor.StandStill(AnswerSeconds, director.OwnerPosition);
            IsAccepted = director.Game.Invite();
            if (IsAccepted) director.Bring(actor);
            director.Say(null, director.RandomLine(IsAccepted ? "passerby.yes" : "passerby.no"));
        }
    }
}

using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Someone in the street who can be asked, once, if they want a room.</summary>
    [RequireComponent(typeof(GuestActor))]
    public sealed class InviteSpot : ActionSpot
    {
        private const float AnswerSeconds = 2.5f;
        private const float NoticesOwnerAt = 5f; // In metres.
        private const float WaitSeconds = 6f;

        private bool walksPast;
        private bool wasAsked;
        private bool hasWaited;

        public bool IsAccepted { get; private set; }

        public void StartWalk()
        {
            walksPast = true;
            wasAsked = hasWaited = IsAccepted = false;
        }

        public void EndWalk() => walksPast = false;

        private bool CanBeAsked => walksPast && !wasAsked && director.Game.CanInvite;

        /// <summary>Someone who sees the owner close by stops for a moment, once, so the owner has time to come and ask.</summary>
        private void Update()
        {
            if (!CanBeAsked || hasWaited || Vector3.Distance(transform.position, director.OwnerPosition) > NoticesOwnerAt) return;
            hasWaited = true;
            GetComponent<GuestActor>().StandStill(WaitSeconds, director.OwnerPosition);
        }

        public override string ActionLabel => CanBeAsked ? director.Texts.Get("action.invite") : "";

        public override void Act()
        {
            var actor = GetComponent<GuestActor>();
            wasAsked = true;
            actor.StandStill(AnswerSeconds, director.OwnerPosition);
            bool isSent = director.Game.WillPakRtSendGuest;
            IsAccepted = director.Game.Invite();
            if (IsAccepted)
            {
                actor.WalkNormally();
                director.Bring(actor);
            }
            director.Say(null, IsAccepted && isSent ? director.Texts.Get("favour.sent") : director.RandomLine(IsAccepted ? "passerby.yes" : "passerby.no"));
        }
    }
}

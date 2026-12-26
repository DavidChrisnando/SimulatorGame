using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// A guest who is outside for a moment. The owner can have a short chat with each guest once in a stay, and give tea to
    /// someone who asked for it.
    /// </summary>
    [RequireComponent(typeof(GuestActor))]
    public sealed class ChatSpot : ActionSpot
    {
        private const float ChatSeconds = 3.5f;

        private float thanksUntil;

        /// <summary>Whose body this is now, or null.</summary>
        public Guest Guest { get; set; }

        private bool WantsTea => Guest != null && director.Game.GuestWantingTea == Guest;
        // A second tap right after the tea would hide the thanks.
        private bool CanChat => Guest != null && Time.time >= thanksUntil && director.Game.CanChatWith(Guest);

        public override string ActionLabel => WantsTea ? director.Texts.Get("action.tea") : CanChat ? director.Texts.Get("action.chat") : "";
        public override string InfoTitle => WantsTea || CanChat ? director.Texts.GuestName(Guest.Number) : "";

        public override bool IsUrgent => WantsTea;

        public override bool IsCompany => CanChat;

        public override string InfoBody
        {
            get
            {
                if (WantsTea) return director.Texts.Get("chat.tea", Guest.Room.Number);
                if (!CanChat) return "";
                long until = Guest.Stay.checkOutAt;
                return director.Texts.Get("chat.guest", Guest.Room.Number, director.Texts.DayName(GameClock.DayOf(until)), GameClock.FormatTime(until));
            }
        }

        public override void Act()
        {
            if (director.Game.GiveTea(Guest))
            {
                GetComponent<GuestActor>().StandStill(ChatSeconds, director.OwnerPosition);
                thanksUntil = Time.time + ChatSeconds;
                WalkMotion body = WalkMotion.Of(this);
                if (body != null) body.Play(PersonMove.Drink, ChatSeconds);
                director.Say(Guest, director.RandomLine("say.tea_thanks"));
                return;
            }
            string story = NextStory();
            Complaint complaint = director.Game.ChatWith(Guest);
            GetComponent<GuestActor>().StandStill(ChatSeconds, director.OwnerPosition);
            if (director.Texts.Has(story) && Guest.Stay.toldStory) director.Say(Guest, story);
            else if (complaint == Complaint.None) director.Say(Guest, director.RandomLine("say.chat"));
            else director.Say(Guest, "say.chat_but", director.Texts.Get("review.complaint." + (int)complaint));
        }

        /// <summary>The next part of this guest's story, which goes on each time someone with this name stays again.</summary>
        private string NextStory()
        {
            GameTexts texts = director.Texts;
            int name = texts.NameNumber(Guest.Number);
            return $"story.{name}.{director.Game.StoryPartsFrom(number => texts.NameNumber(number) == name) + 1}";
        }
    }
}

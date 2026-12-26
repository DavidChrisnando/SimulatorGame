using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>A guest who is outside for a moment. The owner can have a short chat with each guest once in a stay.</summary>
    [RequireComponent(typeof(GuestActor))]
    public sealed class ChatSpot : ActionSpot
    {
        private const float ChatSeconds = 3.5f;

        /// <summary>Whose body this is now, or null.</summary>
        public Guest Guest { get; set; }

        private bool CanChat => Guest != null && director.Game.CanChatWith(Guest);

        public override string ActionLabel => CanChat ? director.Texts.Get("action.chat") : "";
        public override string InfoTitle => CanChat ? director.Texts.GuestName(Guest.Number) : "";

        public override string InfoBody
        {
            get
            {
                if (!CanChat) return "";
                long until = Guest.Stay.checkOutAt;
                return director.Texts.Get("chat.guest", Guest.Room.Number, director.Texts.DayName(GameClock.DayOf(until)), GameClock.FormatTime(until));
            }
        }

        public override void Act()
        {
            string story = NextStory();
            Complaint complaint = director.Game.ChatWith(Guest);
            GetComponent<GuestActor>().StandStill(ChatSeconds, director.OwnerPosition);
            // Every guest in a simple room minds the thin mattress a little. That doesn't stop anyone from telling their story.
            if (director.Texts.Has(story) && (complaint == Complaint.None || complaint == Complaint.ThinMattress)) director.Say(Guest, story);
            else if (complaint == Complaint.None) director.Say(Guest, director.RandomLine("say.chat"));
            else director.Say(Guest, "say.chat_but", director.Texts.Get("review.complaint." + (int)complaint));
        }

        /// <summary>The next part of this guest's story, which goes on each time someone with this name stays again.</summary>
        private string NextStory()
        {
            GameTexts texts = director.Texts;
            int name = texts.NameNumber(Guest.Number);
            return $"story.{name}.{director.Game.ChatsWith(number => texts.NameNumber(number) == name) + 1}";
        }
    }
}

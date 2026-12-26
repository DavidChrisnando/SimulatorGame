using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>In front of Bu Sri's counter, where the owner can talk to her while the warung is open.</summary>
    public sealed class WarungSpot : ActionSpot
    {
        [SerializeField] private GameObject buSri;

        private void Update()
        {
            int minute = director.Game.Clock.MinuteOfDay;
            bool isThere = minute >= HotelGame.WarungOpens && minute < HotelGame.WarungCloses;
            if (buSri.activeSelf != isThere) buSri.SetActive(isThere);
        }

        public override string ActionLabel => director.Game.IsWarungOpen ? director.Texts.Get("action.talk") : "";
        public override void Act() => director.TalkToBuSri();
        public override string InfoTitle => director.Texts.Get("warung.title");

        public override string InfoBody => director.Texts.Get(!director.Game.IsWarungOpen ? "warung.hours"
            : director.Game.CanTalkAboutQuest(QuestGiver.BuSri) ? "quest.busri.info"
            : director.Game.CanTakeOrder ? "warung.has_orders" : "warung.sells");
    }
}

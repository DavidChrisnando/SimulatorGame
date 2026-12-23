using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>At the foot of the stairs, where the player pays for each step of the second floor.</summary>
    public sealed class UpstairsSpot : ActionSpot
    {
        private HotelGame Game => director.Game;

        public override string ActionLabel => Game.IsUpstairsForSale ? director.Texts.Get("action.build") : "";

        public override bool CanAct => Game.CanBuildUpstairs;

        public override bool IsPurchase => true;

        public override void Act() => director.BuildUpstairs();

        public override string InfoTitle => Game.IsUpstairsOffered || Game.IsUpstairsBeingBuilt ? director.Texts.Get("floor.name") : "";

        public override string InfoBody
        {
            get
            {
                GameTexts texts = director.Texts;
                if (Game.IsUpstairsBeingBuilt) return texts.Get("room.building");
                if (!Game.IsLikedEnoughForUpstairs) return texts.Get("floor.not_liked", GameTexts.OneDecimal(Game.RatingNeededForUpstairs), GameTexts.OneDecimal(Game.Rating));
                long missing = Game.UpstairsCost - Game.Wallet.Balance;
                string cost = Rupiah.Format(Game.UpstairsCost);
                string step = texts.Get("room.stage", Game.UpstairsStagesPaid + 1, Game.UpstairsStageCount, texts.Get("floor.stage." + (Game.UpstairsStagesPaid + 1)));
                return step + "\n" + (missing > 0 ? texts.Get("floor.price_short", cost, Rupiah.Format(missing)) : texts.Get("floor.price", cost));
            }
        }
    }
}

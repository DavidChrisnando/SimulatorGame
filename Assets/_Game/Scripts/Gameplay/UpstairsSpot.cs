using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Where the player pays for the second floor: at the foot of the stairs, and later at the end of the gallery for the longer floor.</summary>
    public sealed class UpstairsSpot : ActionSpot
    {
        [Tooltip("0 at the foot of the stairs, and 1 at the end of the gallery.")]
        [SerializeField] private int part;

        private HotelGame Game => director.Game;

        // While the workers are busy, the step they work on is already counted.
        private bool IsLongFloor => Game.UpstairsStagesPaid - (Game.IsUpstairsBeingBuilt ? 1 : 0) >= Game.UpstairsStepsToFloor;
        private bool IsHere => IsLongFloor == (part == 1);

        public override string ActionLabel => IsHere && Game.IsUpstairsForSale ? director.Texts.Get("action.build") : "";

        public override bool CanAct => IsHere && Game.CanBuildUpstairs;

        public override bool IsPurchase => true;

        public override void Act() => director.BuildUpstairs();

        public override string InfoTitle => IsHere && (Game.IsUpstairsOffered || Game.IsUpstairsBeingBuilt) ? director.Texts.Get(part == 1 ? "floor.name_long" : "floor.name") : "";

        public override string InfoBody
        {
            get
            {
                GameTexts texts = director.Texts;
                if (Game.IsUpstairsBeingBuilt) return texts.Get("room.building");
                if (!Game.IsLikedEnoughForUpstairs) return texts.Get("floor.not_liked", GameTexts.OneDecimal(Game.RatingNeededForUpstairs), GameTexts.OneDecimal(Game.Rating));
                long missing = Game.UpstairsCost - Game.Wallet.Balance;
                string cost = Rupiah.Format(Game.UpstairsCost);
                string stage = texts.Get("floor.stage." + (Game.UpstairsStagesPaid + 1));
                string step = part == 1 ? texts.Get("floor.long_offer") : texts.Get("room.stage", Game.UpstairsStagesPaid + 1, Game.UpstairsStepsToFloor, stage);
                return step + "\n" + (missing > 0 ? texts.Get("floor.price_short", cost, Rupiah.Format(missing)) : texts.Get("floor.price", cost));
            }
        }
    }
}

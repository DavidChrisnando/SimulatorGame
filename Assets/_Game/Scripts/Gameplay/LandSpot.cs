using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>At the fence beside Kamar 3: buying the land behind it, with a sign on that land while it is for sale.</summary>
    public sealed class LandSpot : ActionSpot
    {
        [SerializeField] private GameObject saleSign;

        private HotelGame Game => director.Game;

        private void Start()
        {
            Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && Game != null) Game.Changed -= Refresh;
        }

        private void Refresh() => saleSign.SetActive(Game.IsWestLandForSale);

        public override string ActionLabel => Game.IsWestLandForSale ? director.Texts.Get("action.land") : "";

        public override bool CanAct => Game.CanBuyWestLand;

        public override bool IsPurchase => true;

        public override void Act() => director.BuyWestLand();

        public override string InfoTitle => Game.IsWestLandForSale ? director.Texts.Get("land.name") : "";

        public override string InfoBody
        {
            get
            {
                long missing = Game.WestLandCost - Game.Wallet.Balance;
                string cost = Rupiah.Format(Game.WestLandCost);
                return missing > 0 ? director.Texts.Get("land.offer_short", cost, Rupiah.Format(missing)) : director.Texts.Get("land.offer", cost);
            }
        }
    }
}

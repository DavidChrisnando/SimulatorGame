using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The breakfast display beside the gate: buying it, and showing it once it is there.</summary>
    public sealed class BreakfastSpot : ActionSpot
    {
        [SerializeField] private GameObject display;
        [Tooltip("The marked piece of ground, shown while the display is for sale.")]
        [SerializeField] private GameObject site;

        [Tooltip("The food, which is gone after the morning's sale.")]
        [SerializeField] private GameObject[] portions;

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

        private void Refresh()
        {
            display.SetActive(Game.HasBreakfastDisplay);
            site.SetActive(Game.IsBreakfastForSale);
            foreach (GameObject portion in portions) portion.SetActive(Game.IsBreakfastOut);
        }

        public override string ActionLabel => Game.IsBreakfastForSale ? director.Texts.Get("action.breakfast") : "";

        public override bool CanAct => Game.CanBuyBreakfast;

        public override bool IsPurchase => Game.IsBreakfastForSale;

        public override void Act() => director.BuyBreakfastDisplay();

        public override string InfoTitle =>
            Game.IsBreakfastForSale || Game.HasBreakfastDisplay ? director.Texts.Get("breakfast.name") : "";

        public override string InfoBody
        {
            get
            {
                string gain = Rupiah.Format(Game.BreakfastGain);
                if (Game.CanServeOrders) return director.Texts.Get("breakfast.orders");
                if (Game.HasBreakfastDisplay) return director.Texts.Get("breakfast.owned", gain);
                long missing = Game.BreakfastDisplayCost - Game.Wallet.Balance;
                string cost = Rupiah.Format(Game.BreakfastDisplayCost);
                return missing > 0
                    ? director.Texts.Get("breakfast.offer_short", cost, gain, Rupiah.Format(missing))
                    : director.Texts.Get("breakfast.offer", cost, gain);
            }
        }
    }
}

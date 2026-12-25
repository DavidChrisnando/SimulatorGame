using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The terrace canopy with a bench, east of the rooms: buying it, and showing who uses it.</summary>
    public sealed class CanopySpot : ActionSpot
    {
        [SerializeField] private GameObject canopy;
        [Tooltip("The marked piece of ground, shown while the canopy is for sale.")]
        [SerializeField] private GameObject site;
        [Tooltip("Neighbours who wait here for their travel bus in the afternoon.")]
        [SerializeField] private GameObject neighbours;
        [Tooltip("The guest who waits for a dirty room.")]
        [SerializeField] private GameObject waitingGuest;

        private HotelGame Game => director.Game;

        // This also depends on the time, so it isn't enough to look when something changes. Unity ignores a value that stays the same.
        private void Update()
        {
            canopy.SetActive(Game.HasCanopy);
            site.SetActive(Game.IsCanopyForSale);
            neighbours.SetActive(Game.AreNeighboursOnBench);
            waitingGuest.SetActive(Game.IsSomeoneOnBench);
        }

        public override string ActionLabel => Game.IsCanopyForSale ? director.Texts.Get("action.canopy") : "";

        public override bool CanAct => Game.CanBuyCanopy;

        public override bool IsPurchase => true;

        /// <summary>The finished terrace reaches as far as Sari's corner, and has nothing to press.</summary>
        public override bool GivesWay => Game.HasCanopy;

        public override void Act() => director.BuyCanopy();

        public override string InfoTitle => Game.IsCanopyForSale || Game.HasCanopy ? director.Texts.Get("canopy.name") : "";

        public override string InfoBody
        {
            get
            {
                string gain = Rupiah.Format(Game.DrinkGain);
                if (Game.HasCanopy) return director.Texts.Get("canopy.owned", gain);
                long missing = Game.CanopyCost - Game.Wallet.Balance;
                string cost = Rupiah.Format(Game.CanopyCost);
                return missing > 0
                    ? director.Texts.Get("canopy.offer_short", cost, gain, Rupiah.Format(missing))
                    : director.Texts.Get("canopy.offer", cost, gain);
            }
        }
    }
}

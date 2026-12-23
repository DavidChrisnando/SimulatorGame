using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The food stall behind the canopy: buying each level, and showing it with the people who eat there in the evening.</summary>
    public sealed class RestaurantSpot : ActionSpot
    {
        [Tooltip("The marked piece of ground, shown while the first level is for sale.")]
        [SerializeField] private GameObject site;
        [Tooltip("What each level adds, the first one first.")]
        [SerializeField] private GameObject[] levels;
        [Tooltip("The words on the first roof. They go when the last level brings a bigger sign.")]
        [SerializeField] private GameObject[] smallSign = new GameObject[0];
        [Tooltip("Who eats there in the evening, for each level.")]
        [SerializeField] private GameObject[] diners;

        private HotelGame Game => director.Game;

        // This also depends on the time. Unity ignores a value that stays the same.
        private void Update()
        {
            site.SetActive(Game.IsRestaurantForSale && Game.RestaurantLevel == 0);
            for (int i = 0; i < levels.Length; i++) levels[i].SetActive(Game.RestaurantLevel > i);
            foreach (GameObject part in smallSign) part.SetActive(Game.RestaurantLevel < levels.Length);
            for (int i = 0; i < diners.Length; i++) diners[i].SetActive(Game.IsDinnerTime && Game.RestaurantLevel > i);
        }

        public override string ActionLabel => !Game.IsRestaurantForSale ? "" : director.Texts.Get(Game.RestaurantLevel == 0 ? "action.build" : "action.upgrade");

        public override bool CanAct => Game.CanBuyRestaurant;

        public override bool IsPurchase => true;

        public override void Act() => director.BuyRestaurant();

        public override string InfoTitle => !Game.IsRestaurantForSale && Game.RestaurantLevel == 0 ? "" : director.Texts.Get("restaurant.name." + Mathf.Max(1, Game.RestaurantLevel));

        public override string InfoBody
        {
            get
            {
                GameTexts texts = director.Texts;
                string gain = Rupiah.Format(Game.MealGain);
                if (!Game.IsRestaurantForSale)
                {
                    int next = Game.RestaurantLevel;
                    string more = next < Game.RestaurantLevels.Count ? texts.Get("restaurant.later", Game.RestaurantLevels[next].starsNeeded) : texts.Get("restaurant.open");
                    return texts.Get("restaurant.owned", gain) + "\n" + more;
                }
                long missing = Game.RestaurantCost - Game.Wallet.Balance;
                string cost = Rupiah.Format(Game.RestaurantCost);
                string price = missing > 0 ? texts.Get("floor.price_short", cost, Rupiah.Format(missing)) : texts.Get("floor.price", cost);
                return texts.Get("restaurant.why." + (Game.RestaurantLevel + 1), gain) + "\n" + price;
            }
        }
    }
}

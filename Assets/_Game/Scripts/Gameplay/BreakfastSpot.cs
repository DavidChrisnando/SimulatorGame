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

        [Header("The longer display that comes with the third star")]
        [SerializeField] private GameObject bigDisplay;
        [SerializeField] private GameObject[] bigPortions = new GameObject[0];
        [SerializeField] private RuntimeNavMesh walkableArea;

        private const int StarForBigDisplay = 3;

        private string cookingWords = "";
        private string cookingId;
        private int cookingSeconds;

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
            bool isBig = bigDisplay != null && Game.Stars >= StarForBigDisplay;
            display.SetActive(Game.HasBreakfastDisplay && !isBig);
            if (bigDisplay != null && bigDisplay.activeSelf != (Game.HasBreakfastDisplay && isBig))
            {
                bigDisplay.SetActive(!bigDisplay.activeSelf);
                if (walkableArea != null) walkableArea.Refresh(); // It is longer, so guests walk around it differently.
            }
            site.SetActive(Game.IsBreakfastForSale);
            foreach (GameObject portion in portions) portion.SetActive(Game.IsBreakfastOut);
            foreach (GameObject portion in bigPortions) portion.SetActive(Game.IsBreakfastOut);
        }

        public override string ActionLabel =>
            Game.IsBreakfastForSale ? director.Texts.Get("action.breakfast") : Game.CanCookBreakfast ? CookingLabel() : "";

        // Cooking goes on by itself, so there is nothing to press meanwhile.
        public override bool CanAct => Game.CanBuyBreakfast || (Game.CanCookBreakfast && !Game.IsOwnerCooking);

        public override bool IsOwnerWorkingHere => Game.IsOwnerCooking;
        public override float WorkProgress => IsOwnerWorkingHere ? (float)Game.OwnerProgress : 0f;
        public override void StopWork() => Game.PauseOwnerWork();

        public override bool IsPurchase => Game.IsBreakfastForSale;

        public override void Act()
        {
            if (Game.IsBreakfastForSale) director.BuyBreakfastDisplay();
            else Game.StartCooking();
        }

        /// <summary>The words only change once a second, but the screen asks for them in every frame.</summary>
        private string CookingLabel()
        {
            string id = Game.IsOwnerCooking ? "action.cooking" : Game.CookingProgress > 0 ? "action.clean_on" : "action.cook";
            int seconds = Mathf.CeilToInt((float)Game.CookingSecondsLeft - 0.001f);
            if (id == cookingId && seconds == cookingSeconds) return cookingWords;
            cookingId = id;
            cookingSeconds = seconds;
            cookingWords = director.Texts.Get(id, seconds);
            return cookingWords;
        }

        public override string InfoTitle =>
            Game.IsBreakfastForSale || Game.HasBreakfastDisplay ? director.Texts.Get("breakfast.name") : "";

        public override string InfoBody
        {
            get
            {
                string gain = Rupiah.Format(Game.BreakfastGain);
                if (Game.IsOwnerCooking) return director.Texts.Get("breakfast.cooking");
                if (Game.HasBreakfastDisplay && Game.IsBreakfastCooked)
                {
                    return director.Texts.Get(Game.IsBreakfastOut ? "breakfast.cooked" : "breakfast.cooked_sold", Rupiah.Format(Game.CookedBreakfastGain));
                }
                if (Game.CanCookBreakfast) return director.Texts.Get("breakfast.can_cook", gain, Rupiah.Format(Game.CookedBreakfastGain));
                if (Game.CanServeOrders) return director.Texts.Get("breakfast.orders");
                if (Game.LacksIngredients) return director.Texts.Get("breakfast.no_food", gain);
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

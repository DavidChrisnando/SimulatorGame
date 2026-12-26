using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The vegetable garden behind the hotel. Every few days the owner may pick some for the breakfast of the guests.</summary>
    public sealed class GardenSpot : ActionSpot
    {
        [SerializeField] private GameObject gardener;
        [Tooltip("From young plants to ripe ones.")]
        [SerializeField] private GameObject[] stages;

        private HotelGame Game => director.Game;

        private void Update()
        {
            if (gardener.activeSelf != Game.IsGardenerThere) gardener.SetActive(Game.IsGardenerThere);
            for (int i = 0; i < stages.Length; i++)
            {
                bool isNow = i + 1 == Game.GardenStage;
                if (stages[i].activeSelf != isNow) stages[i].SetActive(isNow);
            }
        }

        public override string ActionLabel => Game.CanHarvest ? director.Texts.Get("action.harvest") : "";
        public override void Act() => director.StartHarvest();
        public override string InfoTitle => director.Texts.Get("garden.title");

        public override string InfoBody
        {
            get
            {
                if (!Game.IsGardenerThere) return director.Texts.Get("garden.closed");
                if (Game.DaysUntilHarvest > 0) return director.Texts.Get(Game.DaysUntilHarvest == 1 ? "garden.tomorrow" : "garden.grows", Game.DaysUntilHarvest);
                if (Game.CanHarvest) return director.Texts.Get("garden.ripe", Game.HarvestPortions);
                return director.Texts.Get(Game.HasBreakfastDisplay && Game.UsesStock ? "garden.full" : "garden.no_breakfast");
            }
        }
    }
}

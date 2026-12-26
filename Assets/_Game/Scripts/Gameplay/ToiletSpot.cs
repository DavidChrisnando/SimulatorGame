using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The door of the shared bathroom. Everything is done from outside.</summary>
    public sealed class ToiletSpot : ActionSpot
    {
        private const float CleanSeconds = 3f;
        private const float RefillSeconds = 1f;
        private const float BorrowSeconds = 5f; // Without paper in stock, the owner asks for some at the warung.

        [Tooltip("The building. It comes together with Kamar 1.")]
        [SerializeField] private GameObject building;

        [Tooltip("Closes the gap in the fence until the building is there.")]
        [SerializeField] private GameObject fence;

        private HotelGame Game => director.Game;
        private ToiletProblem Problem => Game.Toilet.Problem;
        private bool HasPaper => Game.Stock.AmountOf(StockItem.Paper) > 0 || Game.InHands(HandItem.Paper) > 0;

        private void Start()
        {
            Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            building.SetActive(Game.Rooms[0].IsBuilt);
            if (fence != null) fence.SetActive(!Game.Rooms[0].IsBuilt);
        }

        public override string ActionLabel
        {
            get
            {
                if (Problem == ToiletProblem.Dirty) return director.Texts.Get("action.clean");
                return Problem == ToiletProblem.NoPaper ? director.Texts.Get("action.paper") : "";
            }
        }

        public override bool CanAct => Problem != ToiletProblem.NoPaper || Game.HasPaperForToilet;

        public override float HoldSeconds => Problem == ToiletProblem.Dirty ? CleanSeconds : HasPaper ? RefillSeconds : BorrowSeconds;

        public override void Act() => Game.FixToilet();

        public override string InfoTitle => building.activeSelf ? director.Texts.Get("toilet.name") : "";

        public override string InfoBody
        {
            get
            {
                if (Problem == ToiletProblem.Dirty) return director.Texts.Get("toilet.dirty");
                if (Problem == ToiletProblem.NoPaper) return director.Texts.Get(!Game.HasPaperForToilet ? "toilet.fetch" : HasPaper ? "toilet.no_paper" : "toilet.borrow");
                if (building.TryGetComponent(out BathroomFixtures fixtures) && fixtures.HasGuest) return director.Texts.Get("toilet.taken");
                return director.Texts.Get("toilet.fine", Game.Stock.AmountOf(StockItem.Paper));
            }
        }
    }
}

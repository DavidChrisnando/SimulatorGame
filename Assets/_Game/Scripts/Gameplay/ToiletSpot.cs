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

        [Tooltip("The old brick look, until the first star. May stay empty, like the next one.")]
        [SerializeField] private GameObject simpleLook;

        [Tooltip("The bathroom from the first star on.")]
        [SerializeField] private GameObject betterLook;

        [Header("The roof, which lifts off while the owner is there")]
        [SerializeField] private GameObject roof;
        [SerializeField] private GameObject simpleRoof;
        [SerializeField] private GameObject betterRoof;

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
            // Only the look changes. Everything solid and every place is the same for both.
            if (simpleLook != null && betterLook != null)
            {
                bool isSimple = Game.Stars == 0;
                simpleLook.SetActive(isSimple);
                betterLook.SetActive(!isSimple);
                if (building.TryGetComponent(out BathroomFixtures fixtures)) fixtures.IsSimple = isSimple;
            }
            building.SetActive(Game.Rooms[0].IsBuilt);
            if (roof == null) return; // Until the neighbourhood is built again.
            bool isOld = simpleLook != null && simpleLook.activeSelf;
            roof.SetActive(building.activeSelf);
            simpleRoof.SetActive(isOld);
            betterRoof.SetActive(!isOld);
        }

        // With nothing to do at the door, it lets go at once. Otherwise the sink just behind it had no button.
        protected override float KeepsButton => Problem == ToiletProblem.None ? 0f : base.KeepsButton;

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

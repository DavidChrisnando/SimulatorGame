using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Boxes that were delivered at the gate. The owner takes them to the storage with one press.</summary>
    public sealed class BoxSpot : ActionSpot
    {
        [Tooltip("As many show as there are orders, up to the last one.")]
        [SerializeField] private GameObject[] boxes;

        private HotelGame Game => director.Game;
        private bool IsHere => Game.Stock.HasBoxesAtGate;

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
            int count = 0;
            foreach (SupplyOrder order in Game.Stock.Orders)
            {
                if (order.IsAtGate) count++;
            }
            for (int i = 0; i < boxes.Length; i++) boxes[i].SetActive(i < count);
            GuestActor.StandsInStreet(transform, count > 0);
        }

        public override string ActionLabel => IsHere ? director.Texts.Get("action.boxes") : "";
        public override string InfoTitle => IsHere ? director.Texts.Get("delivery.boxes") : "";
        public override string InfoBody => IsHere ? director.Texts.Get("delivery.contents") : "";
        public override void Act() => Game.FetchBoxes();
    }
}

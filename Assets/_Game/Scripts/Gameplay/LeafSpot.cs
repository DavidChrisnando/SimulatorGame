using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>A pile of leaves in the yard. New ones lie there every morning, and the owner can sweep them away.</summary>
    public sealed class LeafSpot : ActionSpot
    {
        [Tooltip("Which pile this is, counted from 1.")]
        [SerializeField] private int number;
        [SerializeField] private GameObject leaves;
        [SerializeField] private float sweepSeconds = 1.2f;

        private bool IsHere => director.Game.HasLeaves(number - 1);

        private void Start()
        {
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh() => leaves.SetActive(IsHere);

        public override string ActionLabel => IsHere ? director.Texts.Get("action.sweep") : "";
        public override bool WaitsForCompany => true;
        public override float HoldSeconds => sweepSeconds;
        public override PersonMove HoldMove => PersonMove.Sweep;
        public override void Act() => director.Game.Sweep(number - 1);
    }
}

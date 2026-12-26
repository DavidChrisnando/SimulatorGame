using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Someone in the street who waits for their order from the warung. They are only there while the owner carries it.</summary>
    public sealed class OrderSpot : ActionSpot
    {
        [Tooltip("Counted from 1, in the order of warung.place in Texts.txt.")]
        [SerializeField] private int place = 1;
        [SerializeField] private GameObject customer;

        private bool IsWaiting => director.Game.CarriesOrderTo == place;

        private void Start()
        {
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            customer.SetActive(IsWaiting);
            GuestActor.StandsInStreet(transform, IsWaiting);
        }

        public override string ActionLabel => IsWaiting ? director.Texts.Get("action.give_order") : "";
        public override bool IsUrgent => IsWaiting;
        public override void Act() => director.Game.DeliverOrder(place);

        /// <summary>For the generator, when it makes this place.</summary>
        public void Use(int number) => place = number;
    }
}

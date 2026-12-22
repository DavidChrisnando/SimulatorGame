using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Sits on the reception desk and on the guest, so the player can look at either.</summary>
    public sealed class ServeGuestInteractable : Interactable
    {
        [SerializeField] private HotelDirector director;

        public override string Prompt
        {
            get
            {
                if (director.Game.Guest == GuestState.WaitingAtReception) return "Layani tamu";
                if (director.Game.GuestReadyToCheckOut) return "Proses check-out";
                return "";
            }
        }

        public override void Interact() => director.ServeGuest();
    }
}

namespace HotelJuragan.Gameplay
{
    /// <summary>The reception table, where the player serves the waiting guest.</summary>
    public sealed class ReceptionSpot : ActionSpot
    {
        public override string ActionLabel => director.Game.GuestAtTable != null ? director.Texts.Get("action.serve") : "";

        public override bool IsUrgent => director.Game.GuestAtTable != null;

        public override void Act() => director.ServeGuest();
    }
}

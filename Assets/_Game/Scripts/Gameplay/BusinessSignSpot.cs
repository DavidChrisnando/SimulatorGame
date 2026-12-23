namespace HotelJuragan.Gameplay
{
    /// <summary>The sign at the gate, where the player chooses its look and opens the business.</summary>
    public sealed class BusinessSignSpot : ActionSpot
    {
        public override string ActionLabel => director.Game.CanOpenBusiness ? director.Texts.Get("action.open") : "";

        public override void Act() => director.ChooseSign();
    }
}

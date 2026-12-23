namespace HotelJuragan.Gameplay
{
    /// <summary>The middle of the family's land, where a new player clears the weeds and the rubbish with one tap.</summary>
    public sealed class TidyLandSpot : ActionSpot
    {
        public override string ActionLabel => director.Game.IsLandTidy ? "" : director.Texts.Get("action.tidy");

        public override void Act() => director.Game.TidyLand();
    }
}

namespace HotelJuragan.Gameplay
{
    /// <summary>Talk to Pak RT, who sells the plot.</summary>
    public sealed class PakRtSpot : ActionSpot
    {
        public override string ActionLabel => director.Game.OwnsPlot ? "" : director.Texts.Get("action.talk");

        public override void Act() => director.TalkToPakRt();
    }
}

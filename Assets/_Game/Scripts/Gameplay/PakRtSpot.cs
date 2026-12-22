namespace HotelJuragan.Gameplay
{
    /// <summary>Talk to Pak RT, who sells the plot and later knows how much is still owed.</summary>
    public sealed class PakRtSpot : ActionSpot
    {
        public override string ActionLabel => director.Texts.Get("action.talk");

        public override void Act() => director.TalkToPakRt();
    }
}

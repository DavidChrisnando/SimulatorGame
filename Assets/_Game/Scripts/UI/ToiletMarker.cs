using HotelJuragan.Core;

namespace HotelJuragan.UI
{
    /// <summary>Shows what is wrong with the toilet above its door. When everything is fine there is no sign.</summary>
    public sealed class ToiletMarker : DoorMarker
    {
        protected override void Refresh()
        {
            ToiletProblem problem = director.Game.Toilet.Problem;
            Symbol icon = problem == ToiletProblem.None ? Symbol.None : problem == ToiletProblem.Dirty ? Symbol.Dirty : Symbol.Paper;
            Show(icon, "WC", true);
        }
    }
}

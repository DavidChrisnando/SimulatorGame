using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Shows what is wrong with the toilet above its door. When everything is fine there is no sign.</summary>
    public sealed class ToiletMarker : DoorMarker
    {
        [SerializeField] private Color colour = new Color(0.9f, 0.45f, 0.05f);

        protected override void Refresh()
        {
            ToiletProblem problem = director.Game.Toilet.Problem;
            NeedsPlayer = true;
            canvas.SetActive(problem != ToiletProblem.None);
            if (problem != ToiletProblem.None) Show(problem == ToiletProblem.Dirty ? "marker.toilet_dirty" : "marker.paper", colour);
        }
    }
}

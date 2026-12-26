using System;

namespace HotelJuragan.Core
{
    // The part of the rules about a guest who sits outside in the evening and would like some tea.
    public sealed partial class HotelGame
    {
        /// <summary>A guest asks for tea.</summary>
        public event Action<Guest> TeaAsked;

        /// <summary>The guest who waits outside for tea, or null.</summary>
        public Guest GuestWantingTea => null;

        private void RunTea() { }
    }
}

using System;

namespace HotelJuragan.Core
{
    // The part of the rules about the small evening request of Pak RT.
    public sealed partial class HotelGame
    {
        /// <summary>Pak RT comes to the gate with his request.</summary>
        public event Action FavourAsked;

        public bool IsFavourAsked => false;

        private void RunFavour() { }

        private void SaveFavour(SaveData save) { }

        private void RestoreFavour(SaveData save) { }
    }
}

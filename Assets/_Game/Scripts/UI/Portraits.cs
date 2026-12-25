using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>The faces in Portraits.png, from the top left to the bottom right. After GuestLook1 come the other seven looks of guests.</summary>
    public enum Portrait { None = -1, OwnerGirl, OwnerBoy, Sari, BuSri, PakRt, PakJoko, Dimas, DimasInUniform, GuestLook1 }

    /// <summary>Shows one of Jiliani's people in a small round picture. All of them are in one picture file.</summary>
    public static class Portraits
    {
        private const int CellsInRow = 4;
        private const int GuestLooks = 8;

        /// <summary>False if there is no picture for this person, and then nothing is shown.</summary>
        public static bool Show(RawImage picture, Portrait person)
        {
            if (picture == null) return false;
            bool isKnown = person != Portrait.None && picture.texture != null;
            picture.gameObject.SetActive(isKnown);
            if (!isKnown) return false;
            const float size = 1f / CellsInRow;
            picture.uvRect = new Rect((int)person % CellsInRow * size, 1f - ((int)person / CellsInRow + 1) * size, size, size);
            return true;
        }

        public static Portrait Of(OwnerLook look) => look == OwnerLook.Boy ? Portrait.OwnerBoy : Portrait.OwnerGirl;

        /// <summary>The face of this guest as they stand in the hotel now.</summary>
        public static Portrait Of(HotelDirector director, Guest guest)
        {
            int look = director.LookOf(guest);
            return look < 0 || look >= GuestLooks ? Portrait.None : Portrait.GuestLook1 + look;
        }
    }
}

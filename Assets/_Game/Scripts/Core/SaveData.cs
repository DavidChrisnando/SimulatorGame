using System;
using System.Collections.Generic;

namespace HotelJuragan.Core
{
    /// <summary>
    /// Everything a saved game contains. When its meaning changes, raise CurrentVersion
    /// and convert older saves in SaveFile, so nobody loses their hotel.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public long minute = GameClock.StartMinute; // Saves from before the clock continue on the first morning.
        public long balance;
        public bool ownsPlot;
        public long landDebt;
        public bool isOpen;
        public bool hadPayingGuest;
        public List<RoomSave> rooms = new List<RoomSave>();
        public List<GuestSave> guests = new List<GuestSave>();
    }

    [Serializable]
    public sealed class RoomSave
    {
        public RoomState state;
        public bool hasBetterMattress;
    }

    /// <summary>A guest who has paid. Others are not saved.</summary>
    [Serializable]
    public sealed class GuestSave
    {
        public int roomNumber;
        public long arrivedAt;
        public long paidAt;
        public long checkOutAt;
    }
}

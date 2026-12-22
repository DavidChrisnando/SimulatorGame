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

        // Empty in saves from before receipts. Then only the balance is known.
        public List<Transaction> transactions = new List<Transaction>();
        public List<Stay> stays = new List<Stay>();

        // Missing in saves from before version 0.2. Then guests are planned for the current day.
        public bool hasBreakfastDisplay;
        public int demandSeed;
        public int plannedDay;
        public List<long> visitors = new List<long>();
        public List<MissedGuest> missed = new List<MissedGuest>();
        public List<Morning> mornings = new List<Morning>();
    }

    [Serializable]
    public sealed class RoomSave
    {
        public RoomState state;
        public bool hasBetterMattress;
    }
}

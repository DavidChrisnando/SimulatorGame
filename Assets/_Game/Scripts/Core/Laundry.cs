using System;

namespace HotelJuragan.Core
{
    /// <summary>
    /// Sheets go round: from the storage to a bed, then dirty into the basket, then through the machine and back into the
    /// storage. Someone has to load the machine. After that it runs by itself.
    /// </summary>
    public sealed class Laundry
    {
        private readonly EconomyValues values;

        /// <summary>Sheets in the basket.</summary>
        public int Dirty { get; internal set; }
        public int InMachine { get; private set; }

        /// <summary>When the machine is done, on the game clock. 0 while it is empty.</summary>
        public long DoneAt { get; private set; }
        public int LoadsWashed { get; private set; }
        public bool IsRunning => InMachine > 0;

        internal Laundry(EconomyValues values)
        {
            this.values = values;
        }

        internal void Restore(SaveData save)
        {
            Dirty = save.dirtySheets;
            InMachine = save.sheetsInMachine;
            DoneAt = save.machineDoneAt;
            LoadsWashed = save.loadsWashed;
        }

        internal void Save(SaveData save)
        {
            save.hasLaundry = true;
            save.dirtySheets = Dirty;
            save.sheetsInMachine = InMachine;
            save.machineDoneAt = DoneAt;
            save.loadsWashed = LoadsWashed;
        }

        internal void Start(int most, long now)
        {
            InMachine = Math.Min(Dirty, most);
            Dirty -= InMachine;
            DoneAt = now + values.MachineMinutes;
        }

        internal void Hurry(long now)
        {
            if (IsRunning) DoneAt = Math.Min(DoneAt, now);
        }

        /// <summary>Returns the clean sheets once the machine is done, or 0.</summary>
        internal int TakeOut(long now)
        {
            if (!IsRunning || now < DoneAt) return 0;
            int clean = InMachine;
            InMachine = 0;
            DoneAt = 0;
            LoadsWashed++;
            return clean;
        }
    }
}

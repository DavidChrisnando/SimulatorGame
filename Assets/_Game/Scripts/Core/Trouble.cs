using System;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum TroubleKind { None, Power, Water, Wifi, Noise }

    /// <summary>What the EconomyConfig says about troubles in the whole hotel.</summary>
    [Serializable]
    public sealed class TroubleValues
    {
        /// <summary>A small hotel has enough to do without them.</summary>
        public int roomsNeeded;
        /// <summary>Counted from the end of the last one.</summary>
        public float fewestDays;
        public float mostDays;
        /// <summary>In game minutes. Guests only mind what takes longer.</summary>
        public int minutesToFix;
        /// <summary>One token for the electricity.</summary>
        public long powerCost;
        /// <summary>One tank of water.</summary>
        public long waterCost;
        /// <summary>What the player can give someone who can't sleep.</summary>
        public long refund;
        /// <summary>The chance that a noisy guest listens when the player asks for quiet.</summary>
        public float quietChance;
    }

    /// <summary>
    /// Now and then something bothers everyone: no electricity, no water, no WiFi, or a guest who makes noise. Never two at
    /// once. If nobody does anything it passes by itself, so it can't end the game.
    /// </summary>
    public sealed class Trouble
    {
        private const int FirstHour = 9;
        private const int LastHour = 18;
        private const int FirstNoise = 19 * 60;
        private const int LastNoise = 21 * 60;
        private const int MinutesUntilItPasses = 10 * 60;

        private readonly TroubleValues values;
        private readonly Func<double> random;
        private long startedAt;
        private long nextAt;
        private TroubleKind nextKind;

        public TroubleKind Kind { get; private set; }

        /// <summary>With noise: the room of the guest who can't sleep, and the room it comes from.</summary>
        public int RoomNumber { get; private set; }
        public int NoisyRoom { get; private set; }

        /// <summary>The player asked for quiet and it didn't help.</summary>
        public bool WasAskedForQuiet { get; internal set; }

        /// <summary>When the technician has repaired it, or 0.</summary>
        public long RepairedAt { get; internal set; }

        /// <summary>Until this minute nobody minds.</summary>
        public long DueAt => startedAt + (values?.minutesToFix ?? 0);

        internal Trouble(TroubleValues values, Func<double> random)
        {
            this.values = values;
            this.random = random;
        }

        internal bool IsLate(long now) => Kind != TroubleKind.None && now > DueAt;
        internal bool HasPassed(long now) => Kind != TroubleKind.None && now > startedAt + MinutesUntilItPasses;

        /// <summary>What starts at this minute, or None. The rules still check if there are guests for it.</summary>
        internal TroubleKind DueNow(long now)
        {
            if (Kind != TroubleKind.None) return TroubleKind.None;
            if (nextAt == 0) PlanNext(now);
            if (now < nextAt) return TroubleKind.None;
            int minute = GameClock.MinuteOfDayOf(now);
            bool isTime = nextKind == TroubleKind.Noise ? minute >= FirstNoise && minute < LastNoise : minute >= FirstHour * 60 && minute < LastHour * 60;
            return isTime ? nextKind : TroubleKind.None;
        }

        internal void Start(TroubleKind kind, long now, int roomNumber = 0, int noisyRoom = 0)
        {
            Kind = kind;
            startedAt = now;
            RoomNumber = roomNumber;
            NoisyRoom = noisyRoom;
            WasAskedForQuiet = false;
            RepairedAt = 0;
        }

        internal void End(long now)
        {
            Start(TroubleKind.None, 0);
            PlanNext(now);
        }

        private void PlanNext(long now)
        {
            double days = values.fewestDays + random() * (values.mostDays - values.fewestDays);
            nextAt = now + Math.Max(1, (long)(days * GameClock.MinutesPerDay));
            int kinds = Enum.GetValues(typeof(TroubleKind)).Length - 1;
            nextKind = (TroubleKind)(1 + (int)(random() * kinds));
        }

        internal void Restore(TroubleSave save)
        {
            if (save == null) return;
            Start(save.kind, save.startedAt, save.roomNumber, save.noisyRoom);
            WasAskedForQuiet = save.wasAskedForQuiet;
            RepairedAt = save.repairedAt;
            nextAt = save.nextAt;
            nextKind = save.nextKind;
        }

        internal TroubleSave ToSave() => new TroubleSave
        {
            kind = Kind, startedAt = startedAt, roomNumber = RoomNumber, noisyRoom = NoisyRoom,
            wasAskedForQuiet = WasAskedForQuiet, repairedAt = RepairedAt, nextAt = nextAt, nextKind = nextKind
        };
    }

    [Serializable]
    public sealed class TroubleSave
    {
        public TroubleKind kind;
        public long startedAt;
        public int roomNumber;
        public int noisyRoom;
        public bool wasAskedForQuiet;
        public long repairedAt;
        public long nextAt; // 0 in older saves: nothing is planned yet.
        public TroubleKind nextKind;
    }
}

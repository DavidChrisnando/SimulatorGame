namespace HotelJuragan.Core
{
    /// <summary>
    /// Sari, who may clean the rooms for a daily wage. She follows the same rules as the owner: one sheet and one soap for
    /// each room. She only takes longer. The wage is paid once, in the morning. Without money she stays home, and nothing is owed.
    /// </summary>
    public sealed class Cleaner
    {
        public const int StartsWork = 8 * 60;
        public const int EndsWork = 16 * 60;

        /// <summary>True while the player wants her to come every day.</summary>
        public bool IsHired { get; internal set; }

        /// <summary>The last day the player paid her for, or 0. She works that whole day, also if the player ends it meanwhile.</summary>
        public int PaidDay { get; private set; }

        /// <summary>The last day she stayed home because there was no money for her wage, or 0.</summary>
        public int AbsentDay { get; internal set; }

        /// <summary>The number of the room she is cleaning, or 0.</summary>
        public int RoomNumber { get; private set; }

        /// <summary>When that room is clean.</summary>
        public long DoneAt { get; private set; }

        /// <summary>What she did on PaidDay.</summary>
        public int RoomsCleaned { get; private set; }

        /// <summary>The rooms she couldn't clean before going home on PaidDay, because sheets or soap were gone.</summary>
        public int RoomsLeft { get; internal set; }

        /// <summary>The last day she asked for sheets and soap. She only asks once a day.</summary>
        internal int AskedDay;

        internal bool IsAtWork(long now)
        {
            int minute = GameClock.MinuteOfDayOf(now);
            return PaidDay > 0 && PaidDay == GameClock.DayOf(now) && minute >= StartsWork && minute < EndsWork;
        }

        internal void StartDay(int day)
        {
            PaidDay = day;
            RoomsCleaned = 0;
            RoomsLeft = 0;
        }

        internal void StartRoom(int roomNumber, long doneAt)
        {
            RoomNumber = roomNumber;
            DoneAt = doneAt;
        }

        internal void LeaveRoom()
        {
            RoomNumber = 0;
            DoneAt = 0;
        }

        internal void FinishRoom()
        {
            RoomsCleaned++;
            LeaveRoom();
        }

        internal void Restore(SaveData save)
        {
            IsHired = save.cleanerHired;
            PaidDay = save.cleanerPaidDay;
            AbsentDay = save.cleanerAbsentDay;
            RoomNumber = save.cleanerRoom;
            DoneAt = save.cleanerDoneAt;
            RoomsCleaned = save.cleanerRoomsCleaned;
            RoomsLeft = save.cleanerRoomsLeft;
            AskedDay = save.cleanerAskedDay;
        }

        internal void Save(SaveData save)
        {
            save.cleanerHired = IsHired;
            save.cleanerPaidDay = PaidDay;
            save.cleanerAbsentDay = AbsentDay;
            save.cleanerRoom = RoomNumber;
            save.cleanerDoneAt = DoneAt;
            save.cleanerRoomsCleaned = RoomsCleaned;
            save.cleanerRoomsLeft = RoomsLeft;
            save.cleanerAskedDay = AskedDay;
        }
    }
}

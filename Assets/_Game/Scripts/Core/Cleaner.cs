using System;

namespace HotelJuragan.Core
{
    /// <summary>
    /// Sari, who may clean the rooms for a daily wage. She follows the same rules as the owner: one sheet and one soap for
    /// each room, and the same table of times. The wage is paid once, in the morning. Without money she stays home, and nothing is owed.
    /// </summary>
    public sealed class Cleaner
    {
        public const int StartsWork = 8 * 60;
        public const int EndsWork = 16 * 60;
        public const int DaysUntilSheAsksAgain = 7;

        // Game minutes for her walks, a little longer than her body needs at normal speed. The rules use only these, so
        // saving, loading and fast time give the same result as watching her.
        private const int WalkFromGate = 16;
        private const int WalkFromCorner = 11;
        private const int WalkBetweenRooms = 5;

        /// <summary>True while the player wants her to come every day.</summary>
        public bool IsHired { get; internal set; }

        /// <summary>The last day the player paid her for, or 0. She works that whole day, also if the player ends it meanwhile.</summary>
        public int PaidDay { get; private set; }

        /// <summary>The last day she stayed home because there was no money for her wage, or 0.</summary>
        public int AbsentDay { get; internal set; }

        /// <summary>The day the player told her "not now" or ended the work, or 0. She goes home then, and asks again a week later.</summary>
        public int DeclinedDay { get; internal set; }

        /// <summary>The number of the room she is cleaning, or 0.</summary>
        public int RoomNumber { get; private set; }

        /// <summary>When she reaches the door of that room and starts to work.</summary>
        public long ArrivesAt { get; private set; }

        /// <summary>The room the player wants her to clean first, or 0 when she chooses herself.</summary>
        public int FirstRoom { get; internal set; }

        // When she last left a room, to know where she is now.
        private long leftRoomAt;
        private int leftRoom; // 0 in saves from before Kamar 4.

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

        /// <summary>How long she walks to another room that needs her now, also if she still has to leave the one she is in.</summary>
        internal long WalkMinutes(long now, int toRoom)
        {
            long dayStart = now - GameClock.MinuteOfDayOf(now) + StartsWork;
            bool leftJustNow = RoomNumber > 0 || leftRoomAt >= dayStart && now - leftRoomAt < WalkBetweenRooms;
            // If the owner took over her room while she was still walking to it, the rest of that walk comes first.
            int from = RoomNumber > 0 ? RoomNumber : leftRoom;
            if (leftJustNow) return WalkBetweenRooms + (from > 0 ? RoomPlan.ExtraMinutesBetween(from, toRoom) : RoomPlan.ExtraMinutesTo(toRoom)) + Math.Max(0, ArrivesAt - now);
            return (leftRoomAt < dayStart && now - dayStart < WalkFromGate ? WalkFromGate : WalkFromCorner) + RoomPlan.ExtraMinutesTo(toRoom);
        }

        internal void StartRoom(int roomNumber, long now)
        {
            ArrivesAt = now + WalkMinutes(now, roomNumber);
            RoomNumber = roomNumber;
        }

        internal void LeaveRoom(long now)
        {
            if (RoomNumber > 0)
            {
                leftRoomAt = now;
                leftRoom = RoomNumber;
            }
            RoomNumber = 0;
        }

        internal void FinishRoom(long now)
        {
            RoomsCleaned++;
            LeaveRoom(now);
        }

        internal void Restore(SaveData save)
        {
            IsHired = save.cleanerHired;
            PaidDay = save.cleanerPaidDay;
            AbsentDay = save.cleanerAbsentDay;
            DeclinedDay = save.cleanerDeclinedDay;
            RoomNumber = save.cleanerRoom;
            FirstRoom = save.cleanerFirstRoom;
            ArrivesAt = save.cleanerArrivesAt;
            leftRoomAt = save.cleanerLeftRoomAt;
            leftRoom = save.cleanerLeftRoom;
            RoomsCleaned = save.cleanerRoomsCleaned;
            RoomsLeft = save.cleanerRoomsLeft;
            AskedDay = save.cleanerAskedDay;
        }

        internal void Save(SaveData save)
        {
            save.cleanerHired = IsHired;
            save.cleanerPaidDay = PaidDay;
            save.cleanerAbsentDay = AbsentDay;
            save.cleanerDeclinedDay = DeclinedDay;
            save.cleanerRoom = RoomNumber;
            save.cleanerFirstRoom = FirstRoom;
            save.cleanerArrivesAt = ArrivesAt;
            save.cleanerLeftRoomAt = leftRoomAt;
            save.cleanerLeftRoom = leftRoom;
            save.cleanerRoomsCleaned = RoomsCleaned;
            save.cleanerRoomsLeft = RoomsLeft;
            save.cleanerAskedDay = AskedDay;
        }
    }
}

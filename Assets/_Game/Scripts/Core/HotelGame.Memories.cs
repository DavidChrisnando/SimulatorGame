using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>What a returning guest talks about.</summary>
    public enum GuestMemory { SameRoom, SoftMattress, Towel, Breakfast, Mother, BringsMother, MoreRooms, NewStar, NewMattress, NewAc, NewBathroom, NewBed }

    // The part of the rules about what guests who come back remember, and what they see has changed.
    public sealed partial class HotelGame
    {
        private const int NoticedRooms = 2;

        /// <summary>How many parts of their story guests like this one already told in a chat, so it can go on where it stopped.</summary>
        public int StoryPartsFrom(Func<int, bool> isSame) => stays.Count(stay => stay.toldStory && isSame(stay.guestNumber));

        /// <summary>
        /// The one thing this guest says, taken from their last stay and how the hotel is now, so it is always true.
        /// Asking again gives the same answer, and after another stay it can be something else.
        /// </summary>
        public GuestMemory MemoryOf(Guest guest)
        {
            Stay last = guest.LastStay;
            if (guest.BringsMother) return GuestMemory.BringsMother;
            if (last.withMother) return GuestMemory.Mother;

            Room room = rooms[last.roomNumber - 1];
            var news = new List<GuestMemory>();
            if (last.hotelRooms > 0 && BuiltRooms >= last.hotelRooms + NoticedRooms) news.Add(GuestMemory.MoreRooms);
            if (last.hotelRooms > 0 && Stars > last.hotelStars) news.Add(GuestMemory.NewStar);
            if (!last.hadBetterMattress && room.HasBetterMattress) news.Add(GuestMemory.NewMattress);
            if (room.Bed > last.bed) news.Add(GuestMemory.NewBed);
            if (!last.hadAc && room.HasAc) news.Add(GuestMemory.NewAc);
            if (!last.hadBathroom && room.Has(RoomExtras.Bathroom)) news.Add(GuestMemory.NewBathroom);

            // One time in so many they talk about the old days, also when there is news.
            int pick = last.number % (news.Count + 1);
            if (pick < news.Count) return news[pick];
            if (last.Towel == TowelState.OnTime) return GuestMemory.Towel;
            if (last.servedBreakfast) return GuestMemory.Breakfast;
            return last.hadBetterMattress && last.number % 2 == 0 ? GuestMemory.SoftMattress : GuestMemory.SameRoom;
        }
    }
}

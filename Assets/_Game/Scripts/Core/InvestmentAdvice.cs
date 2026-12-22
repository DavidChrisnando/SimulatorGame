using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    public enum Investment { Mattress, Breakfast, NextRoom, Canopy }

    /// <summary>
    /// What one investment would have earned with the guests of the last seven days.
    /// It looks only at what really happened, so it is a comparison and not a promise.
    /// </summary>
    public sealed class InvestmentAdvice
    {
        public const int Days = 7;

        public Investment Investment { get; private set; }
        /// <summary>Which room NextRoom is about. 0 for the others.</summary>
        public int RoomNumber { get; private set; }
        public long Cost { get; private set; }
        public bool IsOwned { get; private set; }

        /// <summary>What the player keeps for each night or portion, after food, sheets and soap.</summary>
        public long GainEach { get; private set; }

        /// <summary>Nights sold in Kamar 1, breakfast buyers, neighbours on the bench, or guests missed because the hotel was full.</summary>
        public int Count { get; private set; }

        public long Gain => GainEach * Count;

        internal static List<InvestmentAdvice> Compare(HotelGame game, EconomyValues values)
        {
            long since = game.Clock.Minute - Days * GameClock.MinutesPerDay;
            int firstDay = game.Clock.Day - Days + 1;
            Room room1 = game.Rooms[0];
            Room nextRoom = game.Rooms[game.HasSideLand ? 2 : 1];
            // An extra guest also needs soap: one for the room, and a part of the one for the laundry. This uses the first supplier, who is the dearest.
            long suppliesPerStay = game.UsesStock ? values.Suppliers[0].soapPrice + values.Suppliers[0].soapPrice / game.MachineSize : 0;
            return new List<InvestmentAdvice>
            {
                new InvestmentAdvice
                {
                    Investment = Investment.Mattress,
                    Cost = values.MattressCost,
                    IsOwned = room1.HasBetterMattress,
                    GainEach = values.RoomPriceWithMattress - values.RoomPrice,
                    Count = game.Stays.Count(stay => stay.roomNumber == room1.Number && stay.paidAt > since)
                },
                new InvestmentAdvice
                {
                    Investment = Investment.Breakfast,
                    Cost = values.BreakfastDisplayCost,
                    IsOwned = game.HasBreakfastDisplay,
                    GainEach = game.BreakfastGain,
                    Count = game.Mornings.Where(morning => morning.day >= firstDay).Sum(morning => morning.buyers)
                },
                new InvestmentAdvice
                {
                    Investment = Investment.Canopy,
                    Cost = values.CanopyCost,
                    IsOwned = game.HasCanopy,
                    GainEach = game.DrinkGain,
                    Count = game.DrinkersInLastDays(Days)
                },
                new InvestmentAdvice
                {
                    Investment = Investment.NextRoom,
                    RoomNumber = nextRoom.Number,
                    Cost = game.BuildCostLeft(nextRoom),
                    IsOwned = nextRoom.IsBuilt,
                    GainEach = values.RoomPrice + game.Stars * values.StarPriceExtra - suppliesPerStay,
                    Count = game.Missed.Count(missed => missed.reason == MissedReason.Full && missed.minute > since)
                }
            };
        }
    }
}

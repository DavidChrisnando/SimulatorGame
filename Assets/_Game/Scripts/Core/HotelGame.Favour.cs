using System;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about the small evening request of Pak RT.
    public sealed partial class HotelGame
    {
        private const int FavourStarts = 19 * 60 + 30;
        private const int FavourEnds = 21 * 60;

        private int favourDay;
        private int favourAnsweredDay;
        private int favourGivenDay;

        /// <summary>Pak RT comes to the gate with his request.</summary>
        public event Action FavourAsked;

        /// <summary>Pak RT waits at the gate for an answer. At 21.00 he goes home, and nobody minds.</summary>
        public bool IsFavourAsked => favourDay == Clock.Day && favourAnsweredDay != Clock.Day && Clock.MinuteOfDay >= FavourStarts && Clock.MinuteOfDay < FavourEnds;

        /// <summary>The player never answered him before, so the game shows where he is.</summary>
        public bool IsFirstFavour => IsFavourAsked && favourAnsweredDay == 0;

        /// <summary>What he asks for today: soap and toilet paper by turns.</summary>
        public StockItem FavourItem => Enumerable.Range(1, Clock.Day).Count(IsFavourDay) % 2 == 1 ? StockItem.Soap : StockItem.Paper;

        /// <summary>It has to come from the storage.</summary>
        public bool CanGiveFavour => IsFavourAsked && Stock.AmountOf(FavourItem) > 0;

        /// <summary>Today the first person the owner invites surely comes, because the owner helped Pak RT yesterday.</summary>
        public bool WillPakRtSendGuest => favourGivenDay > 0 && favourGivenDay == Clock.Day - 1;

        public bool GiveFavour()
        {
            if (!CanGiveFavour) return false;
            Stock.UseUpTo(FavourItem, 1);
            favourAnsweredDay = favourGivenDay = Clock.Day;
            return Done();
        }

        public bool DeclineFavour()
        {
            if (!IsFavourAsked) return false;
            favourAnsweredDay = Clock.Day;
            return Done();
        }

        /// <summary>Tuesday, Thursday and Saturday, but not while the street celebrates.</summary>
        private bool IsFavourDay(int day)
        {
            int weekday = (day - 1) % 7;
            return (weekday == 1 || weekday == 3 || weekday == 5) && !Demand.IsEvent(day, values);
        }

        private void RunFavour()
        {
            if (Clock.MinuteOfDay == FavourEnds && favourDay == Clock.Day && favourAnsweredDay != Clock.Day) Done(); // He goes home.
            if (Clock.MinuteOfDay != FavourStarts || !values.PakRtAsksFavours || !UsesStock || stays.Count < GuestsBeforeDemand) return;
            if (!IsFavourDay(Clock.Day) || Trouble.Kind != TroubleKind.None) return;
            favourDay = Clock.Day;
            IsSkipping = false; // Otherwise the player would never notice it.
            FavourAsked?.Invoke();
            Done();
        }

        private void SaveFavour(SaveData save)
        {
            save.favourDay = favourDay;
            save.favourAnsweredDay = favourAnsweredDay;
            save.favourGivenDay = favourGivenDay;
        }

        private void RestoreFavour(SaveData save)
        {
            favourDay = save.favourDay;
            favourAnsweredDay = save.favourAnsweredDay;
            favourGivenDay = save.favourGivenDay;
        }
    }
}

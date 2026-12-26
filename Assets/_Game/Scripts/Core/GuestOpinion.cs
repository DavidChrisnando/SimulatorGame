using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum Praise { None, Clean, SoftMattress, FastTowel, NearToilet, CoolRoom, GoodPrice, Friendly, Bathroom, Breakfast, FastService, ColdAc, SpringBed, PremiumBed }
    public enum Complaint { None, ThinMattress, SlowService, LateTowel, NoTowel, OldSheets, NoPaper, DirtyToilet, FarToilet, NoFan, BrokenFan, BrokenAc, Expensive, NoAc, NoBreakfast, NoBathroom, NoPower, NoWater, NoWifi, Noise }

    /// <summary>One thing a guest liked or minded. Only one of the two is set.</summary>
    public readonly struct OpinionPoint
    {
        public readonly Praise Praise;
        public readonly Complaint Complaint;
        /// <summary>What it did to the stars: above 0 is good.</summary>
        public readonly int Stars;

        public bool IsPraise => Praise != Praise.None;

        internal OpinionPoint(Praise praise, Complaint complaint, int stars)
        {
            Praise = praise;
            Complaint = complaint;
            Stars = stars;
        }
    }

    /// <summary>One complaint, added up over several guests.</summary>
    public readonly struct ComplaintCount
    {
        public readonly Complaint Complaint;
        public readonly int Guests;
        /// <summary>How much lower the reviews of these guests are together because of it. 0 if it didn't matter to the score.</summary>
        public readonly int StarsLost;

        /// <summary>The rooms of these guests by number, or empty if it had nothing to do with their room.</summary>
        public readonly IReadOnlyList<int> Rooms;

        internal ComplaintCount(Complaint complaint, int guests, int starsLost, IReadOnlyList<int> rooms)
        {
            Rooms = rooms;
            Complaint = complaint;
            Guests = guests;
            StarsLost = starsLost;
        }
    }

    /// <summary>What a guest thinks when leaving. It uses only what really happened during the stay.</summary>
    public static class GuestOpinion
    {
        private const int UsualStars = 3;

        // Minutes from appearing on the street until paying. Walking to the table takes about 20 of them.
        internal const int SlowServiceMinutes = 75;

        /// <summary>Helping someone this soon after they appear on the street is quick.</summary>
        internal const int FastServiceMinutes = 35;

        /// <summary>A price this much above or below the usual one is worth a star.</summary>
        internal const long NoticedPrice = 15000;

        private const int LowestTipPercent = 3;
        private const int HighestTipPercent = 8;
        private const long TipRounding = 500;

        /// <summary>
        /// Everything the guest liked and minded, the most important first, with what it did to the stars.
        /// It only reads the stay, so the phone can show it again later. There is always something they liked.
        /// </summary>
        public static List<OpinionPoint> PointsOf(Stay stay)
        {
            var points = new List<OpinionPoint>();
            void Good(bool happened, Praise what, int stars)
            {
                if (happened) points.Add(new OpinionPoint(what, Complaint.None, stars));
            }
            void Bad(bool happened, Complaint what, int stars)
            {
                if (happened) points.Add(new OpinionPoint(Praise.None, what, stars));
            }

            Good(stay.withMother && !stay.hadBathroom && Room.IsNearToilet(stay.roomNumber), Praise.NearToilet, 1);
            Good(stay.wantedFan && stay.hadFan && !stay.fanFailed, Praise.CoolRoom, 1);
            Good(stay.hadBathroom, Praise.Bathroom, 1);
            Good(stay.Towel == TowelState.OnTime, Praise.FastTowel, 1);
            Good(stay.aboveUsual <= -NoticedPrice, Praise.GoodPrice, 1);
            // One of the three. A better bed makes up for one more thing that went wrong.
            Good(stay.bed == RoomExtras.PremiumBed, Praise.PremiumBed, 2);
            Good(stay.bed == RoomExtras.SpringBed, Praise.SpringBed, 2);
            Good(stay.hadBetterMattress && stay.bed == RoomExtras.None, Praise.SoftMattress, 1);
            // These make a review say what happened. They don't change its score.
            Good(stay.servedBreakfast, Praise.Breakfast, 0);
            Good(stay.hadAc && !stay.fanFailed && !stay.wantedFan, Praise.ColdAc, 0);
            Good(stay.paidAt > stay.arrivedAt && stay.paidAt - stay.arrivedAt <= FastServiceMinutes, Praise.FastService, 0);
            Good(stay.chattedAt > 0, Praise.Friendly, 0);
            Good(!stay.hadOldSheets || points.Count == 0, Praise.Clean, 0);

            Bad(stay.Towel == TowelState.Never, Complaint.NoTowel, -2);
            Bad(stay.Towel == TowelState.Late, Complaint.LateTowel, -1);
            Bad(stay.fanFailed, stay.hadAc ? Complaint.BrokenAc : Complaint.BrokenFan, -1);
            Bad(stay.toiletProblem != ToiletProblem.None, stay.toiletProblem == ToiletProblem.NoPaper ? Complaint.NoPaper : Complaint.DirtyToilet, -1);
            Bad(stay.trouble != TroubleKind.None, ComplaintAbout(stay.trouble), -1);
            Bad(stay.hadOldSheets, Complaint.OldSheets, -1);
            Bad(stay.paidAt - stay.arrivedAt > SlowServiceMinutes + stay.extraPatience, Complaint.SlowService, -1);
            Bad(stay.IgnoredMother, Complaint.FarToilet, -1);
            // A broken fan counts once, also for someone who asked for one.
            Bad(stay.IgnoredFan && !stay.fanFailed, Complaint.NoFan, -1);
            Bad(stay.IgnoredWish, ComplaintAbout(stay.missing), -1);
            Bad(stay.aboveUsual >= NoticedPrice, Complaint.Expensive, -1);
            Bad(!stay.hadBetterMattress && !points.Any(point => point.Complaint == Complaint.ThinMattress), Complaint.ThinMattress, 0);
            return points;
        }

        /// <summary>What the guest liked most. Stays added by the test menu have stars but no saved praise, so it is worked out again.</summary>
        public static Praise MainPraise(Stay stay)
        {
            return stay.praise != Praise.None ? stay.praise : PointsOf(stay).First(point => point.IsPraise).Praise;
        }

        /// <summary>Something else they liked, for a longer review, or None. It isn't always the same one.</summary>
        public static Praise SecondPraise(Stay stay)
        {
            Praise main = MainPraise(stay);
            List<Praise> others = PointsOf(stay).Where(point => point.IsPraise && point.Praise != main).Select(point => point.Praise).ToList();
            return others.Count == 0 ? Praise.None : others[stay.number % others.Count];
        }

        /// <summary>True if the player can do something about it in the room where this guest slept.</summary>
        internal static bool IsAboutRoom(Complaint complaint)
        {
            switch (complaint)
            {
                case Complaint.ThinMattress:
                case Complaint.FarToilet:
                case Complaint.NoFan:
                case Complaint.BrokenFan:
                case Complaint.NoAc:
                case Complaint.BrokenAc:
                case Complaint.NoBathroom:
                case Complaint.Expensive:
                    return true;
                default:
                    return false;
            }
        }

        private static Complaint ComplaintAbout(TroubleKind trouble)
        {
            switch (trouble)
            {
                case TroubleKind.Power: return Complaint.NoPower;
                case TroubleKind.Water: return Complaint.NoWater;
                case TroubleKind.Wifi: return Complaint.NoWifi;
                default: return Complaint.Noise;
            }
        }

        private static Complaint ComplaintAbout(Facilities missing)
        {
            if ((missing & Facilities.Ac) != 0) return Complaint.NoAc;
            if ((missing & Facilities.Bathroom) != 0) return Complaint.NoBathroom;
            return (missing & Facilities.Breakfast) != 0 ? Complaint.NoBreakfast : Complaint.ThinMattress;
        }

        /// <summary>Decides everything once and writes it in the stay, so loading a saved game can't change it.</summary>
        internal static void Decide(Stay stay, EconomyValues values, Func<double> random, double extraTipChance = 0)
        {
            List<OpinionPoint> points = PointsOf(stay);
            stay.stars = Math.Max(1, Math.Min(5, UsualStars + points.Sum(point => point.Stars)));
            stay.praise = points.First(point => point.IsPraise).Praise;
            stay.complaint = points.Where(point => !point.IsPraise).Select(point => point.Complaint).FirstOrDefault();

            bool fastTowel = stay.Towel == TowelState.OnTime;
            bool noTowel = stay.Towel == TowelState.Never;
            double tipChance = noTowel ? 0 : values.TipChance + extraTipChance + (fastTowel ? values.ExtraTipChanceForFastTowel : 0)
                + (stay.servedBreakfast ? values.ExtraTipChanceForBreakfast : 0) + (stay.chattedAt > 0 ? values.ExtraTipChanceForChat : 0)
                + (stay.teaGivenAt > 0 ? values.ExtraTipChanceForTea : 0)
                + (stay.bed == RoomExtras.PremiumBed ? values.ExtraTipChanceForPremiumBed : 0);
            if (random() >= tipChance) return;
            double percent = LowestTipPercent + random() * (HighestTipPercent - LowestTipPercent);
            long tip = (long)Math.Round(stay.Total * percent / 100 / TipRounding, MidpointRounding.AwayFromZero) * TipRounding;
            stay.tip = Math.Min(values.HighestTip, Math.Max(TipRounding, tip));
        }
    }
}

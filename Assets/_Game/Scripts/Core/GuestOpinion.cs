using System;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum Praise { None, Clean, SoftMattress, FastTowel, NearToilet, CoolRoom }
    public enum Complaint { None, ThinMattress, SlowService, LateTowel, NoTowel, OldSheets, NoPaper, DirtyToilet, FarToilet, NoFan, BrokenFan, BrokenAc }

    /// <summary>What a guest thinks when leaving. It uses only what really happened during the stay.</summary>
    internal static class GuestOpinion
    {
        // Minutes from appearing on the street until paying. Walking to the table takes about 20 of them.
        private const int SlowServiceMinutes = 75;

        private const int LowestTipPercent = 3;
        private const int HighestTipPercent = 8;
        private const long TipRounding = 500;

        /// <summary>Decides everything once and writes it in the stay, so loading a saved game can't change it.</summary>
        public static void Decide(Stay stay, EconomyValues values, Func<double> random)
        {
            bool fastTowel = stay.Towel == TowelState.OnTime;
            bool noTowel = stay.Towel == TowelState.Never;
            bool lateTowel = stay.Towel == TowelState.Late;
            bool slowService = stay.paidAt - stay.arrivedAt > SlowServiceMinutes;

            int stars = stay.hadBetterMattress ? 4 : 3;
            if (fastTowel) stars += 1;
            if (lateTowel) stars -= 1;
            if (noTowel) stars -= 2;
            if (slowService) stars -= 1;
            if (stay.hadOldSheets) stars -= 1;
            if (stay.toiletProblem != ToiletProblem.None) stars -= 1;
            bool nearToilet = stay.withMother && Room.IsNearToilet(stay.roomNumber);
            if (nearToilet) stars += 1;
            if (stay.IgnoredMother) stars -= 1;
            bool coolRoom = stay.wantedFan && stay.hadFan && !stay.fanFailed;
            if (coolRoom) stars += 1;
            if (stay.IgnoredFan || stay.fanFailed) stars -= 1;
            stay.stars = Math.Max(1, Math.Min(5, stars));

            stay.praise = nearToilet ? Praise.NearToilet : coolRoom ? Praise.CoolRoom : fastTowel ? Praise.FastTowel : stay.hadBetterMattress ? Praise.SoftMattress : Praise.Clean;
            stay.complaint =
                noTowel ? Complaint.NoTowel :
                lateTowel ? Complaint.LateTowel :
                stay.fanFailed ? (stay.hadAc ? Complaint.BrokenAc : Complaint.BrokenFan) :
                stay.toiletProblem == ToiletProblem.NoPaper ? Complaint.NoPaper :
                stay.toiletProblem == ToiletProblem.Dirty ? Complaint.DirtyToilet :
                stay.hadOldSheets ? Complaint.OldSheets :
                slowService ? Complaint.SlowService :
                stay.IgnoredMother ? Complaint.FarToilet :
                stay.IgnoredFan ? Complaint.NoFan :
                stay.hadBetterMattress ? Complaint.None : Complaint.ThinMattress;

            double tipChance = noTowel ? 0 : values.TipChance + (fastTowel ? values.ExtraTipChanceForFastTowel : 0)
                + (stay.servedBreakfast ? values.ExtraTipChanceForBreakfast : 0);
            if (random() >= tipChance) return;
            double percent = LowestTipPercent + random() * (HighestTipPercent - LowestTipPercent);
            long tip = (long)Math.Round(stay.Total * percent / 100 / TipRounding, MidpointRounding.AwayFromZero) * TipRounding;
            stay.tip = Math.Min(values.HighestTip, Math.Max(TipRounding, tip));
        }
    }
}

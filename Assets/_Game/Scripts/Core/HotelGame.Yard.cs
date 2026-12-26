using System;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about filling the wait: sweeping the yard, inviting people from the street, and quick nights.
    public sealed partial class HotelGame
    {
        public const int LeafPiles = 3;

        private const int LeavesFall = 6 * 60;
        private const int FirstInvite = 8 * 60;
        private const int LastInvite = 20 * 60;
        private const int NightStarts = 22 * 60;

        private int leavesDay;
        private int invitesDay;
        private int invitesToday;
        private bool[] leaves = new bool[LeafPiles];
        private bool isQuickNight;

        /// <summary>Leaves lie in the yard for the first time.</summary>
        public event Action LeavesFell;

        /// <summary>The last leaves of today are gone.</summary>
        public event Action YardTidied;

        /// <summary>The time starts to run fast by itself.</summary>
        public event Action QuickNightStarted;

        // The yard

        /// <summary>Is this pile still there? Counted from 0.</summary>
        public bool HasLeaves(int pile) => leaves[pile];

        /// <summary>Everything is swept today. People from the street are easier to invite then.</summary>
        public bool IsYardTidy => leavesDay == Clock.Day && !leaves.Any(pile => pile);

        public bool Sweep(int pile)
        {
            if (!leaves[pile]) return false;
            leaves[pile] = false;
            Done();
            if (IsYardTidy) YardTidied?.Invoke();
            return true;
        }

        private void DropLeaves()
        {
            if (values.InvitesPerDay <= 0 || stays.Count < GuestsBeforeDemand || Clock.MinuteOfDay != LeavesFall) return;
            bool isFirstTime = leavesDay == 0;
            leavesDay = Clock.Day;
            leaves = Enumerable.Repeat(true, LeafPiles).ToArray();
            if (isFirstTime) LeavesFell?.Invoke();
            Done();
        }

        // People in the street

        /// <summary>How many people from the street became guests.</summary>
        public int InvitedGuests { get; private set; }

        /// <summary>True if there is a room for someone from the street, and the player hasn't asked too many people today.</summary>
        public bool CanInvite =>
            values.InvitesPerDay > 0 && stays.Count >= GuestsBeforeDemand && HasRoomForStranger
            && Clock.MinuteOfDay >= FirstInvite && Clock.MinuteOfDay < LastInvite
            && (invitesDay != Clock.Day || invitesToday < values.InvitesPerDay);

        private bool HasRoomForStranger => CanGuestArrive && guestDueAt < 0 && !IsBookedGuestDue;

        private void TakeStranger()
        {
            InvitedGuests++;
            guestDueAt = Clock.Minute;
            IsSkipping = false;
        }

        /// <summary>Asks someone in the street to stay. Returns true if they come along. Then IsGuestDue is true straight away.</summary>
        public bool Invite()
        {
            if (!CanInvite) return false;
            if (invitesDay != Clock.Day) invitesToday = 0;
            invitesDay = Clock.Day;
            invitesToday++;
            bool isSent = WillPakRtSendGuest;
            bool comes = isSent || random() < (IsYardTidy ? values.InviteChanceWhenTidy : values.InviteChance);
            if (comes)
            {
                if (isSent) favourGivenDay = 0; // Pak RT sends one person.
                TakeStranger();
            }
            Done();
            return comes;
        }

        // The night

        /// <summary>True while the night passes by itself, because there is nothing to do.</summary>
        public bool IsQuickNight => isQuickNight && IsSkipping;

        /// <summary>Everyone sleeps from 22.00 to 06.00, so the time runs fast without a press on Lewati, unless there is work.</summary>
        private void PassTheNight()
        {
            if (!values.NightsAreQuick) return;
            int minute = Clock.MinuteOfDay;
            if (minute >= LeavesFall && minute < NightStarts)
            {
                if (minute == LeavesFall && isQuickNight) IsSkipping = false;
                isQuickNight = false;
                return;
            }
            if (IsSkipping || !CanSkip || HasWorkAtNight) return;
            isQuickNight = true;
            IsSkipping = true;
            QuickNightStarted?.Invoke();
            Done();
        }

        private bool HasWorkAtNight =>
            Toilet.Problem != ToiletProblem.None || ShouldWash
            || rooms.Any(CanRepairFan) || (rooms.Any(room => room.State == RoomState.Dirty) && !WillCleanerClean);

        private void SaveYard(SaveData save)
        {
            save.leavesDay = leavesDay;
            save.leaves = Enumerable.Range(0, LeafPiles).Where(pile => leaves[pile]).ToList();
            save.invitesDay = invitesDay;
            save.invitesToday = invitesToday;
            save.invitedGuests = InvitedGuests;
            save.shelterAnsweredDay = shelterAnsweredDay;
            save.shelterTookRoomDay = shelterTookRoomDay;
        }

        private void RestoreYard(SaveData save)
        {
            leavesDay = save.leavesDay;
            foreach (int pile in save.leaves.Where(pile => pile >= 0 && pile < LeafPiles)) leaves[pile] = true;
            invitesDay = save.invitesDay;
            invitesToday = save.invitesToday;
            InvitedGuests = save.invitedGuests;
            shelterAnsweredDay = save.shelterAnsweredDay;
            shelterTookRoomDay = save.shelterTookRoomDay;
        }
    }
}

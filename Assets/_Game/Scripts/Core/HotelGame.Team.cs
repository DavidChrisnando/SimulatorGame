using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum HelperRole { Receptionist, Technician }

    /// <summary>What a helper costs and when the hotel is big enough for one. The numbers come from the EconomyConfig.</summary>
    [Serializable]
    public sealed class HelperValues
    {
        public HelperRole role;
        public long wage;
        public int roomsNeeded;
    }

    /// <summary>Someone who comes every day until the player ends it. The wage works like Sari's: paid in the morning, or a day off.</summary>
    [Serializable]
    public sealed class Helper
    {
        public HelperRole role;
        public bool isHired;
        /// <summary>The last day the player paid for, or 0.</summary>
        public int paidDay;
        /// <summary>The guests served or the things repaired on that day.</summary>
        public int doneToday;

        internal Helper Copy() => (Helper)MemberwiseClone();
    }

    // The part of the rules about the receptionist and the technician. The player hires and dismisses both with the phone.
    public sealed partial class HotelGame
    {
        public const int HelpersStart = 8 * 60;
        public const int HelpersEnd = 20 * 60;

        // The walk from the street takes about 20 minutes. After this the guest really stands and waits.
        private const int MinutesBeforeReceptionistHelps = 35;

        private readonly List<Helper> helpers = new List<Helper>();

        /// <summary>A helper stays home today, because there isn't enough money for the wage.</summary>
        public event Action<HelperRole> HelperStayedHome;

        /// <summary>The receptionist served this guest. The payment itself is told by GuestPaid.</summary>
        public event Action<Guest> ReceptionistServed;

        private HelperValues ValuesOf(HelperRole role) => values.Helpers?.FirstOrDefault(item => item.role == role);

        /// <summary>True once Sari can be hired. From then on there is a team to manage.</summary>
        public bool HasTeam => Level >= LevelGoal.CleanerLevel;

        /// <summary>False if this version of the game doesn't have this helper.</summary>
        public bool HasHelper(HelperRole role) => ValuesOf(role) != null;

        public long WageOf(HelperRole role) => ValuesOf(role)?.wage ?? 0;
        public int RoomsNeededFor(HelperRole role) => ValuesOf(role)?.roomsNeeded ?? 0;
        public bool IsHired(HelperRole role) => Find(role).isHired;
        public int DoneToday(HelperRole role) => Find(role).paidDay == Clock.Day ? Find(role).doneToday : 0;

        public bool IsPaidToday(HelperRole role) => Find(role).paidDay == Clock.Day;

        /// <summary>At work now: paid for today, and between 08.00 and 20.00.</summary>
        public bool IsAtWork(HelperRole role) => IsPaidToday(role) && Clock.MinuteOfDay >= HelpersStart && Clock.MinuteOfDay < HelpersEnd;

        /// <summary>With few rooms there isn't enough work for one.</summary>
        public bool CanHire(HelperRole role) => IsOpen && HasHelper(role) && !IsHired(role) && rooms.Count(room => room.IsBuilt) >= RoomsNeededFor(role);

        /// <summary>Hiring costs nothing. The work starts at the next 08.00, when the first wage is paid.</summary>
        public bool Hire(HelperRole role)
        {
            if (!CanHire(role)) return false;
            Find(role).isHired = true;
            return Done();
        }

        /// <summary>Someone who is already paid for today still finishes the day.</summary>
        public bool Dismiss(HelperRole role)
        {
            if (!IsHired(role)) return false;
            Find(role).isHired = false;
            return Done();
        }

        private Helper Find(HelperRole role)
        {
            Helper helper = helpers.Find(item => item.role == role);
            if (helper != null) return helper;
            helper = new Helper { role = role };
            helpers.Add(helper);
            return helper;
        }

        private void LetHelpersWork()
        {
            if (values.Helpers == null) return;
            if (Clock.MinuteOfDay == HelpersStart)
            {
                foreach (Helper helper in helpers.Where(item => item.isHired).ToList()) PayHelper(helper);
            }
            if (IsAtWork(HelperRole.Receptionist)) LetReceptionistServe();
            if (IsAtWork(HelperRole.Technician)) LetTechnicianRepair();
        }

        private void PayHelper(Helper helper)
        {
            if (helper.paidDay == Clock.Day) return;
            TransactionKind kind = helper.role == HelperRole.Receptionist ? TransactionKind.ReceptionistWage : TransactionKind.TechnicianWage;
            if (Wallet.TrySpend(WageOf(helper.role), kind))
            {
                helper.paidDay = Clock.Day;
                helper.doneToday = 0;
            }
            else
            {
                IsSkipping = false;
                HelperStayedHome?.Invoke(helper.role);
            }
            Done();
        }

        // The receptionist

        /// <summary>
        /// The best free room for the guest at the table: one that has what they ask for, and of those the one that earns most.
        /// Null if there is none.
        /// </summary>
        public Room BestRoomFor(Guest guest)
        {
            return RoomsFor(guest)
                .OrderBy(room => Each(MissingFor(guest, room)).Count())
                .ThenByDescending(room => guest.BringsMother && HasToiletNear(room))
                .ThenByDescending(room => PriceFor(guest, room))
                .FirstOrDefault();
        }

        private void LetReceptionistServe()
        {
            Guest guest = GuestAtTable;
            if (guest == null || Clock.Minute < guest.ArrivedAt + MinutesBeforeReceptionistHelps) return;
            if (!ServeWithoutOwner(guest)) return;
            Find(HelperRole.Receptionist).doneToday++;
            ReceptionistServed?.Invoke(guest);
            Done();
        }

        /// <summary>
        /// The same steps as the conversation of the player, always with the friendly answer. So nobody leaves angry, but the owner,
        /// who can keep the price or choose a room, earns a little more. Returns true if the guest paid.
        /// </summary>
        private bool ServeWithoutOwner(Guest guest)
        {
            if (BestRoomFor(guest) == null || LeavesBecauseOfPrice()) return false;
            WelcomeBack();
            if (!guest.HasAgreed && guest.Bargains) AnswerBargain(BargainAnswer.GiveDiscount);
            if (!guest.HasAgreed && IsWishMissing && !AnswerWish(true)) return false;
            if (!guest.HasAgreed && guest.State == GuestState.AtTable) AnswerQuestion();
            if (!guest.HasAgreed) return false;
            if (IsMothersRoomMissing) SetMothersDiscount(true);
            Room room = BestRoomFor(guest);
            if (MindsPriceOf(room)) AnswerPrice(true);
            return AssignRoom(room) && CollectPayment();
        }

        // The technician

        /// <summary>The repairs are part of the wage. The owner may still be quicker.</summary>
        private void LetTechnicianRepair()
        {
            if (Fans.BrokenRoom == 0) return;
            Room room = rooms[Fans.BrokenRoom - 1];
            if (!CanRepairFan(room) || room == OwnerRoom) return;
            jobs.Remove(JobIn(room, room.RepairKind));
            Fans.CallTechnician(Clock.Minute, TechnicianMinutes(room));
            Find(HelperRole.Technician).doneToday++;
            Done();
        }

        private void SaveTeam(SaveData save) => save.helpers.AddRange(helpers.Select(helper => helper.Copy()));

        private void RestoreTeam(SaveData save)
        {
            if (save.helpers != null) helpers.AddRange(save.helpers.Select(helper => helper.Copy()));
        }
    }
}

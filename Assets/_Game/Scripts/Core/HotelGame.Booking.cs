using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelJuragan.Core
{
    // The part of the rules about the room that someone books by phone, for a wedding in the neighbourhood or for a trip.
    public sealed partial class HotelGame
    {
        private const int BookingAskedAt = 9 * 60;
        private const int BookedGuestComesAt = 14 * 60;
        private const int MinutesBookedGuestWaits = 30;
        private const int MinutesToWalkUp = 20;
        // The time to clean a room between the last guest and the booked one.
        private const int MinutesToPrepare = 60;
        private const int StaysBeforeBookings = 3;
        private const int StarsForMoreBookings = 2;
        // The celebrations take turns, and the first of these is a wedding. Texts.txt has their names, in this order.
        private const int KindsOfEvent = 3;
        private const int StarsForBrokenBooking = 1;

        /// <summary>Someone wants to book a room for tomorrow.</summary>
        public event Action<Booking> BookingAsked;

        /// <summary>The booked guest is here, but no room is ready. They wait a little.</summary>
        public event Action<Booking> BookedGuestWaits;

        /// <summary>The latest booking, or null before the first one.</summary>
        public Booking Booking { get; private set; }

        public bool HasBookingToAnswer => Booking != null && Booking.state == BookingState.Asked;
        public bool HasBookedGuest => Booking != null && Booking.state == BookingState.Accepted;

        /// <summary>When the booked guest comes, as a minute on the game clock.</summary>
        public long BookedArrival => GameClock.StartOfDay(Booking.day) + BookedGuestComesAt;

        /// <summary>The booked guest leaves at this minute if there still is no room.</summary>
        public long BookedGuestLeavesAt => BookedArrival + MinutesBookedGuestWaits;

        /// <summary>True while the booked guest is here and no room is ready.</summary>
        public bool IsBookedGuestWaiting => IsBookedGuestOutside && Clock.Minute >= BookedArrival;

        /// <summary>True from a little before the booked guest arrives, if no room is ready, until they come in or leave.</summary>
        public bool IsBookedGuestOutside =>
            HasBookedGuest && Clock.Minute >= BookedArrival - MinutesToWalkUp && BookedGuestOnTheWay == null
            && !rooms.Any(room => room.State == RoomState.Ready);

        /// <summary>From the morning of the booked day, nobody else gets this room.</summary>
        public bool IsKeptForBooking(Room room) => IsHeld(room) && Clock.Day >= Booking.day;

        private bool IsHeld(Room room) => HasBookedGuest && Booking.roomNumber == room.Number;

        private Guest BookedGuestOnTheWay => guests.Find(guest => guest.IsBooked && (guest.State == GuestState.Arriving || guest.State == GuestState.AtTable));

        private bool IsReceptionFree => !guests.Any(guest => guest.State == GuestState.Arriving || guest.State == GuestState.AtTable);

        private bool IsBookedGuestDue => HasBookedGuest && Clock.Minute >= BookedArrival && IsReceptionFree && rooms.Any(room => room.State == RoomState.Ready);

        // The answer

        /// <summary>Can this room be promised? Not if someone is still in it by then, or is about to get it for longer.</summary>
        public bool CanBook(Room room)
        {
            if (!HasBookingToAnswer || !room.IsBuilt) return false;
            Guest inside = guests.Find(guest => guest.Room == room && guest.HasPaid);
            if (inside != null) return inside.Stay.checkOutAt + MinutesToPrepare <= BookedArrival;
            Guest next = guests.Find(guest => guest.State == GuestState.Arriving || guest.State == GuestState.AtTable);
            bool needsThisRoom = next != null && (next.Room == room || !rooms.Any(other => other != room && other.State == RoomState.Ready));
            return !needsThisRoom || LeavesInTime(next.Length);
        }

        /// <summary>What a booked guest pays for this room: a little more than usual, because the player keeps it free.</summary>
        public long BookingPrice(Room room) => UsualPrice(room) + BookingExtra(room);

        private long BookingExtra(Room room)
        {
            double price = UsualPrice(room) * (100 + values.BookingExtraPercent) / 100.0;
            return (long)Math.Round(price / PriceRounding, MidpointRounding.AwayFromZero) * PriceRounding - UsualPrice(room);
        }

        /// <summary>Promises this room for the price that is shown.</summary>
        public bool AcceptBooking(Room room)
        {
            if (!CanBook(room)) return false;
            Booking.state = BookingState.Accepted;
            Booking.roomNumber = room.Number;
            Booking.price = BookingPrice(room);
            Booking.extra = BookingExtra(room);
            return Done();
        }

        public bool DeclineBooking()
        {
            if (!HasBookingToAnswer) return false;
            Booking.state = BookingState.Declined;
            return Done();
        }

        // Holding the room

        /// <summary>Can this guest have this room now? A held room still takes guests who leave in time.</summary>
        public bool IsFreeFor(Guest guest, Room room)
        {
            if (room.State != RoomState.Ready) return false;
            // The booked guest gets the room they were promised. Another one is only the way out if that one isn't ready.
            if (guest.IsBooked) return IsHeld(room) || rooms[Booking.roomNumber - 1].State != RoomState.Ready;
            return !IsHeld(room) || LeavesInTime(guest.Length);
        }

        private bool LeavesInTime(StayLength length)
        {
            long leavesAt = length == StayLength.Rest ? Clock.Minute + values.RestMinutes : GameClock.StartOfDay(LeavingDay(length)) + LastCheckOut;
            return leavesAt + MinutesToPrepare <= BookedArrival;
        }

        // What happens by itself

        private void CheckBooking()
        {
            if (values.TakesBookings && Clock.MinuteOfDay == BookingAskedAt) AskForBooking();
            if (HasBookingToAnswer && Clock.Day >= Booking.day)
            {
                Booking.state = BookingState.Declined; // The guest found another place in the meantime.
                Done();
            }
            // Someone else can keep the table busy, but the booked guest doesn't wait past midnight for that.
            // One who was at the table when the game was saved is due again, so that guest isn't lost.
            bool isTooLate = HasBookedGuest && Clock.Day > Booking.day && BookedGuestOnTheWay == null && !IsBookedGuestDue;
            if (!IsBookedGuestWaiting && !isTooLate) return;
            if (isTooLate || Clock.Minute >= BookedGuestLeavesAt)
            {
                Booking.state = BookingState.Broken;
                IsSkipping = false;
                Miss(Booking.guestNumber, MissedReason.BookingBroken);
                Done();
            }
            else if (Clock.Minute == BookedArrival)
            {
                IsSkipping = false;
                BookedGuestWaits?.Invoke(Booking);
                Done();
            }
        }

        private void AskForBooking()
        {
            int tomorrow = Clock.Day + 1;
            bool isKnown = stays.Count >= StaysBeforeBookings && rooms.Any(room => room.IsBuilt);
            // On a day with another celebration the hotel is full anyway.
            bool isTrip = Stars >= StarsForMoreBookings && values.DaysBetweenBookings > 0 && tomorrow % values.DaysBetweenBookings == 0 && !Demand.IsEvent(tomorrow, values);
            if (!(IsWedding(tomorrow) || isTrip) || !isKnown || HasBookedGuest) return;
            Booking = new Booking { day = tomorrow, guestNumber = ChooseWhoBooks() };
            IsSkipping = false;
            BookingAsked?.Invoke(Booking);
            Done();
        }

        /// <summary>True if this booking is for a wedding, and not for an ordinary trip.</summary>
        public bool IsBookedForWedding => Booking != null && IsWedding(Booking.day);

        private bool IsWedding(int day) => Demand.IsEvent(day, values) && (day - values.FirstEventDay) / values.DaysBetweenEvents % KindsOfEvent == 0;

        /// <summary>Someone who was happy here and isn't here now, or a new guest.</summary>
        private int ChooseWhoBooks()
        {
            List<int> happy = stays.Where(stay => stay.stars >= HappyStars && guests.All(guest => guest.Number != stay.guestNumber))
                .Select(stay => stay.guestNumber).Distinct().ToList();
            return happy.Count > 0 ? happy[(int)(random() * happy.Count)] : (int)(random() * 1000);
        }

        private Guest NewBookedGuest()
        {
            return new Guest(false) { Number = Booking.guestNumber, IsBooked = true, HasAgreed = true };
        }

        /// <summary>
        /// The difference between the normal price and what the booked guest pays. In a cheaper room they pay less, and in a
        /// better one never more than they were promised. The extra for keeping a room free stays the same.
        /// </summary>
        private long PriceChangeForBooking(Room room) => Math.Min(Booking.price - Booking.extra, UsualPrice(room)) + Booking.extra - RoomPrice(room);

        private void KeepBooking(Stay stay)
        {
            Booking.state = BookingState.Kept;
            Booking.roomNumber = stay.roomNumber;
            Booking.price = stay.Total;
        }

        // Reviews

        /// <summary>The stars of all reviews, the oldest first. A broken booking counts as one too, although that guest never stayed.</summary>
        private IEnumerable<int> AllStars()
        {
            var reviews = stays.Where(stay => stay.stars > 0).Select(stay => (minute: stay.paidAt, stay.stars));
            var broken = missed.Where(guest => guest.reason == MissedReason.BookingBroken).Select(guest => (guest.minute, stars: StarsForBrokenBooking)).ToList();
            return (broken.Count == 0 ? reviews : reviews.Concat(broken).OrderBy(review => review.minute)).Select(review => review.stars);
        }

        // Saving. A booked guest who hasn't paid yet simply comes again after loading.

        private void SaveBooking(SaveData save)
        {
            if (Booking != null) save.booking = Booking.Copy();
        }

        private void RestoreBooking(SaveData save)
        {
            if (save.booking != null && save.booking.day > 0) Booking = save.booking.Copy();
        }
    }
}

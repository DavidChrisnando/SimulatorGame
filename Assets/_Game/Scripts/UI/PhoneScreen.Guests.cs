using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;

namespace HotelJuragan.UI
{
    // The pages about guests: bookings, trouble, missed guests, reviews, complaints and stories.
    public sealed partial class PhoneScreen
    {
        /// <summary>Someone who wants to book a room for tomorrow. One row for each room, and one to say no.</summary>
        private void AddMessage()
        {
            string time = GameClock.FormatTime(game.BookedArrival);
            string name = texts.GuestName(game.Booking.guestNumber);
            rows.Add(new Row { Words = name + ": \"" + texts.Get(game.IsBookedForWedding ? "booking.ask" : "booking.ask_trip", time) + "\"" });
            if (game.Booking.state == BookingState.Accepted)
            {
                rows.Add(new Row { Words = name + ": \"" + texts.Get("booking.thanks", time) + "\"" });
                rows.Add(new Row { Words = texts.Get("booking.held", game.Booking.roomNumber) });
            }
            else if (game.Booking.state == BookingState.Declined)
            {
                rows.Add(new Row { Words = name + ": \"" + texts.Get("booking.sorry") + "\"" });
            }
            if (!game.HasBookingToAnswer) return;

            // Saying no stays on every page. With more rooms than fit, the buttons below turn the page.
            int roomsOnPage = rowButtons.Length - 2;
            List<Room> built = game.Rooms.Where(room => room.IsBuilt).ToList();
            rowCount = (built.Count + roomsOnPage - 1) / roomsOnPage * rowButtons.Length;
            foreach (Room room in built.Skip(firstRow / rowButtons.Length * roomsOnPage).Take(roomsOnPage))
            {
                bool canBook = game.CanBook(room);
                rows.Add(new Row
                {
                    Words = texts.Get(canBook ? "booking.accept" : "booking.no_room", room.Number, time),
                    Value = canBook ? Rupiah.Format(game.BookingPrice(room)) : "",
                    Tapped = !canBook ? (Action)null : () => Answer(() => game.AcceptBooking(room))
                });
            }
            rows.Add(new Row { Words = texts.Get("booking.decline"), Tapped = () => Answer(() => game.DeclineBooking()) });

            void Answer(Func<bool> answer)
            {
                answer();
                ShowRows(PhonePage.Message, 0);
            }
        }

        /// <summary>What bothers the guests now, and what the player can do about it.</summary>
        private void AddTrouble()
        {
            Trouble trouble = game.Trouble;
            string number = ((int)trouble.Kind).ToString();
            if (trouble.Kind == TroubleKind.None)
            {
                rows.Add(new Row { Words = texts.Get("trouble.none") });
                return;
            }
            if (trouble.Kind != TroubleKind.Noise)
            {
                rows.Add(new Row { Words = texts.Get("trouble.about." + number) });
                if (trouble.RepairedAt > 0) rows.Add(new Row { Words = texts.Get("trouble.repaired_at", GameClock.FormatTime(trouble.RepairedAt)) });
                else rows.Add(TroubleRow(texts.Get("trouble.solve." + number), Price(game.TroubleCost), game.CanSolveTrouble, () => game.SolveTrouble()));
                return;
            }
            rows.Add(new Row { Words = texts.Get("trouble.about.4", texts.GuestName(game.DisturbedGuest.Number), trouble.RoomNumber, trouble.NoisyRoom) });
            rows.Add(TroubleRow(texts.Get(trouble.WasAskedForQuiet ? "noise.still" : "noise.ask", trouble.NoisyRoom), "", game.CanAskForQuiet, () => game.AskForQuiet()));
            Room other = game.RoomToMoveTo;
            rows.Add(TroubleRow(other == null ? texts.Get("noise.no_room") : texts.Get("noise.move", other.Number), "", other != null, () => game.MoveDisturbedGuest()));
            rows.Add(TroubleRow(texts.Get("noise.refund"), Price(game.Refund), game.CanGiveRefund, () => game.GiveRefund()));
        }

        private string Price(long cost) => cost > 0 ? "-" + Rupiah.Format(cost) : texts.Get("trouble.free");

        private Row TroubleRow(string words, string value, bool canTap, Action solve)
        {
            return new Row
            {
                Words = words,
                Value = value,
                Tapped = !canTap ? (Action)null : () =>
                {
                    solve();
                    if (game.HasTroubleToSolve) ShowRows(PhonePage.Trouble, 0);
                    else Close(); // The player sees at once that it is over.
                }
            };
        }

        private void AddMissed()
        {
            foreach (MissedGuest guest in OnThisPage(game.Missed))
            {
                string reason = texts.Get("missed.reason." + ((int)guest.reason + 1));
                rows.Add(new Row
                {
                    Words = texts.GuestName(guest.guestNumber) + "\n" + texts.DayAndTime(guest.minute),
                    Value = reason
                });
            }
        }

        /// <summary>First the complaints of this week, and then every review. A tap opens it.</summary>
        private void AddReviews()
        {
            var reviews = game.Stays.Where(stay => stay.stars > 0).ToList();
            if (reviews.Count == 0) return;
            var first = new List<Row> { ComplaintsRow() };
            int known = Enumerable.Range(1, texts.CountLines("guest.name")).Sum(PartsKnown);
            if (known > 0) first.Add(StoriesRow(known));
            if (game.QuestsDone > 0 || game.IsQuestStarted || game.IsQuestStepReady) first.Add(QuestsRow());
            rowCount = reviews.Count + first.Count;
            int end = Math.Min(rowCount, firstRow + rowButtons.Length);
            for (int i = firstRow; i < end; i++) rows.Add(i < first.Count ? first[i] : ReviewRow(reviews[reviews.Count - 1 - (i - first.Count)]));
        }

        /// <summary>How much of the story of this name guests have told in chats.</summary>
        private int PartsKnown(int name) => Math.Min(texts.CountLines("story." + name), game.StoryPartsFrom(number => texts.NameNumber(number) == name));

        private Row StoriesRow(int known)
        {
            int all = Enumerable.Range(1, texts.CountLines("guest.name")).Sum(name => texts.CountLines("story." + name));
            return new Row
            {
                Words = texts.Get("story.title") + "\n" + texts.Get("story.about"),
                Value = known + "/" + all,
                Tapped = () => ShowRows(PhonePage.Stories, 0)
            };
        }

        private Row QuestsRow() => new Row
        {
            Words = texts.Get("quest.title") + "\n" + texts.Get("quest.about"),
            Value = game.QuestsDone + "/" + Quest.All.Count,
            Tapped = () => ShowRows(PhonePage.Quests, 0)
        };

        /// <summary>The story that goes on now, then what is over with its keepsake, and how many are still to come.</summary>
        private void AddQuests()
        {
            var all = new List<Row>();
            if (game.QuestNumber > 0 && (game.IsQuestStarted || game.IsQuestStepReady))
            {
                all.Add(new Row
                {
                    Words = texts.Get($"quest.{game.QuestNumber}.title") + "\n" + texts.Get(game.IsQuestStepReady ? $"quest.{game.QuestNumber}.step.{game.QuestSteps + 1}" : "quest.tomorrow"),
                    Value = game.QuestSteps + "/" + Quest.All[game.QuestNumber - 1].Steps.Count
                });
            }
            for (int number = game.QuestsDone; number > 0; number--)
            {
                all.Add(new Row { Words = texts.Get($"quest.{number}.title") + "\n" + texts.Get($"quest.{number}.kept"), Value = texts.Get("quest.over") });
            }
            int more = Quest.All.Count - all.Count;
            if (more > 0) all.Add(new Row { Words = texts.Get("quest.more", more) });
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        /// <summary>Everyone who told something, or all parts of one story. The player can look up how it went on.</summary>
        private void AddStories()
        {
            if (shownStory > 0)
            {
                int parts = texts.CountLines("story." + shownStory);
                for (int part = 1; part <= parts; part++)
                {
                    rows.Add(new Row { Words = texts.Get(part <= PartsKnown(shownStory) ? $"story.{shownStory}.{part}" : "story.next") });
                }
                return;
            }
            List<int> names = Enumerable.Range(1, texts.CountLines("guest.name")).Where(name => PartsKnown(name) > 0).ToList();
            rowCount = names.Count;
            foreach (int name in names.Skip(firstRow).Take(rowButtons.Length))
            {
                rows.Add(new Row
                {
                    Words = texts.Get("guest.name." + name) + "\n" + texts.Get($"story.{name}.{PartsKnown(name)}"),
                    Value = PartsKnown(name) + "/" + texts.CountLines("story." + name),
                    Tapped = () =>
                    {
                        shownStory = name;
                        firstName = firstRow;
                        ShowRows(PhonePage.Stories, 0);
                    }
                });
            }
        }

        /// <summary>A tap opens the list, if there is anything on it.</summary>
        private Row ComplaintsRow()
        {
            List<ComplaintCount> complaints = game.Complaints(DaysInWeek);
            bool isEmpty = complaints.Count == 0;
            return new Row
            {
                Words = texts.Get("complaints.title") + "\n" + (isEmpty ? texts.Get("complaints.none") : texts.Get("complaints.most", NameOf(complaints[0].Complaint))),
                Value = isEmpty ? "" : texts.Get("complaints.open"),
                Tapped = isEmpty ? (Action)null : () => ShowRows(PhonePage.Complaints, 0)
            };
        }

        /// <summary>What to improve first: every complaint of this week, how many guests had it, and what helps.</summary>
        private void AddComplaints()
        {
            DaySummary week = game.LastDays(DaysInWeek);
            var all = new List<Row> { new Row { Words = texts.Get("complaints.about", week.Reviews, GameTexts.OneDecimal(week.Stars)) } };
            foreach (ComplaintCount item in game.Complaints(DaysInWeek))
            {
                all.Add(new Row
                {
                    Words = texts.Get(item.Rooms.Count > 0 && item.Rooms.Count <= MostNamedRooms ? "complaints.row_rooms" : "complaints.row", NameOf(item.Complaint), item.Guests, string.Join(", ", item.Rooms)) + "\n" + texts.Get("review.advice." + (int)item.Complaint),
                    Value = item.StarsLost > 0 ? texts.Get("complaints.lost", item.StarsLost) : ""
                });
            }
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        // Inside a review these words stand in the middle of a sentence. Here they come first.
        private string NameOf(Complaint complaint)
        {
            string words = texts.Get("review.complaint." + (int)complaint);
            return char.ToUpperInvariant(words[0]) + words.Substring(1);
        }

        private Row ReviewRow(Stay stay)
        {
            return new Row
            {
                Words = texts.Get("review.from", texts.GuestName(stay.guestNumber), stay.roomNumber) + "\n" + ReviewWords(stay),
                Value = Score(stay),
                Tapped = () =>
                {
                    reviewedStay = stay;
                    firstReview = firstRow;
                    ShowRows(PhonePage.Review, 0);
                }
            };
        }

        // A number, because stars are only for the class of the hotel.
        private string Score(Stay stay) => texts.Get("review.score", stay.stars);

        /// <summary>One review: everything this guest liked and minded, and what it did to the score.</summary>
        private void AddReview()
        {
            Stay stay = reviewedStay;
            var all = new List<Row>
            {
                new Row { Words = texts.Get("review.from", texts.GuestName(stay.guestNumber), stay.roomNumber) + "\n" + texts.DayAndTime(stay.leftAt), Value = Score(stay) }
            };
            foreach (OpinionPoint point in GuestOpinion.PointsOf(stay))
            {
                string words = point.IsPraise ? texts.Get("review.liked", Exactly(stay, point))
                    : texts.Get("review.minded", Exactly(stay, point)) + "\n" + texts.Get("review.advice." + (int)point.Complaint);
                all.Add(new Row { Words = words, Value = point.Stars == 0 ? "" : (point.Stars > 0 ? "+" : "-") + Math.Abs(point.Stars) });
            }
            all.Add(new Row { Words = texts.Get("review.receipt"), Tapped = () => ShowReceipt(stay) });
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        private string ReviewWords(Stay stay)
        {
            string praise = texts.Get("review.praise." + (int)GuestOpinion.MainPraise(stay));
            if (stay.complaint != Complaint.None)
            {
                int way = 1 + stay.number % texts.CountLines("review.mixed");
                return texts.Get("review.mixed." + way, praise, texts.Get("review.complaint." + (int)stay.complaint));
            }
            Praise second = GuestOpinion.SecondPraise(stay);
            return second == Praise.None ? texts.Get("review.good", praise) : texts.Get("review.good_both", praise, InSentence(texts.Get("review.praise." + (int)second)));
        }

        // "Sarapan enak" becomes "sarapan enak", and "AC dingin" stays as it is.
        private static string InSentence(string words) => words.Length > 1 && char.IsUpper(words[1]) ? words : char.ToLowerInvariant(words[0]) + words.Substring(1);

        /// <summary>What happened to this guest, with the minutes or the money where that says more than the usual words.</summary>
        private string Exactly(Stay stay, OpinionPoint point)
        {
            switch (point.Praise)
            {
                case Praise.FastTowel: return InMinutes("review.exact.fast_towel", "review.exact.towel_in_time", stay.towelGivenAt - stay.towelAskedAt);
                case Praise.GoodPrice: return texts.Get("review.exact.cheap", Rupiah.Format(-stay.aboveUsual));
                case Praise.FastService: return InMinutes("review.exact.fast_service", "review.exact.no_queue", stay.paidAt - stay.arrivedAt);
                case Praise.None: break;
                default: return InSentence(texts.Get("review.praise." + (int)point.Praise));
            }
            switch (point.Complaint)
            {
                case Complaint.SlowService: return texts.Get("review.exact.slow", stay.paidAt - stay.arrivedAt);
                case Complaint.LateTowel: return texts.Get("review.exact.late_towel", stay.towelGivenAt - stay.towelDueAt);
                case Complaint.Expensive: return texts.Get("review.exact.expensive", Rupiah.Format(stay.aboveUsual));
                default: return texts.Get("review.complaint." + (int)point.Complaint);
            }
        }

        /// <summary>Praise only names the minutes when there are few. "In 58 minutes" would be right, but it doesn't sound like praise.</summary>
        private string InMinutes(string withNumber, string withoutNumber, long minutes)
        {
            return minutes >= 1 && minutes <= MostMinutesInPraise ? texts.Get(withNumber, minutes) : texts.Get(withoutNumber);
        }
    }
}

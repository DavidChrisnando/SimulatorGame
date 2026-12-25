using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Serving a guest at the table: choose a room, which also takes the payment. Only a wish or a bargain asks for an answer first.</summary>
    public sealed class GuestConversation : MonoBehaviour
    {
        private const float TiredChance = 0.4f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private HotelGame game;

        private void Start()
        {
            game = director.Game;
            director.ServeGuestRequested += Serve;
        }

        private void OnDestroy()
        {
            if (director != null) director.ServeGuestRequested -= Serve;
        }

        private string Words(string id, params object[] values) => director.Texts.Get(id, values);

        private void Serve()
        {
            Guest guest = game.GuestAtTable;
            if (guest == null || game.LeavesBecauseOfPrice()) return;
            game.WelcomeBack(); // Does nothing for a new guest.
            if (guest.HasAgreed) ChooseRoom(Words(guest.IsBooked ? "booking.here" : "question.reply"));
            else if (guest.Bargains) ShowBargain();
            else if (guest.Wishes != Facilities.None) AskForWish();
            else if (game.AnswerQuestion()) ChooseRoom(Question(guest));
        }

        /// <summary>What an ordinary guest says. It tells how long they want to stay.</summary>
        private string Question(Guest guest)
        {
            if (guest.Length == StayLength.Rest) return Words(director.RandomLine("question.rest"));
            guest.IsTired = guest.Length == StayLength.Night && Random.value < TiredChance;
            if (guest.IsTired) return Words(director.RandomLine("question.tired"));
            return guest.Length == StayLength.Night ? Words(director.RandomLine("question")) : Words(director.RandomLine("question.long"), HotelGame.NightsOf(guest.Length));
        }

        /// <summary>A guest who asks for something. Without it the player gives a discount or risks a star, and some guests insist.</summary>
        private void AskForWish()
        {
            Guest guest = game.GuestAtTable;
            string wish = Wish(guest);
            if (!game.IsWishMissing)
            {
                if (game.AnswerQuestion()) ChooseRoom(wish);
                return;
            }
            panel.Talk(NameAndLength(guest), Portraits.Of(director, guest), wish, Words("talk.answer"),
                new Choice(Words("fan.sorry"), () => AnswerWish(false)),
                new Choice(Words("fan.discount", Rupiah.Format(game.DiscountAmount)), () => AnswerWish(true)));
        }

        private string Wish(Guest guest)
        {
            if (guest.IsFromOffice) return Words("office.ask", Rupiah.Format(game.OfficeExtra));
            if (guest.Wishes == Facilities.Fan && !guest.Insists) return Words("fan.ask");
            List<string> names = HotelGame.Each(guest.Wishes).Select(one => Words("wish." + one.ToString().ToLowerInvariant())).ToList();
            return Words(guest.Insists ? "wish.insist" : "wish.ask", names.Count == 1 ? names[0] : Words("wish.and", names[0], names[1]));
        }

        private string NameAndLength(Guest guest) => Words("length.of", director.Texts.GuestName(guest.Number), Length(guest));

        private string Length(Guest guest) => Words("length." + ((int)guest.Length + 1));

        private void AnswerWish(bool withDiscount)
        {
            Guest guest = game.GuestAtTable;
            // A guest who insisted may walk away and says so.
            if (game.AnswerWish(withDiscount) && guest.HasAgreed) ChooseRoom(Words(withDiscount ? director.RandomLine("bargain.reply_discount") : "fan.reply"));
        }

        /// <summary>One line with what a returning guest remembers. It is always true, because it comes from the last stay.</summary>
        private string Memory(Guest guest)
        {
            Stay last = guest.LastStay;
            switch (game.MemoryOf(guest))
            {
                case GuestMemory.BringsMother: return Words("return.mother", RoomsNearToilet());
                case GuestMemory.Mother: return Words("return.after_mother", last.roomNumber);
                case GuestMemory.Towel: return Words("return.towel", last.roomNumber);
                case GuestMemory.Breakfast: return Words("return.breakfast");
                case GuestMemory.SoftMattress: return Words("return.mattress", last.roomNumber);
                case GuestMemory.MoreRooms: return Words(last.hotelRooms == 1 ? "return.one_room" : "return.few_rooms", last.hotelRooms);
                case GuestMemory.NewStar: return Words("return.star", game.Stars);
                case GuestMemory.NewMattress: return Words("return.new_mattress", last.roomNumber);
                case GuestMemory.NewBed: return Words("return.new_bed", last.roomNumber);
                case GuestMemory.NewAc: return Words("return.new_ac", last.roomNumber);
                case GuestMemory.NewBathroom: return Words("return.new_bathroom", last.roomNumber);
                default: return Words(game.IsFreeFor(guest, game.Rooms[last.roomNumber - 1]) ? "return.same_room" : "return.same_room_taken", last.roomNumber);
            }
        }

        /// <summary>The numbers of the rooms that suit the mother, such as "1, 3 atau 4".</summary>
        private string RoomsNearToilet()
        {
            List<string> numbers = game.Rooms.Where(room => room.IsBuilt && HotelGame.HasToiletNear(room)).Select(room => room.Number.ToString()).ToList();
            if (numbers.Count == 1) return numbers[0];
            return Words("list.or", string.Join(", ", numbers.Take(numbers.Count - 1)), numbers[numbers.Count - 1]);
        }

        /// <summary>The mother needs a room near the toilet, and none is free. Each answer costs something else: time, money or a star.</summary>
        private void ChooseWithoutMothersRoom()
        {
            var choices = new List<Choice>();
            Room near = game.Rooms.FirstOrDefault(room => HotelGame.HasToiletNear(room) && room.State == RoomState.Dirty);
            Room other = game.GuestAtTable.Room ?? game.Rooms.FirstOrDefault(room => game.IsFreeFor(game.GuestAtTable, room));
            if (near != null) choices.Add(new Choice(Words("return.clean_first", near.Number), null));
            if (other != null)
            {
                choices.Add(new Choice(Words("return.discount", other.Number, Rupiah.Format(game.DiscountAmount)), () => TakeOther(true)));
                choices.Add(new Choice(Words("assign.room", other.Number, Rupiah.Format(game.RoomPrice(other))), () => TakeOther(false)));
            }
            panel.Talk(NameAndLength(game.GuestAtTable), Portraits.Of(director, game.GuestAtTable), Memory(game.GuestAtTable), Words("talk.answer"), choices.ToArray());

            void TakeOther(bool withDiscount)
            {
                game.SetMothersDiscount(withDiscount);
                TakePayment(other);
            }
        }

        private void ShowBargain()
        {
            string discount = Rupiah.Format(game.DiscountAmount);
            panel.Talk(NameAndLength(game.GuestAtTable), Portraits.Of(director, game.GuestAtTable), game.GuestAtTable.MindsRating ? Words("rating.bargain", GameTexts.OneDecimal(game.Rating)) : Words(director.RandomLine("bargain")), Words("talk.answer"),
                new Choice(Words("bargain.discount", discount), () => AnswerBargain(BargainAnswer.GiveDiscount, "bargain.reply_discount")),
                new Choice(Words("bargain.keep"), () => AnswerBargain(BargainAnswer.KeepPrice, "bargain.reply_keep")));
        }

        private void AnswerBargain(BargainAnswer answer, string replyId)
        {
            Guest guest = game.GuestAtTable;
            // A guest who doesn't agree walks away and says so.
            if (game.AnswerBargain(answer) && guest.HasAgreed) ChooseRoom(Words(director.RandomLine(replyId)));
        }

        private void ChooseRoom(string reply)
        {
            if (game.IsMothersRoomMissing)
            {
                ChooseWithoutMothersRoom();
                return;
            }
            Guest guest = game.GuestAtTable;
            // The first guest is always welcome, so a new player can't get lost here.
            bool canDecline = game.HadPayingGuest && !guest.IsBooked;
            var choices = new List<Choice>();
            foreach (Room room in RoomsToOffer(guest, ChoicePanel.MostChoices - (canDecline ? 1 : 0)))
            {
                bool hasWishes = guest.Wishes != Facilities.None && !guest.WantsFan && game.MissingFor(guest, room) == Facilities.None;
                string id = hasWishes ? "assign.room_fits" : !guest.WantsFan || !game.HasWorkingFan(room) ? "assign.room" : room.HasAc ? "assign.room_ac" : "assign.room_fan";
                string label = Words(id, room.Number, Rupiah.Format(game.PriceFor(game.GuestAtTable, room)));
                choices.Add(new Choice(label, () => TakePayment(room)));
            }
            if (canDecline) choices.Add(new Choice(Words("assign.decline"), () => game.DeclineGuest()));
            panel.Talk(director.Texts.GuestName(guest.Number), Portraits.Of(director, guest), guest.LastStay != null ? Memory(guest) : reply, Words("assign.title", Length(guest)), choices.ToArray());
        }

        /// <summary>The free rooms by number. If there are more than fit, the ones that miss something for this guest go first, and then the cheapest.</summary>
        private IEnumerable<Room> RoomsToOffer(Guest guest, int most)
        {
            // The room already given to this guest stays in the list, so the player can keep it.
            return game.Rooms.Where(room => game.IsFreeFor(guest, room) || room == guest.Room)
                .OrderByDescending(room => room == guest.Room)
                .ThenByDescending(room => game.MissingFor(guest, room) == Facilities.None)
                .ThenByDescending(game.RoomPrice)
                .Take(most)
                .OrderBy(room => room.Number);
        }

        private void TakePayment(Room room)
        {
            if (game.MindsPriceOf(room))
            {
                TalkAboutPrice(room);
                return;
            }
            game.AssignRoom(room);
            game.CollectPayment();
        }

        /// <summary>The guest finds this room a little too expensive. The usual price always works, and the high one only sometimes.</summary>
        private void TalkAboutPrice(Room room)
        {
            Guest guest = game.GuestAtTable;
            string price = Rupiah.Format(game.PriceFor(guest, room));
            panel.Talk(NameAndLength(guest), Portraits.Of(director, guest), Words("price.too_high", price), Words("talk.answer"),
                new Choice(Words("price.usual", Rupiah.Format(game.PriceForStay(game.UsualPrice(room), guest.Length))), () => Answer(true)),
                new Choice(Words("price.keep", price), () => Answer(false)));

            void Answer(bool usualPrice)
            {
                if (game.AnswerPrice(usualPrice)) TakePayment(room);
            }
        }
    }
}

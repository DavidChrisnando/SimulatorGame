using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Serving a guest at the table: answer them, choose a room, then take the payment.</summary>
    public sealed class GuestConversation : MonoBehaviour
    {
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
            if (guest == null) return;
            game.WelcomeBack(); // Does nothing for a new guest.
            if (guest.HasAgreed) ChooseRoom(Words("question.reply"));
            else if (guest.Bargains) ShowBargain();
            else if (guest.WantsFan) AskForFan();
            else ShowQuestion();
        }

        /// <summary>A guest who wants a fan. Without one the player gives a discount or risks a star.</summary>
        private void AskForFan()
        {
            if (!game.IsFanMissing)
            {
                if (game.AnswerQuestion()) ChooseRoom(Words("fan.ask"));
                return;
            }
            panel.Show(director.Texts.GuestName(game.GuestAtTable.Number), Quoted(Words("fan.ask")),
                new Choice(Words("fan.sorry"), () => AgreeWithoutFan(false)),
                new Choice(Words("fan.discount", Rupiah.Format(game.DiscountAmount)), () => AgreeWithoutFan(true)));
        }

        private void AgreeWithoutFan(bool withDiscount)
        {
            if (!game.AnswerQuestion()) return;
            game.SetFanDiscount(withDiscount);
            ChooseRoom(Words(withDiscount ? "bargain.reply_discount" : "fan.reply"));
        }

        /// <summary>One line with what a returning guest remembers. It is always true, because it comes from the last stay.</summary>
        private string Memory(Guest guest)
        {
            Stay last = guest.LastStay;
            string id = guest.BringsMother ? "return.mother"
                : last.withMother ? "return.after_mother"
                : last.Towel == TowelState.OnTime ? "return.towel"
                : last.servedBreakfast ? "return.breakfast" : "return.mattress";
            return Words(id, last.roomNumber);
        }

        /// <summary>The mother needs Kamar 1, and it isn't free. Each answer costs something else: time, money or a star.</summary>
        private void ChooseWithoutMothersRoom()
        {
            var choices = new List<Choice>();
            Room near = game.Rooms[Room.NearToilet - 1];
            Room other = game.GuestAtTable.Room ?? game.Rooms.FirstOrDefault(room => room.State == RoomState.Ready);
            if (near.State == RoomState.Dirty) choices.Add(new Choice(Words("return.clean_first", near.Number), null));
            if (other != null)
            {
                choices.Add(new Choice(Words("return.discount", other.Number, Rupiah.Format(game.DiscountAmount)), () => TakeOther(true)));
                choices.Add(new Choice(Words("assign.room", other.Number, Rupiah.Format(game.RoomPrice(other))), () => TakeOther(false)));
            }
            panel.Show(director.Texts.GuestName(game.GuestAtTable.Number), Quoted(Memory(game.GuestAtTable)), choices.ToArray());

            void TakeOther(bool withDiscount)
            {
                game.SetMothersDiscount(withDiscount);
                TakePayment(other);
            }
        }

        private static string Quoted(string words) => "\"" + words + "\"";

        /// <summary>Picks one of the numbered lines in Texts.txt, however many there are.</summary>
        private string RandomLine(string id)
        {
            return $"{id}.{Random.Range(1, director.Texts.CountLines(id) + 1)}";
        }

        private void ShowQuestion()
        {
            string id = RandomLine("question");
            panel.Show(director.Texts.GuestName(game.GuestAtTable.Number), Words(id),
                new Choice(Words(id + ".a"), AnswerQuestion),
                new Choice(Words(id + ".b"), AnswerQuestion),
                new Choice(Words(id + ".c"), AnswerQuestion));
        }

        private void AnswerQuestion()
        {
            if (game.AnswerQuestion()) ChooseRoom(Words("question.reply"));
        }

        private void ShowBargain()
        {
            string discount = Rupiah.Format(game.DiscountAmount);
            panel.Show(director.Texts.GuestName(game.GuestAtTable.Number), game.GuestAtTable.MindsRating ? Words("rating.bargain", GameTexts.OneDecimal(game.Rating)) : Words(RandomLine("bargain")),
                new Choice(Words("bargain.discount", discount), () => AnswerBargain(BargainAnswer.GiveDiscount, "bargain.reply_discount")),
                new Choice(Words("bargain.keep"), () => AnswerBargain(BargainAnswer.KeepPrice, "bargain.reply_keep")),
                new Choice(Words("bargain.joke"), () => AnswerBargain(BargainAnswer.Joke, "bargain.reply_joke")));
        }

        private void AnswerBargain(BargainAnswer answer, string replyId)
        {
            Guest guest = game.GuestAtTable;
            // A guest who doesn't agree walks away and says so.
            if (game.AnswerBargain(answer) && guest.HasAgreed) ChooseRoom(Words(replyId));
        }

        private void ChooseRoom(string reply)
        {
            if (game.IsMothersRoomMissing)
            {
                ChooseWithoutMothersRoom();
                return;
            }
            Guest guest = game.GuestAtTable;
            bool isBack = guest.LastStay != null;
            var choices = new List<Choice>();
            foreach (Room room in game.Rooms)
            {
                // The room already given to this guest stays in the list, so the player can keep it.
                bool free = room.State == RoomState.Ready || room == game.GuestAtTable.Room;
                if (!free) continue;
                string id = !guest.WantsFan || !game.HasWorkingFan(room) ? "assign.room" : room.HasAc ? "assign.room_ac" : "assign.room_fan";
                string label = Words(id, room.Number, Rupiah.Format(game.PriceFor(game.GuestAtTable, room)));
                choices.Add(new Choice(label, () => TakePayment(room)));
            }
            panel.Show(isBack ? director.Texts.GuestName(guest.Number) : Words("assign.title"), Quoted(isBack ? Memory(guest) : reply), choices.ToArray());
        }

        private void TakePayment(Room room)
        {
            game.AssignRoom(room);
            Guest guest = game.GuestAtTable;
            panel.Show(Words("payment.title"), Words("payment.body", guest.Room.Number, Rupiah.Format(game.AmountDue(guest))),
                new Choice(Words("payment.collect"), () => game.CollectPayment()),
                new Choice(Words("payment.change"), () => ChooseRoom(Words("question.reply"))));
        }
    }
}

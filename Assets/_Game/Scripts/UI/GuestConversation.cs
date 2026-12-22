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
            else if (game.AnswerQuestion()) ChooseRoom(Words(RandomLine("question")));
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
            string id = guest.BringsMother ? game.Rooms[2].IsBuilt ? "return.mother_two" : "return.mother"
                : last.withMother ? "return.after_mother"
                : last.Towel == TowelState.OnTime ? "return.towel"
                : last.servedBreakfast ? "return.breakfast" : "return.mattress";
            return Words(id, last.roomNumber);
        }

        /// <summary>The mother needs a room near the toilet, and none is free. Each answer costs something else: time, money or a star.</summary>
        private void ChooseWithoutMothersRoom()
        {
            var choices = new List<Choice>();
            Room near = game.Rooms.FirstOrDefault(room => Room.IsNearToilet(room.Number) && room.State == RoomState.Dirty);
            Room other = game.GuestAtTable.Room ?? game.Rooms.FirstOrDefault(room => room.State == RoomState.Ready);
            if (near != null) choices.Add(new Choice(Words("return.clean_first", near.Number), null));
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

        private void ShowBargain()
        {
            string discount = Rupiah.Format(game.DiscountAmount);
            panel.Show(director.Texts.GuestName(game.GuestAtTable.Number), game.GuestAtTable.MindsRating ? Words("rating.bargain", GameTexts.OneDecimal(game.Rating)) : Words(RandomLine("bargain")),
                new Choice(Words("bargain.discount", discount), () => AnswerBargain(BargainAnswer.GiveDiscount, "bargain.reply_discount")),
                new Choice(Words("bargain.keep"), () => AnswerBargain(BargainAnswer.KeepPrice, "bargain.reply_keep")));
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
            game.CollectPayment();
        }
    }
}

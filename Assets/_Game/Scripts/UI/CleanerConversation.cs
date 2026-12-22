using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The talk with Sari. It says what she costs before the player agrees, and ends the work just as easily.</summary>
    public sealed class CleanerConversation : MonoBehaviour
    {
        private const int DaysToCompare = 3;

        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private HotelGame Game => director.Game;

        private void Start()
        {
            director.TalkToCleanerRequested += Greet;
        }

        private void OnDestroy()
        {
            if (director != null) director.TalkToCleanerRequested -= Greet;
        }

        private string Words(string id, params object[] values) => director.Texts.Get(id, values);

        private void Greet()
        {
            if (Game.CanHireCleaner) ShowOffer();
            else if (Game.Cleaner.IsHired) ShowWork();
        }

        private void ShowOffer()
        {
            bool startsToday = Game.CleanerStartDay == Game.Clock.Day;
            panel.Show(Words("sari.name"),
                Words("sari.greeting", Rupiah.Format(Game.CleanerWage), Rupiah.Format(Game.AverageDailyGain(DaysToCompare))),
                new Choice(Words(startsToday ? "sari.hire_today" : "sari.hire_tomorrow"), Hire),
                new Choice(Words("sari.later"), null));
        }

        private void Hire()
        {
            if (Game.HireCleaner()) Reply("sari.hired");
        }

        private void ShowWork()
        {
            var choices = new List<Choice> { new Choice(Words("sari.keep"), null) };
            if (Game.CanChooseCleanersOrder) choices.Add(new Choice(Words("sari.order"), ShowOrder));
            choices.Add(new Choice(Words("sari.end"), End));
            panel.Show(Words("sari.name"), Words("sari.status", Rupiah.Format(Game.CleanerWage)), choices.ToArray());
        }

        /// <summary>Which dirty room comes first. The panel has three buttons, so with three rooms two of them are on a second page.</summary>
        private void ShowOrder()
        {
            int first = Game.Cleaner.FirstRoom;
            var choices = new List<Choice> { new Choice(Words("sari.order_auto"), () => PutFirst(0)) };
            List<Choice> rooms = Game.Rooms.Where(room => room.IsBuilt)
                .Select(room => new Choice(Words("sari.order_room", room.Number), () => PutFirst(room.Number))).ToList();
            string words = Words(first == 0 ? "sari.order_now_auto" : "sari.order_now_room", first);
            if (rooms.Count <= 2) choices.AddRange(rooms);
            else
            {
                choices.Add(rooms[0]);
                choices.Add(new Choice(Words("sari.order_more"), () => panel.Show(Words("sari.name"), words, rooms[1], rooms[2], new Choice(Words("sari.order_back"), ShowOrder))));
            }
            panel.Show(Words("sari.name"), words, choices.ToArray());
        }

        private void PutFirst(int roomNumber)
        {
            int before = Game.Cleaner.RoomNumber;
            if (!Game.PutRoomFirst(roomNumber)) return;
            bool changesRoom = Game.Cleaner.RoomNumber != before;
            Reply(changesRoom ? "sari.order_switch" : roomNumber == 0 ? "sari.order_auto_reply" : "sari.order_room_reply", roomNumber);
        }

        private void End()
        {
            if (Game.DismissCleaner()) Reply(Game.IsCleanerAtWork ? "sari.ended_today" : "sari.ended");
        }

        private void Reply(string id, params object[] values) => panel.Show(Words("sari.name"), Words(id, values), new Choice(Words("sari.close"), null));
    }
}

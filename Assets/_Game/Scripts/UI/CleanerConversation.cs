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
            panel.Show(Words("sari.name"), Words("sari.status", Rupiah.Format(Game.CleanerWage)),
                new Choice(Words("sari.keep"), null),
                new Choice(Words("sari.end"), End));
        }

        private void End()
        {
            if (Game.DismissCleaner()) Reply(Game.IsCleanerAtWork ? "sari.ended_today" : "sari.ended");
        }

        private void Reply(string id) => panel.Show(Words("sari.name"), Words(id), new Choice(Words("sari.close"), null));
    }
}

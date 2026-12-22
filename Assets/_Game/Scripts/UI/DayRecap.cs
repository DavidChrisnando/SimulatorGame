using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Shows the summary of the day at midnight. Closing it continues skipping, if the player was doing that.</summary>
    public sealed class DayRecap : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private void Start()
        {
            director.Game.DayEnded += Show;
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.DayEnded -= Show;
        }

        private void Show(DaySummary day, bool wasSkipping)
        {
            GameTexts texts = director.Texts;
            panel.Show(texts.Get("recap.title", texts.DayName(day.Day), day.Day),
                texts.Get("recap.body", Rupiah.Format(day.MoneyChange), Rupiah.Format(day.Income),
                    Rupiah.Format(day.Instalments), Rupiah.Format(day.Purchases), day.GuestsPaid,
                    Rupiah.Format(day.FoodCost + day.SupplyCost), day.GuestsMissed),
                new Choice(texts.Get("recap.close"), () =>
                {
                    if (wasSkipping) director.Game.StartSkipping();
                }));
        }
    }
}

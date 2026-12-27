using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>The wrap-up of the day at midnight: the profit, where it came from and how the guests felt. Closing it continues skipping, if the player was doing that.</summary>
    public sealed class DayRecap : MonoBehaviour
    {
        private static readonly Color GoodColour = new Color(0.12f, 0.42f, 0.22f); // Dark enough for the cream card.
        private static readonly Color BadColour = new Color(0.7f, 0.18f, 0.12f);

        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text title;
        [SerializeField] private Text profit;
        [SerializeField] private Text comparison;
        [Tooltip("Words and amounts are separate, so the amounts line up on the right.")]
        [SerializeField] private Text incomeWords;
        [SerializeField] private Text incomeValues;
        [SerializeField] private Text costWords;
        [SerializeField] private Text costValues;
        [Tooltip("The first line of the four columns above, in the same order. It has thicker letters of its own.")]
        [SerializeField] private Text[] totals = new Text[0];
        [SerializeField] private Text guests;
        [SerializeField] private Text extra;
        [SerializeField] private Button closeButton;
        [Tooltip("Offers more money for watching an ad.")]
        [SerializeField] private Button adButton;
        [SerializeField] private AdScreen ads;

        private bool continueSkipping;

        public bool IsOpen => overlay.activeSelf;

        private void Awake()
        {
            overlay.SetActive(false);
            closeButton.onClick.AddListener(Close);
            adButton.onClick.AddListener(() => ads.Show(TakeBonus));
        }

        private void Start()
        {
            director.Game.DayEnded += Show;
        }

        private void Update()
        {
            if (IsOpen && !ads.IsOpen && BackKey.WasPressed) Close();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.DayEnded -= Show;
        }

        private void Show(DaySummary day, bool wasSkipping)
        {
            GameTexts texts = director.Texts;
            continueSkipping = wasSkipping;
            title.text = texts.Get("recap.title", texts.DayName(day.Day), day.Day);
            profit.text = texts.Get(day.Profit < 0 ? "recap.loss" : "recap.profit", Rupiah.Format(System.Math.Abs(day.Profit)));
            profit.color = day.Profit < 0 ? BadColour : GoodColour;
            comparison.text = Compare(day);

            incomeWords.text = texts.Get("recap.income");
            incomeValues.text = Lines(day.Income, day.RoomIncome, day.FoodSales, day.Tips);
            if (day.Interest > 0)
            {
                incomeWords.text += "\n" + texts.Get("recap.interest");
                incomeValues.text += "\n" + Rupiah.Format(day.Interest);
            }
            if (day.JobIncome > 0)
            {
                incomeWords.text += "\n" + texts.Get("recap.jobs");
                incomeValues.text += "\n" + Rupiah.Format(day.JobIncome);
            }
            costWords.text = texts.Get("recap.costs");
            costValues.text = Lines(day.Income - day.Profit, day.FoodCost, day.SupplyCost, day.WageCost, day.RepairCost);

            if (day.TaxCost > 0)
            {
                costWords.text += "\n" + texts.Get("history.tax");
                costValues.text += "\n" + Rupiah.Format(day.TaxCost);
            }
            ShowTotals(incomeWords, incomeValues, costWords, costValues);

            guests.text = texts.Get("recap.guests", day.GuestsPaid, day.GuestsMissed)
                + (day.Reviews > 0 ? texts.Get("recap.stars", GameTexts.OneDecimal(day.Stars)) : "");
            string bought = day.Purchases > 0 ? texts.Get("recap.purchases", Rupiah.Format(day.Purchases)) : "";
            string sari = CleanersDay(day.Day);
            // There is space for two lines, the most interesting ones first.
            extra.text = string.Join("\n", new[] { BookingOn(day.Day), bought, sari }.Where(line => line != "").Take(2));

            closeButton.GetComponentInChildren<Text>(true).text = texts.Get("recap.close");
            OfferBonus();
            SetOpen(true);
        }

        private void OfferBonus()
        {
            long bonus = director.Game.AdBonus;
            adButton.gameObject.SetActive(bonus > 0);
            // Side by side with the offer, and in the middle without it.
            var place = (RectTransform)closeButton.transform;
            float side = -((RectTransform)adButton.transform).anchoredPosition.x;
            place.anchoredPosition = new Vector2(bonus > 0 ? side : 0f, place.anchoredPosition.y);
            ButtonLook.SetUsable(adButton, true);
            adButton.GetComponentInChildren<Text>(true).text = director.Texts.Get("ad.bonus", Rupiah.Format(bonus));
        }

        private void TakeBonus()
        {
            long bonus = director.Game.AdBonus;
            if (!director.Game.ClaimAdBonus()) return;
            ButtonLook.SetUsable(adButton, false);
            adButton.GetComponentInChildren<Text>(true).text = director.Texts.Get("ad.bonus_taken", Rupiah.Format(bonus));
        }

        public void Close()
        {
            if (!IsOpen) return;
            SetOpen(false);
            if (continueSkipping) director.Game.StartSkipping();
        }

        private void SetOpen(bool open)
        {
            overlay.SetActive(open);
            owner.SetBlocked(this, open);
        }

        private string Compare(DaySummary day)
        {
            if (day.Day <= 1) return director.Texts.Get("recap.first");
            long change = day.Profit - director.Game.SummaryOf(day.Day - 1).Profit;
            return director.Texts.Get(change > 0 ? "recap.up" : change < 0 ? "recap.down" : "recap.same", Rupiah.Format(System.Math.Abs(change)));
        }

        /// <summary>Moves the first line of each column to its own text. Bold wouldn't show, because these letters are bold already.</summary>
        private void ShowTotals(params Text[] columns)
        {
            for (int i = 0; i < totals.Length; i++)
            {
                if (totals[i] == null) continue; // Someone deleted it.
                int end = columns[i].text.IndexOf('\n');
                totals[i].text = columns[i].text.Substring(0, end);
                columns[i].text = columns[i].text.Substring(end); // The empty line keeps the others in their place.
            }
        }

        private static string Lines(params long[] amounts) => string.Join("\n", System.Array.ConvertAll(amounts, Rupiah.Format));

        /// <summary>Who comes tomorrow, or how the booking of that day ended.</summary>
        private string BookingOn(int day)
        {
            GameTexts texts = director.Texts;
            Booking booking = director.Game.Booking;
            if (booking == null) return "";
            string name = texts.GuestName(booking.guestNumber);
            if (booking.state == BookingState.Accepted && booking.day == day + 1)
            {
                return texts.Get("recap.booking_soon", name, GameClock.FormatTime(director.Game.BookedArrival), booking.roomNumber);
            }
            if (booking.day != day) return "";
            if (booking.state == BookingState.Kept) return texts.Get("recap.booking_kept", name, Rupiah.Format(booking.price));
            return booking.state == BookingState.Broken ? texts.Get("recap.booking_broken", name) : "";
        }

        /// <summary>What Sari did that day, or nothing if she didn't have to come.</summary>
        private string CleanersDay(int day)
        {
            Cleaner sari = director.Game.Cleaner;
            if (sari.AbsentDay == day) return director.Texts.Get("recap.sari_absent");
            if (sari.PaidDay != day) return "";
            return director.Texts.Get(sari.RoomsLeft > 0 ? "recap.sari_left" : "recap.sari", sari.RoomsCleaned, sari.RoomsLeft);
        }
    }
}

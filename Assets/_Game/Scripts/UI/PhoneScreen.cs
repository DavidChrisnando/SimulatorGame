using System;
using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// The owner's phone (HP): today's numbers, the history of all money with receipts, reviews, missed guests,
    /// a comparison of what to buy first, and ordering sheets, soap and paper. Ordering is the only thing here that costs money. The clock stands still while it is open.
    /// </summary>
    public sealed class PhoneScreen : MonoBehaviour
    {
        private enum Page { Home, History, Reviews, Missed, Investments, Stock, Level, Receipt, Skills }

        private sealed class Row
        {
            public string Words;
            public string Value = "";
            public Action Tapped; // Null for a row that opens nothing.
        }

        private const float ReceiptOfferSeconds = 6f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject panel;
        [Tooltip("The HP button on the main screen. Just after a payment it offers the receipt.")]
        [SerializeField] private Button phoneButton;

        [Header("Inside the phone")]
        [SerializeField] private Text title;
        [SerializeField] private Text clockText;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button[] rowButtons;
        [SerializeField] private Text[] rowValues;
        [SerializeField] private Text receiptWords;
        [SerializeField] private Text receiptValues;
        [SerializeField] private Button backButton;
        [SerializeField] private Button newerButton;
        [SerializeField] private Button olderButton;
        [Tooltip("The business level and its next target, at the bottom of the first page.")]
        [SerializeField] private Button levelButton;

        // Only the rows on the screen. Long lists have rowCount rows in all, and are never built completely.
        private readonly List<Row> rows = new List<Row>();
        private int rowCount;
        private Text phoneButtonWords;
        private HotelGame game;
        private GameTexts texts;
        private InputAction phoneKey;
        private InputAction backKey;
        private Page page;
        private Page pageBeforeReceipt;
        private int firstRow;
        private int chosenOrder = -1;
        private Worker shownWorker;
        private int shownSeconds = -1;
        private float offerReceiptUntil;

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            phoneKey = new InputAction("Phone", InputActionType.Button, "<Keyboard>/h");
            backKey = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape"); // Also Android's back button.
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            phoneKey.Enable();
            backKey.Enable();
        }

        private void OnDisable()
        {
            phoneKey.Disable();
            backKey.Disable();
        }

        private void Start()
        {
            game = director.Game;
            texts = director.Texts;
            game.GuestPaid += OfferReceipt;
            phoneButtonWords = WordsOn(phoneButton);

            phoneButton.onClick.AddListener(PressPhoneButton);
            closeButton.onClick.AddListener(Close);
            backButton.onClick.AddListener(PressLowerLeft);
            newerButton.onClick.AddListener(() => Turn(-rowButtons.Length));
            olderButton.onClick.AddListener(() => Turn(rowButtons.Length));
            for (int i = 0; i < rowButtons.Length; i++)
            {
                int index = i; // Each button needs its own copy of the number.
                rowButtons[i].onClick.AddListener(() => Tap(index));
                Text words = WordsOn(rowButtons[i]);
                words.alignment = TextAnchor.MiddleLeft;
                words.resizeTextForBestFit = true; // Long reviews get smaller letters.
                words.resizeTextMaxSize = words.fontSize;
            }
            levelButton.onClick.AddListener(OpenLevel);
            WordsOn(levelButton).resizeTextForBestFit = true;
            WordsOn(levelButton).resizeTextMaxSize = WordsOn(levelButton).fontSize;
            WordsOn(closeButton).text = texts.Get("phone.close");
            WordsOn(newerButton).text = texts.Get("phone.newer");
            WordsOn(olderButton).text = texts.Get("phone.older");
        }

        private void OnDestroy()
        {
            if (game != null) game.GuestPaid -= OfferReceipt;
            phoneKey.Dispose();
            backKey.Dispose();
        }

        private static Text WordsOn(Button button) => button.GetComponentInChildren<Text>(true);

        private void Update()
        {
            bool offersReceipt = Time.time < offerReceiptUntil;
            phoneButton.gameObject.SetActive(owner.ControlsEnabled && game.IsOpen);
            phoneButtonWords.text = texts.Get(offersReceipt ? "phone.see_receipt" : "phone.button");

            if (IsOpen) FollowWork();
            if (IsOpen && backKey.WasPressedThisFrame()) Back();
            else if (IsOpen && phoneKey.WasPressedThisFrame()) Close();
            else if (phoneButton.gameObject.activeSelf && phoneKey.WasPressedThisFrame()) PressPhoneButton();
        }

        /// <summary>The owner's work goes on while the phone is open, so the phone counts down with it.</summary>
        private void FollowWork()
        {
            int seconds = game.IsOwnerWorking ? Mathf.CeilToInt((float)game.OwnerSecondsLeft - 0.001f) : -1;
            if (seconds == shownSeconds) return;
            bool hasEnded = seconds < 0;
            shownSeconds = seconds;
            if (!hasEnded && game.IsOwnerCooking) clockText.text = texts.Get("phone.cooking", seconds);
            else if (!hasEnded && game.IsOwnerRepairing) clockText.text = texts.Get("phone.repairing", game.OwnerRoom.Number, seconds, texts.Cooling(game.OwnerRoom));
            else if (!hasEnded) clockText.text = texts.Get("phone.working", game.OwnerRoom.Number, seconds);
            else if (page != Page.Receipt) ShowRows(page, firstRow); // The clock went on, so some numbers may be old.
            else clockText.text = texts.DayAndTime(game.Clock.Minute);
        }

        /// <summary>On the first page there is nothing to go back to, so this button opens the skills there.</summary>
        private void PressLowerLeft()
        {
            if (page == Page.Home) OpenSkills();
            else Back();
        }

        public void OpenSkills()
        {
            shownWorker = Worker.Owner;
            ShowRows(Page.Skills, 0);
        }

        private void OfferReceipt(long amount, long instalment) => offerReceiptUntil = Time.time + ReceiptOfferSeconds;

        private void PressPhoneButton()
        {
            Open();
            if (Time.time < offerReceiptUntil) ShowReceipt(game.Stays[game.Stays.Count - 1]);
            offerReceiptUntil = 0f;
        }

        public void Open()
        {
            panel.SetActive(true);
            owner.SetBlocked(this, true, true);
            ShowHome();
        }

        public void Close()
        {
            panel.SetActive(false);
            owner.SetBlocked(this, false);
        }

        /// <summary>Goes back one page. From the first page it closes the phone.</summary>
        public void Back()
        {
            if (page == Page.Home) Close();
            else if (page != Page.Receipt) ShowHome();
            else ShowRows(pageBeforeReceipt, pageBeforeReceipt == Page.Home ? 0 : firstRow);
        }

        /// <summary>Taps one of the rows, counted from 0 at the top.</summary>
        public void Tap(int index)
        {
            if (IsOpen && page != Page.Receipt && index < rows.Count) rows[index].Tapped?.Invoke();
        }

        private void Turn(int by) => ShowRows(page, firstRow + by);

        private void ShowHome() => ShowRows(Page.Home, 0);

        private void ShowRows(Page newPage, int first)
        {
            page = newPage;
            firstRow = first;
            rows.Clear();
            rowCount = 0;
            if (page == Page.History) AddHistory();
            else if (page == Page.Reviews) AddReviews();
            else if (page == Page.Missed) AddMissed();
            else if (page == Page.Investments) AddInvestments();
            else if (page == Page.Stock) AddStock();
            else if (page == Page.Level) AddLevel();
            else if (page == Page.Skills) AddSkills();
            else AddHome();

            title.text = page == Page.Stock ? texts.Get("stock.title", OnTheWay()) : texts.Get(TitleOf(page));
            clockText.text = page == Page.Stock ? StockInShort()
                : page == Page.Reviews ? texts.Get("rating.effect." + ((int)game.RatingEffect + 1))
                : page == Page.Skills ? texts.Get("worker." + ((int)shownWorker + 1))
                : texts.DayAndTime(game.Clock.Minute);
            shownSeconds = -1; // The next frame shows the work again, if there is any.
            WordsOn(backButton).text = texts.Get(page == Page.Home ? "phone.skills" : "phone.back");
            levelButton.gameObject.SetActive(page == Page.Home);
            if (page == Page.Home) WordsOn(levelButton).text = LevelInShort();
            receiptWords.text = rows.Count == 0 ? texts.Get("phone.empty") : "";
            receiptValues.text = "";
            for (int i = 0; i < rowButtons.Length; i++)
            {
                rowButtons[i].gameObject.SetActive(i < rows.Count);
                if (i >= rows.Count) continue;
                WordsOn(rowButtons[i]).text = rows[i].Words;
                rowValues[i].text = rows[i].Value;
                rowButtons[i].interactable = rows[i].Tapped != null;
            }
            newerButton.gameObject.SetActive(firstRow > 0);
            olderButton.gameObject.SetActive(firstRow + rowButtons.Length < rowCount);
        }

        /// <summary>The part of a long list that fits on this page. The newest item, at the end of the list, comes first.</summary>
        private IEnumerable<T> OnThisPage<T>(IReadOnlyList<T> all)
        {
            rowCount = all.Count;
            int end = Math.Min(rowCount, firstRow + rowButtons.Length);
            for (int i = firstRow; i < end; i++) yield return all[rowCount - 1 - i];
        }

        private static string TitleOf(Page page)
        {
            switch (page)
            {
                case Page.History: return "phone.history";
                case Page.Reviews: return "phone.reviews";
                case Page.Missed: return "phone.missed";
                case Page.Level: return "phone.level";
                case Page.Skills: return "phone.skills";
                case Page.Investments: return "phone.investments";
                default: return "phone.title";
            }
        }

        private void AddHome()
        {
            DaySummary today = game.SummaryOf(game.Clock.Day);
            rows.Add(new Row
            {
                Words = texts.Get("phone.history_row", today.GuestsPaid),
                Value = Signed(today.MoneyChange),
                Tapped = () => ShowRows(Page.History, 0)
            });
            rows.Add(new Row
            {
                Words = texts.Get("phone.reviews_row", game.ReviewCount),
                Value = game.ReviewCount == 0 ? texts.Get("rating.new") : texts.Get("rating", GameTexts.OneDecimal(game.Rating)),
                Tapped = () => ShowRows(Page.Reviews, 0)
            });
            long weekAgo = game.Clock.Minute - InvestmentAdvice.Days * GameClock.MinutesPerDay;
            rows.Add(new Row
            {
                Words = texts.Get("phone.missed_row", InvestmentAdvice.Days),
                Value = game.Missed.Count(guest => guest.minute > weekAgo).ToString(),
                Tapped = () => ShowRows(Page.Missed, 0)
            });
            rows.Add(new Row { Words = texts.Get("phone.investments_row"), Tapped = () => ShowRows(Page.Investments, 0) });
            if (!game.UsesStock) return;
            rows.Add(new Row
            {
                Words = texts.Get("phone.stock_row"),
                Value = texts.Get("stock.amounts", game.Stock.AmountOf(StockItem.Sheet), game.Stock.AmountOf(StockItem.Soap)),
                Tapped = OpenStock
            });
        }

        private string LevelInShort()
        {
            string now = texts.Get("level.now", game.Level, texts.Get("level.name." + game.Level));
            if (game.Level >= LevelGoal.LastLevel) return now;
            return now + "\n" + string.Join(", ", game.GoalsFor(game.Level + 1).Select(goal => ShortNameOf(goal) + " " + CountOf(goal)));
        }

        private string NameOf(LevelGoal goal) => texts.Get("level.goal." + goal.Kind.ToString().ToLowerInvariant());

        private string ShortNameOf(LevelGoal goal) => texts.Get("level.short." + goal.Kind.ToString().ToLowerInvariant());

        private static string CountOf(LevelGoal goal) => Math.Min(goal.Done, goal.Needed) + "/" + goal.Needed;

        /// <summary>Opens the page with the next level, what it needs and what it brings.</summary>
        public void OpenLevel() => ShowRows(Page.Level, 0);

        private void AddLevel()
        {
            int next = game.Level + 1;
            rows.Add(new Row { Words = texts.Get("level.now", game.Level, texts.Get("level.name." + game.Level)) });
            if (next > LevelGoal.LastLevel)
            {
                // What the player has achieved so far, because there is no next goal to show.
                foreach (LevelGoal goal in game.GoalsFor(game.Level)) rows.Add(new Row { Words = NameOf(goal), Value = goal.Done.ToString() });
                rows.Add(new Row { Words = texts.Get("level.all_done") });
                return;
            }
            rows.Add(new Row { Words = texts.Get("level.next", next, texts.Get("level.name." + next)) });
            foreach (LevelGoal goal in game.GoalsFor(next)) rows.Add(new Row { Words = NameOf(goal), Value = CountOf(goal) });
            rows.Add(new Row { Words = texts.Get("level.reward", texts.Get("level.reward." + next)) });
        }

        private void AddSkills()
        {
            foreach (Skill skill in Enum.GetValues(typeof(Skill)))
            {
                string name = texts.Get("skill." + ((int)skill + 1));
                int level = game.SkillLevel(shownWorker, skill);
                // Nothing for skills that wait for their work. Sari only cleans.
                JobKind? job = shownWorker == Worker.Owner || skill == Skill.Cleaning ? HotelGame.UsualJob(skill) : null;
                rows.Add(new Row
                {
                    Words = texts.Get("skill.row", name, level) + "\n" + (job.HasValue ? SkillInShort(skill, job.Value, level) : texts.Get("skill.not_used")),
                    Value = job.HasValue ? texts.Get("skill.seconds", game.SecondsAtLevel(job.Value, level)) : ""
                });
            }
            if (game.Level < LevelGoal.CleanerLevel) return;
            Worker other = shownWorker == Worker.Owner ? Worker.Sari : Worker.Owner;
            rows.Add(new Row
            {
                Words = texts.Get("skill.see", texts.Get("worker." + ((int)other + 1))),
                Tapped = () =>
                {
                    shownWorker = other;
                    ShowRows(Page.Skills, 0);
                }
            });
        }

        private string SkillInShort(Skill skill, JobKind job, int level)
        {
            if (level >= game.LastSkillLevel) return texts.Get("skill.highest");
            return texts.Get("skill.progress", game.XpOf(shownWorker, skill), game.XpForLevel(level + 1),
                game.SecondsAtLevel(job, level + 1));
        }

        // The offers fill all rows of the stock page, so the amounts are above them.
        private int OnTheWay() => game.Stock.OnTheWay(StockItem.Sheet) + game.Stock.OnTheWay(StockItem.Soap) + game.Stock.OnTheWay(StockItem.Paper);

        private string StockInShort() => texts.Get("stock.now",
            game.Stock.AmountOf(StockItem.Sheet), game.Stock.AmountOf(StockItem.Soap), game.Stock.AmountOf(StockItem.Paper));

        private void OpenStock()
        {
            chosenOrder = -1;
            ShowRows(Page.Stock, 0);
        }

        /// <summary>One row for each item and supplier. The first tap chooses, and the second one pays.</summary>
        private void AddStock()
        {
            Stock stock = game.Stock;
            foreach (StockItem item in new[] { StockItem.Sheet, StockItem.Soap, StockItem.Paper })
            {
                for (int i = 0; i < stock.Suppliers.Count; i++)
                {
                    if (!stock.Suppliers[i].Sells(item)) continue;
                    int supplier = i; // Each row needs its own copy of the number.
                    int position = rows.Count;
                    long cost = stock.Suppliers[supplier].OrderCost(item);
                    bool chosen = chosenOrder == position;
                    rows.Add(new Row
                    {
                        Words = texts.Get("stock.offer", stock.Suppliers[supplier].orderSize, texts.Get("stock.item." + ((int)item + 1)),
                            texts.Get("supplier." + (supplier + 1)), texts.DayAndTime(stock.DueAt(supplier, game.Clock.Minute))),
                        Value = chosen ? texts.Get("stock.confirm", Rupiah.Format(cost)) : Rupiah.Format(cost),
                        Tapped = !game.CanOrder(item, supplier) ? (Action)null : () => TapOffer(position, item, supplier)
                    });
                }
            }
        }

        private void TapOffer(int position, StockItem item, int supplier)
        {
            bool confirmed = chosenOrder == position;
            if (confirmed) game.OrderSupplies(item, supplier);
            chosenOrder = confirmed ? -1 : position;
            ShowRows(Page.Stock, 0);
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

        /// <summary>Compares the first investments, using the guests of the last seven days.</summary>
        private void AddInvestments()
        {
            foreach (InvestmentAdvice advice in game.CompareInvestments())
            {
                string id = advice.Investment == Investment.Mattress ? "invest.mattress"
                    : advice.Investment == Investment.Breakfast ? "invest.breakfast"
                    : advice.Investment == Investment.Canopy ? "invest.canopy" : "invest.room";
                string name = advice.IsOwned ? texts.Get(id + ".owned") : texts.Get(id, Rupiah.Format(advice.Cost));
                rows.Add(new Row
                {
                    Words = name + "\n" + texts.Get(id + ".why", Rupiah.Format(advice.GainEach), advice.Count),
                    Value = "+" + Rupiah.Format(advice.Gain)
                });
            }
            rows.Add(new Row
            {
                Words = game.IsEventNear
                    ? texts.Get("event.note", texts.EventName(game.NextEventNumber), texts.DayName(game.NextEventDay), game.NextEventDay)
                    : texts.Get("invest.note", InvestmentAdvice.Days)
            });
        }

        private void AddHistory()
        {
            foreach (Transaction item in OnThisPage(game.Wallet.Transactions))
            {
                Stay stay = StayOf(item.stayNumber);
                string what = texts.Get(NameOf(item.kind), item.roomNumber);
                rows.Add(new Row
                {
                    Words = (stay == null ? what : what + ", " + texts.GuestName(stay.guestNumber)) + "\n" + texts.DayAndTime(item.minute),
                    Value = Signed(item.amount),
                    Tapped = stay == null ? (Action)null : () => ShowReceipt(stay)
                });
            }
        }

        private static string NameOf(TransactionKind kind)
        {
            switch (kind)
            {
                case TransactionKind.OpeningBalance: return "history.opening";
                case TransactionKind.DownPayment: return "history.down_payment";
                case TransactionKind.Instalment: return "history.instalment";
                case TransactionKind.BuildRoom: return "history.build";
                case TransactionKind.Mattress: return "history.mattress";
                case TransactionKind.RoomPayment: return "history.room";
                case TransactionKind.Tip: return "history.tip";
                case TransactionKind.BreakfastDisplay: return "history.breakfast_display";
                case TransactionKind.BreakfastSales: return "history.breakfast_sales";
                case TransactionKind.BreakfastFood: return "history.breakfast_food";
                case TransactionKind.Canopy: return "history.canopy";
                case TransactionKind.DrinkSales: return "history.drink_sales";
                case TransactionKind.DrinkCost: return "history.drink_cost";
                case TransactionKind.Supplies: return "history.supplies";
                case TransactionKind.Fan: return "history.fan";
                case TransactionKind.Ac: return "history.ac";
                case TransactionKind.Technician: return "history.technician";
                case TransactionKind.Wage: return "history.wage";
                case TransactionKind.TestMoney: return "history.test";
                default: return "history.other";
            }
        }

        private void AddReviews()
        {
            foreach (Stay stay in OnThisPage(game.Stays.Where(stay => stay.stars > 0).ToList()))
            {
                rows.Add(new Row
                {
                    Words = texts.Get("review.from", texts.GuestName(stay.guestNumber), stay.roomNumber) + "\n" + ReviewWords(stay),
                    Value = texts.Get("rating", stay.stars),
                    Tapped = () => ShowReceipt(stay)
                });
            }
        }

        private string ReviewWords(Stay stay)
        {
            string praise = texts.Get("review.praise." + (int)stay.praise);
            return stay.complaint == Complaint.None
                ? texts.Get("review.good", praise)
                : texts.Get("review.mixed", praise, texts.Get("review.complaint." + (int)stay.complaint));
        }

        private void ShowReceipt(Stay stay)
        {
            pageBeforeReceipt = page;
            page = Page.Receipt;
            levelButton.gameObject.SetActive(false);
            title.text = texts.Get("receipt.title", stay.ReceiptNumber);
            foreach (Button button in rowButtons) button.gameObject.SetActive(false);
            newerButton.gameObject.SetActive(false);
            olderButton.gameObject.SetActive(false);

            var words = new List<string>();
            var amounts = new List<string>();
            void Line(string id, string value)
            {
                words.Add(texts.Get(id));
                amounts.Add(value);
            }

            Line("receipt.guest", texts.GuestName(stay.guestNumber));
            Line("receipt.room", stay.roomNumber.ToString());
            Line("receipt.in", texts.DayAndTime(stay.arrivedAt));
            Line("receipt.out", stay.HasLeft ? texts.DayAndTime(stay.leftAt) : texts.Get("receipt.still_here"));
            Line("receipt.night", Rupiah.Format(stay.roomPrice));
            if (stay.priceChange < 0) Line("receipt.discount", Rupiah.Format(stay.priceChange));
            if (stay.priceChange > 0) Line("receipt.extra", Rupiah.Format(stay.priceChange));
            Line("receipt.total", Rupiah.Format(stay.Total));
            if (stay.tip > 0) Line("receipt.tip", Rupiah.Format(stay.tip));
            Line("receipt.due", Rupiah.Format(0));
            Line("receipt.paid", texts.DayAndTime(stay.paidAt));
            receiptWords.text = string.Join("\n", words);
            receiptValues.text = string.Join("\n", amounts);
        }

        private Stay StayOf(int number) => number == 0 ? null : game.Stays.FirstOrDefault(stay => stay.number == number);

        private static string Signed(long amount) => (amount > 0 ? "+" : "") + Rupiah.Format(amount);
    }
}

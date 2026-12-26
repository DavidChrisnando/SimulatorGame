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
    /// The owner's phone (HP). Its first screen is upright and has a picture for each app: the history of all money with
    /// receipts, reviews, missed guests, advice, the level, skills, room prices, ordering supplies and the bank.
    /// An open app turns the phone sideways, so its lines have room. The clock stands still while the phone is open.
    /// </summary>
    public sealed class PhoneScreen : MonoBehaviour
    {
        private sealed class Row
        {
            public string Words;
            public string Value = "";
            public Action Tapped; // Null for a row that opens nothing.
            public Portrait Person = Portrait.None;
        }

        // The words in a row, from its left edge.
        private const float WordsAtEdge = 24f;
        private const float WordsBesideFace = 140f;
        private const float WordsWidth = 1000f;
        private const float WidthBesideFace = 990f; // Short values stand behind these.

        private const long MostMinutesInPraise = 20;
        private const int MostNamedRooms = 4; // More of them say little, and don't fit in a row.
        private const int DaysInWeek = 7;
        private const float ReceiptOfferSeconds = 6f;
        private const float BetweenButtons = 16f;

        private static readonly Color OnlyToRead = new Color32(0xF1, 0xE8, 0xD2, 0xFF); // A little darker than the page, and white can be tapped.

        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject panel;
        [Tooltip("The HP button on the main screen. Just after a payment it offers the receipt.")]
        [SerializeField] private Button phoneButton;
        [Tooltip("The picture on the button. It makes room for words when there is news.")]
        [SerializeField] private GameObject phoneIcon;
        [Tooltip("The word below the picture.")]
        [SerializeField] private Text phoneName;
        [SerializeField] private HotelNameScreen nameScreen;
        [SerializeField] private AdScreen ads;

        [Header("The first screen")]
        [SerializeField] private GameObject homePanel;
        [SerializeField] private Text homeClock;
        [Tooltip("The day, or what the owner is working on.")]
        [SerializeField] private Text homeLine;
        [Tooltip("In the order of PhonePage, which is also the order of PhoneApp.")]
        [SerializeField] private Button[] appButtons;
        [SerializeField] private Text[] appNames;
        [Tooltip("The red marks on apps that are new.")]
        [SerializeField] private GameObject[] newMarks;
        [Tooltip("The red mark on the HP button while there is a new app.")]
        [SerializeField] private GameObject newMarkOnButton;
        [Tooltip("The red mark on the shop when something is nearly gone.")]
        [SerializeField] private GameObject stockBadge;
        [SerializeField] private Button homeCloseButton;
        [Tooltip("Opens the decoration. It appears with the first star.")]
        [SerializeField] private Button decorButton;

        [Header("Inside an app")]
        [SerializeField] private AppIcon appIcon;
        [SerializeField] private Text title;
        [SerializeField] private Text clockText;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button[] rowButtons;
        [SerializeField] private Text[] rowValues;
        [Tooltip("The face of a person in a row, in the app Tim.")]
        [SerializeField] private RawImage[] rowFaces = new RawImage[0];
        [SerializeField] private Text receiptWords;
        [SerializeField] private Text receiptValues;
        [SerializeField] private Button backButton;
        [SerializeField] private Button newerButton;
        [SerializeField] private Button olderButton;

        // Only the rows on the screen. Long lists have rowCount rows in all, and are never built completely.
        private readonly List<Row> rows = new List<Row>();
        private bool isStarReady;
        private int shownStory; // The number of the name whose story is open, or 0.
        private int firstName; // Where the list of names was.
        private int rowCount;
        private Text phoneButtonWords;
        private Vector2[] appPlaces;
        private HotelGame game;
        private GameTexts texts;
        private InputAction phoneKey;
        private InputAction backKey;
        private PhonePage page;
        private PhonePage pageBeforeReceipt;
        private int firstRow;
        private int chosenOrder = -1;
        private Worker? shownWorker; // Null while the list of people is shown.
        private int furniturePlace = -1; // Counted from 0. Below 0 while all places of the room are shown.
        private Room pricedRoom; // Null while the list of rooms is shown.
        private StockItem? orderedItem; // Null while the list of items is shown.
        private DecorValues shownDecor; // Null while the list of places is shown.
        private Stay reviewedStay;
        private int firstReview;
        private int shownSeconds = -1;
        private float offerReceiptUntil;

        public bool IsOpen => panel.activeSelf || homePanel.activeSelf;

        /// <summary>An open app lies over the middle of the screen.</summary>
        public bool ShowsPage => panel.activeSelf;

        /// <summary>The first screen of the phone, or null while it isn't there.</summary>
        public RectTransform HomePlace => homePanel.activeSelf ? (RectTransform)homePanel.transform : null;

        private void Awake()
        {
            phoneKey = new InputAction("Phone", InputActionType.Button, "<Keyboard>/h");
            backKey = new InputAction("Back", InputActionType.Button, "<Keyboard>/escape"); // Also Android's back button.
            panel.SetActive(false);
            homePanel.SetActive(false);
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
            game.Changed += LookForStar;
            LookForStar();
            phoneButtonWords = WordsOn(phoneButton);
            if (phoneName != null) phoneName.text = texts.Get("phone.button");
            appPlaces = appButtons.Select(button => ((RectTransform)button.transform).anchoredPosition).ToArray();

            phoneButton.onClick.AddListener(PressPhoneButton);
            closeButton.onClick.AddListener(Close);
            homeCloseButton.onClick.AddListener(Close);
            WordsOn(homeCloseButton).text = texts.Get("phone.close");
            decorButton.onClick.AddListener(() => OpenApp(PhonePage.Decor));
            WordsOn(decorButton).text = texts.Get("decor.button");
            WordsOn(backButton).text = texts.Get("phone.back");
            for (int i = 0; i < appButtons.Length; i++)
            {
                var app = (PhonePage)i;
                appButtons[i].onClick.AddListener(() =>
                {
                    game.SeeApp((PhoneApp)app);
                    OpenApp(app);
                });
                appNames[i].text = texts.Get("phone.app." + (i + 1));
            }
            backButton.onClick.AddListener(Back);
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
            WordsOn(closeButton).text = texts.Get("phone.close");
        }

        private void OnDestroy()
        {
            if (game != null)
            {
                game.GuestPaid -= OfferReceipt;
                game.Changed -= LookForStar;
            }
            phoneKey.Dispose();
            backKey.Dispose();
        }

        // Kept, because the mark on the button is looked at in every frame.
        private void LookForStar() => isStarReady = game.CanAskForStar;

        private static Text WordsOn(Button button) => button.GetComponentInChildren<Text>(true);

        private void Update()
        {
            bool offersReceipt = Time.time < offerReceiptUntil;
            phoneButton.gameObject.SetActive(owner.ControlsEnabled && game.IsOpen);
            string news = offersReceipt ? "phone.see_receipt" : game.DoesTroubleNeedOwner ? "phone.see_trouble" : game.HasBookingToAnswer ? "phone.see_message" : "";
            phoneButtonWords.text = news == "" ? "" : texts.Get(news);
            phoneIcon.SetActive(news == "");
            newMarkOnButton.SetActive(news == "" && (game.HasNewApp || isStarReady));

            if (ads.IsOpen) return;
            if (IsOpen) FollowWork();
            if (homePanel.activeSelf) homeClock.text = GameClock.FormatTime(game.Clock.Minute); // It goes on while the owner works.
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
            if (!hasEnded && page == PhonePage.Home) homeLine.text = texts.Get("phone.home_work", ShortNameOfWork(), seconds);
            else if (!hasEnded) clockText.text = WorkInWords(seconds);
            else if (page != PhonePage.Receipt) ShowRows(page, firstRow); // The clock went on, so some numbers may be old.
            else clockText.text = texts.DayAndTime(game.Clock.Minute);
        }

        /// <summary>One line on the first screen has less room than the line in an app.</summary>
        private string ShortNameOfWork()
        {
            if (game.IsOwnerCooking) return texts.Get("skill.3");
            if (game.IsOwnerWashing) return texts.Get("phone.home_washing");
            return (game.IsOwnerRepairing ? texts.Cooling(game.OwnerRoom) + " " : "") + texts.Get("phone.home_room", game.OwnerRoom.Number);
        }

        private string WorkInWords(int seconds)
        {
            if (game.IsOwnerCooking) return texts.Get("phone.cooking", seconds);
            if (game.IsOwnerWashing) return texts.Get("phone.washing", seconds);
            if (game.IsOwnerRepairing) return texts.Get("phone.repairing", game.OwnerRoom.Number, seconds, texts.Cooling(game.OwnerRoom));
            return texts.Get("phone.working", game.OwnerRoom.Number, seconds);
        }

        /// <summary>Opens one of the apps on the first screen.</summary>
        public void OpenApp(PhonePage app)
        {
            shownWorker = game.HasTeam ? (Worker?)null : Worker.Owner;
            chosenOrder = -1;
            pricedRoom = null;
            orderedItem = null;
            shownDecor = null;
            shownStory = 0;
            ShowRows(app, 0);
        }

        private void OfferReceipt(long amount) => offerReceiptUntil = Time.time + ReceiptOfferSeconds;

        private void PressPhoneButton()
        {
            Open();
            if (Time.time < offerReceiptUntil) ShowReceipt(game.Stays[game.Stays.Count - 1]);
            else if (game.DoesTroubleNeedOwner) ShowRows(PhonePage.Trouble, 0);
            else if (game.HasBookingToAnswer) ShowRows(PhonePage.Message, 0);
            offerReceiptUntil = 0f;
        }

        public void Open()
        {
            owner.SetBlocked(this, true, true);
            ShowHome();
        }

        /// <summary>Opens one app straight from the main screen. Nothing happens while the owner is busy or the app isn't there yet.</summary>
        public void OpenAt(PhonePage app, StockItem? item = null)
        {
            if (!owner.ControlsEnabled || IndexOf(game.Apps, (PhoneApp)app) < 0) return;
            game.SeeApp((PhoneApp)app);
            owner.SetBlocked(this, true, true);
            OpenApp(app);
            if (item.HasValue) OpenItem(item.Value);
        }

        public void Close()
        {
            panel.SetActive(false);
            homePanel.SetActive(false);
            owner.SetBlocked(this, false);
        }

        /// <summary>Goes back one page. From the first page it closes the phone.</summary>
        public void Back()
        {
            if (page == PhonePage.Home) Close();
            else if (page == PhonePage.Receipt) ShowRows(pageBeforeReceipt, pageBeforeReceipt == PhonePage.Home ? 0 : firstRow);
            else if (page == PhonePage.Review) ShowRows(PhonePage.Reviews, firstReview);
            else if (page == PhonePage.Finance) ShowRows(PhonePage.History, 0);
            else if (page == PhonePage.Complaints) ShowRows(PhonePage.Reviews, 0);
            else if (page == PhonePage.Quests) ShowRows(PhonePage.Reviews, 0);
            else if (page == PhonePage.Stories)
            {
                bool isList = shownStory == 0;
                shownStory = 0;
                if (isList) ShowRows(PhonePage.Reviews, 0);
                else ShowRows(PhonePage.Stories, firstName);
            }
            else if (page == PhonePage.Locked) ShowRows(PhonePage.Level, 0);
            else if (page == PhonePage.Furniture)
            {
                if (furniturePlace < 0) ShowRows(PhonePage.Prices, 0);
                else ShowPlace(-1);
            }
            else if (page == PhonePage.Prices && pricedRoom != null)
            {
                pricedRoom = null;
                ShowRows(PhonePage.Prices, 0);
            }
            else if (page == PhonePage.Stock && orderedItem.HasValue)
            {
                orderedItem = null;
                chosenOrder = -1;
                ShowRows(PhonePage.Stock, 0);
            }
            else if (page == PhonePage.Decor && shownDecor != null)
            {
                shownDecor = null;
                chosenOrder = -1;
                ShowRows(PhonePage.Decor, 0);
            }
            else if (page == PhonePage.Skills && shownWorker.HasValue && game.HasTeam)
            {
                shownWorker = null;
                ShowRows(PhonePage.Skills, 0);
            }
            else ShowHome();
        }

        /// <summary>Taps one of the rows, counted from 0 at the top.</summary>
        public void Tap(int index)
        {
            if (IsOpen && page != PhonePage.Receipt && page != PhonePage.Home && index < rows.Count) rows[index].Tapped?.Invoke();
        }

        private void Turn(int by) => ShowRows(page, firstRow + by);

        private void ShowHome()
        {
            page = PhonePage.Home;
            ShowPanel();
            homeLine.text = texts.Get("phone.day", texts.DayName(game.Clock.Day), game.Clock.Day)
                + (game.HasBookedGuest ? "\n" + texts.Get("phone.booking", When(game.BookedArrival))
                    : game.Stock.NextDueAt > 0 ? "\n" + texts.Get("phone.delivery", When(game.Stock.NextDueAt)) : "");
            stockBadge.SetActive(game.IsStockLow);
            decorButton.gameObject.SetActive(game.HasDecor);
            // The two buttons stand in the middle together, and the one that closes does so alone.
            var close = (RectTransform)homeCloseButton.transform;
            float side = game.HasDecor ? 0.5f * (((RectTransform)decorButton.transform).sizeDelta.x + BetweenButtons) : 0f;
            close.anchoredPosition = new Vector2(side, close.anchoredPosition.y);
            ShowApps();
            shownSeconds = -1; // The next frame shows the work again, if there is any.
        }

        /// <summary>The apps that are there, without holes between them. A new one comes after the others, so nothing moves.</summary>
        private void ShowApps()
        {
            for (int i = 0; i < appButtons.Length; i++)
            {
                int place = IndexOf(game.Apps, (PhoneApp)i);
                appButtons[i].gameObject.SetActive(place >= 0);
                if (place >= 0) ((RectTransform)appButtons[i].transform).anchoredPosition = appPlaces[place];
                bool canAsk = isStarReady && (PhoneApp)i == PhoneApp.Level;
                newMarks[i].SetActive(place >= 0 && (canAsk || game.IsNewApp((PhoneApp)i)));
                newMarks[i].GetComponentInChildren<Text>(true).text = texts.Get(canAsk ? "phone.star_ready" : "phone.new");
            }
        }

        private static int IndexOf(IReadOnlyList<PhoneApp> apps, PhoneApp app)
        {
            for (int i = 0; i < apps.Count; i++) if (apps[i] == app) return i;
            return -1;
        }

        /// <summary>Upright for the first screen, and sideways for an app.</summary>
        private void ShowPanel()
        {
            homePanel.SetActive(page == PhonePage.Home);
            panel.SetActive(page != PhonePage.Home);
        }

        private void ShowRows(PhonePage newPage, int first)
        {
            if (newPage == PhonePage.Home)
            {
                ShowHome();
                return;
            }
            page = newPage;
            ShowPanel();
            appIcon.Show(page == PhonePage.Review || page == PhonePage.Complaints || page == PhonePage.Stories || page == PhonePage.Quests ? PhonePage.Reviews : page == PhonePage.Finance ? PhonePage.History : page == PhonePage.Locked ? PhonePage.Level : page == PhonePage.Furniture ? PhonePage.Prices : page);
            firstRow = first;
            rows.Clear();
            rowCount = 0;
            if (page == PhonePage.History) AddHistory();
            else if (page == PhonePage.Finance) AddFinance();
            else if (page == PhonePage.Reviews) AddReviews();
            else if (page == PhonePage.Complaints) AddComplaints();
            else if (page == PhonePage.Review) AddReview();
            else if (page == PhonePage.Prices) AddPrices();
            else if (page == PhonePage.Missed) AddMissed();
            else if (page == PhonePage.Investments) AddInvestments();
            else if (page == PhonePage.Stock) AddStock();
            else if (page == PhonePage.Level) AddLevel();
            else if (page == PhonePage.Skills) AddSkills();
            else if (page == PhonePage.Bank) AddBank();
            else if (page == PhonePage.Message) AddMessage();
            else if (page == PhonePage.Trouble) AddTrouble();
            else if (page == PhonePage.Decor) AddDecor();
            else if (page == PhonePage.Locked) AddLocked();
            else if (page == PhonePage.Furniture) AddFurniture();
            else if (page == PhonePage.Stories) AddStories();
            else if (page == PhonePage.Quests) AddQuests();

            title.text = texts.Get(TitleOf(page));
            clockText.text = page == PhonePage.Stock ? texts.Get("stock.laundry", game.Laundry.Dirty + game.InHands(HandItem.DirtySheet), game.Laundry.InMachine)
                : page == PhonePage.Reviews ? texts.Get("rating.effect." + ((int)game.RatingEffect + 1))
                : page == PhonePage.Message && game.HasBookingToAnswer ? texts.Get("booking.risk")
                : page == PhonePage.Trouble && game.HasTroubleToSolve ? texts.Get(game.IsTroubleLate ? "trouble.late" : "trouble.before", GameClock.FormatTime(game.Trouble.DueAt))
                : page == PhonePage.Decor || page == PhonePage.Furniture ? texts.Get("decor.money", Rupiah.Format(game.Wallet.Balance))
                : page == PhonePage.Skills && shownWorker.HasValue ? texts.Get("worker." + ((int)shownWorker.Value + 1))
                : texts.DayAndTime(game.Clock.Minute);
            shownSeconds = -1;
            receiptWords.text = rows.Count == 0 ? texts.Get("phone.empty") : "";
            receiptValues.text = "";
            for (int i = 0; i < rowButtons.Length; i++)
            {
                rowButtons[i].gameObject.SetActive(i < rows.Count);
                if (i >= rows.Count) continue;
                WordsOn(rowButtons[i]).text = rows[i].Words;
                rowValues[i].text = rows[i].Value;
                bool hasFace = i < rowFaces.Length && Portraits.Show(rowFaces[i], rows[i].Person);
                RectTransform place = WordsOn(rowButtons[i]).rectTransform;
                place.anchoredPosition = new Vector2(hasFace ? WordsBesideFace : WordsAtEdge, place.anchoredPosition.y);
                place.sizeDelta = new Vector2(hasFace ? WidthBesideFace : WordsWidth, place.sizeDelta.y);
                bool canTap = rows[i].Tapped != null;
                rowButtons[i].interactable = canTap;
                rowButtons[i].targetGraphic.color = canTap ? Color.white : OnlyToRead;
            }
            // Money and reviews go back in time, but the other lists only have pages.
            bool onlyHasPages = page == PhonePage.Stock || page == PhonePage.Level || page == PhonePage.Review || page == PhonePage.Prices || page == PhonePage.Message || page == PhonePage.Finance || page == PhonePage.Complaints || page == PhonePage.Decor || page == PhonePage.Locked || page == PhonePage.Furniture || page == PhonePage.Stories || page == PhonePage.Quests;
            WordsOn(newerButton).text = texts.Get(onlyHasPages ? "phone.previous" : "phone.newer");
            WordsOn(olderButton).text = texts.Get(onlyHasPages ? "phone.next" : "phone.older");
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

        private static string TitleOf(PhonePage page)
        {
            switch (page)
            {
                case PhonePage.History: return "phone.history";
                case PhonePage.Finance: return "finance.title";
                case PhonePage.Reviews: return "phone.reviews";
                case PhonePage.Review: return "phone.review";
                case PhonePage.Complaints: return "complaints.title";
                case PhonePage.Stories: return "story.title";
                case PhonePage.Quests: return "quest.title";
                case PhonePage.Prices: return "price.title";
                case PhonePage.Missed: return "phone.missed";
                case PhonePage.Level: return "phone.level";
                case PhonePage.Skills: return "phone.skills";
                case PhonePage.Investments: return "phone.investments";
                case PhonePage.Stock: return "stock.title";
                case PhonePage.Bank: return "bank.title";
                case PhonePage.Message: return "booking.title";
                case PhonePage.Trouble: return "trouble.title";
                case PhonePage.Decor: return "decor.title";
                case PhonePage.Locked: return "locked.title";
                case PhonePage.Furniture: return "furniture.title";
                default: return "phone.title";
            }
        }

        private string NameOf(LevelGoal goal) => texts.Get("level.goal." + goal.Kind.ToString().ToLowerInvariant());

        private static string CountOf(LevelGoal goal) => Math.Min(goal.Done, goal.Needed) + "/" + goal.Needed;

        /// <summary>The levels and the checklist for a star, each on its own page. What still has something to do comes first.</summary>
        private void AddLevel()
        {
            List<Row> levels = LevelRows();
            List<Row> star = StarRows();
            var all = game.Level < LevelGoal.LastLevel ? levels.Concat(star) : star.Concat(levels);
            rowCount = levels.Count + star.Count;
            // The best news of the game isn't left on the second page.
            if (game.CanAskForStar) all = new[] { star[star.Count - 1] }.Concat(all.Where(row => row != star[star.Count - 1]));
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        private List<Row> LevelRows()
        {
            int next = game.Level + 1;
            var list = new List<Row> { new Row { Words = texts.Get("level.now", game.Level, texts.Get("level.name." + game.Level)) } };
            if (next > LevelGoal.LastLevel)
            {
                // What the player has achieved so far, because there is no next goal to show.
                foreach (LevelGoal goal in game.GoalsFor(game.Level)) list.Add(new Row { Words = NameOf(goal), Value = goal.Done.ToString() });
                list.Add(WithLocked(texts.Get("level.all_done")));
                if (game.Stars > 0) list.Add(new Row { Words = texts.Get("star.have", game.Stars) });
                return list;
            }
            list.Add(new Row { Words = texts.Get("level.next", next, texts.Get("level.name." + next)) });
            foreach (LevelGoal goal in game.GoalsFor(next)) list.Add(new Row { Words = NameOf(goal), Value = CountOf(goal) });
            list.Add(WithLocked(texts.Get("level.reward", texts.Get("level.reward." + next))));
            return list;
        }

        /// <summary>A row that also leads to everything that is still locked.</summary>
        private Row WithLocked(string words)
        {
            int locked = game.LockedThings().Count;
            return locked == 0 ? new Row { Words = words }
                : new Row { Words = words, Value = texts.Get("locked.count", locked), Tapped = () => ShowRows(PhonePage.Locked, 0) };
        }

        /// <summary>What opens later, with what is still needed for it.</summary>
        private void AddLocked()
        {
            IReadOnlyList<LockedThing> all = game.LockedThings();
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length).Select(LockedRow));
        }

        private Row LockedRow(LockedThing thing) => new Row
        {
            Words = texts.Get("locked." + ((int)thing.Kind + 1)),
            Value = texts.Get("locked.need." + ((int)thing.Need + 1), thing.Has, thing.Needed)
        };

        /// <summary>Empty before Kamar 2, and while the next star is still far away.</summary>
        private List<Row> StarRows()
        {
            var list = new List<Row>();
            if (game.Stars >= 2)
            {
                list.Add(new Row
                {
                    Words = texts.Get(game.DoOfficesSendGuests ? "star.offices_come" : "star.offices_wait"),
                    Value = texts.Get("star.rating", GameTexts.OneDecimal(game.Rating), GameTexts.OneDecimal(game.RatingForOffices))
                });
            }
            if (!game.IsStarAvailable) return list;
            foreach (StarGoal goal in game.StarGoals())
            {
                string count = goal.Need != StarNeed.Rating ? goal.Done + "/" + goal.Needed
                    : texts.Get("star.rating", goal.Done > 0 ? GameTexts.OneDecimal(goal.Done) : "-", GameTexts.OneDecimal(goal.Needed));
                list.Add(new Row { Words = texts.Get("star.goal." + ((int)goal.Need + 1)), Value = count });
            }
            bool ready = game.CanAskForStar;
            list.Add(new Row
            {
                Words = texts.Get("star.ask", game.Stars + 1, Rupiah.Format(game.StarPriceExtra), texts.Get("star.reward." + (game.Stars + 1))),
                Value = texts.Get(ready ? "star.ready" : "star.not_yet"),
                Tapped = !ready ? (Action)null : () =>
                {
                    Close(); // So the player sees the news.
                    game.AskForStar();
                }
            });
            return list;
        }

        /// <summary>Everyone who works here. Before there is anyone to hire, the app only shows what the owner can do.</summary>
        private void AddTeam()
        {
            foreach (Worker worker in Enum.GetValues(typeof(Worker)))
            {
                string line = worker == Worker.Owner ? "team.owner" : !game.Cleaner.IsHired ? "team.sari_free" : "team.sari." + SariDoes;
                rows.Add(new Row
                {
                    Words = texts.Get("worker." + ((int)worker + 1)) + "\n" + texts.Get(line, Rupiah.Format(game.CleanerWage)),
                    Value = texts.Get("team.skills"),
                    Person = worker == Worker.Owner ? Portraits.Of(game.OwnerLook) : Portrait.Sari,
                    Tapped = () =>
                    {
                        shownWorker = worker;
                        ShowRows(PhonePage.Skills, 0);
                    }
                });
            }
            foreach (HelperRole role in Enum.GetValues(typeof(HelperRole)))
            {
                if (game.HasHelper(role)) rows.Add(HelperRow(role));
            }
        }

        // 1: only the rooms, 2: also the yard, 3: also the towels.
        private int SariDoes
        {
            get
            {
                int level = game.SkillLevel(Worker.Sari, Skill.Cleaning);
                return level >= HotelGame.LevelForTowels ? 3 : level >= HotelGame.LevelForSweeping ? 2 : 1;
            }
        }

        /// <summary>Hires Sari or ends her work at any hour, also while she is at home. The first tap asks.</summary>
        private Row SariRow()
        {
            const int position = 0;
            bool isHired = game.Cleaner.IsHired;
            bool chosen = chosenOrder == position;
            return new Row
            {
                Words = texts.Get(isHired ? "team.sari_works" : "sari.offer", Rupiah.Format(game.CleanerWage)),
                Value = texts.Get(chosen ? "team.sure" : isHired ? "team.end" : "team.hire"),
                Person = Portrait.Sari,
                Tapped = !isHired && !game.CanHireCleaner ? (Action)null : () =>
                {
                    if (chosen && isHired) game.DismissCleaner();
                    else if (chosen) game.HireCleaner();
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Skills, 0);
                }
            };
        }

        /// <summary>The first tap asks, and the second one hires or ends the work.</summary>
        private Row HelperRow(HelperRole role)
        {
            int position = (int)role;
            string number = (position + 1).ToString();
            bool isHired = game.IsHired(role);
            bool canTap = isHired || game.CanHire(role);
            bool chosen = chosenOrder == position;
            string value = !canTap ? texts.Get("team.rooms_needed", game.RoomsNeededFor(role))
                : texts.Get(chosen ? "team.sure" : isHired ? "team.end" : "team.hire");
            return new Row
            {
                Words = texts.Get("helper.name." + number) + "\n" + (isHired && game.IsPaidToday(role)
                    ? texts.Get("helper.today." + number, game.DoneToday(role))
                    : texts.Get("helper.offer." + number, Rupiah.Format(game.WageOf(role)))),
                Value = value,
                Person = role != HelperRole.Receptionist ? Portrait.PakJoko : game.HasUniforms ? Portrait.DimasInUniform : Portrait.Dimas,
                Tapped = !canTap ? (Action)null : () =>
                {
                    if (chosen && isHired) game.Dismiss(role);
                    else if (chosen) game.Hire(role);
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Skills, 0);
                }
            };
        }

        private void AddSkills()
        {
            if (!shownWorker.HasValue)
            {
                AddTeam();
                return;
            }
            Worker worker = shownWorker.Value;
            if (worker == Worker.Sari) rows.Add(SariRow());
            foreach (Skill skill in Enum.GetValues(typeof(Skill)))
            {
                string name = texts.Get("skill." + ((int)skill + 1));
                int level = game.SkillLevel(worker, skill);
                // Sari only cleans.
                JobKind? job = worker == Worker.Owner || skill == Skill.Cleaning ? HotelGame.UsualJob(skill) : null;
                rows.Add(new Row
                {
                    Words = texts.Get("skill.row", name, level) + "\n" + (job.HasValue ? SkillInShort(worker, skill, job.Value, level) : texts.Get("skill.not_used")),
                    Value = job.HasValue ? texts.Get("skill.seconds", game.SecondsAtLevel(job.Value, level)) : ""
                });
            }
            // Before there is a team, the player sees who can come. With Sari, what she can still learn.
            rows.AddRange(game.LockedThings()
                .Where(thing => worker == Worker.Sari ? thing.Need == LockedNeed.SariSkill : thing.Kind == LockedKind.Sari)
                .Take(rowButtons.Length - rows.Count).Select(LockedRow));
        }

        private string SkillInShort(Worker worker, Skill skill, JobKind job, int level)
        {
            if (level >= game.LastSkillLevel) return texts.Get("skill.highest");
            return texts.Get("skill.progress", game.XpOf(worker, skill), game.XpForLevel(level + 1),
                game.SecondsAtLevel(job, level + 1));
        }

        /// <summary>One row for each item, with what there is and what is coming. A tap opens the ways to have it delivered.</summary>
        private void AddStock()
        {
            if (!game.UsesStock)
            {
                rows.Add(new Row { Words = texts.Get("stock.locked") });
                return;
            }
            if (orderedItem.HasValue)
            {
                AddDeliveries(orderedItem.Value);
                return;
            }
            var offers = new List<Row>();
            foreach (StockItem item in Enum.GetValues(typeof(StockItem)))
            {
                if (item == StockItem.Food && !game.HasBreakfastDisplay || item == StockItem.Drink && !game.HasCanopy) continue;
                offers.Add(new Row
                {
                    Words = AmountInWords(item) + "\n" + ComingInWords(item),
                    Value = texts.Get("stock.order"),
                    Tapped = () => OpenItem(item)
                });
            }
            if (!game.HasBigStorage)
            {
                offers.Add(Offer(offers.Count, texts.Get("storage.bigger", game.BigStorageSpace, 2 * game.MachineSize), game.StorageCost, game.CanBuyStorage, () => game.BuyStorage()));
            }
            if (game.OffersRegular)
            {
                // On top until the player has chosen, and out of the way afterwards.
                var regulars = Enumerable.Range(0, game.Stock.Suppliers.Count).Where(i => game.Stock.Suppliers[i].RewardsRegulars).Select(RegularOffer);
                offers.InsertRange(game.Stock.Regular < 0 ? 0 : offers.Count, regulars);
            }
            if (game.CanOrderAutomatically)
            {
                // The last row of the first page, so nobody has to look for it.
                offers.Insert(Math.Min(offers.Count, rowButtons.Length - 1), new Row
                {
                    Words = texts.Get("auto.title") + "\n" + texts.Get("auto.about"),
                    Value = texts.Get(game.OrdersAutomatically ? "auto.on" : "auto.off"),
                    Tapped = () =>
                    {
                        game.SetAutoOrder(!game.OrdersAutomatically);
                        ShowRows(PhonePage.Stock, firstRow);
                    }
                });
            }
            if (game.CanSpeedUp)
            {
                offers.Add(SpeedUpRow()); // At the end, so it never moves the other rows.
            }
            rowCount = offers.Count;
            rows.AddRange(offers.Skip(firstRow).Take(rowButtons.Length));
        }

        private Row SpeedUpRow()
        {
            return new Row { Words = texts.Get("ad.speed_up", game.AdSpeedUpsLeft), Value = texts.Get("ad.watch"), Tapped = () => ads.Show(SpeedUp) };
        }

        private void SpeedUp()
        {
            game.SpeedUp();
            chosenOrder = -1;
            ShowRows(PhonePage.Stock, 0);
        }

        private void OpenItem(StockItem item)
        {
            orderedItem = item;
            chosenOrder = -1;
            ShowRows(PhonePage.Stock, 0);
        }

        /// <summary>The fastest way first, which is also the dearest. The first tap chooses, and the second one pays.</summary>
        private void AddDeliveries(StockItem item)
        {
            rows.Add(new Row { Words = AmountInWords(item) + "\n" + ComingInWords(item) });
            Stock stock = game.Stock;
            foreach (int supplier in Enumerable.Range(0, stock.Suppliers.Count).Where(i => stock.Suppliers[i].Sells(item)).OrderBy(i => stock.DueAt(i, game.Clock.Minute)))
            {
                string words = texts.Get("delivery.offer", texts.Get("delivery." + (supplier + 1)), stock.Suppliers[supplier].SizeOf(item), When(stock.DueAt(supplier, game.Clock.Minute)));
                Row row = Offer(supplier, words, stock.OrderCost(item, supplier), game.CanOrder(item, supplier), () => game.OrderSupplies(item, supplier));
                if (!game.HasSpaceFor(item, supplier)) row.Value = texts.Get("stock.full");
                rows.Add(row);
            }
            if (game.CanSpeedUp) rows.Add(SpeedUpRow());
        }

        private string AmountInWords(StockItem item) => texts.Get("stock.item." + ((int)item + 1)) + ": " + texts.Get("stock.have", game.Stock.AmountOf(item));

        private string ComingInWords(StockItem item)
        {
            Stock stock = game.Stock;
            if (stock.Orders.Any(order => order.item == item && order.IsAtGate)) return texts.Get("stock.at_gate");
            SupplyOrder next = stock.Orders.Where(order => order.item == item && order.IsUnderway).OrderBy(order => order.dueAt).FirstOrDefault();
            return next == null ? texts.Get("stock.nothing_coming") : texts.Get("stock.coming", stock.OnTheWay(item), When(next.dueAt));
        }

        /// <summary>A moment today or tomorrow, such as "besok 10.00".</summary>
        private string When(long minute) => texts.Get(GameClock.DayOf(minute) == game.Clock.Day ? "stock.today" : "stock.tomorrow", GameClock.FormatTime(minute));

        private Row RegularOffer(int supplier)
        {
            const int afterOtherOffers = 100;
            int position = afterOtherOffers + supplier;
            SupplierValues seller = game.Stock.Suppliers[supplier];
            bool chosen = chosenOrder == position;
            string value = game.Stock.Regular == supplier ? texts.Get("regular.now")
                : !game.CanBecomeRegular(supplier) ? texts.Get("regular.later", game.RegularUntil)
                : texts.Get(chosen ? "regular.confirm" : "regular.choose");
            return new Row
            {
                Words = texts.Get("regular", texts.Get("supplier." + (supplier + 1))) + "\n"
                    + texts.Get("regular." + (supplier + 1), seller.regularDeliveryMinutes, Rupiah.Format(seller.regularPortionCost), seller.regularDiscountPercent),
                Value = value,
                Tapped = !game.CanBecomeRegular(supplier) ? (Action)null : () =>
                {
                    if (chosen) game.BecomeRegular(supplier);
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Stock, chosen ? 0 : firstRow);
                }
            };
        }

        private Row Offer(int position, string words, long cost, bool canBuy, Action buy)
        {
            bool chosen = chosenOrder == position;
            return new Row
            {
                Words = words,
                Value = chosen ? texts.Get("stock.confirm", Rupiah.Format(cost)) : Rupiah.Format(cost),
                Tapped = !canBuy ? (Action)null : () =>
                {
                    if (chosen) buy();
                    chosenOrder = chosen ? -1 : position;
                    ShowRows(PhonePage.Stock, firstRow);
                }
            };
        }

        private void AddBank()
        {
            if (!game.HasBank)
            {
                rows.Add(new Row { Words = texts.Get("bank.locked", LevelGoal.BankLevel) });
                return;
            }
            rows.Add(new Row { Words = texts.Get("bank.savings", Rupiah.Format(game.MostSavings)), Value = Rupiah.Format(game.Savings) });
            rows.Add(new Row { Words = texts.Get("bank.interest", game.InterestPercent), Value = "+" + Rupiah.Format(game.NextInterest) });
            rows.Add(BankRow("bank.deposit", "-" + Rupiah.Format(game.SavingsStep), game.CanDeposit, () => game.Deposit()));
            rows.Add(BankRow("bank.withdraw", "+" + Rupiah.Format(Math.Min(game.SavingsStep, game.Savings)), game.CanWithdraw, () => game.Withdraw(false)));
            rows.Add(BankRow("bank.withdraw_all", "+" + Rupiah.Format(game.Savings), game.CanWithdraw, () => game.Withdraw(true)));
        }

        private Row BankRow(string words, string value, bool canTap, Action move)
        {
            return new Row
            {
                Words = texts.Get(words),
                Value = value,
                Tapped = !canTap ? (Action)null : () =>
                {
                    move();
                    ShowRows(PhonePage.Bank, 0);
                }
            };
        }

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

        /// <summary>The places for decoration. A tap opens the looks for that place.</summary>
        private void AddDecor()
        {
            if (shownDecor != null)
            {
                AddStyles(shownDecor);
                return;
            }
            rowCount = game.Decor.Count;
            foreach (DecorValues decor in game.Decor.Skip(firstRow).Take(rowButtons.Length))
            {
                int style = game.StyleOf(decor.slot);
                bool isKnown = game.IsDecorKnown(decor);
                rows.Add(new Row
                {
                    Words = DecorInWords(decor),
                    Value = !isKnown ? texts.Get("decor.star_needed", decor.starsNeeded) : style > 0 ? StyleName(decor, style) : DecorPrice(decor.cost),
                    Tapped = !isKnown ? (Action)null : () =>
                    {
                        shownDecor = decor;
                        chosenOrder = -1;
                        ShowRows(PhonePage.Decor, 0);
                    }
                });
            }
        }

        /// <summary>The looks for one place. The first tap asks, and the second one pays. What is free needs only one tap, and can be taken away.</summary>
        private void AddStyles(DecorValues decor)
        {
            rows.Add(new Row { Words = DecorInWords(decor) });
            bool isFree = decor.cost == 0;
            for (int i = 1; i <= decor.styles && rows.Count < rowButtons.Length; i++)
            {
                int style = i; // Each row needs its own copy of the number.
                if (style <= decor.oldStyles && game.StyleOf(decor.slot) != style) continue;
                bool chosen = chosenOrder == style;
                string price = DecorPrice(game.DecorCost(decor.slot));
                rows.Add(new Row
                {
                    Words = StyleName(decor, style),
                    Value = game.StyleOf(decor.slot) == style ? texts.Get("decor.placed") : chosen ? texts.Get("decor.sure", price) : price,
                    Tapped = !game.CanDecorate(decor.slot, style) ? (Action)null : () =>
                    {
                        chosenOrder = chosen ? -1 : style;
                        if (chosen || isFree) game.Decorate(decor.slot, style);
                        if (isFree) chosenOrder = -1;
                        ShowRows(PhonePage.Decor, 0);
                    }
                });
            }
            if (!game.IsStyleForSale(decor.slot, 0) || rows.Count >= rowButtons.Length) return;
            rows.Add(new Row
            {
                Words = texts.Get("decor.none"),
                Tapped = () =>
                {
                    game.Decorate(decor.slot, 0);
                    ShowRows(PhonePage.Decor, 0);
                }
            });
        }

        private string DecorInWords(DecorValues decor)
        {
            string number = ((int)decor.slot + 1).ToString();
            return texts.Get("decor.place." + number) + "\n" + texts.Get("decor.why." + number, Rupiah.Format(decor.priceExtra), decor.drinkers, decor.patienceMinutes);
        }

        private string DecorPrice(long cost) => cost == 0 ? texts.Get("furniture.free") : Rupiah.Format(cost);

        private string StyleName(DecorValues decor, int style) => texts.Get("decor.style." + ((int)decor.slot + 1) + "." + style);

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
                bool needsSite = advice.Investment == Investment.NextRoom && !game.HasSiteOf(game.Rooms[advice.RoomNumber - 1]);
                string withSite = needsSite && RoomPlan.Of(advice.RoomNumber).Floor > 0 ? "invest.room_floor" : "invest.room_land";
                string name = advice.IsOwned ? texts.Get(id + ".owned", advice.RoomNumber) : texts.Get(needsSite ? withSite : id, Rupiah.Format(advice.Cost), advice.RoomNumber);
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
            // The finance page is the first row, once there is something to add up.
            int extra = game.Stays.Count > 0 ? 1 : 0;
            IReadOnlyList<Transaction> all = game.Wallet.Transactions;
            rowCount = all.Count + extra;
            int end = Math.Min(rowCount, firstRow + rowButtons.Length);
            for (int i = firstRow; i < end; i++)
            {
                if (i < extra)
                {
                    rows.Add(new Row
                    {
                        Words = texts.Get("finance.open"),
                        Value = Signed(game.LastDays(DaysInWeek).Profit),
                        Tapped = () => ShowRows(PhonePage.Finance, 0)
                    });
                    continue;
                }
                Transaction item = all[rowCount - 1 - i];
                Stay stay = StayOf(item.stayNumber);
                // A guest who was moved belongs to the new room, just as on the receipt.
                string what = texts.Get(NameOf(item.kind), stay == null ? item.roomNumber : stay.roomNumber);
                rows.Add(new Row
                {
                    Words = (stay == null ? what : what + ", " + texts.GuestName(stay.guestNumber)) + "\n" + texts.DayAndTime(item.minute),
                    Value = Signed(item.amount),
                    Tapped = stay == null ? (Action)null : () => ShowReceipt(stay)
                });
            }
        }

        /// <summary>First the week in five rows, and on the next page what is behind them.</summary>
        private void AddFinance()
        {
            DaySummary week = game.LastDays(DaysInWeek);
            int taxDay = game.NextTaxDay;
            var all = new List<Row>
            {
                new Row { Words = texts.Get("finance.profit"), Value = Signed(week.Profit) },
                new Row { Words = texts.Get("finance.income"), Value = Signed(week.Income) },
                new Row { Words = game.DailyWages > 0 ? texts.Get("finance.wages", Rupiah.Format(game.DailyWages)) : texts.Get("finance.no_wages"), Value = Signed(-week.WageCost) },
                new Row { Words = texts.Get("finance.other"), Value = Signed(-week.OtherCosts) },
                taxDay == 0 ? new Row { Words = texts.Get("finance.no_tax") }
                    : new Row { Words = texts.Get("finance.tax", texts.DayName(taxDay), taxDay), Value = Signed(-game.ExpectedTax) },
                new Row { Words = texts.Get("finance.food"), Value = Signed(-week.FoodCost) },
                new Row { Words = texts.Get("finance.supplies"), Value = Signed(-week.SupplyCost) },
                new Row { Words = texts.Get("finance.repairs"), Value = Signed(-week.RepairCost) },
                new Row { Words = texts.Get("finance.tax_paid"), Value = Signed(-week.TaxCost) },
                new Row { Words = texts.Get("finance.purchases"), Value = Signed(-week.Purchases) }
            };
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        private static string NameOf(TransactionKind kind)
        {
            switch (kind)
            {
                case TransactionKind.OpeningBalance: return "history.opening";
                case TransactionKind.Land: return "history.land";
                case TransactionKind.WestLand: return "history.more_land";
                case TransactionKind.Upstairs: return "history.upstairs";
                case TransactionKind.OldInstalment: return "history.instalment";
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
                case TransactionKind.Storage: return "history.storage";
                case TransactionKind.BankDeposit: return "history.bank_deposit";
                case TransactionKind.BankWithdrawal: return "history.bank_withdrawal";
                case TransactionKind.Tax: return "history.tax";
                case TransactionKind.AdBonus: return "history.ad_bonus";
                case TransactionKind.BankInterest: return "history.bank_interest";
                case TransactionKind.Fan: return "history.fan";
                case TransactionKind.Bathroom: return "history.bathroom";
                case TransactionKind.Bed: return "history.bed";
                case TransactionKind.Ac: return "history.ac";
                case TransactionKind.WarungJob: return "history.warung_job";
                case TransactionKind.Technician: return "history.technician";
                case TransactionKind.Wage: return "history.wage";
                case TransactionKind.ReceptionistWage: return "history.wage_receptionist";
                case TransactionKind.Utilities: return "history.utilities";
                case TransactionKind.Refund: return "history.refund";
                case TransactionKind.Decoration: return "history.decoration";
                case TransactionKind.Furniture: return "history.furniture";
                case TransactionKind.Restaurant: return "history.restaurant";
                case TransactionKind.MealSales: return "history.meal_sales";
                case TransactionKind.MealCost: return "history.meal_cost";
                case TransactionKind.TechnicianWage: return "history.wage_technician";
                case TransactionKind.FamilyHelp: return "history.family_help";
                case TransactionKind.TestMoney: return "history.test";
                default: return "history.other";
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

        /// <summary>The price of each room and the hotel's name. A tap on a room opens the buttons that change its price.</summary>
        private void AddPrices()
        {
            if (pricedRoom != null)
            {
                AddPriceButtons(pricedRoom);
                return;
            }
            var all = new List<Row>();
            foreach (Room room in game.Rooms.Where(room => room.IsBuilt))
            {
                all.Add(new Row
                {
                    Words = texts.Get("rooms.row", room.Number, StateOf(room)) + "\n" + FeelingAbout(room),
                    Value = Rupiah.Format(game.RoomPrice(room)),
                    Tapped = !game.CanSetPrices ? (Action)null : () =>
                    {
                        pricedRoom = room;
                        ShowRows(PhonePage.Prices, 0);
                    }
                });
            }
            all.Add(new Row
            {
                Words = texts.Get("price.hotel_name"),
                Tapped = () =>
                {
                    Close();
                    nameScreen.Open();
                }
            });
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        /// <summary>What the player would see when walking past the door.</summary>
        private string StateOf(Room room)
        {
            if (game.IsFanBroken(room)) return texts.Get(game.CanRepairFan(room) ? "rooms.broken" : "rooms.repairing", texts.Cooling(room));
            switch (room.State)
            {
                case RoomState.Occupied:
                    Stay stay = game.GuestIn(room)?.Stay;
                    return stay == null ? texts.Get("rooms.taken") : texts.Get("rooms.until", texts.GuestName(stay.guestNumber), Until(stay.checkOutAt));
                case RoomState.Reserved: return texts.Get("rooms.taken");
                case RoomState.Dirty: return texts.Get(game.Cleaner.RoomNumber == room.Number ? "rooms.sari" : game.CanTidySheet(room) ? "rooms.sheet" : "rooms.dirty");
                case RoomState.Building: return texts.Get("rooms.building");
                default: return texts.Get(game.IsKeptForBooking(room) ? "rooms.booked" : "rooms.ready");
            }
        }

        private string Until(long minute)
        {
            int days = GameClock.DayOf(minute) - game.Clock.Day;
            return days <= 1 ? When(minute) : texts.Get("rooms.day", texts.DayName(GameClock.DayOf(minute)), GameClock.FormatTime(minute));
        }

        private string FeelingAbout(Room room) => texts.Get(game.CanSetPrices ? "price.feeling." + ((int)game.FeelingAbout(room) + 1) : "price.locked");

        private void AddPriceButtons(Room room)
        {
            var all = new List<Row>();
            all.Add(new Row { Words = texts.Get("price.room", room.Number, Rupiah.Format(game.UsualPrice(room))) + "\n" + FeelingAbout(room), Value = Rupiah.Format(game.RoomPrice(room)) });
            string step = Rupiah.Format(game.PriceStep);
            all.Add(PriceRow("price.up", "+" + step, game.CanChangePrice(room, 1), () => game.ChangePrice(room, 1)));
            all.Add(PriceRow("price.down", "-" + step, game.CanChangePrice(room, -1), () => game.ChangePrice(room, -1)));
            all.Add(PriceRow("price.reset", Rupiah.Format(game.UsualPrice(room)), room.PriceChange != 0, () => game.UseUsualPrice(room)));
            all.Add(new Row { Words = texts.Get("furniture.open"), Value = FurnitureCount(room), Tapped = () => ShowPlace(-1) });
            // What the room needs now can be arranged from here, without walking to the door.
            if (game.CanRepairFan(room))
            {
                all.Add(PriceRow("rooms.call", "-" + Rupiah.Format(game.TechnicianCost(room)), game.CanCallTechnician(room), () => game.CallTechnician(room)));
            }
            else if (room.State == RoomState.Dirty && game.Cleaner.IsHired && game.CanChooseCleanersOrder)
            {
                bool isFirst = game.Cleaner.FirstRoom == room.Number;
                all.Add(PriceRow("rooms.sari_first", isFirst ? texts.Get("rooms.chosen") : "", !isFirst, () => game.PutRoomFirst(room.Number)));
            }
            all.Add(new Row { Words = texts.Get("price.lengths", Rupiah.Format(game.PriceForStay(game.RoomPrice(room), StayLength.Rest)), Rupiah.Format(game.PriceForStay(game.RoomPrice(room), StayLength.TwoNights))) });
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        // Furniture

        private void ShowPlace(int place)
        {
            furniturePlace = place;
            chosenOrder = -1;
            ShowRows(PhonePage.Furniture, 0);
        }

        private string FurnitureCount(Room room) =>
            Enumerable.Range(0, HotelGame.FurniturePlaces).Count(place => room.FurnitureAt(place) != FurnitureKind.None) + "/" + HotelGame.FurniturePlaces;

        private string FurnitureName(FurnitureKind kind) => texts.Get("furniture." + (int)kind);

        /// <summary>The marked places of one room, or everything that can stand in one of them.</summary>
        private void AddFurniture()
        {
            Room room = pricedRoom;
            var all = new List<Row>();
            if (furniturePlace < 0)
            {
                bool canMove = game.CanMoveFurniture(room);
                all.Add(new Row { Words = texts.Get(canMove ? "furniture.room" : "furniture.room_taken", room.Number) });
                for (int i = 0; i < HotelGame.FurniturePlaces; i++)
                {
                    int place = i; // Each row needs its own copy of the number.
                    all.Add(new Row
                    {
                        Words = texts.Get("furniture.place." + (place + 1)),
                        Value = FurnitureName(room.FurnitureAt(place)),
                        Tapped = !canMove ? (Action)null : () => ShowPlace(place)
                    });
                }
            }
            else
            {
                foreach (FurnitureValues item in game.Furniture) all.Add(FurnitureRow(room, item));
                if (room.FurnitureAt(furniturePlace) != FurnitureKind.None)
                {
                    all.Insert(0, new Row { Words = texts.Get("furniture.clear", FurnitureName(room.FurnitureAt(furniturePlace))), Value = texts.Get("furniture.free"), Tapped = () => Put(room, FurnitureKind.None) });
                }
            }
            rowCount = all.Count;
            rows.AddRange(all.Skip(firstRow).Take(rowButtons.Length));
        }

        /// <summary>Buying asks first. Moving is free, so it happens at once.</summary>
        private Row FurnitureRow(Room room, FurnitureValues item)
        {
            FurnitureKind kind = item.kind;
            int other = Enumerable.Range(0, HotelGame.FurniturePlaces).FirstOrDefault(place => room.FurnitureAt(place) == kind);
            bool isInRoom = room.HasFurniture(kind);
            bool isHere = isInRoom && other == furniturePlace;
            bool isStored = game.StoredFurniture(kind) > 0;
            bool isKnown = isInRoom || isStored || game.Stars >= item.starsNeeded;
            bool chosen = chosenOrder == (int)kind;
            string price = Rupiah.Format(item.cost);
            Action tapped = null;
            if (isInRoom && !isHere) tapped = () =>
            {
                game.SwapFurniture(room, furniturePlace, other);
                ShowPlace(-1);
            };
            else if (!isInRoom && isStored) tapped = () => Put(room, kind);
            else if (game.CanPutFurniture(room, furniturePlace, kind)) tapped = () =>
            {
                if (chosen)
                {
                    Put(room, kind);
                    return;
                }
                chosenOrder = (int)kind;
                ShowRows(PhonePage.Furniture, firstRow);
            };
            return new Row
            {
                Words = FurnitureName(kind) + "\n" + texts.Get("furniture.why", Rupiah.Format(item.priceExtra)),
                Value = isHere ? texts.Get("decor.placed") : isInRoom ? texts.Get("furniture.move") : isStored ? texts.Get("furniture.stored", game.StoredFurniture(kind))
                    : !isKnown ? texts.Get("decor.star_needed", item.starsNeeded) : chosen ? texts.Get("decor.sure", price) : price,
                Tapped = tapped
            };
        }

        private void Put(Room room, FurnitureKind kind)
        {
            game.PutFurniture(room, furniturePlace, kind);
            ShowPlace(-1);
        }

        private Row PriceRow(string id, string value, bool canTap, Action change)
        {
            return new Row
            {
                Words = texts.Get(id),
                Value = value,
                Tapped = !canTap ? (Action)null : () =>
                {
                    change();
                    ShowRows(PhonePage.Prices, 0);
                }
            };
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

        private void ShowReceipt(Stay stay)
        {
            pageBeforeReceipt = page;
            page = PhonePage.Receipt;
            ShowPanel();
            appIcon.Show(PhonePage.History);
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
            Line("receipt.length." + ((int)stay.length + 1), Rupiah.Format(stay.roomPrice));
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

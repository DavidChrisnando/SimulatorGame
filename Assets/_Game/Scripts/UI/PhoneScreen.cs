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
    /// An open app turns the phone sideways, so its lines have room. The owner can walk while they look at it, and the time goes on.
    /// </summary>
    public sealed partial class PhoneScreen : MonoBehaviour
    {
        private const long MostMinutesInPraise = 20;
        private const int MostNamedRooms = 4; // More of them say little, and don't fit in a row.
        private const int DaysInWeek = 7;
        private const float ReceiptOfferSeconds = 6f;
        private const float BetweenButtons = 16f;
        private const int BadReview = 2; // Out of 5, or worse.
        private const int GoodReview = 4;
        private const float RefreshesEvery = 0.5f; // Real seconds.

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
        [Tooltip("The red marks on rooms that need the owner, and on a bad review.")]
        [SerializeField] private GameObject roomBadge;
        [SerializeField] private GameObject reviewBadge;
        [SerializeField] private Button homeCloseButton;
        [Tooltip("Opens the decoration. It appears with the first star.")]
        [SerializeField] private Button decorButton;
        [Tooltip("Opens the map of the village.")]
        [SerializeField] private Button mapButton;

        [Header("Inside an app")]
        [SerializeField] private AppIcon appIcon;
        [SerializeField] private Text title;
        [SerializeField] private Text clockText;
        [SerializeField] private Button closeButton;
        [SerializeField] private PhoneRowView[] rowViews;
        [Tooltip("The pictures in Art/UI/Phone, in the order of PhonePicture without None.")]
        [SerializeField] private Texture2D[] pictures;
        [SerializeField] private VillageMap map;
        [SerializeField] private Text receiptWords;
        [SerializeField] private Text receiptValues;
        [SerializeField] private Button backButton;
        [SerializeField] private Button newerButton;
        [SerializeField] private Button olderButton;

        // Only the rows on the screen. Long lists have rowCount rows in all, and are never built completely.
        private readonly List<PhoneRow> rows = new List<PhoneRow>();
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
        private bool hasNews; // Something changed in the hotel since the page was filled in.
        private long shownMinute;
        private float refreshesAt;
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
            game.Changed += NoteChange;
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
            mapButton.onClick.AddListener(() => OpenApp(PhonePage.Map));
            WordsOn(mapButton).text = texts.Get("map.button");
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
            newerButton.onClick.AddListener(() => Turn(-rowViews.Length));
            olderButton.onClick.AddListener(() => Turn(rowViews.Length));
            for (int i = 0; i < rowViews.Length; i++)
            {
                int index = i; // Each button needs its own copy of the number.
                rowViews[i].Button.onClick.AddListener(() => Tap(index));
            }
            WordsOn(closeButton).text = texts.Get("phone.close");
        }

        private void OnDestroy()
        {
            if (game != null)
            {
                game.GuestPaid -= OfferReceipt;
                game.Changed -= LookForStar;
                game.Changed -= NoteChange;
            }
            phoneKey.Dispose();
            backKey.Dispose();
        }

        // Kept, because the mark on the button is looked at in every frame.
        private void NoteChange() => hasNews = true;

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
            if (IsOpen && !owner.CanWalk) Close(); // The wrap-up of the day or the pause screen came over it.
            if (IsOpen) FollowWork();
            if (IsOpen) FollowTime();
            if (homePanel.activeSelf) homeClock.text = GameClock.FormatTime(game.Clock.Minute);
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

        /// <summary>The time goes on while the phone is open, so what it shows stays up to date. A row that asks for a second tap keeps asking.</summary>
        private void FollowTime()
        {
            if (Time.unscaledTime < refreshesAt || (!hasNews && shownMinute == game.Clock.Minute)) return;
            refreshesAt = Time.unscaledTime + RefreshesEvery;
            hasNews = false;
            shownMinute = game.Clock.Minute;
            if (page == PhonePage.Receipt)
            {
                if (shownSeconds < 0) clockText.text = texts.DayAndTime(game.Clock.Minute);
                return;
            }
            int seconds = shownSeconds;
            ShowRows(page, firstRow);
            if (seconds < 0) return;
            shownSeconds = -1;
            FollowWork(); // Its countdown stands in the place of the date.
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
            roomBadge.SetActive(DoesRoomNeedOwner);
            reviewBadge.SetActive(IsNewestReviewBad);
            ArrangeButtonsBelow();
            ShowApps();
            shownSeconds = -1; // The next frame shows the work again, if there is any.
        }

        /// <summary>The buttons below the apps stand in the middle together, whether there are two or three.</summary>
        private void ArrangeButtonsBelow()
        {
            RectTransform[] buttons = new[] { decorButton, mapButton, homeCloseButton }.Where(button => button.gameObject.activeSelf)
                .Select(button => (RectTransform)button.transform).ToArray();
            float from = -0.5f * (buttons.Sum(button => button.sizeDelta.x) + BetweenButtons * (buttons.Length - 1));
            foreach (RectTransform button in buttons)
            {
                button.anchoredPosition = new Vector2(from + 0.5f * button.sizeDelta.x, button.anchoredPosition.y);
                from += button.sizeDelta.x + BetweenButtons;
            }
        }

        /// <summary>Something is broken, or a room is dirty and nobody is cleaning it.</summary>
        private bool DoesRoomNeedOwner => game.Rooms.Any(room => room.IsBuilt
            && (game.CanRepairFan(room) || room.State == RoomState.Dirty && game.Cleaner.RoomNumber != room.Number));

        private bool IsNewestReviewBad
        {
            get
            {
                Stay newest = game.Stays.LastOrDefault(stay => stay.stars > 0);
                return newest != null && newest.stars <= BadReview;
            }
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
appIcon.Show(AppOf(page), PictureOf(HeaderOf(page)));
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
            map.gameObject.SetActive(page == PhonePage.Map);
            if (page == PhonePage.Map) map.Show(game, texts, director.OwnerPosition);

            title.text = texts.Get(TitleOf(page));
            clockText.text = page == PhonePage.Stock ? texts.Get("stock.laundry", game.Laundry.Dirty + game.InHands(HandItem.DirtySheet), game.Laundry.InMachine)
                : page == PhonePage.Reviews ? texts.Get("rating.effect." + ((int)game.RatingEffect + 1))
                : page == PhonePage.Message && game.HasBookingToAnswer ? texts.Get("booking.risk")
                : page == PhonePage.Trouble && game.HasTroubleToSolve ? texts.Get(game.IsTroubleLate ? "trouble.late" : "trouble.before", GameClock.FormatTime(game.Trouble.DueAt))
                : page == PhonePage.Decor || page == PhonePage.Furniture ? texts.Get("decor.money", Rupiah.Format(game.Wallet.Balance))
                : page == PhonePage.Skills && shownWorker.HasValue ? texts.Get("worker." + ((int)shownWorker.Value + 1))
                : texts.DayAndTime(game.Clock.Minute);
            shownSeconds = -1;
            bool isEmpty = rows.Count == 0 && page != PhonePage.Map;
            if (isEmpty) rows.Add(new PhoneRow { Words = texts.Get("phone.empty"), Picture = EmptyPictureOf(page) });
            receiptWords.text = "";
            receiptValues.text = "";
            for (int i = 0; i < rowViews.Length; i++)
            {
                if (i < rows.Count) rowViews[i].Show(rows[i], PictureOf(rows[i].Picture), HasCards || isEmpty, i, rows.Count);
                else rowViews[i].Hide();
            }
            // Money and reviews go back in time, but the other lists only have pages.
            bool onlyHasPages = page != PhonePage.History && page != PhonePage.Reviews && page != PhonePage.Missed;
            WordsOn(newerButton).text = texts.Get(onlyHasPages ? "phone.previous" : "phone.newer");
            WordsOn(olderButton).text = texts.Get(onlyHasPages ? "phone.next" : "phone.older");
            newerButton.gameObject.SetActive(firstRow > 0);
            olderButton.gameObject.SetActive(firstRow + rowViews.Length < rowCount);
        }

        /// <summary>The app that a page belongs to.</summary>
        private static PhonePage AppOf(PhonePage page)
        {
            switch (page)
            {
                case PhonePage.Review:
                case PhonePage.Complaints:
                case PhonePage.Stories:
                case PhonePage.Quests: return PhonePage.Reviews;
                case PhonePage.Finance: return PhonePage.History;
                case PhonePage.Locked: return PhonePage.Level;
                case PhonePage.Furniture: return PhonePage.Prices;
                default: return page;
            }
        }

        /// <summary>The picture beside the title of a page that isn't one of the nine apps.</summary>
        private static PhonePicture HeaderOf(PhonePage page) => page == PhonePage.Map ? PhonePicture.Map
            : page == PhonePage.Decor ? PhonePicture.Paint : page == PhonePage.Message ? PhonePicture.Message : PhonePicture.None;

        /// <summary>On the one card of a page that has nothing yet.</summary>
        private static PhonePicture EmptyPictureOf(PhonePage page) => page == PhonePage.Stories ? PhonePicture.Story : page == PhonePage.Missed ? PhonePicture.Guests
            : page == PhonePage.Message ? PhonePicture.Message : page == PhonePage.History ? PhonePicture.Receipt : PhonePicture.AllGood;

        /// <summary>Pages where the player chooses something show large cards. Long lists and long sentences stay lines.</summary>
        private bool HasCards => page == PhonePage.Stock || page == PhonePage.Bank || page == PhonePage.Investments || page == PhonePage.Missed || page == PhonePage.Trouble
            || page == PhonePage.Skills || page == PhonePage.Prices || page == PhonePage.Furniture || page == PhonePage.Decor || page == PhonePage.Locked;

        private Texture2D PictureOf(PhonePicture picture) => picture == PhonePicture.None ? null : pictures[(int)picture - 1];

        /// <summary>The part of a long list that fits on this page. The newest item, at the end of the list, comes first.</summary>
        private IEnumerable<T> OnThisPage<T>(IReadOnlyList<T> all)
        {
            rowCount = all.Count;
            int end = Math.Min(rowCount, firstRow + rowViews.Length);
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
                case PhonePage.Map: return "map.title";
                default: return "phone.title";
            }
        }
    }
}

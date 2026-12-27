using System.Collections.Generic;
using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>The main screen: money, the current goal, the action button, information about a room, guests' words and the phone controls.</summary>
    public sealed class GameScreen : MonoBehaviour
    {
        // Above and below the words in the goal strip together.
        private const int DishCount = 6; // As many as there are in Texts.txt.
        private const float GoalMargin = 23f;
        private const float GoalLineHeight = 45f;
        private const float GoalSideMargin = 72f;
        private const float NarrowestGoal = 360f;
        private const float GoalStep = 20f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerInteractor interactor;
        [SerializeField] private OwnerController owner;
        [SerializeField] private FollowCamera followCamera;
        [SerializeField] private ChoicePanel choicePanel;

        [Header("Always visible")]
        [SerializeField] private Text moneyText;
        [SerializeField] private Text goalText;
        [SerializeField] private Text roomCountText;
        [SerializeField] private Text ratingText;
        [SerializeField] private Text speechText;
        [Tooltip("The note behind the words. It only shows when there are words.")]
        [SerializeField] private GameObject speechStrip;
        [SerializeField] private GameObject roomCountIcon;
        [SerializeField] private GameObject ratingIcon;
        [SerializeField] private Text clockText;
        [Tooltip("Makes the time run fast until something needs the player.")]
        [SerializeField] private Button skipButton;

        [Header("Shortcuts to the phone, and the speed")]
        [Tooltip("Lies over the money and the clock. Opens Uang.")]
        [SerializeField] private Button moneyTap;
        [Tooltip("Lies over the number of rooms. Opens Kamar.")]
        [SerializeField] private Button roomsTap;
        [Tooltip("Lies over the rating. Opens Ulasan.")]
        [SerializeField] private Button ratingTap;
        [Tooltip("Pictures of what should be ordered. A tap opens it in Belanja.")]
        [SerializeField] private ItemTiles orderTiles;
        [Tooltip("Replaces the pictures while there is only one, with words beside it.")]
        [SerializeField] private Button orderNote;
        [SerializeField] private Text orderTitle;
        [Tooltip("Normal or double speed.")]
        [SerializeField] private Button speedButton;
        [Tooltip("Stands behind the speed that is chosen now.")]
        [SerializeField] private RoundedShape speedMark;
        [Tooltip("1x and 2x.")]
        [SerializeField] private Text[] speedWords = new Text[0];

        [Header("The cards behind the words, as wide as their words")]
        [SerializeField] private RectTransform moneyCard;
        [SerializeField] private RectTransform clockCard;
        [SerializeField] private RectTransform roomsCard;
        [SerializeField] private GameObject roomsLine;

        [Header("Near something useful")]
        [SerializeField] private Button actionButton;
        [SerializeField] private ActionButtonLook actionLook;
        [Tooltip("Fills up while the player holds the button.")]
        [SerializeField] private Image holdRing;
        [SerializeField] private GameObject infoPanel;
        [SerializeField] private Text infoTitle;
        [SerializeField] private Text infoBody;
        [Tooltip("The pictures of everything on the shelf, at the storage.")]
        [SerializeField] private ItemTiles storageTiles;
        [Tooltip("What the owner carries. It only shows when there is something.")]
        [SerializeField] private ItemTiles handTiles;
        [SerializeField] private RectTransform handCard;
        [SerializeField] private Text handTitle;

        [Header("Camera and phone controls")]
        [SerializeField] private Button northButton;
        [SerializeField] private GameObject touchControls;
        [Tooltip("Shows the phone controls on a computer too, for testing with the mouse.")]
        [SerializeField] private bool alwaysShowTouchControls;

        private const float SpeechSeconds = 4f;
        private const float ThanksSeconds = 3f;
        // Metres around the sign at the gate.
        private const float ClearOfSign = 0.4f;
        private const float HalfOfGate = 1f;
        private const float PlaceBeforeSign = 1.6f;
        private const float QuietBeforeNews = 1.5f;
        private const int FullLines = 3; // In Texts.txt.
        private const int DaysBetweenFull = 3;

        private const int StaysBeforeTapHint = 3;
        private static readonly Color SpeedColour = new Color32(0xF0, 0xC7, 0x4A, 0xFF);
        private static readonly Color FastButWaiting = new Color(0.8f, 0.79f, 0.75f);
        private const float CardStart = 28f; // From the left edge of the screen to the cards.
        private const float CardMargin = 26f;
        private const float WholeRoomsCard = 350f; // The same as in ScreenGenerator.
        private const float RatingPart = 180f;
        private const float AboveList = 66f; // The title of a list and the space around it.
        private const float ListMargin = 16f;
        private const float TightMargin = 12f; // For a full list without a title.
        private const float StorageStart = 78f;
        private const float AboveStorage = 10f; // Between the storage and a message.
        private const float BesidePhone = 20f; // Between a message and the phone.
        private const float InfoBodyStart = 76f; // The same as in ScreenGenerator.
        private const float BetweenCards = 8f;
        private const float SpareGoalMargin = 20f; // The sign of the goal can do with this much less beside its words.
        private const float MostDown = 32f; // The storage may come this much closer to the edge of the screen.
        private const float BelowButton = 8f; // The line under a button is this thick.

        private List<StockItem> toOrder = new List<StockItem>();
        private int shownSpeed = -1;
        private float usualSpeechHeight, usualStripHeight, usualInfoHeight, usualSpeechSide;
        private float shownHandRoom, usualHandHeight, usualInfoPlace, usualNotePlace;
        private PhoneScreen phone;
        private readonly SpeechLine waitingWords = new SpeechLine();
        private HotelGame game;
        private float speechStartedAt;
        private float widestGoal;
        private long shownMinute = -1;
        private string shownGoal;
        private Vector3 startedAt;
        private RatingEffect knownEffect = RatingEffect.None;
        private int starToldReady;
        private bool hasWalked;
        private bool hasSkipped;
        private float infoWordsHeight;
        private string shownLabel;
        private Symbol shownPicture;
        private bool shownForTouch;
        private readonly List<string> newApps = new List<string>();
        private float quietSince;
        private bool ordersGiveWay;
        private bool showsHint;
        private bool knowsNights;
        private bool knowsRain;
        private int nextFullDay;
        // What the hand list showed last, so only what arrives moves.
        private int shownTowels, shownPapers, shownSheets, shownOrder;
        private bool hasShownHands;
        private readonly List<Guest> expectingTowel = new List<Guest>();
        private Guest toThank;
        private bool showsThanks;

        private void Awake()
        {
            CreateEventSystem();
        }

        private void Start()
        {
            game = director.Game;
            startedAt = owner.transform.position;
            knownEffect = game.RatingEffect;
            game.Changed += Refresh;
            northButton.onClick.AddListener(followCamera.FaceNorth);
            skipButton.GetComponentInChildren<Text>(true).text = director.Texts.Get("button.skip");
            skipButton.onClick.AddListener(() => game.StartSkipping());
            StartShortcuts();
            director.GuestSpoke += ShowSpeech;
            director.ChooseSignRequested += StandBeforeSign;
            game.GuestMissed += ShowMissed;
            game.BreakfastSold += ShowBreakfast;
            game.SuppliesArrived += ShowDelivery;
            game.LevelReached += ShowLevel;
            game.DrinksSold += ShowDrinks;
            game.GuestSatDown += ShowWaiting;
            game.EventAnnounced += ShowEvent;
            game.TaxAnnounced += ShowTaxNews;
            game.TaxPaid += ShowTax;
            game.StarEarned += ShowStar;
            game.AreaOpened += ShowArea;
            game.LandBought += ShowLand;
            game.UpstairsGrew += ShowUpstairs;
            game.RestaurantGrew += ShowRestaurant;
            game.MealsSold += ShowMeals;
            game.CleanerStayedHome += ShowCleanerAtHome;
            game.CleanerDeclined += ShowCleanerDeclined;
            game.WarungOrdersReady += ShowWarungOrders;
            game.FavourAsked += ShowFavour;
            game.WarungOrderDelivered += ShowOrderDelivered;
            game.WarungOrderReturned += ShowOrderReturned;
            game.CleanerNeedsStock += ShowCleanerNeedsStock;
            game.HelperStayedHome += ShowHelperAtHome;
            game.ReceptionistServed += ShowServed;
            game.TroubleStarted += ShowTrouble;
            game.TroubleEnded += ShowTroubleOver;
            game.SkillGained += ShowSkill;
            game.LaundryDone += ShowLaundry;
            game.CleanerWashed += ShowCleanerWashed;
            game.GuestPaid += TellAfterPayment;
            game.LeavesFell += ShowLeaves;
            game.CatCame += ShowCat;
            game.StrangerSheltered += ShowRain;
            game.CatNamed += ShowCatName;
            game.CatMovedIn += ShowCatLivesHere;
            game.QuestOffered += ShowQuest;
            game.QuestFinished += ShowQuestDone;
            game.SuppliesDelivered += ShowBoxes;
            game.YardTidied += ShowTidyYard;
            game.AppAdded += ShowNewApp;
            game.SuppliesAutoOrdered += ShowAutoOrder;
            game.AutoOrderWaits += ShowAutoOrderWaits;
            game.CleanerSwept += ShowCleanerSwept;
            game.TowelBrought += ShowTowelBrought;
            game.QuickNightStarted += ShowQuickNight;
            game.TechnicianFinished += ShowTechnician;
            game.BookingAsked += ShowBooking;
            game.BookedGuestWaits += ShowBookedGuest;
            phone = GetComponent<PhoneScreen>();
            speechText.text = "";
            usualSpeechHeight = speechText.rectTransform.anchoredPosition.y;
            usualStripHeight = StripPlace.anchoredPosition.y;
            usualSpeechSide = StripPlace.anchoredPosition.x;
            usualInfoHeight = InfoPlace.sizeDelta.y;
            usualInfoPlace = InfoPlace.anchoredPosition.y;
            if (handCard != null) usualHandHeight = handCard.anchoredPosition.y;
            if (orderNote != null) usualNotePlace = ((RectTransform)orderNote.transform).anchoredPosition.y;
            widestGoal = goalText.rectTransform.sizeDelta.x;
            Refresh();
        }

        private void StartShortcuts()
        {
            if (speedMark == null || orderNote == null) return; // Until the neighbourhood is built again.
            moneyTap.onClick.AddListener(() => phone.OpenAt(PhonePage.History));
            roomsTap.onClick.AddListener(() => phone.OpenAt(PhonePage.Prices));
            ratingTap.onClick.AddListener(() => phone.OpenAt(PhonePage.Reviews));
            orderNote.onClick.AddListener(() => phone.OpenAt(PhonePage.Stock, toOrder.Count == 1 ? toOrder[0] : (StockItem?)null));
            for (int i = 0; i < speedWords.Length; i++) speedWords[i].text = director.Texts.Get("button.speed", i + 1);
            speedButton.onClick.AddListener(() =>
            {
                director.WantsDoubleSpeed = !director.WantsDoubleSpeed;
                ShowSpeed();
            });
            ShowSpeed();
        }

        private void ShowSpeed()
        {
            if (speedMark == null) return; // Until the neighbourhood is built again.
            // This runs in every frame, so the place and the colour only change with the choice and the tasks.
            int look = !director.WantsDoubleSpeed ? 0 : director.IsDoubleNow ? 1 : 2;
            if (look == shownSpeed) return;
            shownSpeed = look;
            speedMark.rectTransform.anchoredPosition = speedWords[look == 0 ? 0 : 1].rectTransform.anchoredPosition;
            // Dimmed while the time runs normally although the player chose 2x, because something waits for the owner.
            speedMark.color = look == 2 ? FastButWaiting : SpeedColour;
        }

        private void OnDestroy()
        {
            if (game != null)
            {
                game.Changed -= Refresh;
                game.GuestMissed -= ShowMissed;
                game.BreakfastSold -= ShowBreakfast;
                game.SuppliesArrived -= ShowDelivery;
                game.LevelReached -= ShowLevel;
                game.DrinksSold -= ShowDrinks;
                game.GuestSatDown -= ShowWaiting;
                game.EventAnnounced -= ShowEvent;
                game.TaxAnnounced -= ShowTaxNews;
                game.TaxPaid -= ShowTax;
                game.StarEarned -= ShowStar;
                game.AreaOpened -= ShowArea;
                game.LandBought -= ShowLand;
                game.UpstairsGrew -= ShowUpstairs;
                game.RestaurantGrew -= ShowRestaurant;
                game.MealsSold -= ShowMeals;
                game.CleanerStayedHome -= ShowCleanerAtHome;
                game.CleanerDeclined -= ShowCleanerDeclined;
                game.WarungOrdersReady -= ShowWarungOrders;
                game.FavourAsked -= ShowFavour;
                game.WarungOrderDelivered -= ShowOrderDelivered;
                game.WarungOrderReturned -= ShowOrderReturned;
                game.CleanerNeedsStock -= ShowCleanerNeedsStock;
                game.HelperStayedHome -= ShowHelperAtHome;
                game.ReceptionistServed -= ShowServed;
                game.TroubleStarted -= ShowTrouble;
                game.TroubleEnded -= ShowTroubleOver;
                game.SkillGained -= ShowSkill;
                game.LaundryDone -= ShowLaundry;
                game.CleanerWashed -= ShowCleanerWashed;
                game.GuestPaid -= TellAfterPayment;
                game.LeavesFell -= ShowLeaves;
                game.CatCame -= ShowCat;
                game.StrangerSheltered -= ShowRain;
                game.CatNamed -= ShowCatName;
                game.CatMovedIn -= ShowCatLivesHere;
                game.QuestOffered -= ShowQuest;
                game.QuestFinished -= ShowQuestDone;
                game.SuppliesDelivered -= ShowBoxes;
                game.YardTidied -= ShowTidyYard;
                game.AppAdded -= ShowNewApp;
                game.SuppliesAutoOrdered -= ShowAutoOrder;
                game.AutoOrderWaits -= ShowAutoOrderWaits;
                game.CleanerSwept -= ShowCleanerSwept;
                game.TowelBrought -= ShowTowelBrought;
                game.QuickNightStarted -= ShowQuickNight;
                game.TechnicianFinished -= ShowTechnician;
                game.BookingAsked -= ShowBooking;
                game.BookedGuestWaits -= ShowBookedGuest;
            }
            if (director != null) director.GuestSpoke -= ShowSpeech;
            if (director != null) director.ChooseSignRequested -= StandBeforeSign;
        }

        /// <summary>The note is only as large as its words, so it covers less of the hotel.</summary>
        private void FitGoalStrip()
        {
            var strip = (RectTransform)goalText.transform.parent;
            RectTransform words = goalText.rectTransform;
            float width = Mathf.Min(goalText.preferredWidth + 1f, widestGoal);
            SetWidth(words, width);
            float height = goalText.preferredHeight;
            int lines = goalText.cachedTextGeneratorForLayout.lineCount;
            // Narrower until it would need one more line. So the lines are about as long, and no single word stands alone below.
            while (width - GoalStep > NarrowestGoal)
            {
                SetWidth(words, width - GoalStep);
                if (goalText.preferredHeight > height + 1f) break;
                width -= GoalStep;
            }
            SetWidth(words, width);
            // The letters of this font have much air above and below them, so the lines are counted instead of measured.
            strip.sizeDelta = new Vector2(width + GoalSideMargin, lines * GoalLineHeight + GoalMargin);
        }

        private static void SetWidth(RectTransform item, float width) => item.sizeDelta = new Vector2(width, item.sizeDelta.y);

        /// <summary>The last three words stay on one line, so "Kamar 1" never stands alone below the rest.</summary>
        private static string KeepEndTogether(string line)
        {
            string[] words = line.Split(' ');
            int end = words.Length - 3;
            if (end < 2) return line; // So short that it fits on one line.
            return string.Join(" ", words.Take(end)) + " " + string.Join("\u00A0", words.Skip(end));
        }

        private void ShowGoal()
        {
            string goal = CurrentGoal();
            if (goal == shownGoal) return;
            shownGoal = goal;
            goalText.text = string.Join("\n", goal.Split('\n').Select(KeepEndTogether));
            goalText.transform.parent.gameObject.SetActive(goal != "");
            FitGoalStrip();
        }

        private void Refresh()
        {
            moneyText.text = Rupiah.Format(game.Wallet.Balance);
            FitCard(moneyCard, moneyText);
            ShowGoal();

            int built = game.Rooms.Count(room => room.IsBuilt);
            int inUse = game.Rooms.Count(room => room.State == RoomState.Reserved || room.State == RoomState.Occupied);
            roomCountText.text = built == 0 ? "" : director.Texts.Get("room.count", inUse, built);
            roomCountIcon.SetActive(built > 0);
            ratingIcon.SetActive(game.IsOpen);
            ratingText.text = !game.IsOpen ? ""
                : game.ReviewCount == 0 ? director.Texts.Get("rating.new")
                : GameTexts.OneDecimal(game.Rating);
            FitRoomsCard(built > 0);
            TellAboutRating();
            TellAboutReadyStar();
            NoticeTowels();
            ShowItems();
        }

        /// <summary>The right edge of the card stays at the same distance from its words.</summary>
        private static void FitCard(RectTransform card, Text words)
        {
            if (card != null) SetWidth(card, words.rectTransform.anchoredPosition.x - CardStart + words.preferredWidth + CardMargin);
        }

        /// <summary>Before the hotel opens there is no rating yet, so its part of the card is missing.</summary>
        private void FitRoomsCard(bool hasRooms)
        {
            if (roomsCard == null) return; // Until the neighbourhood is built again.
            roomsCard.gameObject.SetActive(hasRooms);
            roomsLine.SetActive(hasRooms && game.IsOpen);
            SetWidth(roomsCard, game.IsOpen ? WholeRoomsCard : WholeRoomsCard - RatingPart);
        }

        private void ShowItems()
        {
            if (storageTiles == null || handTiles == null || orderNote == null) return; // Until the neighbourhood is built again.
            storageTiles.Clear();
            // Towels never run out. They come first, because they are what the owner fetches here most often.
            if (game.CarriesByHand) storageTiles.Add(Symbol.Towel, director.Texts.Get("item.towel"), director.Texts.Get("item.always"), SupplyLevel.Enough);
            AddSupply(StockItem.Sheet);
            storageTiles.Add(Symbol.Laundry, director.Texts.Get("item.dirty"), game.Laundry.Dirty.ToString());
            AddSupply(StockItem.Soap);
            AddSupply(StockItem.Paper);
            if (game.HasBreakfastDisplay) AddSupply(StockItem.Food);
            if (game.HasCanopy) AddSupply(StockItem.Drink);
            storageTiles.Show();

            ShowHands();
            ShowOrders();
        }

        /// <summary>What the owner holds and where it goes. The dirty sheets come last, because they can wait.</summary>
        private void ShowHands()
        {
            GameTexts texts = director.Texts;
            handTiles.Clear();
            int towels = game.InHands(HandItem.Towel);
            int papers = game.InHands(HandItem.Paper);
            int sheets = game.InHands(HandItem.DirtySheet);
            int order = game.CarriesOrderTo;
            if (towels > 0)
            {
                string rooms = string.Join(", ", game.Tasks().Where(task => task.Kind == TaskKind.Towel).Take(towels).Select(task => task.RoomNumber));
                handTiles.Add(Symbol.Towel, rooms == "" ? texts.Get("hand.towel_spare", towels) : texts.Get("hand.towel", towels, rooms));
                PopIf(towels > shownTowels);
            }
            if (papers > 0)
            {
                handTiles.Add(Symbol.Paper, texts.Get("hand.paper", papers));
                PopIf(papers > shownPapers);
            }
            if (order > 0)
            {
                handTiles.Add(Symbol.Food, texts.Get("hand.order", texts.Get("warung.place." + order)));
                PopIf(shownOrder == 0);
            }
            if (sheets > 0)
            {
                handTiles.Add(Symbol.Laundry, texts.Get("hand.sheet", sheets));
                PopIf(sheets > shownSheets);
            }
            handTiles.Show();
            shownTowels = towels;
            shownPapers = papers;
            shownSheets = sheets;
            shownOrder = order;
            hasShownHands = true;
            if (handTiles.Count == 0) return;
            // On a very wide phone there is no room for the title above all four kinds.
            shownHandRoom = HandRoom;
            bool hasTitle = AboveList + handTiles.Height + ListMargin <= shownHandRoom;
            float above = hasTitle ? AboveList : TightMargin;
            float below = hasTitle ? ListMargin : TightMargin;
            handTitle.gameObject.SetActive(hasTitle);
            handTitle.text = texts.Get("hand.title");
            var list = (RectTransform)handTiles.transform;
            list.anchoredPosition = new Vector2(list.anchoredPosition.x, -above);
            handCard.sizeDelta = new Vector2(Mathf.Max(handTiles.FitWords(), handTitle.preferredWidth) + 2f * ListMargin, above + handTiles.Height + below);
        }

        /// <summary>How high the card of the hands can be before it reaches the button for the speed.</summary>
        private float HandRoom
        {
            get
            {
                var speed = (RectTransform)speedButton.transform;
                float buttonEnd = ((RectTransform)handCard.parent).rect.height + speed.anchoredPosition.y - speed.sizeDelta.y - BelowButton;
                return buttonEnd - handCard.anchoredPosition.y;
            }
        }

        /// <summary>For the row that was added last. What a saved game already holds didn't just arrive.</summary>
        private void PopIf(bool arrived)
        {
            if (arrived && hasShownHands) handTiles.Pop(handTiles.Count - 1);
        }

        /// <summary>The game has no event for a towel from the owner, so this sees who got the one they were going to ask for.</summary>
        private void NoticeTowels()
        {
            for (int i = expectingTowel.Count - 1; i >= 0; i--)
            {
                Guest guest = expectingTowel[i];
                if (guest.Stay.towelGivenAt > 0) toThank = guest;
                else if (guest.State == GuestState.Staying) continue;
                expectingTowel.RemoveAt(i);
            }
            foreach (Guest guest in game.Guests)
            {
                if (guest.State == GuestState.Staying && guest.Stay.towelAskedAt > 0 && guest.Stay.towelGivenAt == 0 && !expectingTowel.Contains(guest)) expectingTowel.Add(guest);
            }
        }

        /// <summary>
        /// The thanks come at once, also at the door where ordinary words wait. Urgent words go first, and then the thanks are
        /// left out, because later nobody knows what they were for.
        /// </summary>
        private void SayThanks()
        {
            Guest guest = toThank;
            toThank = null;
            bool urgentNow = waitingWords.HasImportant || (speechText.text != "" && waitingWords.IsImportant && !showsHint && !showsThanks);
            if (guest == null || urgentNow) return;
            string id = director.Texts.Has("say.towel_thanks") ? "say.towel_thanks" : "bargain.reply_discount.1";
            speechText.text = SpeechOf(guest.Number, director.Texts.Get(id));
            speechStartedAt = Time.time;
            showsThanks = true;
            showsHint = false;
        }

        /// <summary>What is nearly gone and hasn't been ordered yet. A tap opens the shop.</summary>
        private void ShowOrders()
        {
            GameTexts texts = director.Texts;
            toOrder = game.ItemsToOrder();
            ordersGiveWay = choicePanel.IsOpen; // The answers need this place.
            orderNote.gameObject.SetActive(toOrder.Count > 0 && !ordersGiveWay);
            orderTiles.Clear();
            foreach (StockItem item in toOrder)
            {
                int left = game.AmountOwned(item);
                orderTiles.Add(PictureOf(item), NameOf(item), AmountInWords(left, true), left == 0 ? SupplyLevel.Empty : SupplyLevel.Low);
            }
            orderTiles.Show();
            int more = toOrder.Count - orderTiles.Count;
            orderTitle.text = more > 0 ? texts.Get("buy.title_more", more) : texts.Get("buy.title");
            var note = (RectTransform)orderNote.transform;
            note.sizeDelta = new Vector2(note.sizeDelta.x, AboveList + orderTiles.Height + ListMargin);
        }

        private string NameOf(StockItem item) => director.Texts.Get("item." + ((int)item + 1));

        private string AmountInWords(int amount, bool isLow) => amount == 0 ? director.Texts.Get("item.gone") : isLow ? director.Texts.Get("item.left", amount) : amount.ToString();

        private static Symbol PictureOf(StockItem item)
        {
            switch (item)
            {
                case StockItem.Sheet: return Symbol.Sheet;
                case StockItem.Soap: return Symbol.Soap;
                case StockItem.Paper: return Symbol.Paper;
                case StockItem.Food: return Symbol.Food;
                default: return Symbol.Drink;
            }
        }

        private void AddSupply(StockItem item)
        {
            SupplyLevel level = game.LevelOf(item);
            int amount = game.Stock.AmountOf(item);
            storageTiles.Add(PictureOf(item), NameOf(item), AmountInWords(amount, level == SupplyLevel.Low), level);
        }

        /// <summary>Says once why more or fewer guests will come, when the rating passes a limit.</summary>
        private void TellAboutRating()
        {
            RatingEffect effect = game.RatingEffect;
            if (effect == knownEffect) return;
            bool isBetter = effect > knownEffect;
            knownEffect = effect;
            string id = effect == RatingEffect.Fewer ? "rating.fewer" : isBetter ? "rating.up" : "rating.down";
            waitingWords.AddImportant(director.Texts.Get(id, GameTexts.OneDecimal(game.Rating)));
        }

        /// <summary>
        /// Says once that everything for the next star is there, and again when the player comes back another time. The goal
        /// line says it too, but in a busy hotel there is nearly always a job that goes first.
        /// </summary>
        private void TellAboutReadyStar()
        {
            int next = game.Stars + 1;
            if (starToldReady == next || !game.CanAskForStar) return;
            starToldReady = next;
            waitingWords.AddImportant(director.Texts.Get("star.complete", next));
        }

        // The most urgent thing comes first.
        private string CurrentGoal()
        {
            GameTexts texts = director.Texts;
            Room room1 = game.Rooms[0];
            Room room2 = game.Rooms[1];
            if (!game.IsLandTidy) return texts.Get("goal.tidy");
            if (room1.State == RoomState.NotBuilt) return texts.Get("goal.build");
            if (room1.State == RoomState.Building) return texts.Get("goal.building");
            if (!game.IsOpen) return texts.Get("goal.open");
            if (!game.HadPayingGuest)
            {
                // The first guest is patient enough for someone who still looks around.
                if (game.GuestAtTable != null) return texts.Get("goal.serve");
                return texts.Get(game.Guests.Any(guest => guest.State == GuestState.Arriving) ? "goal.guest_coming" : "goal.wait_guest");
            }

            List<HotelTask> tasks = game.Tasks();
            if (tasks.Count > 0) return tasks.Count > 1 ? WordsFor(tasks[0]) + " " + WordsForMore(tasks) : WordsFor(tasks[0]);
            if (game.CarriesOrderTo > 0) return texts.Get("goal.deliver", texts.Get("warung.place." + game.CarriesOrderTo));
            if (game.HasBookedGuest && game.Clock.Day == game.Booking.day) return texts.Get("goal.booking", game.Booking.roomNumber, GameClock.FormatTime(game.BookedArrival));
            if (game.GuestWantingTea != null) return texts.Get("goal.tea", texts.GuestName(game.GuestWantingTea.Number));
            if (game.IsFavourAsked) return texts.Get("goal.favour");
            if (game.CanTalkToStranger) return texts.Get("goal.shelter");
            // Washing takes soap and stock takes money, so the player sees that the mattress is possible first.
            bool canBuyMattress = room2.State == RoomState.NotBuilt && game.CanBuyMattress(room1);
            string bothNow = texts.Get("goal.first_choice_now", Rupiah.Format(game.MattressCost), Rupiah.Format(game.BreakfastDisplayCost));
            if (canBuyMattress && !game.IsStockLow && !game.HasBreakfastDisplay) return bothNow;
            if (canBuyMattress) return texts.Get(game.IsStockLow ? "goal.mattress_or_stock" : "goal.mattress");
            if (game.Stock.HasBoxesAtGate) return texts.Get("goal.boxes");
            if (game.MustPutSheets) return texts.Get("goal.put_sheets");
            if (game.ShouldWash) return texts.Get("goal.wash");
            if (game.IsStockLow) return texts.Get("goal.stock") + (game.CanTakeOrder ? "\n" + texts.Get("goal.warung") : "");
            // Until it has worked once, so the player knows what to do while a room is empty.
            if (game.InvitedGuests == 0 && game.CanInvite) return texts.Get("goal.invite");
            string story = QuestGoal();
            if (!room1.HasBetterMattress && room2.State == RoomState.NotBuilt)
            {
                if (story != "" && game.Wallet.Balance < game.MattressCost) return story;
                string price = Rupiah.Format(game.MattressCost);
                if (game.Wallet.Balance >= game.MattressCost) return game.HasBreakfastDisplay ? texts.Get("goal.mattress_later") : bothNow; // Only the room isn't free now.
                return game.HasBreakfastDisplay
                    ? texts.Get("goal.save_mattress", price)
                    : texts.Get("goal.first_choice", price, Rupiah.Format(game.BreakfastDisplayCost));
            }
            if (game.CanAskForStar && !game.Rooms.Any(game.IsForSale) && !game.IsWestLandForSale) return texts.Get("goal.star.ready", game.Stars + 1);
            string main = MainPlan(out long cost);
            // While the player is still saving money, there is time for a story.
            return story != "" && cost > game.Wallet.Balance ? story : main + WordsForSidePlan(cost);
        }

        /// <summary>What the player can do now in a neighbour's story, once they said yes. Empty otherwise.</summary>
        private string QuestGoal()
        {
            if (!game.IsQuestStarted || !game.IsQuestStepReady) return "";
            if (game.QuestStep.IsTalk && !game.CanTalkAboutQuest(game.QuestStep.Person)) return "";
            return director.Texts.Get($"quest.{game.QuestNumber}.step.{game.QuestSteps + 1}");
        }

        /// <summary>The next step of the hotel. Gives its price, or 0 if there is nothing else to choose beside it.</summary>
        private string MainPlan(out long cost)
        {
            GameTexts texts = director.Texts;
            Room next = game.Rooms.FirstOrDefault(game.IsForSale);
            if (next != null)
            {
                cost = game.BuildCost(next);
                string stage = texts.StageName(next);
                return game.CanBuild(next)
                    ? texts.Get("goal.build_room", stage, next.Number)
                    : texts.Get("goal.save_room", Rupiah.Format(cost), stage, next.Number);
            }
            if (game.IsWestLandForSale)
            {
                cost = game.WestLandCost;
                return game.CanBuyWestLand ? texts.Get("goal.buy_land") : texts.Get("goal.save_land", Rupiah.Format(cost));
            }
            Upgrade? forStar = game.UpgradeForStar(out Room roomForStar);
            if (forStar.HasValue)
            {
                cost = forStar.Value.Cost;
                return WordsFor(forStar.Value, roomForStar);
            }
            if (game.IsUpstairsForSale)
            {
                cost = game.UpstairsCost;
                string step = texts.Get("floor.stage." + (game.UpstairsStagesPaid + 1));
                return game.CanBuildUpstairs ? texts.Get(game.IsLongFloorNext ? "goal.build_floor_long" : "goal.build_floor", step) : texts.Get("goal.save_floor", Rupiah.Format(cost), step);
            }

            StarGoal missing = game.IsStarAvailable ? game.StarGoals().Find(goal => !goal.IsReached) : default;
            bool isUpgradeNext = !game.IsStarAvailable || missing.Need == StarNeed.Mattresses || missing.Need == StarNeed.Cooling;
            Upgrade? upgrade = game.NextUpgrade(out Room room);
            if (isUpgradeNext && upgrade.HasValue)
            {
                cost = upgrade.Value.Cost;
                return !game.IsStarAvailable || game.Wallet.Balance >= cost
                    ? WordsFor(upgrade.Value, room)
                    : texts.Get("goal.star.buy", game.Stars + 1, texts.Get("goal.upgrade." + ((int)upgrade.Value.Kind + 1)), room.Number, Rupiah.Format(cost));
            }

            // From here on the main plan is itself the food stall or the decoration, or something else than money is missing.
            cost = 0;
            if (!game.IsStarAvailable)
            {
                if (game.IsRestaurantForSale) return RestaurantGoal();
                return game.NextDecor == null ? "" : texts.Get("goal.decorate", texts.Get("decor.place." + ((int)game.NextDecor.slot + 1)));
            }
            if (missing.Need == StarNeed.Restaurant && game.IsRestaurantForSale) return RestaurantGoal();
            if (missing.Need == StarNeed.Rating)
            {
                cost = game.Wallet.Balance; // While the reviews get better, everything the player can pay for is a good idea.
                return RatingGoal();
            }
            return texts.Get("goal.star." + ((int)missing.Need + 1), game.Stars + 1, "", missing.Needed, Rupiah.Format(game.DecorCost(DecorSlot.Parking)));
        }

        /// <summary>The second choice, such as the food stall instead of the next room. Empty if there is none.</summary>
        private string WordsForSidePlan(long mainCost)
        {
            GameTexts texts = director.Texts;
            SidePlan? plan = mainCost == 0 ? null : game.SidePlanBeside(mainCost);
            if (!plan.HasValue) return "";
            DecorSlot? decor = plan.Value.Decor;
            string name = decor.HasValue ? texts.Get("decor.place." + ((int)decor.Value + 1)) : texts.Get("restaurant.name." + (game.RestaurantLevel + 1));
            if (game.Wallet.Balance < plan.Value.Cost) return "\n" + texts.Get("goal.or", name, Rupiah.Format(plan.Value.Cost));
            return "\n" + texts.Get(decor.HasValue ? "goal.or_decor" : "goal.or_restaurant", name);
        }

        /// <summary>Money doesn't help here, so the goal also says what the guests mind most.</summary>
        private string RatingGoal()
        {
            GameTexts texts = director.Texts;
            string rating = GameTexts.OneDecimal(game.RatingForNextStar);
            Complaint complaint = game.CommonComplaint(out _);
            return complaint == Complaint.None
                ? texts.Get("goal.star.4", game.Stars + 1, rating)
                : texts.Get("goal.star.rating", game.Stars + 1, rating, texts.Get("review.complaint." + (int)complaint));
        }

        private string RestaurantGoal()
        {
            string name = director.Texts.Get("restaurant.name." + (game.RestaurantLevel + 1));
            return game.CanBuyRestaurant ? director.Texts.Get("goal.restaurant", name) : director.Texts.Get("goal.save_floor", Rupiah.Format(game.RestaurantCost), name);
        }

        private string WordsFor(Upgrade upgrade, Room room)
        {
            GameTexts texts = director.Texts;
            string name = texts.Get("goal.upgrade." + ((int)upgrade.Kind + 1));
            return game.Wallet.Balance >= upgrade.Cost
                ? texts.Get("goal.upgrade", name, room.Number)
                : texts.Get("goal.save_room", Rupiah.Format(upgrade.Cost), name, room.Number);
        }

        /// <summary>From below, nobody sees which room upstairs needs something, so its number replaces the count.</summary>
        private string WordsForMore(List<HotelTask> tasks)
        {
            string upstairs = string.Join(", ", tasks.Skip(1).Where(IsUpstairs).Select(task => task.RoomNumber).Distinct());
            return IsUpstairs(tasks[0]) || upstairs == ""
                ? director.Texts.Get("goal.more", tasks.Count - 1)
                : director.Texts.Get("goal.more_upstairs", upstairs);
        }

        private static bool IsUpstairs(HotelTask task) => task.RoomNumber > 0 && RoomPlan.Of(task.RoomNumber).Floor > 0;

        private string WordsFor(HotelTask task)
        {
            GameTexts texts = director.Texts;
            int room = task.RoomNumber;
            string time = task.DueAt == HotelTask.NoLimit ? "" : GameClock.FormatTime(task.DueAt);
            switch (task.Kind)
            {
                case TaskKind.Serve: return task.IsLate ? texts.Get("goal.serve_late") : texts.Get("goal.serve_before", time);
                case TaskKind.BookedGuest: return texts.Get("goal.booking_late", room, time);
                case TaskKind.Towel:
                    string towel = game.HasTowelForGuest ? "goal.towel" : "goal.towel_fetch";
                    return task.IsLate ? texts.Get(towel + "_late", room) : texts.Get(towel, room, time);
                case TaskKind.Repair:
                    string cooling = texts.Cooling(game.Rooms[room - 1]);
                    return task.IsLate ? texts.Get("goal.fan_late", room, cooling) : texts.Get("goal.fan", room, time, cooling);
                case TaskKind.Toilet:
                    string id = game.Toilet.Problem == ToiletProblem.Dirty ? "goal.toilet_dirty" : game.HasPaperForToilet ? "goal.no_paper" : "goal.paper_fetch";
                    return task.IsLate ? texts.Get(id + "_late") : texts.Get(id, time);
                case TaskKind.Trouble:
                    string about = texts.Get("goal.trouble." + (int)game.Trouble.Kind);
                    return task.IsLate ? texts.Get("goal.trouble_late", about) : texts.Get("goal.trouble", about, time);
                case TaskKind.MakeBed: return texts.Get("goal.sheet", room);
                default: return time == "" ? texts.Get("goal.clean", room) : texts.Get("goal.clean_before", room, time);
            }
        }

        private void ShowSpeech(Guest guest, string words)
        {
            ShowWords(guest != null ? SpeechOf(guest.Number, words) : director.Texts.Get("passerby.name") + ": \"" + words + "\"");
        }

        private void ShowBoxes(int supplier)
        {
            string number = (supplier + 1).ToString();
            ShowWords(director.Texts.Get("supplier." + number) + ": \"" + director.Texts.Get("delivery.came." + number) + "\"");
        }

        private void ShowLeaves() => PakRtSays(director.Texts.Get("yard.first"));

        private void ShowCat() => ShowWords(director.Texts.Get("cat.first"));

        private void ShowCatName() => waitingWords.AddImportant(director.Texts.Get("cat.named", director.Texts.Get("cat.name." + game.CatName)));

        private void ShowCatLivesHere() => waitingWords.AddImportant(director.Texts.Get("cat.lives", director.Texts.Get("cat.name." + game.CatName)));

        private void ShowQuest(QuestGiver person)
        {
            if (person == QuestGiver.PakRt) PakRtSays(director.Texts.Get("quest.pakrt.news"));
            else waitingWords.AddImportant(director.Texts.Get("warung.name") + ": \"" + director.Texts.Get("quest.busri.news") + "\"");
        }

        private void ShowQuestDone(int number) => waitingWords.AddImportant(director.Texts.Get("quest.kept", director.Texts.Get($"quest.{number}.kept")));

        private void ShowRain()
        {
            if (game.IsSkipping) return; // The rain is over before anyone reaches the roof.
            ShowWords(director.Texts.Get(knowsRain ? "rain.again" : "rain.first"));
            knowsRain = true;
        }

        private void ShowTidyYard() => ShowWords(director.Texts.Get("yard.tidy"));

        /// <summary>Explains it only the first time after opening the game.</summary>
        private void ShowQuickNight()
        {
            if (!knowsNights) ShowWords(director.Texts.Get("night.quick"));
            knowsNights = true;
        }

        private string SpeechOf(int guestNumber, string words) => director.Texts.GuestName(guestNumber) + ": \"" + words + "\"";

        private void ShowMissed(MissedGuest guest)
        {
            if (guest.reason == MissedReason.BookingBroken)
            {
                waitingWords.AddImportant(SpeechOf(guest.guestNumber, director.Texts.Get("booking.broken")));
                return;
            }
            // Someone who was at the table already says so while walking away.
            if (guest.reason != MissedReason.Full && guest.reason != MissedReason.NotClean) return;
            if (guest.reason == MissedReason.Full && !IsTimeForFullHotel()) return;
            string words = director.Texts.Get(guest.reason == MissedReason.Full ? "say.full." + (1 + guest.guestNumber % FullLines) : "say.not_clean");
            ShowIfQuiet(SpeechOf(guest.guestNumber, words)); // About twice a day, and the wrap-up counts them too.
        }

        /// <summary>With one room this happens nearly every evening, so it is only said once in three days. The phone lists everyone.</summary>
        private bool IsTimeForFullHotel()
        {
            if (game.Clock.Day < nextFullDay) return false;
            nextFullDay = game.Clock.Day + DaysBetweenFull;
            return true;
        }

        private void ShowBreakfast(int portions, long gain)
        {
            ShowWords(director.Texts.Get("breakfast.sold", portions, Rupiah.Format(gain)));
        }

        private void ShowDelivery(SupplyOrder order)
        {
            GameTexts texts = director.Texts;
            ShowWords(texts.Get("stock.arrived", texts.Get("supplier." + (order.supplier + 1)), order.quantity,
                texts.Get("stock.item." + ((int)order.item + 1))));
        }

        /// <summary>He only comes with news that the player can prepare for, and goes home again afterwards.</summary>
        public void PakRtSays(string words)
        {
            waitingWords.AddImportant(director.Texts.Get("pakrt.name") + ": \"" + words + "\"");
            director.CallPakRt();
        }

        private void ShowEvent(int days)
        {
            GameTexts texts = director.Texts;
            string name = texts.EventName(game.NextEventNumber);
            PakRtSays(days == 0 ? texts.Get("event.today", name) : texts.Get("event.soon", texts.DayName(game.NextEventDay), name));
        }

        private void ShowBooking(Booking booking) => waitingWords.AddImportant(SpeechOf(booking.guestNumber, director.Texts.Get(game.IsBookedForWedding ? "booking.news" : "booking.news_trip")));

        private void ShowBookedGuest(Booking booking)
        {
            string time = GameClock.FormatTime(game.BookedGuestLeavesAt);
            waitingWords.AddImportant(SpeechOf(booking.guestNumber, director.Texts.Get("booking.waits", time)));
        }

        private void ShowTaxNews(int days) => PakRtSays(director.Texts.Get(days > 1 ? "tax.soon" : "tax.tomorrow", game.TaxPercent));

        private void ShowTax(long amount) => waitingWords.AddImportant(director.Texts.Get("tax.paid", Rupiah.Format(amount)));

        private void ShowWarungOrders(bool isFirstTime)
        {
            string words = director.Texts.Get("warung.name") + ": \"" + director.Texts.Get(isFirstTime ? "warung.first" : "warung.ready") + "\"";
            if (isFirstTime) waitingWords.AddImportant(words);
            else ShowIfQuiet(words);
        }

        private void ShowOrderDelivered(long pay)
        {
            GameTexts texts = director.Texts;
            string customer = "warung.customer." + game.LastOrderPlace;
            string thanks = customer + ".thanks";
            ShowWords(texts.Get(customer) + ": \"" + texts.Get($"{thanks}.{game.Clock.Day % texts.CountLines(thanks) + 1}") + "\"\n" + texts.Get("warung.delivered", Rupiah.Format(pay)));
        }

        private void ShowFavour() => PakRtSays(director.Texts.Get("favour.come"));

        private void ShowOrderReturned() => ShowWords(director.Texts.Get("warung.returned"));

        private void ShowCleanerDeclined() => SariSays("sari.say_later");

        private void ShowCleanerAtHome() => SariSays("sari.say_home");

        private void ShowNewApp(PhoneApp app)
        {
            newApps.Add(director.Texts.Get("phone.app." + ((int)app + 1)));
            quietSince = Time.time;
        }

        /// <summary>An app comes in the same moment as something else, such as the answer of a guest. That goes first.</summary>
        private void TellAboutNewApps()
        {
            bool isQuiet = (speechText.text == "" || showsHint) && waitingWords.Count == 0 && !IsAtInformation && !choicePanel.IsOpen;
            if (!isQuiet) quietSince = Time.time;
            if (newApps.Count == 0 || Time.time - quietSince < QuietBeforeNews) return;
            waitingWords.Add(director.Texts.Get("phone.new_app", string.Join(", ", newApps)));
            newApps.Clear();
        }

        private void ShowAutoOrder(int count, long cost) => ShowIfQuiet(director.Texts.Get("auto.ordered", count, Rupiah.Format(cost)));

        private void ShowAutoOrderWaits() => ShowWords(director.Texts.Get("auto.waits"));

        private void ShowCleanerSwept() => ShowIfQuiet(director.Texts.Get("sari.name") + ": \"" + director.Texts.Get("sari.say_swept") + "\"");

        private void ShowTowelBrought(Guest guest, HelperRole? helper)
        {
            if (toThank == guest) toThank = null; // Whoever brought it tells about it instead.
            ShowIfQuiet((helper.HasValue ? NameOf(helper.Value) : director.Texts.Get("sari.name")) + ": \"" + director.Texts.Get("helper.towel", guest.Room.Number) + "\"");
        }

        private void ShowCleanerWashed() => SariSays("sari.say_washed");

        private void ShowHelperAtHome(HelperRole role) => ShowWords(director.Texts.Get("helper.home", NameOf(role)));

        private void ShowServed(Guest guest) =>
            ShowIfQuiet(NameOf(HelperRole.Receptionist) + ": \"" + director.Texts.Get("helper.served", guest.Room.Number) + "\"");

        private void ShowTrouble(Guest teller) =>
            waitingWords.AddImportant(SpeechOf(teller.Number, director.Texts.Get("trouble.say." + (int)game.Trouble.Kind)));

        private void ShowTroubleOver(TroubleKind kind, HelperRole? helper)
        {
            string words = director.Texts.Get("trouble.over." + (int)kind);
            ShowWords(helper.HasValue ? NameOf(helper.Value) + ": \"" + words + "\"" : words);
        }

        private string NameOf(HelperRole role) => director.Texts.Get("helper.short." + ((int)role + 1));

        private void ShowLaundry(int sheets) => ShowWords(director.Texts.Get("storage.washed", sheets));

        /// <summary>
        /// After the first guest Pak RT comes to congratulate, with a hint about what sells well in this street. A little later
        /// cleaning needs sheets and soap, and Bu Sri tells how that works.
        /// </summary>
        private void TellAfterPayment(long amount)
        {
            if (game.Stays.Count == 1)
            {
                PakRtSays(director.Texts.Get("pakrt.welcome"));
                PakRtSays(director.Texts.Get("street." + (int)game.Street));
            }
            if (game.Stays.Count == StaysBeforeTapHint && speedButton != null) ShowWords(director.Texts.Get("hint.tap"));
            if (game.HasJustStartedStock) waitingWords.AddImportant(director.Texts.Get("supplier.1") + ": \"" + director.Texts.Get("storage.start") + "\"");
        }

        private void ShowCleanerNeedsStock() => SariSays("sari.say_stock");

        /// <summary>What the owner learned. Sari only tells about a new level, because she cleans every day.</summary>
        private void ShowSkill(SkillGain gain)
        {
            GameTexts texts = director.Texts;
            string skill = texts.Get("skill." + ((int)gain.Skill + 1));
            if (gain.IsNewLevel)
            {
                string worker = texts.Get("worker." + ((int)gain.Worker + 1));
                ShowWords(texts.Get("skill.new_level." + ((int)gain.Skill + 1), worker, skill, gain.Level, game.SecondsAtLevel(gain.Job, gain.Level),
                    texts.Get(gain.Job == JobKind.MajorRepair ? "cooling.ac" : "cooling.fan"))); // Only the words about repairs use this.
                if (gain.Worker == Worker.Sari && gain.Skill == Skill.Cleaning && gain.Level == HotelGame.LevelForSweeping) SariSays("sari.say_can_sweep");
                if (gain.Worker == Worker.Sari && gain.Skill == Skill.Cleaning && gain.Level == HotelGame.LevelForTowels) SariSays("sari.say_can_bring");
            }
            else if (gain.Worker == Worker.Owner && gain.Level < game.LastSkillLevel) ShowIfQuiet(texts.Get("skill.gain", skill, gain.Xp));
        }

        private void ShowTechnician(Room room) => ShowWords(director.Texts.Get("fan.technician_done", room.Number, director.Texts.Cooling(room)));

        private void SariSays(string id) => ShowWords(director.Texts.Get("sari.name") + ": \"" + director.Texts.Get(id) + "\"");

        private void ShowDrinks(int sold, long gain) => ShowWords(director.Texts.Get("canopy.sold", sold, Rupiah.Format(gain)));

        private void ShowWaiting() => ShowWords(director.Texts.Get("canopy.waiting"));

        private void ShowLevel(int level)
        {
            GameTexts texts = director.Texts;
            waitingWords.AddImportant(texts.Get("level.reached", level, texts.Get("level.name." + level), texts.Get("level.reward." + level)));
        }

        private void ShowArea(VillageArea area) => waitingWords.AddImportant(director.Texts.Get("village.open." + (int)area));

        private void ShowStar(int stars)
        {
            GameTexts texts = director.Texts;
            string name = game.HotelName == "" ? texts.Get("sign.business") : game.HotelName;
            waitingWords.AddImportant(texts.Get("star.earned", name, stars, Rupiah.Format(game.StarPriceExtra)));
            if (stars == 1)
            {
                PakRtSays(texts.Get("star.land"));
                if (game.HasDecor) waitingWords.AddImportant(texts.Get("star.decor"));
            }
            else if (stars == 3) waitingWords.AddImportant(texts.Get("star.tourists"));
            else waitingWords.AddImportant(texts.Get("star.offices", Rupiah.Format(game.OfficeExtra), GameTexts.OneDecimal(game.RatingForOffices)));
            if (game.HasFreeDecorWithStar(stars)) waitingWords.AddImportant(texts.Get("star.free"));
        }

        private void ShowLand() => PakRtSays(director.Texts.Get("land.bought"));

        private void ShowUpstairs(int step) => PakRtSays(director.Texts.Get("floor.done." + step));

        private void ShowRestaurant(int level) => waitingWords.AddImportant(director.Texts.Get("restaurant.done." + level));

        // Every day another dish, in the order of Texts.txt.
        private void ShowMeals(int sold, long gain)
        {
            string dish = director.Texts.Get("restaurant.dish." + (1 + game.Clock.Day % DishCount));
            ShowWords(director.Texts.Get("restaurant.sold", sold, dish, Rupiah.Format(gain)));
        }

        /// <summary>Several things can happen together, so each line waits for the one before.</summary>
        private void ShowWords(string words) => waitingWords.Add(words);

        /// <summary>Small things that happen often only fill a silence, so the player isn't given three lines in a row.</summary>
        private void ShowIfQuiet(string words)
        {
            if (speechText.text == "" || showsHint) waitingWords.AddIfQuiet(words);
        }

        private void ShowNextWords()
        {
            if (showsThanks)
            {
                if (!waitingWords.HasImportant && Time.time - speechStartedAt < ThanksSeconds) return;
                showsThanks = false;
                speechText.text = "";
            }
            string hint = Hint();
            if (showsHint && (hint == "" || waitingWords.Count > 0))
            {
                // A hint only helps while it is true, and what people say matters more.
                speechText.text = "";
                showsHint = false;
            }
            float shownFor = Time.time - speechStartedAt;
            bool finished = shownFor > Mathf.Max(SpeechSeconds, showsHint ? 0f : (float)waitingWords.SecondsToRead) || (waitingWords.Count > 0 && shownFor > waitingWords.SecondsToRead);
            if (speechText.text != "" && !finished) return;
            // Someone who stands at a door reads about that room. Only urgent words come in between, and the others wait.
            if (IsAtInformation && !waitingWords.HasImportant)
            {
                speechText.text = "";
                return;
            }
            showsHint = waitingWords.Count == 0 && hint != "";
            speechText.text = waitingWords.Count > 0 ? waitingWords.Next() : hint;
            speechStartedAt = Time.time;
        }

        /// <summary>Help for a new player, shown while there is nothing else to say. Empty once they know how it works.</summary>
        private string Hint()
        {
            hasWalked |= Vector3.Distance(owner.transform.position, startedAt) > 1f;
            if (!game.IsLandTidy && !hasWalked) return director.Texts.Get(UsesTouch ? "hint.walk_touch" : "hint.walk_keys");
            // During the first guest's stay, when the wait is long. Before that, Pak RT is still talking.
            hasSkipped |= game.IsSkipping;
            if (!hasSkipped && game.Stays.Count == 1 && !game.Stays[0].HasLeft && skipButton.gameObject.activeSelf) return director.Texts.Get("hint.skip");
            return "";
        }

        // The Device version of Application also answers for the phone in Unity's Device Simulator.
        private bool UsesTouch => alwaysShowTouchControls || UnityEngine.Device.Application.isMobilePlatform;

        private void Update()
        {
            bool usesTouch = UsesTouch;
            touchControls.SetActive(usesTouch && owner.CanWalk && !phone.ShowsPage); // An open app covers most of the screen.
            northButton.gameObject.SetActive(followCamera.Turn != 0f && !choicePanel.IsOpen);
            if (ordersGiveWay != choicePanel.IsOpen) ShowItems();
            ShowClock();
            float work = interactor.Current != null ? interactor.Current.WorkProgress : 0f;
            holdRing.fillAmount = work > 0f ? work : interactor.HoldProgress;
            if (toThank != null && !choicePanel.IsOpen) SayThanks();
            if (!choicePanel.IsOpen) ShowNextWords();
            TellAboutNewApps();
            // They use the same part of the screen, so there is one message at a time.
            speechText.enabled = !choicePanel.IsOpen && !phone.ShowsPage && (!IsAtInformation || showsThanks || (waitingWords.IsImportant && !showsHint));
            speechStrip.SetActive(speechText.enabled && speechText.text != "");
            PlaceSpeech(IsAtStorage ? InfoPlace.sizeDelta.y + AboveStorage : 0f);
            followCamera.PanelIsOpen = choicePanel.IsOpen;
            followCamera.ShowsSign = choicePanel.IsOpen && !game.IsOpen; // The only choice before the hotel opens.
            ShowSpot(owner.ControlsEnabled ? interactor.Current : null, usesTouch);
            PlaceHands();
            PlaceGoal();
            // A message above the storage needs the place of this card for a moment.
            if (handCard != null) handCard.gameObject.SetActive(handTiles.Count > 0 && !(IsAtStorage && speechStrip.activeSelf));
        }

        /// <summary>
        /// While the player chooses a sign, the owner stands in front of it and the camera looks at its front side. From behind,
        /// the board would hang right in front of the owner's head.
        /// </summary>
        private void StandBeforeSign()
        {
            Transform sign = followCamera.BusinessSign;
            if (sign == null) return;
            followCamera.FaceNorth();
            Vector3 place = owner.transform.position;
            if (place.z < sign.position.z - ClearOfSign) return;
            float x = sign.position.x + Mathf.Clamp(place.x - sign.position.x, -HalfOfGate, HalfOfGate);
            owner.WalkAlong(new[]
            {
                new Vector3(x, place.y, place.z), // First to the opening, so the fence isn't in the way.
                new Vector3(x, place.y, sign.position.z - PlaceBeforeSign)
            }, true);
        }

        private RectTransform InfoPlace => (RectTransform)infoPanel.transform;

        private RectTransform StripPlace => (RectTransform)speechStrip.transform;

        /// <summary>Moves the message up while the storage needs its place, and to the left while the phone does.</summary>
        private void PlaceSpeech(float up)
        {
            float side = usualSpeechSide;
            RectTransform home = phone.HomePlace;
            if (home != null)
            {
                float middle = StripPlace.localPosition.x - StripPlace.anchoredPosition.x; // Both lie in the same parent.
                float mostRight = home.localPosition.x + home.rect.xMin - BesidePhone - StripPlace.rect.xMax - middle;
                side = Mathf.Min(side, mostRight);
            }
            speechText.rectTransform.anchoredPosition = new Vector2(side, usualSpeechHeight + up);
            StripPlace.anchoredPosition = new Vector2(side, usualStripHeight + up);
        }

        /// <summary>
        /// A long list of the storage is as high as where the hands begin. The hands move up as far as the button for the speed allows,
        /// and the storage makes up for the rest.
        /// </summary>
        private void PlaceHands()
        {
            if (handCard == null) return; // Until the neighbourhood is built again.
            float over = 0f;
            float raise = 0f;
            if (IsAtStorage && handTiles.Count > 0 && handCard.localPosition.x + handCard.rect.xMax > InfoPlace.localPosition.x + InfoPlace.rect.xMin)
            {
                over = Mathf.Max(0f, usualInfoPlace + InfoPlace.sizeDelta.y + BetweenCards - usualHandHeight);
                float room = HandRoom + handCard.anchoredPosition.y - usualHandHeight;
                raise = Mathf.Clamp(room - handTiles.Height - 2f * TightMargin, 0f, over);
            }
            handCard.anchoredPosition = new Vector2(handCard.anchoredPosition.x, usualHandHeight + raise);
            InfoPlace.anchoredPosition = new Vector2(InfoPlace.anchoredPosition.x, usualInfoPlace - Mathf.Min(over - raise, MostDown));
            if (handTiles.Count > 0 && !Mathf.Approximately(shownHandRoom, HandRoom)) ShowHands(); // With or without its title.
        }

        /// <summary>A goal of more than one line reaches the height of the clock and of the shopping list, so it stands between them.</summary>
        private void PlaceGoal()
        {
            if (clockCard == null || roomsCard == null || orderNote == null) return; // Until the neighbourhood is built again.
            var strip = (RectTransform)goalText.transform.parent;
            var note = (RectTransform)orderNote.transform;
            float whole = ((RectTransform)strip.parent).rect.width;
            float end = strip.sizeDelta.y - strip.anchoredPosition.y; // Down from the top of the screen.
            float width = goalText.rectTransform.sizeDelta.x + GoalSideMargin;
            float side = 0f;
            bool isBesideClock = strip.gameObject.activeSelf && end + BetweenCards > -clockCard.anchoredPosition.y;
            if (isBesideClock)
            {
                // In steps, so the sign doesn't tremble while the time changes.
                float left = GoalStep * Mathf.Ceil((clockCard.anchoredPosition.x + clockCard.sizeDelta.x + BetweenCards) / GoalStep);
                float right = whole + roomsCard.anchoredPosition.x - BetweenCards;
                width = Mathf.Clamp(right - left, width - SpareGoalMargin, width);
                side = Mathf.Max(0f, left + 0.5f * width - 0.5f * whole);
                side = Mathf.Min(side, Mathf.Max(0f, right - 0.5f * width - 0.5f * whole));
            }
            strip.sizeDelta = new Vector2(width, strip.sizeDelta.y);
            strip.anchoredPosition = new Vector2(side, strip.anchoredPosition.y);
            bool isAboveNote = isBesideClock && 0.5f * whole + side + 0.5f * width + BetweenCards > whole + note.anchoredPosition.x - note.sizeDelta.x;
            note.anchoredPosition = new Vector2(note.anchoredPosition.x, isAboveNote ? Mathf.Min(usualNotePlace, -end - BetweenCards) : usualNotePlace);
        }

        private bool IsAtStorage => IsAtInformation && interactor.Current is StorageSpot;

        private bool IsAtInformation => owner.ControlsEnabled && interactor.Current != null && interactor.Current.InfoTitle != "";

        private void ShowClock()
        {
            skipButton.gameObject.SetActive(game.CanSkip && !game.IsSkipping && owner.ControlsEnabled);
            if (speedButton != null)
            {
                speedButton.gameObject.SetActive(game.HadPayingGuest && owner.ControlsEnabled);
                ShowSpeed();
            }
            if (shownMinute == game.Clock.Minute) return;
            shownMinute = game.Clock.Minute;
            clockText.text = director.Texts.DayAndTime(shownMinute);
            FitCard(clockCard, clockText);
            ShowGoal(); // Some goals depend on the time, such as inviting people from 08.00.
        }

        private void ShowSpot(ActionSpot spot, bool usesTouch)
        {
            string label = spot == null ? "" : interactor.IsAskingAgain ? director.Texts.Get("action.again") : spot.ActionLabel;
            actionButton.gameObject.SetActive(label != "");
            if (label != "")
            {
                Symbol picture = PictureOf(spot);
                if (label != shownLabel || usesTouch != shownForTouch || picture != shownPicture)
                {
                    shownLabel = label;
                    shownForTouch = usesTouch;
                    shownPicture = picture;
                    if (actionLook != null) actionLook.Show(usesTouch ? label : "[E] " + label, picture);
                }
                ButtonLook.SetUsable(actionButton, spot.CanAct);
            }

            string title = spot != null ? spot.InfoTitle : "";
            infoPanel.SetActive(title != "" && (IsAtStorage || !(speechText.enabled && speechText.text != "")));
            if (title != "")
            {
                infoTitle.text = title;
                string body = spot.InfoBody;
                bool isStorage = spot is StorageSpot;
                bool hasNewWords = infoBody.text != body;
                infoBody.text = body;
                if (storageTiles != null) storageTiles.gameObject.SetActive(isStorage);
                // Measuring words is slow on a phone, so only new ones are measured.
                if (hasNewWords || infoWordsHeight <= 0f) infoWordsHeight = infoBody.preferredHeight;
                InfoPlace.sizeDelta = new Vector2(InfoPlace.sizeDelta.x, isStorage && storageTiles != null ? StorageStart + storageTiles.Height + ListMargin
                    : Mathf.Max(usualInfoHeight, InfoBodyStart + infoWordsHeight + ListMargin)); // Three lines need a higher card.
            }
        }

        /// <summary>The picture on the action button. Things that only happen once, such as buying land, have words alone.</summary>
        private Symbol PictureOf(ActionSpot spot)
        {
            switch (spot)
            {
                case ReceptionSpot _: case ChatSpot _: case InviteSpot _: case ShelterSpot _: case CleanerSpot _: case PakRtSpot _: case WarungSpot _: return Symbol.Review;
                case RoomSpot room:
                    Symbol state = RoomMarker.IconOf(game, room.Room);
                    return state == Symbol.Free || state == Symbol.Occupied || state == Symbol.Reserved ? Symbol.None : state;
                case StorageSpot _:
                    StorageAction next = game.NextAtStorage;
                    return next == StorageAction.TakeTowels || next == StorageAction.PrepareTowels ? Symbol.Towel : next == StorageAction.TakePaper ? Symbol.Paper : Symbol.Laundry;
                case ToiletSpot _: return game.Toilet.Problem == ToiletProblem.NoPaper ? Symbol.Paper : Symbol.Dirty;
                case LeafSpot _: case TidyLandSpot _: return Symbol.Dirty;
                case BreakfastSpot _: case OrderSpot _: return Symbol.Food;
                default: return Symbol.None;
            }
        }

        // Unity needs one of these for buttons to work. Its default actions can't be stored in a scene.
        private static void CreateEventSystem()
        {
            if (EventSystem.current != null) return;
            var holder = new GameObject("EventSystem");
            holder.SetActive(false);
            holder.AddComponent<EventSystem>();
            holder.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            holder.SetActive(true);
        }
    }
}

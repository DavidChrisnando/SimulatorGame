using System;
using System.Collections;
using System.Collections.Generic;
using HotelJuragan.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HotelJuragan.Gameplay
{
    /// <summary>Owns the game rules and runs everything that takes time: the clock, building, each guest's visit, and saving.</summary>
    [DefaultExecutionOrder(-50)] // Game must exist before other scripts look for it.
    public sealed class HotelDirector : MonoBehaviour
    {
        [SerializeField] private EconomyConfig economy;
        [SerializeField] private TextAsset texts;
        [SerializeField] private RuntimeNavMesh walkableArea;
        [Tooltip("The clock stands still while the owner can't move, because then the player is reading something.")]
        [SerializeField] private OwnerController owner;

        [Header("Guests")]
        [Tooltip("The switched-off guest in the scene. Every guest is a copy of it.")]
        [SerializeField] private GuestActor guestTemplate;
        [SerializeField] private Transform arrivalPoint;
        [SerializeField] private Transform tablePoint;
        [Tooltip("Where a guest stands before going in, for Kamar 1, Kamar 2 and so on.")]
        [SerializeField] private Transform[] doorPoints;
        [SerializeField] private GuestLife guestLife;

        // Where a booked guest waits for a room: on the pavement beside the gate, clear of the gutter, the boxes and Pak RT.
        private static readonly Vector3 BookedWaitsAt = new Vector3(3.3f, 0f, 3.4f);

        private const int UsualStars = 3;

        private static bool startFresh;

        private readonly List<GuestActor> actors = new List<GuestActor>();
        private bool needsSaving;
        private float lastPaymentAt;
        private Transform bookedPoint;
        private GuestActor waiting; // The booked guest, who stands at the gate until a room is ready.
        private GuestActor invited; // Someone from the street who is about to become a guest.

        public HotelGame Game { get; private set; }
        public GameTexts Texts { get; private set; }

        // Nobody wants hours to fly past while they read. Skipping goes on when the phone closes.
        private bool IsOnThePhone => owner.CanWalk && !owner.ControlsEnabled;

        /// <summary>How fast the clock runs now.</summary>
        public float MinutesPerSecond => Game.IsSkipping && !IsOnThePhone ? economy.minutesPerSecondWhenSkipping : economy.minutesPerSecond * (IsSlowNow ? economy.clockShareOutside : IsDoubleNow ? 2f : 1f);

        /// <summary>The player wants waiting to take half as long. Unlike Lewati, it doesn't stop by itself.</summary>
        public bool WantsDoubleSpeed { get; set; }

        /// <summary>While something waits for the owner, or the owner works, the time runs normally, so nobody runs out of time.</summary>
        public bool IsDoubleNow => WantsDoubleSpeed && !IsSlowNow && !Game.IsOwnerWorking && !NeedsOwner();

        private const float GatewayAt = 20f; // Metres along the street, at both ends.

        private const float PathBehindAt = 16f; // Metres north of the street, behind the hotel's back fence.
        private const float LaneToSquareAt = -5f; // South of the street.

        /// <summary>The owner is past one of the gateways or on the path behind the hotel, away from the work.</summary>
        public bool IsOwnerOutside => Mathf.Abs(OwnerPosition.x) > GatewayAt || OwnerPosition.z > PathBehindAt || OwnerPosition.z < LaneToSquareAt;

        /// <summary>The way to the far neighbours takes less of the day. The owner's work counts in seconds, so it keeps the usual clock.</summary>
        private bool IsSlowNow => !Game.IsOwnerWorking && (IsOwnerOutside || HotelGame.IsFarPlace(Game.CarriesOrderTo));

        private long checkedMinute = -1;
        private bool needsOwner;

        // The list of tasks only changes with the time or with a change in the game.
        private bool NeedsOwner()
        {
            if (checkedMinute == Game.Clock.Minute) return needsOwner;
            checkedMinute = Game.Clock.Minute;
            needsOwner = Game.Tasks().Count > 0;
            return needsOwner;
        }

        public OwnerController Owner => owner;

        public Vector3 OwnerPosition => owner.transform.position;

        /// <summary>True if the player chose Main Baru, so the saved game was ignored.</summary>
        public bool StartedFresh { get; private set; }

        /// <summary>True if there is something to lose by starting again.</summary>
        public bool HasProgress { get; private set; }

        /// <summary>The player wants to talk to Pak RT. The screen shows the conversation.</summary>
        public event Action TalkToPakRtRequested;

        /// <summary>The player is about to open the business. The screen shows the signs to choose from.</summary>
        public event Action ChooseSignRequested;

        /// <summary>The player wants to talk to Sari. The screen shows the conversation.</summary>
        public event Action TalkToCleanerRequested;

        /// <summary>The player looks at the broken fan of this room. The screen shows the choices.</summary>
        public event Action<Room> CheckFanRequested;

        /// <summary>The player wants to improve a room that can get more than one thing.</summary>
        public event Action<Room> ChooseUpgradeRequested;

        /// <summary>A clean room needs its sheet. The screen shows the bed, if the owner is there.</summary>
        public event Action MakeBedRequested;

        /// <summary>The player starts serving the guest at the table. The screen shows the conversation.</summary>
        public event Action ServeGuestRequested;

        /// <summary>A guest says something while walking. The screen shows the words.</summary>
        public event Action<Guest, string> GuestSpoke;

        /// <summary>Pak RT has news, so he should come to the gate.</summary>
        public event Action PakRtNeeded;

        private void Awake()
        {
            StartedFresh = startFresh;
            startFresh = false;
            SaveData save = StartedFresh ? null : SaveFile.Read();
            HasProgress = save != null;

            Game = new HotelGame(economy.ToValues(), new System.Random().NextDouble, save);
            Game.Changed += () => needsSaving = true;
            Game.Changed += () => checkedMinute = -1;
            // The player confirmed that the old game may go, so the new one replaces it straight away.
            needsSaving = StartedFresh;
            Game.GuestPaid += LogPace;
            Game.TowelRequested += guest => Say(guest, "say.towel");
            Game.TeaAsked += guest => Say(guest, "say.tea");
            Game.ToiletNeedsCare += guest => Say(guest, Game.Toilet.Problem == ToiletProblem.Dirty ? "say.toilet_dirty" : "say.no_paper");
            Game.FanBroke += guest => Say(guest, guest.Room.HasAc ? "say.ac_broken" : "say.fan_broken");
            Game.BedNeedsSheet += room => MakeBed();
            Texts = new GameTexts(texts.text);
        }

        private IEnumerator Start()
        {
            // By the next frame, everything that isn't built yet has been hidden.
            yield return null;
            walkableArea.Refresh();

            // Guests from a saved game are already in their rooms.
            foreach (Guest guest in Game.Guests) StartCoroutine(StayAndLeave(guest, TakeActor(guest)));
            bookedPoint = new GameObject("Point booked guest").transform;
            bookedPoint.SetPositionAndRotation(BookedWaitsAt, Quaternion.Euler(0f, 270f, 0f)); // Looks at the gate.
            StartCoroutine(SendGuests());
            StartCoroutine(ShowBookedGuest());
        }

        private void Update()
        {
            // The time goes on while the owner looks at the phone. Every other screen stops it.
            if (!owner.CanWalk) return;
            Game.PassTime(Time.deltaTime * MinutesPerSecond);
        }

        // The clock alone doesn't count as a change, so it is saved when the player puts the game away.
        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveTime();
        }

        private void OnApplicationQuit() => SaveTime();

        private void SaveTime()
        {
            if (enabled && Game.IsOpen) SaveFile.Write(Game.ToSave());
        }

        // Every change is saved in the same frame, so closing the app never loses more than a few minutes of waiting.
        private void LateUpdate()
        {
            if (!needsSaving) return;
            needsSaving = false;
            HasProgress = true;
            SaveFile.Write(Game.ToSave());
        }

        /// <summary>The next scene that loads ignores the saved game and replaces it with a new one.</summary>
        public static void IgnoreSaveOnNextLoad() => startFresh = true;

        /// <summary>Runs at every start of Play, before the first scene, so a stopped test can't make the next game ignore its save.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReadTheSaveAgain() => startFresh = false;

        public void StartNewGame()
        {
            IgnoreSaveOnNextLoad();
            SceneManager.LoadScene(gameObject.scene.path);
        }

        // Real numbers for balancing. docs/ECONOMY.md assumes a time per guest.
        private void LogPace(long amount)
        {
            if (!Application.isEditor) return;
            if (lastPaymentAt > 0f) Debug.Log($"Pace: {Time.time - lastPaymentAt:0} seconds since the previous payment.");
            lastPaymentAt = Time.time;
        }

        public void CallPakRt() => PakRtNeeded?.Invoke();

        public void TalkToPakRt() => TalkToPakRtRequested?.Invoke();

        /// <summary>A sign hangs at the gate to look at, before the player decides. Null shows the one the hotel has.</summary>
        public event Action SignTried;

        public int? TriedSign { get; private set; }

        public void TrySign(int? style)
        {
            TriedSign = style;
            SignTried?.Invoke();
        }

        public void ChooseSign() => ChooseSignRequested?.Invoke();

        /// <summary>The player wants to talk to Bu Sri. The screen shows the conversation.</summary>
        public event Action TalkToBuSriRequested;

        public void TalkToBuSri() => TalkToBuSriRequested?.Invoke();

        /// <summary>The owner is at the ripe vegetables behind the hotel. The screen shows what to pick.</summary>
        public event Action HarvestRequested;

        public void StartHarvest() => HarvestRequested?.Invoke();

        /// <summary>The cat knows the owner well. The screen shows the names to choose from.</summary>
        public event Action ChooseCatNameRequested;

        public void ChooseCatName() => ChooseCatNameRequested?.Invoke();

        /// <summary>The owner stands at the daybed. The screen shows what they can do there.</summary>
        public event Action<RestSpot> ChooseMomentRequested;

        public void ChooseMoment(RestSpot spot) => ChooseMomentRequested?.Invoke(spot);

        /// <summary>Everyone from outside with a body who is visible this close to a point.</summary>
        public List<GuestActor> PeopleNear(Vector3 point, float metres) =>
            actors.FindAll(actor => actor.IsVisible && Vector3.Distance(actor.transform.position, point) < metres);

        public void TalkToCleaner() => TalkToCleanerRequested?.Invoke();

        public void CheckFan(Room room) => CheckFanRequested?.Invoke(room);

        public void ChooseUpgrade(Room room) => ChooseUpgradeRequested?.Invoke(room);

        public void MakeBed() => MakeBedRequested?.Invoke();

        public void ServeGuest() => ServeGuestRequested?.Invoke();

        public void Build(Room room)
        {
            if (Game.StartBuilding(room)) StartCoroutine(FinishBuildingLater(room));
        }

        public void BuyBreakfastDisplay()
        {
            // Guests must walk around the new table.
            if (Game.BuyBreakfastDisplay()) walkableArea.Refresh();
        }

        public void BuyCanopy()
        {
            // Guests must walk around the posts and the bench.
            if (Game.BuyCanopy()) walkableArea.Refresh();
        }

        public void BuyWestLand()
        {
            // The fence between the old and the new land is gone.
            if (Game.BuyWestLand()) walkableArea.Refresh();
        }

        public void BuyRestaurant()
        {
            if (Game.BuyRestaurant()) walkableArea.Refresh(); // The counter and the tables are solid.
        }

        public void BuildUpstairs()
        {
            if (!Game.StartUpstairs()) return;
            walkableArea.Refresh(); // Guests walk around the scaffolding.
            StartCoroutine(FinishUpstairsLater());
        }

        private IEnumerator FinishUpstairsLater()
        {
            yield return new WaitForSeconds(economy.buildSeconds);
            Game.FinishUpstairs();
            walkableArea.Refresh();
        }

        private IEnumerator FinishBuildingLater(Room room)
        {
            yield return new WaitForSeconds(economy.buildSeconds);
            Game.FinishBuilding(room);
            // Guests must walk around the new walls.
            walkableArea.Refresh();
        }

        private IEnumerator SendGuests()
        {
            while (true)
            {
                yield return new WaitUntil(() => Game.IsGuestDue);
                Guest guest = Game.GuestArrives();
                if (guest != null) StartCoroutine(Visit(guest));
            }
        }

        // Read this from top to bottom: it is a guest's whole visit, in order.
        private IEnumerator Visit(Guest guest)
        {
            // Someone who is in the street already only walks on from there.
            GuestActor actor = guest.IsBooked ? waiting : invited;
            if (guest.IsBooked) waiting = null;
            else invited = null;
            if (actor == null)
            {
                actor = TakeActor(guest);
                actor.Appear(arrivalPoint);
            }
            else if (guest.IsBooked)
            {
                // The walk to the gate has to end first, or it would stop this one.
                yield return null;
                yield return null;
            }
            // Someone invited from the street already has a body, so a new guest gets a name that fits it. An earlier guest keeps their name.
            if (actor.IsWoman != Texts.IsWoman(guest.Number) && !Game.Rename(guest, number => Texts.IsWoman(number) == actor.IsWoman))
            {
                actor.Dress(Texts.IsWoman(guest.Number));
            }
            actor.GetComponent<ChatSpot>().Guest = guest;
            yield return actor.WalkTo(tablePoint);

            Game.GuestReachesTable(guest);
            yield return new WaitUntil(() => guest.State != GuestState.AtTable);

            if (guest.State == GuestState.WalkingToRoom)
            {
                Say(guest, "say.thanks");
                yield return actor.WalkTo(doorPoints[guest.Room.Number - 1]);

                // Going through the door is not shown. From here on RoomGuest shows the guest inside.
                actor.Disappear();
                Game.GuestReachesRoom(guest);
                yield return StayAndLeave(guest, actor);
            }
            else
            {
                Say(guest, WordsAtLeaving(guest));
                yield return Leave(guest, actor);
            }
        }

        /// <summary>Lets the booked guest wait at the gate while no room is ready. Visit takes over as soon as there is one.</summary>
        private IEnumerator ShowBookedGuest()
        {
            while (true)
            {
                yield return new WaitUntil(() => Game.IsBookedGuestOutside);
                GuestActor actor = waiting = TakeActor(null, Texts.IsWoman(Game.Booking.guestNumber));
                actor.Appear(Game.IsBookedGuestWaiting ? bookedPoint : arrivalPoint); // Already there in a saved game.
                yield return actor.WalkTo(bookedPoint, () => waiting == actor && Game.HasBookedGuest);
                yield return new WaitUntil(() => waiting != actor || !Game.HasBookedGuest);
                if (waiting != actor) continue;
                waiting = null;
                yield return actor.WalkTo(arrivalPoint);
                actor.EndVisit();
            }
        }

        private IEnumerator StayAndLeave(Guest guest, GuestActor actor)
        {
            // The game clock ends the stay. A guest who is outside at that moment leaves from there.
            yield return guestLife.Live(guest, actor);
            if (!actor.IsVisible) actor.Appear(doorPoints[guest.Room.Number - 1]);
            Say(guest, RandomLine(guest.Stay.stars < UsualStars ? "say.goodbye_bad" : "say.goodbye"));
            yield return Leave(guest, actor);
        }

        private IEnumerator Leave(Guest guest, GuestActor actor)
        {
            yield return actor.WalkTo(arrivalPoint);
            actor.EndVisit();
            Game.GuestIsGone(guest);
        }

        private string WordsAtLeaving(Guest guest)
        {
            switch (guest.LeftBecause)
            {
                case MissedReason.TooExpensive: return "say.too_expensive";
                case MissedReason.NoFacility: return "say.no_facility";
                case MissedReason.Declined: return RandomLine("say.declined");
                default: return RandomLine("say.no_deal");
            }
        }

        /// <summary>Shows what a guest says, from Texts.txt. The guest is null for someone in the street.</summary>
        public void Say(Guest guest, string id, params object[] values) => GuestSpoke?.Invoke(guest, Texts.Get(id, values));

        /// <summary>Picks one of the numbered lines in Texts.txt, however many there are.</summary>
        public string RandomLine(string id) => $"{id}.{UnityEngine.Random.Range(1, Texts.CountLines(id) + 1)}";

        /// <summary>True if the owner or anyone walking around is this close to a point.</summary>
        public bool IsSomeoneNear(Vector3 point, float metres)
        {
            if (Vector3.Distance(OwnerPosition, point) < metres) return true;
            foreach (GuestActor actor in actors)
            {
                if (actor.IsVisible && Vector3.Distance(actor.transform.position, point) < metres) return true;
            }
            return false;
        }

        /// <summary>Which of the looks in GuestActor this guest has, or -1 without a body.</summary>
        public int LookOf(Guest guest)
        {
            GuestActor actor = actors.Find(item => item.IsTaken && item.GetComponent<ChatSpot>().Guest == guest);
            return actor != null ? actor.Look : -1;
        }

        /// <summary>This person from the street becomes the next guest, and walks to the table from where they are.</summary>
        public void Bring(GuestActor actor) => invited = actor;

        /// <summary>
        /// Reuses the body of someone who has left, or makes one more. The guest is null for people who only walk past, who are a man
        /// or a woman by chance unless it is given. A guest looks like their name.
        /// </summary>
        public GuestActor TakeActor(Guest guest, bool? isWoman = null)
        {
            GuestActor actor = actors.Find(item => !item.IsTaken);
            if (actor == null)
            {
                actor = Instantiate(guestTemplate, guestTemplate.transform.parent);
                actors.Add(actor);
            }
            actor.StartVisit(guest != null ? Texts.IsWoman(guest.Number) : isWoman ?? UnityEngine.Random.value < 0.5f);
            actor.GetComponent<ChatSpot>().Guest = guest;
            return actor;
        }
    }
}

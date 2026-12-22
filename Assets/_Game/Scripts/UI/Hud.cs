using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Everything on screen: money, the current goal, prompts, guest speech and the booking panel.</summary>
    public sealed class Hud : MonoBehaviour
    {
        private const float SpeechSeconds = 5f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerInteractor interactor;

        [Header("Always visible")]
        [SerializeField] private Text moneyText;
        [SerializeField] private Text goalText;
        [SerializeField] private Text promptText;
        [SerializeField] private Text speechText;

        [Header("Booking panel")]
        [SerializeField] private GameObject bookingPanel;
        [SerializeField] private Text bookingText;
        [SerializeField] private Button acceptButton;
        [SerializeField] private Button rejectButton;
        [SerializeField] private Button laterButton;

        [Header("Phone controls")]
        [SerializeField] private GameObject touchControls;
        [SerializeField] private Button interactButton;
        [Tooltip("Shows the phone controls on a computer too, for testing with the mouse.")]
        [SerializeField] private bool alwaysShowTouchControls;

        private HotelGame game;
        private bool usesTouch;
        private float hideSpeechAt;

        private void Awake()
        {
            // The Device version of Application also answers for the phone in Unity's Device Simulator.
            usesTouch = alwaysShowTouchControls || UnityEngine.Device.Application.isMobilePlatform;
            player.UsesTouch = usesTouch;
            CreateEventSystem();
        }

        private void Start()
        {
            game = director.Game;
            game.Changed += Refresh;
            director.GuestSpoke += ShowSpeech;
            director.BookingRequested += OpenBooking;

            acceptButton.onClick.AddListener(Accept);
            rejectButton.onClick.AddListener(Reject);
            laterButton.onClick.AddListener(CloseBooking);
            interactButton.onClick.AddListener(interactor.TryInteract);

            speechText.text = "";
            CloseBooking();
            Refresh();
        }

        private void OnDestroy()
        {
            if (game != null) game.Changed -= Refresh;
            if (director == null) return;
            director.GuestSpoke -= ShowSpeech;
            director.BookingRequested -= OpenBooking;
        }

        private void Update()
        {
            UpdatePrompt();
            if (speechText.text != "" && Time.time > hideSpeechAt) speechText.text = "";
        }

        private void UpdatePrompt()
        {
            Interactable target = bookingPanel.activeSelf ? null : interactor.Current;
            string prompt = target != null ? target.Prompt : "";
            bool usable = prompt != "" && target.CanInteract;

            promptText.text = usable && !usesTouch ? "[E] " + prompt : prompt;
            interactButton.gameObject.SetActive(usable);
        }

        private void Refresh()
        {
            moneyText.text = Rupiah.Format(game.Wallet.Balance);
            goalText.text = CurrentGoal();
        }

        // The most urgent thing comes first.
        private string CurrentGoal()
        {
            if (game.Guest == GuestState.WaitingAtReception)
            {
                return game.Room == RoomState.Ready
                    ? "Layani tamu di meja resepsionis"
                    : "Tamu menunggu! Bersihkan Kamar 1 dulu";
            }
            if (game.GuestReadyToCheckOut) return "Proses check-out di meja resepsionis";
            if (game.Room == RoomState.Dirty) return "Bersihkan tempat tidur di Kamar 1";
            if (game.CanBuyUpgrade) return "Uang cukup! Beli kipas angin baru di papan belanja";

            switch (game.Guest)
            {
                case GuestState.WalkingToRoom: return "Tamu sedang menuju Kamar 1";
                case GuestState.Staying: return "Tamu sedang menginap. Tunggu sampai check-out";
                case GuestState.CheckingOut: return "Tamu mau check-out. Tunggu di resepsionis";
                default: return "Tunggu tamu datang ke resepsionis";
            }
        }

        private void ShowSpeech(string line)
        {
            speechText.text = "Tamu: \"" + line + "\"";
            hideSpeechAt = Time.time + SpeechSeconds;
        }

        private void OpenBooking()
        {
            string roomLine = game.CanAcceptBooking
                ? "Kamar 1: siap ditempati"
                : "Kamar 1: masih kotor, bersihkan dulu";
            bookingText.text = $"Tamu mau menginap 1 malam\n{roomLine}\nHarga: {Rupiah.Format(game.RoomPrice)}";
            acceptButton.interactable = game.CanAcceptBooking;
            ShowBooking(true);
        }

        private void Accept()
        {
            game.AcceptBooking();
            CloseBooking();
        }

        private void Reject()
        {
            game.RejectBooking();
            CloseBooking();
        }

        private void CloseBooking() => ShowBooking(false);

        private void ShowBooking(bool visible)
        {
            bookingPanel.SetActive(visible);
            touchControls.SetActive(usesTouch && !visible);
            player.ControlsEnabled = !visible;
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

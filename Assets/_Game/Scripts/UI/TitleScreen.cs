using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>The title screen, which is also the pause screen. The game stands still while it is open.</summary>
    public sealed class TitleScreen : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text title;
        [SerializeField] private Text message;
        [SerializeField] private Button upperButton;
        [SerializeField] private Button lowerButton;
        [Tooltip("Replaces the saved game. It only shows after the question, in a place where no button was before.")]
        [SerializeField] private Button eraseButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private HotelNameScreen nameScreen;
        [Tooltip("Opens the name screen itself. Empty while the owner has no models to choose from.")]
        [SerializeField] private OwnerChoiceScreen ownerScreen;

        private bool asksToReplace;
        private Color lowerColour;

        public bool IsOpen => overlay.activeSelf;

        private void Start()
        {
            title.text = director.Texts.Get("title.name");
            lowerColour = lowerButton.targetGraphic.color;
            upperButton.onClick.AddListener(PressUpper);
            eraseButton.onClick.AddListener(PressErase);
            lowerButton.onClick.AddListener(PressLower);
            pauseButton.onClick.AddListener(Open);

            // The player already chose Main Baru, so there is nothing left to ask.
            if (director.StartedFresh) Close();
            else Open();
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        public void Open()
        {
            overlay.SetActive(true);
            owner.SetBlocked(this, true);
            Time.timeScale = 0f;
            AskToReplace(false);
        }

        private void Close()
        {
            overlay.SetActive(false);
            owner.SetBlocked(this, false);
            Time.timeScale = 1f;
            if (ownerScreen == null || !ownerScreen.OpenIfNeeded()) nameScreen.OpenIfNeeded();
        }

        /// <summary>Lanjutkan.</summary>
        public void PressUpper()
        {
            if (!asksToReplace) Close();
        }

        /// <summary>The "yes" when asked about replacing the saved game.</summary>
        public void PressErase()
        {
            if (asksToReplace) director.StartNewGame();
        }

        /// <summary>Main Baru, or the "no" when asked about replacing the saved game. So tapping twice changes nothing.</summary>
        public void PressLower() => AskToReplace(!asksToReplace);

        private void AskToReplace(bool ask)
        {
            asksToReplace = ask;
            message.text = ask ? director.Texts.Get("title.replace") : "";

            // Without anything to lose, the only button starts the game that is already waiting.
            SetLabel(upperButton, director.HasProgress ? "title.continue" : "title.new");
            SetLabel(lowerButton, ask ? "title.no" : "title.new");
            SetLabel(eraseButton, "title.yes");
            upperButton.gameObject.SetActive(!ask);
            eraseButton.gameObject.SetActive(ask);
            // Keeping the saved game is the safe choice, so it gets the main colour.
            lowerButton.targetGraphic.color = ask ? upperButton.targetGraphic.color : lowerColour;
            lowerButton.gameObject.SetActive(director.HasProgress);
        }

        private void SetLabel(Button button, string id)
        {
            button.GetComponentInChildren<Text>(true).text = director.Texts.Get(id);
        }
    }
}

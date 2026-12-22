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
        [SerializeField] private ChoicePanel choicePanel;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text title;
        [SerializeField] private Text message;
        [SerializeField] private Button upperButton;
        [SerializeField] private Button lowerButton;
        [SerializeField] private Button pauseButton;

        private bool asksToReplace;

        public bool IsOpen => overlay.activeSelf;

        private void Start()
        {
            title.text = director.Texts.Get("title.name");
            upperButton.onClick.AddListener(PressUpper);
            lowerButton.onClick.AddListener(PressLower);
            pauseButton.onClick.AddListener(Open);
            pauseButton.GetComponentInChildren<Text>(true).text = director.Texts.Get("button.pause");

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
            owner.ControlsEnabled = false;
            Time.timeScale = 0f;
            AskToReplace(false);
        }

        private void Close()
        {
            overlay.SetActive(false);
            owner.ControlsEnabled = !choicePanel.IsOpen;
            Time.timeScale = 1f;
        }

        /// <summary>Lanjutkan, or the "yes" when asked about replacing the saved game.</summary>
        public void PressUpper()
        {
            if (asksToReplace) director.StartNewGame();
            else Close();
        }

        /// <summary>Main Baru, or the "no" when asked about replacing the saved game.</summary>
        public void PressLower() => AskToReplace(!asksToReplace);

        private void AskToReplace(bool ask)
        {
            asksToReplace = ask;
            message.text = ask ? director.Texts.Get("title.replace") : "";

            // Without anything to lose, the only button starts the game that is already waiting.
            string continueId = director.HasProgress ? "title.continue" : "title.new";
            SetLabel(upperButton, ask ? "title.yes" : continueId);
            SetLabel(lowerButton, ask ? "title.no" : "title.new");
            lowerButton.gameObject.SetActive(director.HasProgress);
        }

        private void SetLabel(Button button, string id)
        {
            button.GetComponentInChildren<Text>(true).text = director.Texts.Get(id);
        }
    }
}

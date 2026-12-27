using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Asks for the hotel's name at the start. A suggestion is already filled in, so one tap is enough.</summary>
    public sealed class HotelNameScreen : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject overlay;
        [Tooltip("How the family got here. It only shows in a new game.")]
        [SerializeField] private Text story;
        [SerializeField] private Text title;
        [SerializeField] private Text hint;
        [SerializeField] private InputField nameField;
        [SerializeField] private Button suggestButton;
        [SerializeField] private Button startButton;
        [Tooltip("Keeps the old name. It only shows when the hotel has one.")]
        [SerializeField] private Button cancelButton;

        private int suggestion;

        public bool IsOpen => overlay.activeSelf;

        private void Awake()
        {
            overlay.SetActive(false);
            nameField.characterLimit = HotelGame.LongestName;
            nameField.onValueChanged.AddListener(typed => ButtonLook.SetUsable(startButton, HotelGame.CleanName(typed) != ""));
            suggestButton.onClick.AddListener(SuggestNext);
            startButton.onClick.AddListener(Confirm);
            if (cancelButton != null) cancelButton.onClick.AddListener(Cancel);
        }

        private void Update()
        {
            if (IsOpen && BackKey.WasPressed) Cancel();
        }

        /// <summary>Does nothing if the hotel already has a name.</summary>
        public void OpenIfNeeded()
        {
            if (director.Game.HotelName == "") Open();
        }

        /// <summary>Also lets the player change the name later, from the phone.</summary>
        public void Open()
        {
            bool isNew = director.Game.HotelName == "";
            story.text = isNew ? director.Texts.Get("name.story") : "";
            if (cancelButton != null)
            {
                cancelButton.gameObject.SetActive(!isNew);
                WordsOn(cancelButton).text = director.Texts.Get("name.cancel");
            }
            title.text = director.Texts.Get("name.title");
            hint.text = director.Texts.Get("name.hint");
            WordsOn(suggestButton).text = director.Texts.Get("name.suggest");
            WordsOn(startButton).text = director.Texts.Get("name.start");
            suggestion = 0;
            if (isNew) SuggestNext();
            else nameField.text = director.Game.HotelName;
            overlay.SetActive(true);
            owner.SetBlocked(this, true);
        }

        private static Text WordsOn(Button button) => button.GetComponentInChildren<Text>(true);

        private void SuggestNext()
        {
            int count = director.Texts.CountLines("name.idea");
            suggestion = suggestion % count + 1;
            nameField.text = director.Texts.Get("name.idea." + suggestion);
        }

        public void Confirm()
        {
            if (!IsOpen || !director.Game.Rename(nameField.text)) return;
            Close();
        }

        /// <summary>Keeps the old name. A new hotel needs one first.</summary>
        public void Cancel()
        {
            if (IsOpen && director.Game.HotelName != "") Close();
        }

        private void Close()
        {
            overlay.SetActive(false);
            owner.SetBlocked(this, false);
        }
    }
}

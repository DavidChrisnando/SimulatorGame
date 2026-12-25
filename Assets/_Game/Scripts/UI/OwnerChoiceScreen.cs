using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Asks who the player wants to be, before the hotel gets its name. The first one is already chosen.</summary>
    public sealed class OwnerChoiceScreen : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text title;
        [Tooltip("The pictures to tap, in the order of OwnerLook without NotChosen.")]
        [SerializeField] private Button[] pictures;
        [SerializeField] private Button[] labels;
        [Tooltip("A frame around each picture. Only the one of the chosen owner shows.")]
        [SerializeField] private GameObject[] frames;
        [SerializeField] private Button startButton;
        [SerializeField] private HotelNameScreen nameScreen;
        [SerializeField] private Color chosenColour = new Color(0.2f, 0.6f, 0.3f);
        [SerializeField] private Color otherColour = new Color(0.35f, 0.38f, 0.4f);

        private int chosen;

        public bool IsOpen => overlay.activeSelf;

        private void Awake()
        {
            overlay.SetActive(false);
            for (int i = 0; i < pictures.Length; i++)
            {
                int look = i;
                pictures[i].onClick.AddListener(() => Choose(look));
                labels[i].onClick.AddListener(() => Choose(look));
            }
            startButton.onClick.AddListener(Confirm);
        }

        /// <summary>Returns false if the player has already chosen.</summary>
        public bool OpenIfNeeded()
        {
            if (director.Game.OwnerLook != OwnerLook.NotChosen) return false;
            title.text = director.Texts.Get("owner.title");
            for (int i = 0; i < labels.Length; i++) labels[i].GetComponentInChildren<Text>(true).text = director.Texts.Get("owner.look." + (i + 1));
            startButton.GetComponentInChildren<Text>(true).text = director.Texts.Get("owner.start");
            Choose(0);
            overlay.SetActive(true);
            owner.SetBlocked(this, true);
            return true;
        }

        public void Choose(int look)
        {
            chosen = look;
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i].image.color = i == chosen ? chosenColour : otherColour;
                frames[i].SetActive(i == chosen);
            }
        }

        public void Confirm()
        {
            if (!IsOpen || !director.Game.ChooseOwner((OwnerLook)(chosen + 1))) return;
            overlay.SetActive(false);
            owner.SetBlocked(this, false);
            nameScreen.OpenIfNeeded();
        }
    }
}

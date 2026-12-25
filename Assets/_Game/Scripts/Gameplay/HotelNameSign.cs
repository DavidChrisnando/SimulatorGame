using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows the hotel's own name on the banner at the gate. A long name gets smaller letters. A star the hotel earned stands before it. The player chose the board at the opening.</summary>
    public sealed class HotelNameSign : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private Text words;
        [Tooltip("One board for each look, in the order of sign.style in Texts.txt.")]
        [SerializeField] private GameObject[] boards = new GameObject[0];
        [Tooltip("The colour of the letters on each board.")]
        [SerializeField] private Color[] letters = { Color.white, new Color(1f, 0.93f, 0.75f), new Color(0.15f, 0.25f, 0.4f) };
        [Tooltip("The colour of the stars on each board.")]
        [SerializeField] private Color[] starColours = { new Color(1f, 0.8f, 0.2f), new Color(1f, 0.8f, 0.2f), new Color(0.85f, 0.45f, 0f) };

        private void Start()
        {
            words.resizeTextForBestFit = true;
            words.resizeTextMaxSize = words.fontSize;
            director.Game.Changed += Refresh;
            director.SignTried += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director == null) return;
            director.SignTried -= Refresh;
            if (director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            string name = director.Game.HotelName;
            if (name == "") name = director.Texts.Get("sign.business");
            int style = director.TriedSign ?? director.Game.SignStyle;
            for (int i = 0; i < boards.Length; i++) boards[i].SetActive(i == style);
            words.color = letters[style];
            string stars = new string('★', director.Game.Stars);
            words.text = stars == "" ? name : "<color=#" + ColorUtility.ToHtmlStringRGB(starColours[style]) + ">" + stars + "</color> " + name;
        }
    }
}

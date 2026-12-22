using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.Gameplay
{
    /// <summary>Shows the hotel's own name on the banner at the gate. A long name gets smaller letters.</summary>
    public sealed class HotelNameSign : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private Text words;

        private void Start()
        {
            words.resizeTextForBestFit = true;
            words.resizeTextMaxSize = words.fontSize;
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            string name = director.Game.HotelName;
            words.text = name == "" ? director.Texts.Get("sign.business") : name;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Makes a button that can't be used now grey. Unity only makes it a little darker, which still looks like it works.</summary>
    public sealed class ButtonLook : MonoBehaviour
    {
        private static readonly Color Unusable = new Color(0.5f, 0.5f, 0.5f);

        private const float SideMargin = 18f;
        private const float TopMargin = 4f;
        private const int SmallestLetters = 26;

        internal static readonly Color UnusableCard = new Color(0.8f, 0.79f, 0.75f); // Dark letters stay readable on it.

        private Graphic image;
        private Color usual;

        /// <summary>
        /// Keeps long words away from the edges of a button. They then use a second line, and smaller letters if even that is too little.
        /// </summary>
        public static void GiveWordsRoom(Button button)
        {
            var words = button.GetComponentInChildren<Text>(true);
            words.rectTransform.sizeDelta = new Vector2(-2f * SideMargin, -2f * TopMargin); // It is as large as the button without this.
            words.resizeTextForBestFit = true;
            words.resizeTextMinSize = SmallestLetters;
            words.resizeTextMaxSize = words.fontSize;
        }

        public static void SetUsable(Button button, bool usable)
        {
            button.interactable = usable;
            var look = button.GetComponent<ButtonLook>();
            if (look == null)
            {
                if (usable) return; // Nothing to change until the first time.
                look = button.gameObject.AddComponent<ButtonLook>();
                look.image = button.targetGraphic is RoundedShape ? button.targetGraphic : button.GetComponent<Image>();
                look.usual = look.image.color;
            }
            look.image.color = usable ? look.usual : look.image is RoundedShape ? UnusableCard : Unusable;
        }
    }
}

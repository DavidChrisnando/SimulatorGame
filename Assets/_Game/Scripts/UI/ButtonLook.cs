using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Makes a button that can't be used now grey. Unity only makes it a little darker, which still looks like it works.</summary>
    public sealed class ButtonLook : MonoBehaviour
    {
        private static readonly Color Unusable = new Color(0.5f, 0.5f, 0.5f);

        private Image image;
        private Color usual;

        public static void SetUsable(Button button, bool usable)
        {
            button.interactable = usable;
            var look = button.GetComponent<ButtonLook>();
            if (look == null)
            {
                if (usable) return; // Nothing to change until the first time.
                look = button.gameObject.AddComponent<ButtonLook>();
                look.image = button.GetComponent<Image>();
                look.usual = look.image.color;
            }
            look.image.color = usable ? look.usual : Unusable;
        }
    }
}

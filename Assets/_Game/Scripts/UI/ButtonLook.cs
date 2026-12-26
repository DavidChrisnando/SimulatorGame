using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// Presses a button in while a finger is on it, and makes a button that can't be used now grey. Unity only makes it a little
    /// darker, which still looks like it works.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ButtonLook : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private static readonly Color Unusable = new Color(0.5f, 0.5f, 0.5f);

        private const float SideMargin = 18f;
        private const float TopMargin = 4f;
        private const int SmallestLetters = 26;
        private const float PressSeconds = 0.05f;
        private const float ReleaseSeconds = 0.12f;
        private const float Depth = 12f; // How much narrower and lower a pressed card is, in canvas units.
        private const float MostSmaller = 0.07f; // For small buttons, as a part of their size.

        internal static readonly Color UnusableCard = new Color(0.8f, 0.79f, 0.75f); // Dark letters stay readable on it.

        private Graphic image;
        private Color usual;

        private readonly List<Vector3> usualSizes = new List<Vector3>(); // Of the parts, or of the button itself.
        private Graphic card;
        private Vector4 usualPadding;
        private bool isWhole;
        private bool isHeld;
        private bool goesIn;
        private bool isMoving;
        private float pressed;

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
            if (look == null || look.image == null)
            {
                if (usable) return; // Nothing to change until the first time.
                if (look == null) look = button.gameObject.AddComponent<ButtonLook>();
                look.image = button.targetGraphic is RoundedShape ? button.targetGraphic : button.GetComponent<Image>();
                look.usual = look.image.color;
            }
            look.image.color = usable ? look.usual : look.image is RoundedShape ? UnusableCard : Unusable;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (!TryGetComponent(out Selectable button) || !button.IsInteractable() || button.targetGraphic == null) return;
            if (!isActiveAndEnabled) return; // Another part of the button may have closed the panel already.
            isHeld = goesIn = true;
            if (isMoving) return;
            Remember(button.targetGraphic);
            isMoving = true;
            StartCoroutine(Move());
        }

        public void OnPointerUp(PointerEventData eventData) => isHeld = false;

        public void OnPointerExit(PointerEventData eventData) => isHeld = false;

        // Many buttons close the panel they are in, and then nothing moves any more.
        private void OnDisable()
        {
            if (!isMoving) return;
            StopAllCoroutines();
            Rest();
        }

        private void Remember(Graphic target)
        {
            card = target;
            // A picture that is the button itself, such as an app on the phone, only moves together with its place for taps.
            isWhole = card.gameObject == gameObject;
            usualPadding = card.raycastPadding;
            usualSizes.Clear();
            if (isWhole) usualSizes.Add(transform.localScale);
            else
            {
                for (int i = 0; i < transform.childCount; i++) usualSizes.Add(transform.GetChild(i).localScale);
            }
        }

        private IEnumerator Move()
        {
            while (true)
            {
                float step = Mathf.Min(Time.unscaledDeltaTime, SoftOpen.LongestStep); // Also while the game stands still.
                if (goesIn)
                {
                    pressed = Mathf.MoveTowards(pressed, 1f, step / PressSeconds);
                    if (pressed >= 1f && !isHeld) goesIn = false; // A very short tap also goes all the way in.
                }
                else
                {
                    pressed = Mathf.MoveTowards(pressed, 0f, step / ReleaseSeconds);
                    if (pressed <= 0f) break;
                }
                Show();
                yield return null;
            }
            Rest();
        }

        private void Rest()
        {
            pressed = 0f;
            isHeld = goesIn = isMoving = false;
            Show();
        }

        /// <summary>
        /// Only the parts inside become smaller. The button keeps its size and place, so a finger at its edge still hits it and
        /// scripts that place it don't notice.
        /// </summary>
        private void Show()
        {
            Rect box = ((RectTransform)transform).rect;
            float narrower = pressed * Mathf.Min(MostSmaller, Depth / Mathf.Max(box.width, 1f));
            float lower = pressed * Mathf.Min(MostSmaller, Depth / Mathf.Max(box.height, 1f));
            if (isWhole)
            {
                float size = 1f - Mathf.Min(narrower, lower);
                transform.localScale = usualSizes[0] * size;
                // As much larger for taps as the picture is smaller. The order is left, bottom, right, top.
                if (card != null) card.raycastPadding = usualPadding + new Vector4(box.xMin, box.yMin, -box.xMax, -box.yMax) * (1f / size - 1f);
                return;
            }
            int parts = Mathf.Min(transform.childCount, usualSizes.Count);
            for (int i = 0; i < parts; i++)
            {
                Transform part = transform.GetChild(i);
                bool isCard = card != null && part == card.transform;
                part.localScale = Vector3.Scale(usualSizes[i], new Vector3(1f - (isCard ? narrower : lower), 1f - lower, 1f));
            }
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// The large action button: round, with a picture above its word. A longer label gets a wider button instead of small letters.
    /// </summary>
    public sealed class ActionButtonLook : MonoBehaviour
    {
        private const float SideMargin = 24f;
        private const float WideRadius = 72f;
        private const float LineHeight = 44f;
        private const float PictureSpace = 78f; // The picture and a small gap below it.
        private const float PictureHeight = 72f;
        private const int LinesWithPicture = 2;
        private const int LinesWithoutPicture = 3;
        private const int SmallestLetters = 26;

        // The first one is as wide as the button is high, so it is a circle.
        private static readonly float[] Widths = { 236f, 300f, 360f };

        [SerializeField] private RoundedShape card;
        [SerializeField] private GameIcon picture;
        [SerializeField] private Text words;

        public void Show(string label, Symbol kind)
        {
            bool hasPicture = kind != Symbol.None;
            picture.gameObject.SetActive(hasPicture);
            if (hasPicture) picture.Show(kind);

            words.text = label;
            words.resizeTextForBestFit = false;
            int most = hasPicture ? LinesWithPicture : LinesWithoutPicture;
            float width = Widths[Widths.Length - 1];
            int lines = 0;
            foreach (float option in Widths)
            {
                lines = CountLines(label, option - 2f * SideMargin);
                if (lines > most) continue;
                width = option;
                break;
            }
            if (lines > most)
            {
                // No label of the game is this long, but a changed one could be.
                lines = most;
                words.resizeTextMinSize = SmallestLetters;
                words.resizeTextMaxSize = words.fontSize;
                words.resizeTextForBestFit = true;
            }

            var button = (RectTransform)transform;
            button.sizeDelta = new Vector2(width, button.sizeDelta.y);
            card.Set(width > Widths[0] ? WideRadius : 0.5f * width);

            // The picture and the words stand in the middle together.
            float height = lines * LineHeight;
            float top = 0.5f * (height + (hasPicture ? PictureSpace : 0f));
            picture.rectTransform.anchoredPosition = new Vector2(0f, top - 0.5f * PictureHeight);
            words.rectTransform.sizeDelta = new Vector2(-2f * SideMargin, height - button.sizeDelta.y); // It stretches with the button.
            words.rectTransform.anchoredPosition = new Vector2(0f, 0.5f * height - top);
        }

        /// <summary>How many lines these words need, or far too many if one word is wider than a line.</summary>
        private int CountLines(string label, float width)
        {
            int lines = 0;
            foreach (string part in label.Split('\n'))
            {
                string line = "";
                foreach (string word in part.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (WidthOf(word) > width) return int.MaxValue;
                    string longer = line == "" ? word : line + " " + word;
                    if (line != "" && WidthOf(longer) > width)
                    {
                        lines++;
                        longer = word;
                    }
                    line = longer;
                }
                lines++;
            }
            return lines;
        }

        private float WidthOf(string text)
        {
            TextGenerationSettings settings = words.GetGenerationSettings(Vector2.zero);
            settings.horizontalOverflow = HorizontalWrapMode.Overflow;
            return words.cachedTextGeneratorForLayout.GetPreferredWidth(text, settings) / words.pixelsPerUnit;
        }
    }
}

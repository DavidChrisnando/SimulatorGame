using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// Shows one PhoneRow, either as a wide line or as an upright card with a large picture. Both use the same objects, so a tap
    /// on the first card is the same as a tap on the first line.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class PhoneRowView : MonoBehaviour
    {
        private const int CardsOnPage = 5;
        private const float FirstLineAt = -140f;
        private const float BetweenLines = 125f;
        private const float BetweenCards = 295f;
        private const float MeterEdge = 4f;
        private const int SmallestWords = 32; // On a 5.5 inch phone, smaller ones are hard to read.
        private const float Pale = 0.45f;     // The picture of something that isn't there yet.

        private static readonly Vector2 LineSize = new Vector2(1460f, 120f);
        private static readonly Vector2 CardSize = new Vector2(280f, 612f);
        private static readonly Vector2 Left = new Vector2(0f, 0.5f);
        private static readonly Vector2 Right = new Vector2(1f, 0.5f);
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);

        // Jiliani's colours, or paler ones of the same kind behind words.
        private static readonly Color Ink = new Color32(0x2B, 0x2F, 0x36, 0xFF);
        private static readonly Color OnlyToRead = new Color32(0xF1, 0xE8, 0xD2, 0xFF);
        private static readonly Color GoodBack = new Color32(0xD9, 0xEC, 0xD3, 0xFF);
        private static readonly Color WarnBack = new Color32(0xFF, 0xE6, 0xA3, 0xFF);
        private static readonly Color BadBack = new Color32(0xFA, 0xCF, 0xC5, 0xFF);
        private static readonly Color LockedBack = new Color32(0xD8, 0xD2, 0xC4, 0xFF);
        private static readonly Color Yellow = new Color32(0xF0, 0xC7, 0x4A, 0xFF);
        private static readonly Color Coral = new Color32(0xF2, 0x70, 0x5B, 0xFF);
        private static readonly Color Green = new Color32(0x4E, 0x8B, 0x63, 0xFF);
        private static readonly Color DarkGreen = new Color32(0x2F, 0x6B, 0x4F, 0xFF);
        private static readonly Color Red = new Color32(0xC2, 0x3A, 0x3F, 0xFF);

        [SerializeField] private RoundedShape card;
        [SerializeField] private Text words;
        [SerializeField] private Text value;
        [Tooltip("The coloured button behind the value. Only on a card.")]
        [SerializeField] private RoundedShape pill;
        [SerializeField] private RawImage picture;
        [SerializeField] private RawImage face;
        [Tooltip("The padlock on the picture of something that opens later.")]
        [SerializeField] private RawImage padlock;
        [SerializeField] private RoundedShape meter;
        [SerializeField] private RoundedShape meterFill;

        private Button button;

        public Button Button => button != null ? button : button = GetComponent<Button>();

        /// <summary>For the tests: which picture this row shows, or null.</summary>
        public Texture Picture => picture.gameObject.activeInHierarchy ? picture.texture : null;

        /// <summary>For the tests: how full the bar is, or below 0 without one.</summary>
        public float Meter { get; private set; } = -1f;

        /// <summary>For the tests: what the colour says.</summary>
        public PhoneTone Tone { get; private set; }

        /// <param name="index">Counted from 0, from the top or from the left.</param>
        /// <param name="count">How many rows this page has. Fewer cards stand together in the middle.</param>
        public void Show(PhoneRow row, Texture drawing, bool asCard, int index, int count)
        {
            gameObject.SetActive(true);
            bool canTap = row.Tapped != null;
            bool isLocked = row.Tone == PhoneTone.Locked;
            bool hasFace = Portraits.Show(face, row.Person);
            bool hasPicture = !hasFace && drawing != null;
            picture.gameObject.SetActive(hasPicture);
            picture.texture = drawing;
            picture.color = isLocked ? new Color(1f, 1f, 1f, Pale) : Color.white;
            padlock.gameObject.SetActive(isLocked && (hasFace || hasPicture));

            Button.interactable = canTap;
            card.color = BackOf(row.Tone, canTap);
            words.text = row.Words;
            words.resizeTextForBestFit = true; // Long reviews get smaller letters.
            words.resizeTextMinSize = SmallestWords;
            words.resizeTextMaxSize = words.fontSize;
            bool hasValue = row.Value != "";
            value.text = row.Value;
            value.color = !asCard && row.Value.StartsWith("+") ? DarkGreen : !asCard && row.Value.StartsWith("-") ? Red : Ink;
            value.resizeTextForBestFit = true;
            value.resizeTextMinSize = SmallestWords;
            value.resizeTextMaxSize = value.fontSize;
            pill.gameObject.SetActive(asCard && hasValue);
            pill.color = row.Tone == PhoneTone.Ask ? Coral : canTap && !isLocked ? Yellow : Color.white; // A tap on a locked one only explains.
            Meter = row.Meter;
            Tone = row.Tone;
            meter.gameObject.SetActive(row.Meter >= 0f);
            meterFill.gameObject.SetActive(row.Meter > 0f);
            meterFill.color = row.Tone == PhoneTone.Bad ? Red : row.Tone == PhoneTone.Warn ? Coral : Green;

            if (asCard) ArrangeCard(index, Mathf.Min(count, CardsOnPage), hasValue);
            else ArrangeLine(index, hasFace || hasPicture, hasValue);
        }

        public void Hide()
        {
            Meter = -1f;
            gameObject.SetActive(false);
        }

        private static Color BackOf(PhoneTone tone, bool canTap)
        {
            switch (tone)
            {
                case PhoneTone.Good: return GoodBack;
                case PhoneTone.Warn: return WarnBack;
                case PhoneTone.Bad: return BadBack;
                case PhoneTone.Locked: return LockedBack;
                case PhoneTone.Ask: return Yellow;
                default: return canTap ? Color.white : OnlyToRead; // White can be tapped.
            }
        }

        private void ArrangeLine(int index, bool hasPicture, bool hasValue)
        {
            Place(transform, Top, new Vector2(0f, FirstLineAt - BetweenLines * index), LineSize);
            Place(picture.transform, Left, new Vector2(20f, 0f), new Vector2(100f, 100f));
            Place(face.transform, Left, new Vector2(18f, 0f), new Vector2(108f, 108f));
            Place(padlock.transform, Left, new Vector2(84f, -24f), new Vector2(52f, 52f));
            float from = hasPicture ? 144f : 24f;
            float width = LineSize.x - from - (hasValue ? 400f : 24f);
            bool hasMeter = Meter >= 0f;
            Place(words.transform, Left, new Vector2(from, hasMeter ? 10f : 0f), new Vector2(width, hasMeter ? 88f : 112f));
            words.alignment = TextAnchor.MiddleLeft;
            Place(value.transform, Right, new Vector2(-24f, 0f), new Vector2(360f, 112f));
            value.alignment = TextAnchor.MiddleRight;
            PlaceMeter(Left, new Vector2(from, -46f), new Vector2(Mathf.Min(width, 720f), 18f));
        }

        private void ArrangeCard(int index, int count, bool hasValue)
        {
            const float inside = 260f;
            bool hasMeter = Meter >= 0f;
            float across = (index - 0.5f * (count - 1)) * BetweenCards;
            Place(transform, Top, new Vector2(across, FirstLineAt), CardSize);
            Place(picture.transform, Top, new Vector2(0f, -20f), new Vector2(176f, 176f));
            Place(face.transform, Top, new Vector2(0f, -20f), new Vector2(176f, 176f));
            Place(padlock.transform, Top, new Vector2(72f, -120f), new Vector2(84f, 84f));
            float below = (hasValue ? 152f : 16f) + (hasMeter ? 40f : 0f);
            Place(words.transform, Top, new Vector2(0f, -206f), new Vector2(inside, CardSize.y - 206f - below));
            words.alignment = hasValue ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter;
            PlaceMeter(Bottom, new Vector2(0f, hasValue ? 156f : 20f), new Vector2(228f, 24f));
            Place(pill.transform, Bottom, new Vector2(0f, 16f), new Vector2(252f, 124f));
            Place(value.transform, Bottom, new Vector2(0f, 20f), new Vector2(236f, 112f));
            value.alignment = TextAnchor.MiddleCenter;
        }

        private void PlaceMeter(Vector2 anchor, Vector2 position, Vector2 size)
        {
            Place(meter.transform, anchor, position, size);
            var full = new Vector2(size.x - 2f * MeterEdge, size.y - 2f * MeterEdge);
            // Never shorter than it is high, or its round ends would turn inside out.
            Place(meterFill.transform, Left, new Vector2(MeterEdge, 0f), new Vector2(Mathf.Max(full.y, full.x * Mathf.Clamp01(Meter)), full.y));
        }

        private static void Place(Transform item, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)item;
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}

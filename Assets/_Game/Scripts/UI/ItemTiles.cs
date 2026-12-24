using HotelJuragan.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>A row of small boxes, each with a picture and a number. The colour behind it says how much is left.</summary>
    public sealed class ItemTiles : MonoBehaviour
    {
        private const float Step = 142f; // One box and the space beside it.

        [SerializeField] private RoundedShape[] backs = new RoundedShape[0];
        [SerializeField] private GameIcon[] icons = new GameIcon[0];
        [SerializeField] private Text[] numbers = new Text[0];

        [Header("Behind the pictures")]
        [SerializeField] private Color enough = new Color(0.72f, 0.87f, 0.68f);
        [SerializeField] private Color low = new Color(1f, 0.82f, 0.35f);
        [SerializeField] private Color empty = new Color(0.95f, 0.5f, 0.42f);
        [SerializeField] private Color plain = new Color(0.86f, 0.86f, 0.82f);

        private int count;

        /// <summary>Boxes that hang from the middle of the row stay around it. Others start at the left.</summary>
        private bool IsCentred => backs.Length > 0 && backs[0].rectTransform.anchorMin.x > 0f;

        public void Clear() => count = 0;

        public void Add(Symbol symbol, int amount, SupplyLevel level) => Add(symbol, amount, level == SupplyLevel.Empty ? empty : level == SupplyLevel.Low ? low : enough);

        /// <summary>For something that can't run out.</summary>
        public void Add(Symbol symbol, int amount) => Add(symbol, amount, plain);

        private void Add(Symbol symbol, int amount, Color colour)
        {
            if (count >= backs.Length) return;
            backs[count].color = colour;
            icons[count].Show(symbol);
            numbers[count].text = amount.ToString();
            count++;
        }

        /// <summary>Puts the boxes in their places, after the last one was added.</summary>
        public void Show()
        {
            float first = IsCentred ? -0.5f * Step * (count - 1) : 0f;
            for (int i = 0; i < backs.Length; i++)
            {
                backs[i].gameObject.SetActive(i < count);
                RectTransform place = backs[i].rectTransform;
                place.anchoredPosition = new Vector2(first + i * Step, place.anchoredPosition.y);
            }
            gameObject.SetActive(count > 0);
        }
    }
}

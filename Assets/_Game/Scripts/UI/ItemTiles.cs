using System;
using HotelJuragan.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>A row of small boxes, each with a picture and a number. The colour behind it says how much is left.</summary>
    public sealed class ItemTiles : MonoBehaviour
    {
        private const float Step = 142f; // One box and the space beside it.
        private const float StepUp = 120f;

        [SerializeField] private RoundedShape[] backs = new RoundedShape[0];
        [SerializeField] private GameIcon[] icons = new GameIcon[0];
        [SerializeField] private Text[] numbers = new Text[0];

        [Tooltip("0 puts all boxes in one row. Otherwise they stand on top of each other, this many in one column.")]
        [SerializeField] private int perColumn;

        [Header("Behind the pictures")]
        [SerializeField] private Color enough = new Color(0.72f, 0.87f, 0.68f);
        [SerializeField] private Color low = new Color(1f, 0.82f, 0.35f);
        [SerializeField] private Color empty = new Color(0.95f, 0.5f, 0.42f);
        [SerializeField] private Color plain = new Color(0.86f, 0.86f, 0.82f);

        /// <summary>The player tapped one of the boxes, counted from 0. Only boxes with a button can be tapped.</summary>
        public event Action<int> Tapped;

        private int count;

        private void Awake()
        {
            for (int i = 0; i < backs.Length; i++)
            {
                int index = i; // Each button needs its own copy of the number.
                var button = backs[i].GetComponent<Button>();
                if (button == null) continue;
                backs[i].raycastTarget = true;
                button.onClick.AddListener(() => Tapped?.Invoke(index));
            }
        }

        // Where the boxes hang in the row: 0 at the left, 0.5 around the middle, 1 at the right.
        private float Side => backs.Length > 0 ? backs[0].rectTransform.anchorMin.x : 0f;

        public void Clear() => count = 0;

        public void Add(Symbol symbol, int amount, SupplyLevel level) => Add(symbol, amount, ColourOf(level));

        /// <summary>For something that can't run out.</summary>
        public void Add(Symbol symbol, int amount) => Add(symbol, amount, plain);

        /// <summary>The colour behind a picture of which there is this much left.</summary>
        public Color ColourOf(SupplyLevel level) => level == SupplyLevel.Empty ? empty : level == SupplyLevel.Low ? low : enough;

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
            float first = -Side * Step * (count - 1);
            for (int i = 0; i < backs.Length; i++)
            {
                backs[i].gameObject.SetActive(i < count);
                RectTransform place = backs[i].rectTransform;
                place.anchoredPosition = perColumn > 0
                    ? new Vector2(i / perColumn * Step, (i % perColumn - perColumn + 1) * StepUp) // The first one at the bottom.
                    : new Vector2(first + i * Step, place.anchoredPosition.y);
            }
            gameObject.SetActive(count > 0);
        }
    }
}

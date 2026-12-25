using HotelJuragan.Core;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>A list of things, each with a picture, its name and how many there are. The colour behind it says how much is left.</summary>
    public sealed class ItemTiles : MonoBehaviour
    {
        private const float Gap = 10f;
        private const float AfterWords = 20f;

        [SerializeField] private RoundedShape[] backs = new RoundedShape[0];
        [SerializeField] private GameIcon[] icons = new GameIcon[0];
        [SerializeField] private Text[] names = new Text[0];
        [SerializeField] private Text[] amounts = new Text[0];

        [Tooltip("0 or 1 puts everything below each other.")]
        [SerializeField] private int columns;

        [Header("Behind the words")]
        [SerializeField] private Color enough = new Color(0.72f, 0.87f, 0.68f);
        [SerializeField] private Color low = new Color(1f, 0.82f, 0.35f);
        [SerializeField] private Color empty = new Color(0.95f, 0.5f, 0.42f);
        [SerializeField] private Color plain = new Color(0.86f, 0.86f, 0.82f);

        private int count;

        /// <summary>How many things the list has room for.</summary>
        public int Space => backs.Length;

        public int Count => count;

        /// <summary>The height of the rows that are shown.</summary>
        public float Height
        {
            get
            {
                int rows = (count + Columns - 1) / Columns;
                return rows == 0 ? 0f : rows * Step.y - Gap;
            }
        }

        private int Columns => Mathf.Max(1, columns);

        private Vector2 Step => backs[0].rectTransform.sizeDelta + new Vector2(Gap, Gap);

        public void Clear() => count = 0;

        public void Add(Symbol symbol, string name, string amount, SupplyLevel level) =>
            Add(symbol, name, amount, level == SupplyLevel.Empty ? empty : level == SupplyLevel.Low ? low : enough);

        /// <summary>For something that can't run out.</summary>
        public void Add(Symbol symbol, string name, string amount = "") => Add(symbol, name, amount, plain);

        private void Add(Symbol symbol, string name, string amount, Color colour)
        {
            if (count >= backs.Length) return;
            backs[count].color = colour;
            icons[count].Show(symbol);
            names[count].text = name;
            amounts[count].text = amount;
            count++;
        }

        /// <summary>Puts everything in its place, after the last one was added.</summary>
        public void Show()
        {
            for (int i = 0; i < backs.Length; i++)
            {
                backs[i].gameObject.SetActive(i < count);
                backs[i].rectTransform.anchoredPosition = new Vector2(i % Columns * Step.x, -(i / Columns) * Step.y);
            }
        }

        /// <summary>Makes all rows as wide as the longest words need, for a list without amounts. Returns that width.</summary>
        public float FitWords()
        {
            float widest = 0f;
            for (int i = 0; i < count; i++) widest = Mathf.Max(widest, names[i].rectTransform.anchoredPosition.x + names[i].preferredWidth + AfterWords);
            foreach (RoundedShape back in backs) back.rectTransform.sizeDelta = new Vector2(widest, back.rectTransform.sizeDelta.y);
            return widest;
        }
    }
}

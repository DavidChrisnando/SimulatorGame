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
        private const float PopScale = 1.15f;
        private const float PopSeconds = 0.22f;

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
        private float[] popStarts; // When each row began to pop. 0 while it lies still.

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
            if (icons[count].Kind != symbol) EndPop(count); // The row shows something else now.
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
                if (i >= count) EndPop(i);
                Place(i);
            }
        }

        /// <summary>Lets a row that was added swell for a moment, because something new is in it.</summary>
        public void Pop(int row)
        {
            if (row < 0 || row >= backs.Length) return;
            if (popStarts == null) popStarts = new float[backs.Length];
            // The clock of the game may stand still, so this counts real time.
            popStarts[row] = Mathf.Max(Time.unscaledTime, 0.001f);
            enabled = true;
            Place(row);
        }

        private void Update()
        {
            bool isMoving = false;
            for (int i = 0; popStarts != null && i < popStarts.Length; i++)
            {
                if (popStarts[i] == 0f) continue;
                if (Time.unscaledTime - popStarts[i] >= PopSeconds) EndPop(i);
                else
                {
                    Place(i);
                    isMoving = true;
                }
            }
            if (!isMoving) enabled = false; // Nothing to do until the next pop.
        }

        private void OnDisable()
        {
            for (int i = 0; popStarts != null && i < popStarts.Length; i++) EndPop(i);
        }

        private void EndPop(int row)
        {
            if (popStarts == null || popStarts[row] == 0f) return;
            popStarts[row] = 0f;
            Place(row);
        }

        /// <summary>Puts a row in its place with its size. It swells around its middle, although it hangs from its corner.</summary>
        private void Place(int row)
        {
            if (backs[row] == null) return; // While the scene closes.
            float scale = 1f;
            if (popStarts != null && popStarts[row] != 0f)
            {
                scale = Mathf.SmoothStep(PopScale, 1f, (Time.unscaledTime - popStarts[row]) / PopSeconds);
            }
            RectTransform back = backs[row].rectTransform;
            back.localScale = new Vector3(scale, scale, 1f);
            var home = new Vector2(row % Columns * Step.x, -(row / Columns) * Step.y);
            back.anchoredPosition = home - back.rect.center * (scale - 1f);
        }

        /// <summary>Makes all rows as wide as the longest words need, for a list without amounts. Returns that width.</summary>
        public float FitWords()
        {
            float widest = 0f;
            for (int i = 0; i < count; i++) widest = Mathf.Max(widest, names[i].rectTransform.anchoredPosition.x + names[i].preferredWidth + AfterWords);
            for (int i = 0; i < backs.Length; i++)
            {
                backs[i].rectTransform.sizeDelta = new Vector2(widest, backs[i].rectTransform.sizeDelta.y);
                Place(i); // The middle of the row moved with its width.
            }
            return widest;
        }
    }
}

using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// Lets the amount of money on the main screen count up or down when it changes, a little larger and in green or red.
    /// GameScreen writes the new amount and fits the card to it. This only shows the way there.
    /// </summary>
    [DefaultExecutionOrder(100)] // After GameScreen, which may write the final amount again in the same frame.
    public sealed class MoneyCounter : MonoBehaviour
    {
        private const float Seconds = 0.5f;
        private const float SecondsPerNumber = 0.04f; // Every new number is a new text, so not in every frame.
        private const float Swell = 0.07f; // The card has room for this.

        private static readonly Color MoreColour = new Color(0.12f, 0.42f, 0.22f); // The same as in DayRecap, dark enough for the cream card.
        private static readonly Color LessColour = new Color(0.7f, 0.18f, 0.12f);

        [SerializeField] private HotelDirector director;
        [SerializeField] private Text words;

        private HotelGame game;
        private long from, shown, target;
        private string shownWords;
        private Color usualColour;
        private Vector3 usualSize;
        private float age, nextNumberAt;
        private bool isCounting;

        private void Start()
        {
            enabled = false; // Nothing to do until the money changes.
            if (words == null) return; // Someone deleted it.
            game = director.Game;
            shown = target = game.Wallet.Balance;
            usualColour = words.color;
            usualSize = words.transform.localScale;
            game.Changed += Notice;
        }

        private void OnDestroy()
        {
            if (game != null) game.Changed -= Notice;
        }

        private void OnDisable()
        {
            if (isCounting) Finish();
        }

        private void Notice()
        {
            long balance = game.Wallet.Balance;
            if (balance == target || words == null) return;
            from = shown;
            target = balance;
            // The card already fits the new amount, so a longer one from before would stick out.
            if (target >= 0 && from > target) from = System.Math.Min(from, LargestAsLongAs(target));
            age = nextNumberAt = 0f;
            isCounting = enabled = true;
        }

        private static long LargestAsLongAs(long amount)
        {
            long largest = 9;
            while (largest < amount) largest = largest * 10 + 9;
            return largest;
        }

        private void LateUpdate()
        {
            if (!isCounting) return;
            if (words == null || age >= Seconds)
            {
                enabled = false; // This also finishes.
                return;
            }
            float part = age / Seconds;
            if (age >= nextNumberAt)
            {
                nextNumberAt = age + SecondsPerNumber;
                float left = 1f - part;
                shown = target - (long)((target - from) * (double)(left * left * left)); // Fast at first.
                shownWords = Rupiah.Format(shown);
                words.color = Color.Lerp(target > from ? MoreColour : LessColour, usualColour, part * part * part);
            }
            words.text = shownWords;
            words.transform.localScale = usualSize * (1f + Swell * Mathf.Sin(part * Mathf.PI));
            age += Mathf.Min(Time.unscaledDeltaTime, SoftOpen.LongestStep);
        }

        private void Finish()
        {
            isCounting = false;
            shown = target;
            if (words == null) return; // While the scene closes.
            words.text = Rupiah.Format(target);
            words.color = usualColour;
            words.transform.localScale = usualSize;
        }
    }
}

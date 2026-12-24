using System;
using System.Linq;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>One answer in a ChoicePanel.</summary>
    public readonly struct Choice
    {
        public readonly string Label;
        public readonly Action Chosen;
        public readonly bool Enabled;

        public Choice(string label, Action chosen, bool enabled = true)
        {
            Label = label;
            Chosen = chosen;
            Enabled = enabled;
        }
    }

    /// <summary>The panel for conversations and offers: a title, some words and up to nine answers, in rows of four.</summary>
    public sealed class ChoicePanel : MonoBehaviour
    {
        /// <summary>How many answers fit: eight rooms and one more.</summary>
        public const int MostChoices = 9;

        private const int WideButtons = 3;
        private const int ButtonsInRow = 4;
        private const float RowHeight = 140f;

        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text title;
        [SerializeField] private Text body;
        [SerializeField] private Button[] buttons;

        private Choice[] choices = new Choice[0];
        private float usualHeight;
        private float lowestRow;

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i; // Each button needs its own copy of the number.
                buttons[i].onClick.AddListener(() => Choose(index));
                ButtonLook.GiveWordsRoom(buttons[i]);
            }
            usualHeight = ((RectTransform)panel.transform).sizeDelta.y;
            lowestRow = ((RectTransform)buttons[0].transform).anchoredPosition.y;
            body.resizeTextForBestFit = true; // Three lines get smaller letters, instead of losing the last line.
            body.resizeTextMaxSize = body.fontSize;
            SetOpen(false);
        }

        public void Show(string newTitle, string newBody, params Choice[] newChoices)
        {
            choices = newChoices;
            title.text = newTitle;
            body.text = newBody;
            // Two lines on a button need its full width, so a fourth one then starts a new row.
            PlaceButtons(newChoices.Length, newChoices.Length > WideButtons && !newChoices.Any(choice => choice.Label.Contains("\n")));
            for (int i = 0; i < buttons.Length; i++)
            {
                bool used = i < choices.Length;
                buttons[i].gameObject.SetActive(used);
                if (!used) continue;
                buttons[i].GetComponentInChildren<Text>(true).text = choices[i].Label;
                ButtonLook.SetUsable(buttons[i], choices[i].Enabled);
            }
            SetOpen(true);
        }

        /// <summary>Picks an answer. The panel closes, unless the answer opens it again with something new.</summary>
        public void Choose(int index)
        {
            if (!IsOpen || index >= choices.Length || !choices[index].Enabled) return;
            Action chosen = choices[index].Chosen;
            SetOpen(false);
            chosen?.Invoke();
        }

        /// <summary>Three answers have room for wide buttons. More make all of them narrower, and a fifth one starts a second row in a higher panel.</summary>
        private void PlaceButtons(int count, bool narrow)
        {
            float width = narrow ? 385f : 500f;
            float step = narrow ? 396f : 530f;
            int inRow = narrow ? ButtonsInRow : WideButtons;
            int rows = Mathf.Max(1, (count + inRow - 1) / inRow);
            var frame = (RectTransform)panel.transform;
            frame.sizeDelta = new Vector2(frame.sizeDelta.x, usualHeight + (rows - 1) * RowHeight);
            for (int i = 0; i < buttons.Length; i++)
            {
                var place = (RectTransform)buttons[i].transform;
                place.sizeDelta = new Vector2(width, place.sizeDelta.y);
                place.anchoredPosition = new Vector2((i % inRow - (inRow - 1) * 0.5f) * step, lowestRow + (rows - 1 - i / inRow) * RowHeight);
            }
        }

        private void SetOpen(bool open)
        {
            panel.SetActive(open);
            owner.SetBlocked(this, open);
        }
    }
}

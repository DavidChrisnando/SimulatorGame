using System;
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

    /// <summary>The panel for conversations and offers: a title, some words and up to four answers.</summary>
    public sealed class ChoicePanel : MonoBehaviour
    {
        private const int WideButtons = 3;

        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text title;
        [SerializeField] private Text body;
        [SerializeField] private Button[] buttons;

        private Choice[] choices = new Choice[0];

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i; // Each button needs its own copy of the number.
                buttons[i].onClick.AddListener(() => Choose(index));
            }
            body.resizeTextForBestFit = true; // Three lines get smaller letters, instead of losing the last line.
            body.resizeTextMaxSize = body.fontSize;
            SetOpen(false);
        }

        public void Show(string newTitle, string newBody, params Choice[] newChoices)
        {
            choices = newChoices;
            title.text = newTitle;
            body.text = newBody;
            PlaceButtons(newChoices.Length);
            for (int i = 0; i < buttons.Length; i++)
            {
                bool used = i < choices.Length;
                buttons[i].gameObject.SetActive(used);
                if (!used) continue;
                buttons[i].GetComponentInChildren<Text>(true).text = choices[i].Label;
                buttons[i].interactable = choices[i].Enabled;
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

        /// <summary>Three answers have room for wide buttons. A fourth one makes all of them narrower.</summary>
        private void PlaceButtons(int count)
        {
            bool narrow = count > WideButtons;
            float width = narrow ? 385f : 500f;
            float step = narrow ? 396f : 530f;
            for (int i = 0; i < buttons.Length; i++)
            {
                var place = (RectTransform)buttons[i].transform;
                place.sizeDelta = new Vector2(width, place.sizeDelta.y);
                place.anchoredPosition = new Vector2((i - ((narrow ? buttons.Length : WideButtons) - 1) * 0.5f) * step, place.anchoredPosition.y);
            }
        }

        private void SetOpen(bool open)
        {
            panel.SetActive(open);
            owner.SetBlocked(this, open);
        }
    }
}

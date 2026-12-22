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

    /// <summary>The panel for conversations and offers: a title, some words and up to three answers.</summary>
    public sealed class ChoicePanel : MonoBehaviour
    {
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

        private void SetOpen(bool open)
        {
            panel.SetActive(open);
            owner.SetBlocked(this, open);
        }
    }
}

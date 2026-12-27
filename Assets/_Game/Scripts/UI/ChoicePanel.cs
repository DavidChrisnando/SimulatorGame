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

    /// <summary>
    /// The panel for conversations and offers: a title and up to nine answers at the right, near the thumb. What a person says
    /// stands in a speech bubble at the left, and an offer without a person has its words in the panel.
    /// </summary>
    public sealed class ChoicePanel : MonoBehaviour
    {
        /// <summary>How many answers fit: eight rooms and one more.</summary>
        public const int MostChoices = 9;

        private const int MostInOneColumn = 4;
        private const float Margin = 24f;
        private const float Gap = 12f;
        private const float TitleHeight = 60f;
        private const float OneColumnWidth = 572f;
        private const float TwoColumnsWidth = 374f;
        private const float FreeNextToPanel = 90f; // Left of the bubble, for the portrait, and between the bubble and the panel.
        private const float WidestBubble = 1090f;
        private const float WordsStart = 124f; // Right of the portrait.
        private const float TagTop = 20f;
        private const float RoomForCross = 56f; // The cross lies over the corner of the panel.

        private static readonly Color PointedAnswer = new Color32(0xF2, 0x70, 0x5B, 0xFF); // Koral Juragan

        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text title;
        [SerializeField] private Text body;
        [SerializeField] private Button[] buttons;
        [Tooltip("The cross at the corner, which closes the panel without an answer.")]
        [SerializeField] private Button cancelButton;
        [SerializeField] private RectTransform bubble;
        [SerializeField] private RectTransform speakerTag;
        [SerializeField] private Text speaker;
        [Tooltip("The face of the person who speaks. Someone without a picture gets the icon.")]
        [SerializeField] private RawImage face;
        [SerializeField] private GameObject faceIcon;
        [SerializeField] private Text spoken;

        private const float DoubleTapSeconds = 0.35f;

        private Choice[] choices = new Choice[0];
        private Action cancelled;
        private float openedAt;
        private int pointed = -1; // The answer under the mouse or the finger, or -1.

        public bool IsOpen => panel.activeSelf;

        private void Awake()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                int index = i; // Each button needs its own copy of the number.
                buttons[i].onClick.AddListener(() => Tap(index));
                ButtonLook.GiveWordsRoom(buttons[i]);
                buttons[i].gameObject.AddComponent<ChoiceButton>().Pointed = isOn => Point(index, isOn);
            }
            if (cancelButton != null) cancelButton.onClick.AddListener(Cancel);
            SetOpen(false, false);
        }

        private void Update()
        {
            if (IsOpen && BackKey.WasPressed) Cancel();
        }

        /// <summary>An offer without a person, such as what can be added to a room.</summary>
        public void Show(string newTitle, string newBody, params Choice[] newChoices) => Open(newTitle, newBody, false, newChoices);

        /// <summary>Someone says something, and the player answers.</summary>
        public void Talk(string name, Portrait person, string words, string newTitle, params Choice[] newChoices)
        {
            bool hasFace = Portraits.Show(face, person);
            if (faceIcon != null) faceIcon.SetActive(!hasFace);
            speaker.text = name;
            spoken.text = words;
            Open(newTitle, "", true, newChoices);
        }

        private void Open(string newTitle, string newBody, bool isTalk, Choice[] newChoices)
        {
            choices = newChoices;
            cancelled = null;
            openedAt = Time.unscaledTime;
            title.text = newTitle;
            body.text = newBody;
            SetOpen(true, isTalk); // Hidden words can't be measured.
            if (cancelButton != null) cancelButton.gameObject.SetActive(!OnlyCloses);
            float width = PlaceAnswers();
            if (isTalk) PlaceBubble(width);

            pointed = -1;
            for (int i = 0; i < buttons.Length; i++)
            {
                bool used = i < choices.Length;
                buttons[i].gameObject.SetActive(used);
                if (!used) continue;
                buttons[i].GetComponentInChildren<Text>(true).text = choices[i].Label;
                buttons[i].interactable = choices[i].Enabled;
                Paint(i);
            }
        }

        /// <summary>Only the answer that the player is about to choose has the strong colour.</summary>
        private void Point(int index, bool isOn)
        {
            if (isOn ? pointed == index : pointed != index) return;
            int before = pointed;
            pointed = isOn ? index : -1;
            Paint(before);
            Paint(pointed);
        }

        private void Paint(int index)
        {
            if (index < 0 || index >= choices.Length) return;
            buttons[index].targetGraphic.color = !choices[index].Enabled ? ButtonLook.UnusableCard : index == pointed ? PointedAnswer : Color.white;
        }

        /// <summary>The answers can lie where the finger just pressed the action button, so the second half of a double tap doesn't count.</summary>
        private void Tap(int index)
        {
            if (Time.unscaledTime - openedAt >= DoubleTapSeconds) Choose(index);
        }

        /// <summary>Picks an answer. The panel closes, unless the answer opens it again with something new.</summary>
        public void Choose(int index)
        {
            if (!IsOpen || index >= choices.Length || !choices[index].Enabled) return;
            Action chosen = choices[index].Chosen;
            SetOpen(false, false);
            chosen?.Invoke();
        }

        /// <summary>The one answer does nothing but close the panel, such as "Oke". A cross beside it would say the same.</summary>
        private bool OnlyCloses => choices.Length == 1 && choices[0].Chosen == null;

        /// <summary>What else has to happen if the player closes the panel that opened last without an answer.</summary>
        public void WhenCancelled(Action action) => cancelled = action;

        /// <summary>
        /// Closes the panel without an answer. Nothing is decided then: a guest keeps waiting at the table and a neighbour at their
        /// place, and the player can talk to them again.
        /// </summary>
        public void Cancel()
        {
            if (!IsOpen) return;
            Action action = cancelled;
            SetOpen(false, false);
            action?.Invoke();
        }

        /// <summary>Up to four answers stand below each other, and more get two columns. The panel is as high as they need. Returns its width.</summary>
        private float PlaceAnswers()
        {
            int columns = choices.Length > MostInOneColumn ? 2 : 1;
            float answer = columns == 1 ? OneColumnWidth : TwoColumnsWidth;
            float inside = columns * answer + (columns - 1) * Gap;
            float top = Margin + TitleHeight + Gap;
            title.rectTransform.sizeDelta = new Vector2(inside - (cancelButton != null && !OnlyCloses ? RoomForCross : 0f), TitleHeight);
            body.gameObject.SetActive(body.text != "");
            if (body.text != "")
            {
                body.rectTransform.sizeDelta = new Vector2(inside, 0f);
                body.rectTransform.sizeDelta = new Vector2(inside, body.preferredHeight);
                body.rectTransform.anchoredPosition = new Vector2(Margin, -top);
                top += body.preferredHeight + Gap;
            }
            float height = ((RectTransform)buttons[0].transform).sizeDelta.y;
            for (int i = 0; i < buttons.Length; i++)
            {
                var place = (RectTransform)buttons[i].transform;
                place.sizeDelta = new Vector2(answer, height);
                place.anchoredPosition = new Vector2(Margin + i % columns * (answer + Gap), -top - i / columns * (height + Gap));
            }
            int rows = (choices.Length + columns - 1) / columns;
            var frame = (RectTransform)panel.transform;
            frame.sizeDelta = new Vector2(inside + 2f * Margin, top + rows * (height + Gap) - Gap + Margin);
            return frame.sizeDelta.x - frame.anchoredPosition.x;
        }

        /// <summary>The bubble is as wide and as high as its words, and never reaches the panel.</summary>
        private void PlaceBubble(float panelWidth)
        {
            float free = ((RectTransform)bubble.parent).rect.width - panelWidth - FreeNextToPanel - Margin;
            float tag = speaker.preferredWidth + 36f;
            float width = Mathf.Min(Mathf.Max(spoken.preferredWidth, tag) + WordsStart + Margin, Mathf.Min(free, WidestBubble));
            RectTransform words = spoken.rectTransform;
            words.sizeDelta = new Vector2(width - WordsStart - Margin, 0f);
            float height = spoken.preferredHeight;
            words.sizeDelta = new Vector2(words.sizeDelta.x, height);
            speakerTag.sizeDelta = new Vector2(tag, speakerTag.sizeDelta.y);
            words.anchoredPosition = new Vector2(WordsStart, -TagTop - speakerTag.sizeDelta.y - 6f);
            bubble.sizeDelta = new Vector2(width, -words.anchoredPosition.y + height + 14f);
        }

        private void SetOpen(bool open, bool isTalk)
        {
            panel.SetActive(open);
            bubble.gameObject.SetActive(open && isTalk);
            owner.SetBlocked(this, open);
        }
    }
}

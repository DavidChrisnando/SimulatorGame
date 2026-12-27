using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// What the mini-games share: a few pieces that belong in places. The player drags a piece to its place, or taps the
    /// piece and then the place. There is no time limit, a mistake costs nothing, and the usual way of working is always
    /// one button away. The clock stands still meanwhile, and nothing changes in the hotel until every piece is in place.
    /// </summary>
    public abstract class MatchScreen : MonoBehaviour
    {
        private const float CloseEnough = 90f;
        private const float SecondsToAdmire = 0.7f;

        [SerializeField] protected HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] protected OwnerInteractor interactor;
        [Tooltip("Shown where the work is, above the normal button.")]
        [SerializeField] private Button openButton;
        [SerializeField] private GameObject panel;
        [SerializeField] protected Text title;
        [SerializeField] protected Text hint;
        [FormerlySerializedAs("corners")]
        [SerializeField] protected RectTransform[] pieces;
        [SerializeField] protected Button[] places;
        [SerializeField] private Button normalButton;
        [SerializeField] private Button quickButton;
        [Tooltip("The cross at the corner. It closes this without doing the work.")]
        [SerializeField] private Button cancelButton;

        private Vector2[] starts;
        private bool[] inPlace;
        private int chosen = -1;
        private float closeAt = -1f;

        public bool IsOpen => panel.activeSelf;

        /// <summary>True while the owner stands where this work can be done now.</summary>
        protected abstract bool IsWorkHere { get; }
        protected abstract bool CanFinishQuickly { get; }
        protected abstract string OpenWords { get; }

        /// <summary>The number of the place where a piece belongs.</summary>
        public abstract int PlaceFor(int piece);

        /// <summary>Fills in the words before the panel opens.</summary>
        protected abstract void Prepare();

        /// <summary>Every piece is in place.</summary>
        protected abstract void Complete();
        protected abstract void DoNormally();

        /// <summary>The words on the button that closes this without finishing.</summary>
        protected virtual string NormalWords => director.Texts.Get("game.normal");

        /// <summary>False if the normal action button opens this, so it needs no button of its own.</summary>
        protected virtual bool HasOpenButton => true;

        /// <summary>Where a piece ends up exactly.</summary>
        protected virtual Vector2 TargetOf(int piece) => ((RectTransform)places[PlaceFor(piece)].transform).anchoredPosition;

        protected virtual bool IsCloseEnough(int piece) => Vector2.Distance(pieces[piece].anchoredPosition, TargetOf(piece)) <= CloseEnough;
        protected virtual void AfterMoving() { }

        /// <summary>True if a piece dropped in the wrong place goes back to where it started, so it can't cover a place.</summary>
        protected virtual bool ReturnsWhenWrong => false;

        private void Awake()
        {
            starts = new Vector2[pieces.Length];
            inPlace = new bool[pieces.Length];
            for (int i = 0; i < pieces.Length; i++) starts[i] = pieces[i].anchoredPosition;
            for (int i = 0; i < places.Length; i++)
            {
                int index = i; // Each button needs its own copy of the number.
                places[i].onClick.AddListener(() => TapPlace(index));
            }
            openButton.onClick.AddListener(Open);
            normalButton.onClick.AddListener(WorkNormally);
            quickButton.onClick.AddListener(FinishQuickly);
            if (cancelButton != null) cancelButton.onClick.AddListener(Cancel);
            panel.SetActive(false);
        }

        private void Start()
        {
            SetWords(openButton, OpenWords);
            SetWords(normalButton, NormalWords);
            SetWords(quickButton, director.Texts.Get("game.quick"));
        }

        private void Update()
        {
            openButton.gameObject.SetActive(HasOpenButton && owner.ControlsEnabled && !interactor.IsBusy && IsWorkHere);
            if (closeAt >= 0f && Time.time >= closeAt) Close();
            if (IsOpen && BackKey.WasPressed) Cancel();
        }

        public void Open()
        {
            if (IsOpen || !owner.ControlsEnabled || !IsWorkHere) return;
            closeAt = -1f;
            Prepare();
            for (int i = 0; i < pieces.Length; i++)
            {
                inPlace[i] = false;
                CatchTaps(i, true);
                MovePiece(i, starts[i]);
            }
            Choose(-1);
            normalButton.gameObject.SetActive(true);
            quickButton.gameObject.SetActive(CanFinishQuickly);
            if (cancelButton != null) cancelButton.gameObject.SetActive(true);
            panel.SetActive(true);
            owner.SetBlocked(this, true);
        }

        public void MovePiece(int index, Vector2 position)
        {
            if (inPlace[index]) return;
            pieces[index].anchoredPosition = position;
            AfterMoving();
        }

        /// <summary>The player let go. Missing the place costs nothing: the player can try again.</summary>
        public void DropPiece(int index)
        {
            if (IsCloseEnough(index)) PutInPlace(index);
            else if (ReturnsWhenWrong) MovePiece(index, starts[index]);
        }

        public void TapPiece(int index)
        {
            if (!inPlace[index]) Choose(index);
        }

        public void TapPlace(int index)
        {
            if (chosen >= 0 && PlaceFor(chosen) == index) PutInPlace(chosen);
        }

        /// <summary>Closes this and does the work the usual way.</summary>
        public void WorkNormally()
        {
            if (!IsOpen || closeAt >= 0f) return;
            Close();
            DoNormally();
        }

        /// <summary>Closes this and leaves the work for later.</summary>
        public void Cancel()
        {
            if (IsOpen && closeAt < 0f) Close();
        }

        public void FinishQuickly()
        {
            if (!CanFinishQuickly) return;
            for (int i = 0; i < pieces.Length; i++) PutInPlace(i);
        }

        private void PutInPlace(int index)
        {
            if (!IsOpen || inPlace[index]) return;
            MovePiece(index, TargetOf(index));
            inPlace[index] = true;
            CatchTaps(index, false);
            Choose(-1);
            if (System.Array.IndexOf(inPlace, false) >= 0) return;

            Complete();
            normalButton.gameObject.SetActive(false);
            if (cancelButton != null) cancelButton.gameObject.SetActive(false);
            quickButton.gameObject.SetActive(false);
            closeAt = Time.time + SecondsToAdmire;
        }

        // A piece in its place lets taps through to the place below it.
        private void CatchTaps(int index, bool value) => pieces[index].GetComponent<Graphic>().raycastTarget = value;

        // The chosen piece is drawn larger, so it doesn't depend on seeing colours.
        private void Choose(int index)
        {
            chosen = index;
            for (int i = 0; i < pieces.Length; i++) pieces[i].localScale = Vector3.one * (i == index ? 1.3f : 1f);
        }

        private void Close()
        {
            closeAt = -1f;
            panel.SetActive(false);
            owner.SetBlocked(this, false);
        }

        /// <summary>Puts the numbers in a random order.</summary>
        protected static void Shuffle(int[] numbers)
        {
            for (int i = numbers.Length - 1; i > 0; i--)
            {
                int other = Random.Range(0, i + 1);
                (numbers[i], numbers[other]) = (numbers[other], numbers[i]);
            }
        }

        /// <summary>The colour of a piece or a place. Its card shows it, because the object itself only receives the taps.</summary>
        protected static void Paint(Component holder, Color colour) => holder.GetComponentInChildren<RoundedShape>(true).color = colour;

        protected static void SetWords(Component holder, string words) => holder.GetComponentInChildren<Text>(true).text = words;
    }
}

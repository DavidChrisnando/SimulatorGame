using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// "Seprai rapi": an optional way to clean a room by pulling two corners of the sheet into place.
    /// The clock stands still meanwhile, so the room is ready sooner. Nothing changes until both corners
    /// are in place, so closing the game halfway leaves the room dirty.
    /// </summary>
    public sealed class TidySheetScreen : MonoBehaviour
    {
        private const float CloseEnough = 90f;
        private const float SecondsToAdmire = 0.7f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private OwnerInteractor interactor;
        [Tooltip("Shown at the door of a dirty room, above the normal button.")]
        [SerializeField] private Button openButton;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text title;
        [SerializeField] private Text hint;
        [SerializeField] private SheetShape sheet;
        [Tooltip("The upper corner first, then the lower one. The places have the same order.")]
        [SerializeField] private RectTransform[] corners;
        [SerializeField] private Button[] places;
        [SerializeField] private Button normalButton;
        [SerializeField] private Button quickButton;

        private readonly Vector2[] starts = new Vector2[2];
        private readonly bool[] inPlace = new bool[2];
        private Room room;
        private int chosen = -1;
        private float closeAt = -1f;

        public bool IsOpen => panel.activeSelf;

        private Room RoomAtDoor => owner.ControlsEnabled && interactor.Current is RoomSpot spot ? spot.RoomToTidy : null;

        private void Awake()
        {
            for (int i = 0; i < corners.Length; i++)
            {
                int index = i; // Each button needs its own copy of the number.
                starts[i] = corners[i].anchoredPosition;
                places[i].onClick.AddListener(() => TapPlace(index));
            }
            openButton.onClick.AddListener(Open);
            normalButton.onClick.AddListener(WorkNormally);
            quickButton.onClick.AddListener(FinishQuickly);
            panel.SetActive(false);
        }

        private void Start()
        {
            GameTexts texts = director.Texts;
            for (int i = 0; i < places.Length; i++) SetWords(places[i], (i + 1).ToString());
            SetWords(openButton, texts.Get("sheet.open"));
            SetWords(normalButton, texts.Get("sheet.normal"));
            SetWords(quickButton, texts.Get("sheet.quick"));
        }

        private void Update()
        {
            openButton.gameObject.SetActive(RoomAtDoor != null && interactor.HoldProgress <= 0f);
            if (closeAt >= 0f && Time.time >= closeAt) Close();
        }

        public void Open()
        {
            Room dirty = RoomAtDoor;
            if (IsOpen || dirty == null) return;
            room = dirty;
            closeAt = -1f;
            title.text = director.Texts.Get("sheet.title", room.Number);
            hint.text = director.Texts.Get("sheet.hint");
            for (int i = 0; i < corners.Length; i++)
            {
                inPlace[i] = false;
                MoveCorner(i, starts[i]);
            }
            Choose(-1);
            normalButton.gameObject.SetActive(true);
            quickButton.gameObject.SetActive(director.Game.CanFinishSheetQuickly);
            panel.SetActive(true);
            owner.SetBlocked(this, true);
        }

        public void MoveCorner(int index, Vector2 position)
        {
            if (inPlace[index]) return;
            corners[index].anchoredPosition = position;
            sheet.SetCorners(corners[0].anchoredPosition, corners[1].anchoredPosition);
        }

        /// <summary>The player let go. Missing the place costs nothing: the corner stays there to try again.</summary>
        public void DropCorner(int index)
        {
            if (Vector2.Distance(corners[index].anchoredPosition, PlaceOf(index)) <= CloseEnough) PutInPlace(index);
        }

        public void TapCorner(int index)
        {
            if (!inPlace[index]) Choose(index);
        }

        public void TapPlace(int index)
        {
            if (chosen == index) PutInPlace(index);
        }

        /// <summary>Closes this and cleans the usual way, without needing to hold the button.</summary>
        public void WorkNormally()
        {
            if (!IsOpen || closeAt >= 0f) return;
            Close();
            interactor.HoldByItself();
        }

        public void FinishQuickly()
        {
            if (!director.Game.CanFinishSheetQuickly) return;
            for (int i = 0; i < corners.Length; i++) PutInPlace(i);
        }

        private Vector2 PlaceOf(int index) => ((RectTransform)places[index].transform).anchoredPosition;

        private void PutInPlace(int index)
        {
            if (!IsOpen || inPlace[index]) return;
            MoveCorner(index, PlaceOf(index));
            inPlace[index] = true;
            Choose(-1);
            if (!inPlace[0] || !inPlace[1]) return;

            director.Game.TidySheet(room);
            sheet.CoverBed();
            hint.text = director.Texts.Get("sheet.done");
            normalButton.gameObject.SetActive(false);
            quickButton.gameObject.SetActive(false);
            closeAt = Time.time + SecondsToAdmire;
        }

        // The chosen corner is drawn larger, so it doesn't depend on seeing colours.
        private void Choose(int index)
        {
            chosen = index;
            for (int i = 0; i < corners.Length; i++) corners[i].localScale = Vector3.one * (i == index ? 1.3f : 1f);
        }

        private void Close()
        {
            closeAt = -1f;
            panel.SetActive(false);
            owner.SetBlocked(this, false);
        }

        private static void SetWords(Button button, string words) => button.GetComponentInChildren<Text>(true).text = words;
    }
}

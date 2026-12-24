using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>The shelf and the washing machine between the rooms. It appears when cleaning starts to need sheets.</summary>
    public sealed class StorageSpot : ActionSpot
    {
        [SerializeField] private GameObject furniture;
        [Tooltip("Folded sheets on the shelf. As many show as there are clean ones.")]
        [SerializeField] private GameObject[] cleanSheets;
        [Tooltip("Heaps in the basket, one for each dirty sheet.")]
        [SerializeField] private GameObject[] dirtySheets;
        [SerializeField] private GameObject[] papers = new GameObject[0];
        [SerializeField] private GameObject[] soaps = new GameObject[0];
        [Tooltip("The drum of the machine. It turns while the machine runs.")]
        [SerializeField] private Spin drum;

        private string washingWords = "";
        private string washingId;
        private int washingSeconds;

        private HotelGame Game => director.Game;

        private void Start()
        {
            Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            furniture.SetActive(Game.UsesStock);
            ShowFirst(cleanSheets, Game.Stock.AmountOf(StockItem.Sheet));
            ShowFirst(dirtySheets, Game.Laundry.Dirty);
            ShowFirst(papers, Game.Stock.AmountOf(StockItem.Paper));
            ShowFirst(soaps, Game.Stock.AmountOf(StockItem.Soap));
            drum.enabled = Game.Laundry.IsRunning;
        }

        private static void ShowFirst(GameObject[] items, int count)
        {
            for (int i = 0; i < items.Length; i++) items[i].SetActive(i < count);
        }

        public override string ActionLabel
        {
            get
            {
                if (IsOwnerWorkingHere) return WashingLabel();
                StorageAction action = Game.NextAtStorage;
                if (action != StorageAction.None) return director.Texts.Get("action.storage." + (int)action);
                return Game.UsesStock && Game.CanWash ? WashingLabel() : "";
            }
        }

        public override bool CanAct => !Game.IsOwnerWashing; // It goes on by itself, so there is nothing to press meanwhile.
        public override bool IsOwnerWorkingHere => Game.IsOwnerWashing;
        public override float WorkProgress => IsOwnerWorkingHere ? (float)Game.OwnerProgress : 0f;
        public override void StopWork() => Game.PauseOwnerWork();

        public override void Act()
        {
            if (!Game.UseStorage()) Game.StartWashing();
        }

        /// <summary>The words only change once a second, but the screen asks for them in every frame.</summary>
        private string WashingLabel()
        {
            string id = Game.IsOwnerWashing ? "action.washing" : Game.WashingProgress > 0 ? "action.clean_on" : "action.wash";
            int seconds = Mathf.CeilToInt((float)Game.WashingSecondsLeft - 0.001f);
            if (id == washingId && seconds == washingSeconds) return washingWords;
            washingId = id;
            washingSeconds = seconds;
            washingWords = director.Texts.Get(id, seconds);
            return washingWords;
        }

        // The screen shows what is on the shelf as pictures below this.
        public override string InfoTitle => !Game.UsesStock ? "" : Game.Laundry.IsRunning
            ? director.Texts.Get("storage.name_washing", GameClock.FormatTime(Game.Laundry.DoneAt))
            : director.Texts.Get("storage.name");
    }
}

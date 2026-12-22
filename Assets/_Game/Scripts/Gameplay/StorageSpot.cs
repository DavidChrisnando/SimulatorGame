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
            drum.enabled = Game.Laundry.IsRunning;
        }

        private static void ShowFirst(GameObject[] items, int count)
        {
            for (int i = 0; i < items.Length; i++) items[i].SetActive(i < count);
        }

        public override string ActionLabel => Game.UsesStock && Game.CanWash ? WashingLabel() : "";
        public override bool CanAct => !Game.IsOwnerWashing; // It goes on by itself, so there is nothing to press meanwhile.
        public override bool IsOwnerWorkingHere => Game.IsOwnerWashing;
        public override float WorkProgress => IsOwnerWorkingHere ? (float)Game.OwnerProgress : 0f;
        public override void StopWork() => Game.PauseOwnerWork();
        public override void Act() => Game.StartWashing();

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

        public override string InfoTitle => Game.UsesStock ? director.Texts.Get("storage.name") : "";

        public override string InfoBody
        {
            get
            {
                Stock stock = Game.Stock;
                Laundry laundry = Game.Laundry;
                string sheets = director.Texts.Get("storage.sheets", stock.AmountOf(StockItem.Sheet), laundry.Dirty, stock.AmountOf(StockItem.Soap));
                string second = laundry.IsRunning ? director.Texts.Get("storage.machine", laundry.InMachine, GameClock.FormatTime(laundry.DoneAt))
                    : laundry.Dirty > 0 && !Game.HasSoapToWash ? director.Texts.Get("storage.no_soap")
                    : director.Texts.Get("storage.rest", stock.AmountOf(StockItem.Paper), stock.AmountOf(StockItem.Food), stock.AmountOf(StockItem.Drink));
                return sheets + "\n" + second;
            }
        }
    }
}

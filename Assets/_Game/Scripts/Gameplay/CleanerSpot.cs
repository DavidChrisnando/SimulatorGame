using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// The corner with the broom and the bucket, where the owner talks to Sari. It appears at the level that unlocks her.
    /// They only talk while she stands there. At any other time, the app Tim on the phone hires her or ends the work.
    /// </summary>
    [RequireComponent(typeof(CleanerView))]
    public sealed class CleanerSpot : ActionSpot
    {
        [SerializeField] private GameObject corner;

        private CleanerView sariHerself;

        private HotelGame Game => director.Game;
        private bool IsUnlocked => Game.Level >= LevelGoal.CleanerLevel;

        private void Start()
        {
            sariHerself = GetComponent<CleanerView>();
            Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh() => corner.SetActive(IsUnlocked);

        public override string ActionLabel => IsUnlocked && sariHerself.IsWaiting ? director.Texts.Get("action.talk") : "";
        public override void Act() => director.TalkToCleaner();
        public override string InfoTitle => IsUnlocked && (Game.Cleaner.IsHired || Game.IsCleanerAtWork || Game.IsCleanerLookingForWork) ? director.Texts.Get("sari.name") : "";

        public override string InfoBody
        {
            get
            {
                Cleaner sari = Game.Cleaner;
                if (Game.IsCleanerCleaning) return director.Texts.Get(Game.IsCleanerOnTheWay ? "sari.walking" : "sari.cleaning", sari.RoomNumber, GameClock.FormatTime(Game.CleanerDoneAt));
                if (Game.IsCleanerWithoutStock) return director.Texts.Get("sari.no_stock");
                if (Game.IsCleanerAtWork) return director.Texts.Get("sari.ready", sari.RoomsCleaned);
                return sari.IsHired ? director.Texts.Get("sari.comes") : director.Texts.Get(sariHerself.IsWaiting ? "sari.looks" : "sari.later_today");
            }
        }
    }
}

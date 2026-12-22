using HotelJuragan.Core;
using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>Sits on the bed. Shows whether the room is dirty and which fan it has, and lets the player clean.</summary>
    public sealed class Bedroom : Interactable
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private GameObject cleanLook;
        [SerializeField] private GameObject dirtyLook;
        [SerializeField] private GameObject oldFan;
        [SerializeField] private GameObject newFan;

        public override string Prompt => director.Game.Room == RoomState.Dirty ? "Bersihkan kamar" : "";

        public override void Interact() => director.Game.CleanRoom();

        private void Start()
        {
            director.Game.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= Refresh;
        }

        private void Refresh()
        {
            bool dirty = director.Game.Room == RoomState.Dirty;
            Show(cleanLook, !dirty);
            Show(dirtyLook, dirty);
            Show(oldFan, !director.Game.UpgradeOwned);
            Show(newFan, director.Game.UpgradeOwned);
        }

        // These are decoration, so a missing one must not stop the game.
        private static void Show(GameObject target, bool visible)
        {
            if (target != null) target.SetActive(visible);
        }
    }
}

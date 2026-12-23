using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// "Seprai rapi": after cleaning a room, the player pulls two corners of the fresh sheet into place. It opens by itself
    /// if the owner is still at the door, and otherwise with the action button there. The clock stands still meanwhile.
    /// </summary>
    public sealed class TidySheetScreen : MatchScreen
    {
        [SerializeField] private SheetShape sheet;

        private Room room;

        private Room RoomAtDoor => interactor.Current is RoomSpot spot ? spot.RoomToTidy : null;

        private void OnEnable() => director.MakeBedRequested += Open;

        private void OnDisable()
        {
            if (director != null) director.MakeBedRequested -= Open;
        }

        protected override bool HasOpenButton => false;
        protected override string NormalWords => director.Texts.Get("game.later");
        protected override bool IsWorkHere => RoomAtDoor != null;
        protected override bool CanFinishQuickly => director.Game.CanFinishSheetQuickly;
        protected override string OpenWords => director.Texts.Get("sheet.open");

        /// <summary>The upper corner is first, then the lower one. The places have the same order.</summary>
        public override int PlaceFor(int piece) => piece;

        protected override void Prepare()
        {
            room = RoomAtDoor;
            title.text = director.Texts.Get("sheet.title", room.Number);
            hint.text = director.Texts.Get("sheet.hint");
            for (int i = 0; i < places.Length; i++) SetWords(places[i], (i + 1).ToString());
        }

        protected override void AfterMoving() => sheet.SetCorners(pieces[0].anchoredPosition, pieces[1].anchoredPosition);

        protected override void Complete()
        {
            director.Game.TidySheet(room);
            sheet.CoverBed();
            hint.text = director.Texts.Get("sheet.done");
        }

        /// <summary>The bed waits until the player comes back.</summary>
        protected override void DoNormally() { }
    }
}

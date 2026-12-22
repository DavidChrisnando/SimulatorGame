using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// "Seprai rapi": an optional way to clean a room by pulling two corners of the sheet into place.
    /// The clock stands still meanwhile, so the room is ready sooner.
    /// </summary>
    public sealed class TidySheetScreen : MatchScreen
    {
        [SerializeField] private SheetShape sheet;

        private Room room;

        private Room RoomAtDoor => interactor.Current is RoomSpot spot ? spot.RoomToTidy : null;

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

        // The player doesn't need to hold the button for this.
        protected override void DoNormally() => interactor.HoldByItself();
    }
}

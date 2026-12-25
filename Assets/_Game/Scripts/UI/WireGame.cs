using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// "Sambung kabel": an optional way to repair a fan or an AC, by putting three wires on the sockets of the same colour.
    /// It is repaired at once, with the same experience as the normal repair.
    /// </summary>
    public sealed class WireGame : MatchScreen
    {
        // Each colour also has its name on it, for players who can't see the difference.
        private static readonly Color[] Colours =
        {
            new Color32(0xF2, 0x70, 0x5B, 0xFF), new Color32(0xF0, 0xC7, 0x4A, 0xFF), new Color32(0x7F, 0xB4, 0xCF, 0xFF)
        };

        private readonly int[] wires = { 0, 1, 2 };
        private readonly int[] sockets = { 0, 1, 2 };
        private Room room;

        private Room RoomAtDoor => interactor.Current is RoomSpot spot ? spot.RoomToRepair : null;

        protected override bool IsWorkHere => RoomAtDoor != null;
        protected override bool CanFinishQuickly => director.Game.CanRepairQuickly;
        protected override string OpenWords => director.Texts.Get("wire.open");
        protected override bool ReturnsWhenWrong => true;

        public override int PlaceFor(int piece) => System.Array.IndexOf(sockets, wires[piece]);

        protected override void Prepare()
        {
            room = RoomAtDoor;
            Shuffle(wires);
            Shuffle(sockets);
            title.text = director.Texts.Get("wire.title", director.Texts.Cooling(room), room.Number);
            hint.text = director.Texts.Get("wire.hint");
            for (int i = 0; i < wires.Length; i++)
            {
                Show(pieces[i], wires[i], 1f);
                Show(places[i], sockets[i], 0.45f);
            }
        }

        private void Show(Component item, int colour, float strength)
        {
            Paint(item, Color.Lerp(Color.white, Colours[colour], strength)); // A socket is a paler colour.
            SetWords(item, director.Texts.Get("wire.colour." + (colour + 1)));
        }

        protected override void Complete()
        {
            director.Game.RepairNow(room);
            hint.text = director.Texts.Get("wire.done", director.Texts.Cooling(room));
        }

        protected override void DoNormally() => director.Game.StartRepair(room);
    }
}

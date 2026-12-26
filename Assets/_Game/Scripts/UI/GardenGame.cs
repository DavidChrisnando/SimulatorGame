using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// "Panen sayur": what is ripe goes into the basket, and what isn't stays on the plant. The reward is a few portions of
    /// ingredients for breakfast. There is no other way to do this work, so the other button only closes it.
    /// </summary>
    public sealed class GardenGame : MatchScreen
    {
        private const int InEachPlace = 2;
        private const float SideOfPlace = 122f;
        private static readonly Vector2 HalfPlace = new Vector2(250f, 120f);
        private static readonly Color[] PlaceColours = { new Color32(0xD9, 0xB5, 0x82, 0xFF), new Color32(0xB9, 0xD8, 0x95, 0xFF) }; // A basket, and leaves.
        private static readonly Color Ripe = new Color32(0xF2, 0x70, 0x5B, 0xFF), Young = new Color32(0xDD, 0xEE, 0xC2, 0xFF);

        // Pieces 0 and 1 of this list are ripe, 2 and 3 are not. Each time they lie in another order.
        private readonly int[] items = { 0, 1, 2, 3 };

        private void OnEnable() => director.HarvestRequested += Open;

        private void OnDisable()
        {
            if (director != null) director.HarvestRequested -= Open;
        }

        protected override bool IsWorkHere => interactor.Current is GardenSpot && director.Game.CanHarvest;
        protected override bool HasOpenButton => false;
        protected override bool CanFinishQuickly => false;
        protected override string OpenWords => director.Texts.Get("action.harvest");
        protected override string NormalWords => director.Texts.Get("garden.later");
        protected override bool ReturnsWhenWrong => true;

        public override int PlaceFor(int piece) => items[piece] / InEachPlace;

        protected override Vector2 TargetOf(int piece)
        {
            return base.TargetOf(piece) + new Vector2(items[piece] % InEachPlace == 0 ? -SideOfPlace : SideOfPlace, 0f);
        }

        protected override bool IsCloseEnough(int piece)
        {
            Vector2 offset = pieces[piece].anchoredPosition - base.TargetOf(piece);
            return Mathf.Abs(offset.x) <= HalfPlace.x && Mathf.Abs(offset.y) <= HalfPlace.y;
        }

        protected override void Prepare()
        {
            Shuffle(items);
            title.text = director.Texts.Get("garden.game");
            hint.text = director.Texts.Get("garden.hint");
            for (int i = 0; i < places.Length; i++)
            {
                SetWords(places[i], director.Texts.Get("garden.place." + (i + 1)));
                Paint(places[i], PlaceColours[i]);
            }
            for (int i = 0; i < pieces.Length; i++)
            {
                SetWords(pieces[i], director.Texts.Get("garden.item." + (items[i] + 1)));
                Paint(pieces[i], PlaceFor(i) == 0 ? Ripe : Young);
            }
        }

        protected override void Complete()
        {
            int portions = director.Game.HarvestPortions;
            hint.text = director.Texts.Get("garden.done", portions);
            director.Game.Harvest();
        }

        protected override void DoNormally() { }
    }
}

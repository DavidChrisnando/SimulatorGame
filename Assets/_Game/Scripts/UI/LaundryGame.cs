using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// "Pilah cucian": an optional way to load the washing machine, by sorting white and coloured laundry into two baskets.
    /// The machine starts at once, with the same experience as loading it normally.
    /// </summary>
    public sealed class LaundryGame : MatchScreen
    {
        private const int Baskets = 2;
        private const float SideOfBasket = 122f;
        private static readonly Vector2 HalfBasket = new Vector2(250f, 120f);
        private static readonly Color BasketColour = new Color32(0xD9, 0xB5, 0x82, 0xFF);
        private static readonly Color[] Colours = { new Color32(0xF2, 0x70, 0x5B, 0xFF), new Color32(0x7F, 0xB4, 0xCF, 0xFF) }; // Koral Juragan, Kaca Langit

        // Pieces 0 and 1 of this list are white, 2 and 3 have a colour. Each time they lie in another order.
        private readonly int[] items = { 0, 1, 2, 3 };

        protected override bool IsWorkHere => interactor.Current is StorageSpot && director.Game.CanWash;
        protected override bool CanFinishQuickly => director.Game.CanSortQuickly;
        protected override string OpenWords => director.Texts.Get("laundry.open");
        protected override bool ReturnsWhenWrong => true;

        public override int PlaceFor(int piece) => items[piece] / Baskets;

        protected override Vector2 TargetOf(int piece)
        {
            return base.TargetOf(piece) + new Vector2(items[piece] % Baskets == 0 ? -SideOfBasket : SideOfBasket, 0f);
        }

        protected override bool IsCloseEnough(int piece)
        {
            Vector2 offset = pieces[piece].anchoredPosition - base.TargetOf(piece);
            return Mathf.Abs(offset.x) <= HalfBasket.x && Mathf.Abs(offset.y) <= HalfBasket.y;
        }

        protected override void Prepare()
        {
            Shuffle(items);
            title.text = director.Texts.Get("laundry.title");
            hint.text = director.Texts.Get("laundry.hint");
            for (int i = 0; i < places.Length; i++)
            {
                SetWords(places[i], director.Texts.Get("laundry.basket." + (i + 1)));
                Paint(places[i], BasketColour);
            }
            for (int i = 0; i < pieces.Length; i++)
            {
                SetWords(pieces[i], director.Texts.Get("laundry.item." + (items[i] + 1)));
                Paint(pieces[i], PlaceFor(i) == 0 ? Color.white : Colours[items[i] - Baskets]);
            }
        }

        protected override void Complete()
        {
            director.Game.LoadMachineNow();
            hint.text = director.Texts.Get("laundry.done");
        }

        protected override void DoNormally() => director.Game.StartWashing();
    }
}

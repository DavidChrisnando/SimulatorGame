using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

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
        private static readonly Color White = new Color(0.92f, 0.93f, 0.95f);
        private static readonly Color DarkWords = new Color(0.1f, 0.12f, 0.15f);
        private static readonly Color BasketColour = new Color(0.2f, 0.25f, 0.3f);
        private static readonly Color[] Colours = { new Color(0.75f, 0.25f, 0.25f), new Color(0.2f, 0.4f, 0.75f) };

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
                places[i].GetComponent<Graphic>().color = BasketColour;
            }
            for (int i = 0; i < pieces.Length; i++)
            {
                SetWords(pieces[i], director.Texts.Get("laundry.item." + (items[i] + 1)));
                pieces[i].GetComponent<Graphic>().color = PlaceFor(i) == 0 ? White : Colours[items[i] - Baskets];
                pieces[i].GetComponentInChildren<Text>(true).color = PlaceFor(i) == 0 ? DarkWords : Color.white;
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

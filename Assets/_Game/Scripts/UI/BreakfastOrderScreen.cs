using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// "Pesanan sarapan": once a day the player may put the right food and drink on two trays. The guests are a little
    /// more likely to tip. Breakfast is sold as usual either way.
    /// </summary>
    public sealed class BreakfastOrderScreen : MatchScreen
    {
        // Where the food and the drink stand on a tray, and how far from its middle a piece may be dropped.
        private const float SideOfTray = 122f;
        private static readonly Vector2 HalfTray = new Vector2(250f, 120f);

        [Tooltip("Who gets each tray, and what they ordered.")]
        [SerializeField] private Text[] orderWords;

        [Header("Jiliani's pictures above the words on the pieces")]
        [SerializeField] private RawImage[] piecePictures = new RawImage[0];
        [Tooltip("In the order of the words order.food.1, order.food.2 and so on.")]
        [SerializeField] private Texture2D[] foodPictures = new Texture2D[0];
        [SerializeField] private Texture2D[] drinkPictures = new Texture2D[0];

        private BreakfastOrders orders;

        protected override bool IsWorkHere => interactor.Current is BreakfastSpot && director.Game.CanServeOrders;
        protected override bool CanFinishQuickly => director.Game.CanServeOrdersQuickly;
        protected override string OpenWords => director.Texts.Get("order.open");
        protected override bool ReturnsWhenWrong => true;

        public override int PlaceFor(int piece) => orders.TrayOf(piece);

        protected override Vector2 TargetOf(int piece)
        {
            return base.TargetOf(piece) + new Vector2(orders.IsDrink(piece) ? SideOfTray : -SideOfTray, 0f);
        }

        protected override bool IsCloseEnough(int piece)
        {
            Vector2 offset = pieces[piece].anchoredPosition - base.TargetOf(piece);
            return Mathf.Abs(offset.x) <= HalfTray.x && Mathf.Abs(offset.y) <= HalfTray.y;
        }

        protected override void Prepare()
        {
            GameTexts texts = director.Texts;
            orders = director.Game.TodaysOrders();
            title.text = texts.Get("order.title");
            hint.text = texts.Get("order.hint");
            for (int tray = 0; tray < places.Length; tray++)
            {
                string name = tray < orders.Guests.Count ? texts.GuestName(orders.Guests[tray].Number) : texts.Get("order.neighbour");
                orderWords[tray].text = texts.Get("order.words", name, texts.Get("order.food." + orders.Food[tray]), texts.Get("order.drink." + orders.Drinks[tray]));
                SetWords(places[tray], "");
            }
            for (int i = 0; i < pieces.Length; i++)
            {
                bool isDrink = orders.IsDrink(i);
                int kind = (isDrink ? orders.Drinks : orders.Food)[orders.TrayOf(i)];
                SetWords(pieces[i], texts.Get((isDrink ? "order.drink." : "order.food.") + kind));
                if (i < piecePictures.Length) piecePictures[i].texture = (isDrink ? drinkPictures : foodPictures)[kind - 1];
            }
        }

        protected override void Complete()
        {
            director.Game.ServeOrders(true);
            hint.text = director.Texts.Get("order.done");
        }

        protected override void DoNormally() => director.Game.ServeOrders(false);
    }
}

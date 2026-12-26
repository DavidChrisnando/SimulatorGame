using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The talk with Bu Sri: bring an order to a neighbour, buy a soap or a roll of paper that can't wait, or listen to a story.</summary>
    public sealed class WarungConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private HotelGame Game => director.Game;

        private void Start()
        {
            director.TalkToBuSriRequested += Greet;
        }

        private void OnDestroy()
        {
            if (director != null) director.TalkToBuSriRequested -= Greet;
        }

        private string Words(string id, params object[] values) => director.Texts.Get(id, values);

        private string PlaceName(int place) => Words("warung.place." + place);

        private void Greet()
        {
            if (Game.CanTalkAboutQuest(QuestGiver.BuSri))
            {
                panel.Talk(Words("warung.name"), Portrait.BuSri, Words(Game.IsQuestStarted ? "quest.busri.go_on" : "quest.busri.hello"), Words("talk.answer"),
                    new Choice(Words("quest.busri.listen"), () => QuestTalk.Open(director, panel, QuestGiver.BuSri)),
                    new Choice(Words("quest.busri.shop"), Trade),
                    new Choice(Words("warung.close"), null));
                return;
            }
            Trade();
        }

        private void Trade()
        {
            panel.Talk(Words("warung.name"), Portrait.BuSri, Greeting(), Words("talk.answer"),
                new Choice(Words("warung.take", Rupiah.Format(Game.WarungOrderPay)), () => Game.TakeOrder(), Game.CanTakeOrder),
                Offer(StockItem.Soap, "warung.soap"),
                Offer(StockItem.Paper, "warung.paper"),
                new Choice(Words("warung.close"), null));
        }

        private Choice Offer(StockItem item, string id) => new Choice(Words(id, Rupiah.Format(Game.WarungPrice(item))), () =>
        {
            Game.BuyAtWarung(item);
            Trade(); // The player may need more than one.
        }, Game.CanBuyAtWarung(item));

        private string Greeting()
        {
            string stock = Game.UsesStock ? "\n" + Words("warung.stock", Game.Stock.AmountOf(StockItem.Soap), Game.Stock.AmountOf(StockItem.Paper)) : "";
            if (Game.CarriesOrderTo > 0) return Words("warung.carrying", PlaceName(Game.CarriesOrderTo)) + stock;
            if (Game.CanTakeOrder) return Words(Game.IsRegularHelper ? "warung.order_regular" : "warung.order", PlaceName(Game.NextOrderPlace), director.Texts.OrderedItem(Game.Clock.Day, Game.NextOrderPlace), Words("warung.customer." + Game.NextOrderPlace)) + stock;
            return Words(Game.WarungOrdersLeft == 0 ? "warung.no_more" : Game.IsLastOrderLater ? "warung.last_later" : "warung.later") + stock;
        }
    }
}

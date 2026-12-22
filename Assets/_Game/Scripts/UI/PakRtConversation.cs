using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Pak RT's conversation. Every answer leads to the offer for the plot.</summary>
    public sealed class PakRtConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private void Start()
        {
            director.TalkToPakRtRequested += Greet;
        }

        private void OnDestroy()
        {
            if (director != null) director.TalkToPakRtRequested -= Greet;
        }

        private string Words(string id) => director.Texts.Get(id);

        private void Greet()
        {
            panel.Show(Words("pakrt.name"), Words("pakrt.greeting"),
                new Choice(Words("pakrt.ask_price"), () => Reply("pakrt.reply_price")),
                new Choice(Words("pakrt.ask_instalments"), () => Reply("pakrt.reply_instalments")),
                new Choice(Words("pakrt.ask_safe"), () => Reply("pakrt.reply_safe")));
        }

        private void Reply(string id)
        {
            panel.Show(Words("pakrt.name"), Words(id), new Choice(Words("pakrt.see_offer"), ShowOffer));
        }

        private void ShowOffer()
        {
            HotelGame game = director.Game;
            panel.Show(Words("plot.title"), director.Texts.Get("plot.offer", Rupiah.Format(game.PlotPrice)),
                new Choice(Words("plot.buy"), () => game.BuyPlot(), game.CanBuyPlot),
                new Choice(Words("plot.later"), null));
        }
    }
}

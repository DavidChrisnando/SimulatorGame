using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Pak RT's conversation. Every answer leads to the offer for the plot. After that, it shows how much is still owed.</summary>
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
            if (director.Game.OwnsPlot)
            {
                ShowDebt();
                return;
            }
            panel.Show(Words("pakrt.name"), Words("pakrt.greeting"),
                new Choice(Words("pakrt.ask_price"), () => Reply("pakrt.reply_price")),
                new Choice(Words("pakrt.ask_instalments"), () => Reply("pakrt.reply_instalments")),
                new Choice(Words("pakrt.ask_safe"), () => Reply("pakrt.reply_safe")));
        }

        private void ShowDebt()
        {
            HotelGame game = director.Game;
            string words = game.LandDebt > 0
                ? director.Texts.Get("debt.status", Rupiah.Format(game.LandDebt), Rupiah.Format(game.LandPaid),
                    game.LandMilestones, Rupiah.Format(game.UntilNextMilestone))
                : Words("debt.done");
            if (game.IsOpen) words += "\n" + Words("street." + (int)game.Street);
            panel.Show(Words("pakrt.name"), words, new Choice(Words("debt.close"), null));
        }

        private void Reply(string id)
        {
            panel.Show(Words("pakrt.name"), Words(id), new Choice(Words("pakrt.see_offer"), ShowOffer));
        }

        private void ShowOffer()
        {
            HotelGame game = director.Game;
            panel.Show(Words("plot.title"), director.Texts.Get("plot.offer",
                    Rupiah.Format(game.PlotPrice), Rupiah.Format(game.DownPayment), game.InstalmentPercent),
                new Choice(Words("plot.buy"), () => game.BuyPlot(), game.CanBuyPlot),
                new Choice(Words("plot.later"), null));
        }
    }
}

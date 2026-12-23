using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>Pak RT offers the plot. When he comes back with news, he also tells what sells well in this street.</summary>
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
            HotelGame game = director.Game;
            if (game.OwnsPlot)
            {
                string words = Words(game.IsOpen ? "street." + (int)game.Street : "pakrt.build_first");
                panel.Show(Words("pakrt.name"), words, new Choice(Words("pakrt.close"), null));
                return;
            }
            panel.Show(Words("pakrt.name"), director.Texts.Get("plot.offer", Rupiah.Format(game.PlotPrice)),
                new Choice(Words("plot.buy"), BuyPlot, game.CanBuyPlot),
                new Choice(Words("plot.later"), null));
        }

        private void BuyPlot()
        {
            if (director.Game.BuyPlot()) GetComponent<GameScreen>().PakRtSays(Words("pakrt.goodbye"));
        }
    }
}

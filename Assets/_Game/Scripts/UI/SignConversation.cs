using System.Linq;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>The choice between three simple signs. A tap hangs one at the gate to look at, and "Pasang" keeps it and opens the business.</summary>
    public sealed class SignConversation : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private ChoicePanel panel;

        private void Start()
        {
            director.ChooseSignRequested += Ask;
        }

        private void OnDestroy()
        {
            if (director != null) director.ChooseSignRequested -= Ask;
        }

        private void Ask() => Try(0);

        private void Try(int shown)
        {
            director.TrySign(shown);
            GameTexts texts = director.Texts;
            var choices = Enumerable.Range(0, HotelGame.SignStyles)
                .Select(style => new Choice(texts.Get("sign.style." + (style + 1)), () => Try(style))).ToList();
            choices.Add(new Choice(texts.Get("sign.hang"), () => Hang(shown)));
            panel.Show(texts.Get("sign.choose_now", texts.Get("sign.style." + (shown + 1))), texts.Get("sign.choose_why"), choices.ToArray());
            panel.WhenCancelled(() => director.TrySign(null));
        }

        private void Hang(int style)
        {
            director.Game.OpenBusiness(style);
            director.TrySign(null);
        }
    }
}

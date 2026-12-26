using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Shows a guest's payment or tip rising from the reception table.</summary>
    public sealed class MoneyPopup : MonoBehaviour
    {
        private const float Seconds = 3f;
        private const float MetresUp = 1.5f;
        private const float GrowSeconds = 0.18f;
        private const float FadeSeconds = 0.7f; // At the end.
        private const float FirstSize = 0.6f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private Text words;
        [SerializeField] private Transform table;
        [SerializeField] private Camera view;

        private string payment = "";
        private float startedAt = -Seconds;

        private void Start()
        {
            director.Game.GuestPaid += ShowPayment;
            director.Game.TipGiven += ShowTip;
        }

        private void OnDestroy()
        {
            if (director == null || director.Game == null) return;
            director.Game.GuestPaid -= ShowPayment;
            director.Game.TipGiven -= ShowTip;
        }

        private void ShowTip(Stay stay)
        {
            payment = director.Texts.Get("money.tip", Rupiah.Format(stay.tip));
            startedAt = Time.time;
        }

        private void ShowPayment(long amount)
        {
            payment = "+" + Rupiah.Format(amount);
            startedAt = Time.time;
        }

        private void LateUpdate()
        {
            float age = Time.time - startedAt;
            Vector3 onScreen = view.WorldToScreenPoint(table.position + Vector3.up * (MetresUp * Mathf.Clamp01(age / Seconds)));
            words.enabled = age < Seconds && onScreen.z > 0f;
            if (!words.enabled) return;
            words.text = payment;
            words.rectTransform.position = new Vector3(onScreen.x, onScreen.y, 0f);
            float size = Mathf.SmoothStep(FirstSize, 1f, age / GrowSeconds);
            words.rectTransform.localScale = new Vector3(size, size, 1f);
            words.canvasRenderer.SetAlpha(Mathf.Clamp01((Seconds - age) / FadeSeconds)); // The letters aren't drawn again for this.
        }
    }
}

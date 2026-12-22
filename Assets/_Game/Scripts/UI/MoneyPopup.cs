using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Shows a guest's payment rising from the reception table, then the part that goes to the land.</summary>
    public sealed class MoneyPopup : MonoBehaviour
    {
        private const float Seconds = 3f;
        private const float InstalmentAfter = 1f;
        private const float MetresUp = 1.5f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private Text words;
        [SerializeField] private Transform table;
        [SerializeField] private Camera view;

        private string payment = "";
        private string instalment = "";
        private float startedAt = -Seconds;

        private void Start()
        {
            director.Game.GuestPaid += Show;
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.GuestPaid -= Show;
        }

        private void Show(long amount, long landInstalment)
        {
            payment = "+" + Rupiah.Format(amount);
            instalment = landInstalment > 0 ? "\n" + director.Texts.Get("money.instalment", Rupiah.Format(landInstalment)) : "";
            startedAt = Time.time;
        }

        private void LateUpdate()
        {
            float age = Time.time - startedAt;
            Vector3 onScreen = view.WorldToScreenPoint(table.position + Vector3.up * (MetresUp * Mathf.Clamp01(age / Seconds)));
            words.enabled = age < Seconds && onScreen.z > 0f;
            if (!words.enabled) return;
            words.text = age < InstalmentAfter ? payment : payment + instalment;
            words.rectTransform.position = new Vector3(onScreen.x, onScreen.y, 0f);
        }
    }
}

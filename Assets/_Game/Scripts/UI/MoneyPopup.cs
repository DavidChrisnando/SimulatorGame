using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Shows the amount rising from the reception table when a guest pays.</summary>
    public sealed class MoneyPopup : MonoBehaviour
    {
        private const float Seconds = 1.6f;
        private const float MetresUp = 1.5f;

        [SerializeField] private HotelDirector director;
        [SerializeField] private Text words;
        [SerializeField] private Transform table;
        [SerializeField] private Camera view;

        private long lastBalance;
        private float startedAt = -Seconds;

        private void Start()
        {
            lastBalance = director.Game.Wallet.Balance;
            director.Game.Changed += CheckBalance;
        }

        private void OnDestroy()
        {
            if (director != null && director.Game != null) director.Game.Changed -= CheckBalance;
        }

        private void CheckBalance()
        {
            long earned = director.Game.Wallet.Balance - lastBalance;
            lastBalance += earned;
            if (earned <= 0) return;
            words.text = "+" + Rupiah.Format(earned);
            startedAt = Time.time;
        }

        private void LateUpdate()
        {
            float progress = (Time.time - startedAt) / Seconds;
            Vector3 onScreen = view.WorldToScreenPoint(table.position + Vector3.up * (MetresUp * Mathf.Clamp01(progress)));
            words.enabled = progress < 1f && onScreen.z > 0f;
            if (words.enabled) words.rectTransform.position = new Vector3(onScreen.x, onScreen.y, 0f);
        }
    }
}

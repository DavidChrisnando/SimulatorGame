using System;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// A pretend ad, to try out the rewards. It shows no real ad, uses no internet and earns nothing. A real ad service
    /// would replace only this class: everything else calls Show and gets its reward when the ad was watched to the end.
    /// </summary>
    public sealed class AdScreen : MonoBehaviour
    {
        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerController owner;
        [SerializeField] private GameObject overlay;
        [SerializeField] private Text title;
        [SerializeField] private Text body;
        [Tooltip("Gives up the reward while the ad runs, and takes it afterwards.")]
        [SerializeField] private Button closeButton;
        [SerializeField, Min(0f)] private float seconds = 5f;

        private Action reward;
        private float secondsLeft;

        public bool IsOpen => overlay.activeSelf;

        private void Awake()
        {
            overlay.SetActive(false);
            closeButton.onClick.AddListener(Close);
        }

        /// <summary>Shows an ad. The reward is only given if the player watches all of it.</summary>
        public void Show(Action whenWatched)
        {
            if (IsOpen) return;
            reward = whenWatched;
            secondsLeft = seconds;
            overlay.SetActive(true);
            owner.SetBlocked(this, true);
            title.text = director.Texts.Get("ad.title");
            ShowTime();
        }

        private void Update()
        {
            if (!IsOpen || secondsLeft <= 0f) return;
            secondsLeft -= Time.unscaledDeltaTime;
            ShowTime();
        }

        private void ShowTime()
        {
            bool isDone = secondsLeft <= 0f;
            body.text = isDone ? director.Texts.Get("ad.done") : director.Texts.Get("ad.body", Mathf.CeilToInt(secondsLeft));
            closeButton.GetComponentInChildren<Text>(true).text = director.Texts.Get(isDone ? "ad.take" : "ad.stop");
        }

        public void Close()
        {
            if (!IsOpen) return;
            overlay.SetActive(false);
            owner.SetBlocked(this, false);
            Action watched = secondsLeft <= 0f ? reward : null;
            reward = null;
            watched?.Invoke();
        }
    }
}

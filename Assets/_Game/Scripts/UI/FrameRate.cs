using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>
    /// How often a phone draws the game: 30 times a second to save the battery, or 60 if the player wants smoother movement.
    /// A test version also shows how fast it really goes. A computer always draws as fast as its screen.
    /// </summary>
    public sealed class FrameRate : MonoBehaviour
    {
        private const string SmoothKey = "SmoothMovement";
        private const float MeasureSeconds = 1f;

        [SerializeField] private HotelDirector director;
        [Tooltip("On the pause screen. Only a phone shows it.")]
        [SerializeField] private Button button;
        [SerializeField] private Text measured;

        private bool isMeasuring;
        private int frames;
        private float seconds;
        private float slowest;

        private static bool IsSmooth
        {
            get => PlayerPrefs.GetInt(SmoothKey, 0) == 1;
            set => PlayerPrefs.SetInt(SmoothKey, value ? 1 : 0);
        }

        private void Start()
        {
            bool isPhone = Application.isMobilePlatform;
            isMeasuring = isPhone && Debug.isDebugBuild;
            measured.gameObject.SetActive(isMeasuring);
            button.gameObject.SetActive(isPhone);
            if (!isPhone) return;
            button.onClick.AddListener(Switch);
            Apply();
        }

        private void Switch()
        {
            IsSmooth = !IsSmooth;
            Apply();
        }

        private void Apply()
        {
            Application.targetFrameRate = IsSmooth ? 60 : 30;
            button.GetComponentInChildren<Text>(true).text = director.Texts.Get(IsSmooth ? "title.smooth" : "title.save_battery");
        }

        private void Update()
        {
            if (!isMeasuring) return;
            frames++;
            seconds += Time.unscaledDeltaTime;
            slowest = Mathf.Max(slowest, Time.unscaledDeltaTime);
            if (seconds < MeasureSeconds) return;
            measured.text = director.Texts.Get("test.frame_rate", Mathf.RoundToInt(frames / seconds), Mathf.RoundToInt(slowest * 1000f));
            frames = 0;
            seconds = 0f;
            slowest = 0f;
        }
    }
}

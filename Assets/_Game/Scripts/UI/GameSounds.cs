using System;
using System.Collections.Generic;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace HotelJuragan.UI
{
    /// <summary>Plays a sound for what happens in the hotel, the street all the time, and the broom while the owner cleans.</summary>
    public sealed class GameSounds : MonoBehaviour
    {
        private const string VolumeKey = "Volume";
        private const float ShortestGap = 0.3f; // Seconds between two of the same sound.
        private const float GapWhenSkipping = 3f; // Otherwise a day in a few seconds would be one long rattle.
        private const float LoopFade = 1.5f; // How much a repeating sound changes its volume in a second.
        private const float BroomFade = 8f;
        private const float WaterFade = 4f;
        private const float WaterFullWithin = 3f; // Metres.
        private const float WaterSilentFrom = 9f;
        private const int NightStarts = 19 * 60;
        private const int NightEnds = 5 * 60;

        // Loud, soft and off, in the order in which a tap changes them.
        private static readonly float[] Volumes = { 1f, 0.4f, 0f };

        [SerializeField] private HotelDirector director;
        [SerializeField] private OwnerInteractor interactor;
        [Tooltip("Its water can be heard close by.")]
        [SerializeField] private BathroomFixtures bathroom;
        [Tooltip("On the pause screen.")]
        [SerializeField] private Button volumeButton;
        [Tooltip("Recordings that replace the calculated sounds.")]
        [SerializeField] private SoundSet replacements;

        private readonly Dictionary<SoundKind, AudioClip> clips = new Dictionary<SoundKind, AudioClip>();
        private readonly Dictionary<SoundKind, float> playedAt = new Dictionary<SoundKind, float>();
        private HotelGame game;
        private AudioSource effects;
        private AudioSource day;
        private AudioSource night;
        private AudioSource broom;
        private AudioSource water;

        /// <summary>How often a sound was started. Only for tests.</summary>
        public int TimesPlayed(SoundKind kind) => counts.TryGetValue(kind, out int count) ? count : 0;
        private readonly Dictionary<SoundKind, int> counts = new Dictionary<SoundKind, int>();

        public bool IsSweeping => broom.isPlaying && broom.volume > 0f;

        private static int Volume
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, 0), 0, Volumes.Length - 1);
            set => PlayerPrefs.SetInt(VolumeKey, value);
        }

        private void Start()
        {
            game = director.Game;
            foreach (SoundKind kind in Enum.GetValues(typeof(SoundKind))) clips[kind] = ClipFor(kind);
            effects = NewSource();
            day = NewLoop(SoundKind.Day);
            night = NewLoop(SoundKind.Night);
            broom = NewLoop(SoundKind.Broom);
            water = NewLoop(SoundKind.Water);
            foreach (Button button in GetComponentsInChildren<Button>(true)) button.onClick.AddListener(PlayTap);
            volumeButton.onClick.AddListener(ChangeVolume);
            ApplyVolume();

            game.GuestPaid += PlayPayment;
            game.BreakfastSold += PlaySale;
            game.DrinksSold += PlaySale;
            game.MealsSold += PlaySale;
            game.GuestCameToTable += PlayBell;
            game.TowelRequested += PlayTowelRequest;
            game.ToiletNeedsCare += PlayRequest;
            game.FanBroke += PlayRequest;
            game.TroubleStarted += PlayRequest;
            game.BookingAsked += PlayMessage;
            game.LevelReached += PlayFanfare;
            game.StarEarned += PlayFanfare;
        }

        private void OnDestroy()
        {
            foreach (AudioClip clip in clips.Values)
            {
                if (clip != null && !IsRecording(clip)) Destroy(clip);
            }
            if (game == null) return;
            game.GuestPaid -= PlayPayment;
            game.BreakfastSold -= PlaySale;
            game.DrinksSold -= PlaySale;
            game.MealsSold -= PlaySale;
            game.GuestCameToTable -= PlayBell;
            game.TowelRequested -= PlayTowelRequest;
            game.ToiletNeedsCare -= PlayRequest;
            game.FanBroke -= PlayRequest;
            game.TroubleStarted -= PlayRequest;
            game.BookingAsked -= PlayMessage;
            game.LevelReached -= PlayFanfare;
            game.StarEarned -= PlayFanfare;
        }

        private AudioClip ClipFor(SoundKind kind)
        {
            AudioClip recording = replacements != null ? replacements.Find(kind) : null;
            if (recording != null) return recording;
            float[] sound = SoundMaker.Make(kind);
            AudioClip clip = AudioClip.Create(kind.ToString(), sound.Length, 1, SoundMaker.Rate, false);
            clip.SetData(sound, 0);
            return clip;
        }

        private bool IsRecording(AudioClip clip)
        {
            if (replacements == null) return false;
            foreach (SoundKind kind in clips.Keys) if (replacements.Find(kind) == clip) return true;
            return false;
        }

        private AudioSource NewSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f; // Equally loud everywhere.
            return source;
        }

        private AudioSource NewLoop(SoundKind kind)
        {
            AudioSource source = NewSource();
            source.clip = clips[kind];
            source.loop = true;
            source.volume = 0f;
            return source;
        }

        private void PlayPayment(long amount) => Play(SoundKind.Money);
        private void PlaySale(int count, long amount) => Play(SoundKind.Money);
        private void PlayBell() => Play(SoundKind.Bell);
        private void PlayRequest(Guest guest) => Play(SoundKind.Alert);
        private void PlayTowelRequest(Guest guest)
        {
            if (!game.WillStaffBringTowel(guest)) Play(SoundKind.Alert);
        }

        private void PlayMessage(Booking booking) => Play(SoundKind.Message);
        private void PlayFanfare(int number) => Play(SoundKind.Fanfare);
        private void PlayTap() => Play(SoundKind.Tap);

        private void Play(SoundKind kind)
        {
            float gap = game.IsSkipping && kind != SoundKind.Tap ? GapWhenSkipping : ShortestGap;
            if (playedAt.TryGetValue(kind, out float last) && Time.unscaledTime - last < gap) return;
            playedAt[kind] = Time.unscaledTime;
            counts[kind] = TimesPlayed(kind) + 1;
            effects.PlayOneShot(clips[kind]);
        }

        private void Update()
        {
            int minute = game.Clock.MinuteOfDay;
            bool isNight = minute >= NightStarts || minute < NightEnds;
            Fade(day, isNight ? 0f : 1f, LoopFade);
            Fade(night, isNight ? 1f : 0f, LoopFade);
            Fade(broom, OwnerSweeps ? 1f : 0f, BroomFade);
            Fade(water, WaterVolume, WaterFade);
        }

        private float WaterVolume
        {
            get
            {
                if (Time.timeScale == 0f || bathroom == null || !bathroom.IsWaterRunning) return 0f;
                float distance = Vector3.Distance(interactor.transform.position, bathroom.transform.position);
                return Mathf.InverseLerp(WaterSilentFrom, WaterFullWithin, distance);
            }
        }

        private bool OwnerSweeps
        {
            get
            {
                if (Time.timeScale == 0f) return false; // The pause screen.
                if (interactor.Current is LeafSpot && interactor.HoldProgress > 0f) return true;
                return game.OwnerRoom != null && !game.IsOwnerRepairing;
            }
        }

        private static void Fade(AudioSource source, float wanted, float speed)
        {
            source.volume = Mathf.MoveTowards(source.volume, wanted, speed * Time.unscaledDeltaTime);
            if (source.volume > 0f && !source.isPlaying) source.Play();
            else if (source.volume <= 0f && source.isPlaying) source.Stop(); // A silent sound still costs battery.
        }

        private void ChangeVolume()
        {
            Volume = (Volume + 1) % Volumes.Length;
            ApplyVolume();
        }

        private void ApplyVolume()
        {
            AudioListener.volume = Volumes[Volume];
            volumeButton.GetComponentInChildren<Text>(true).text = director.Texts.Get("title.sound." + (Volume + 1));
        }
    }
}

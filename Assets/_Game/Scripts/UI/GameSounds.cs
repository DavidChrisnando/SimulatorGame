using System;
using System.Collections;
using System.Collections.Generic;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

namespace HotelJuragan.UI
{
    /// <summary>Plays a sound for what happens in the hotel, the kampung around it by the time of day and the weather, and the broom while the owner cleans.</summary>
    public sealed partial class GameSounds : MonoBehaviour
    {
        private const string VolumeKey = "Volume";
        private const float ShortestGap = 0.3f; // Seconds between two of the same sound.
        private const float GapWhenSkipping = 3f; // Otherwise a day in a few seconds would be one long rattle.
        private const float GapOfAlerts = 1.5f; // Several troubles at once are one call.
        private const float LoopFade = 0.4f; // How much the ambience changes its volume in a second.
        private const float WaitingAmbience = 0.2f; // Of the usual, on the title and pause screen.
        private const float CalmFade = 1.5f;
        private const float LongestStep = 0.5f; // Seconds. The app may have been away for a long time.
        // Feedback: one source for each sound whose pitch changes, and one for all the others.
        private const int Voices = 4;
        private const float BroomFade = 8f;
        private const float WaterFade = 4f;
        private const float WaterFullWithin = 3f; // Metres.
        private const float WaterSilentFrom = 9f;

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
        private readonly AudioSource[] effects = new AudioSource[Voices];
        private readonly AudioSource[] loops = new AudioSource[Soundscape.Loops.Length];
        private readonly float[] loopLevels = new float[Soundscape.Loops.Length];
        private readonly AudioSource[] visitors = new AudioSource[2];
        private readonly float[] visitorLoudness = new float[2];
        private readonly float[] waits = new float[Soundscape.Visitors.Length];
        private readonly Random random = new Random();
        private HotelGame game;
        private int nextVisitor;
        private float calm = 1f;
        private RainSound rain;
        private AudioSource rainLoop;
        private AudioSource thunder;
        private AudioSource drops;
        private AudioSource cat;
        private AudioSource broom;
        private AudioSource water;

        /// <summary>How often a sound was started. Only for tests.</summary>
        public int TimesPlayed(SoundKind kind) => counts.TryGetValue(kind, out int count) ? count : 0;
        private readonly Dictionary<SoundKind, int> counts = new Dictionary<SoundKind, int>();

        public bool IsSweeping => broom.isPlaying && broom.volume > 0f;

        /// <summary>How loud a long ambience loop or the rain is now. Only for tests.</summary>
        public float LoopVolume(SoundKind kind)
        {
            if (kind == SoundKind.Rain) return rainLoop.isPlaying ? rainLoop.volume : 0f;
            int i = Array.IndexOf(Soundscape.Loops, kind);
            return i >= 0 && loops[i].isPlaying ? loops[i].volume : 0f;
        }

        private static int Volume
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(VolumeKey, 0), 0, Volumes.Length - 1);
            set => PlayerPrefs.SetInt(VolumeKey, value);
        }

        private void Start()
        {
            game = director.Game;
            // The short sounds are ready at once. The ambience takes longer and follows, one in each frame.
            foreach (SoundKind kind in Enum.GetValues(typeof(SoundKind)))
            {
                if (!IsAmbience(kind) && !SoundMaker.IsMusic(kind)) clips[kind] = ClipFor(kind);
            }
            for (int i = 0; i < effects.Length; i++) effects[i] = NewSource();
            for (int i = 0; i < visitors.Length; i++) visitors[i] = NewSource();
            for (int i = 0; i < loops.Length; i++)
            {
                loops[i] = NewSource();
                loops[i].loop = true;
                loops[i].volume = 0f;
            }
            for (int i = 0; i < waits.Length; i++) waits[i] = -1f;
            rain = new RainSound(random.NextDouble);
            rainLoop = NewSource();
            rainLoop.loop = true;
            rainLoop.volume = 0f;
            thunder = NewSource();
            drops = NewSource();
            cat = NewSource();
            StartStreet();
            StartMusic();
            StartCoroutine(MakeAmbience());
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
            game.CatPetted += PlayPurr;
            game.CatCame += PlayMeow;
            game.CatNamed += PlayMeow;
        }

        private void OnDestroy()
        {
            foreach (AudioClip clip in clips.Values)
            {
                if (clip != null && !IsRecording(clip)) Destroy(clip);
            }
            if (bump != null) bump.Happened -= PlayBump;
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
            game.CatPetted -= PlayPurr;
            game.CatCame -= PlayMeow;
            game.CatNamed -= PlayMeow;
        }

        // Made after the loops, one in each frame.
        private static readonly SoundKind[] Later = { SoundKind.Rain, SoundKind.Purr, SoundKind.Meow, SoundKind.Drip, SoundKind.Thunder, SoundKind.Engine, SoundKind.Cluck, SoundKind.BikeBell, SoundKind.Bowl, SoundKind.HandWater };

        private static bool IsAmbience(SoundKind kind) => Array.IndexOf(Soundscape.Loops, kind) >= 0 || Array.IndexOf(Soundscape.Visitors, kind) >= 0 || Array.IndexOf(Later, kind) >= 0;

        private IEnumerator MakeAmbience()
        {
            for (int i = 0; i < loops.Length; i++)
            {
                SoundKind kind = Soundscape.Loops[i];
                clips[kind] = ClipFor(kind);
                loops[i].clip = clips[kind];
                yield return null;
            }
            foreach (SoundKind kind in Later)
            {
                clips[kind] = ClipFor(kind);
                if (kind == SoundKind.Rain) rainLoop.clip = clips[kind];
                if (kind == SoundKind.Engine) engine.clip = clips[kind];
                if (kind == SoundKind.HandWater) handWater.clip = clips[kind];
                yield return null;
            }
            foreach (SoundKind kind in Soundscape.Visitors)
            {
                clips[kind] = ClipFor(kind);
                yield return null;
            }
        }

        private AudioClip ClipFor(SoundKind kind)
        {
            AudioClip recording = replacements != null ? replacements.Find(kind) : null;
            if (recording != null) return recording;
            return ClipOf(kind, SoundMaker.Make(kind));
        }

        private static AudioClip ClipOf(SoundKind kind, float[] sound)
        {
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
        private void PlayPurr() => PlayFrom(cat, SoundKind.Purr, 1f, 0.03f);

        /// <summary>Only when it comes for the first time and when it gets its name.</summary>
        private void PlayMeow()
        {
            if (!game.IsSkipping) PlayFrom(cat, SoundKind.Meow, 1f, 0.04f);
        }

        private void PlayTap() => Play(SoundKind.Tap);

        private void Play(SoundKind kind)
        {
            float gap = game.IsSkipping && kind != SoundKind.Tap ? GapWhenSkipping : kind == SoundKind.Alert ? GapOfAlerts : ShortestGap;
            if (playedAt.TryGetValue(kind, out float last) && Time.unscaledTime - last < gap) return;
            playedAt[kind] = Time.unscaledTime;
            counts[kind] = TimesPlayed(kind) + 1;
            int which = kind == SoundKind.Tap ? 0 : kind == SoundKind.Money ? 1 : kind == SoundKind.Alert ? 2 : 3;
            // What is heard often is a little different every time.
            float spread = which == 0 ? 0.06f : which == 1 ? 0.04f : which == 2 ? 0.015f : 0f;
            effects[which].pitch = 1f + Vary(spread);
            effects[which].PlayOneShot(clips[kind]);
        }

        /// <summary>A sound of the weather or the cat. It is soft and doesn't matter, so without its clip nothing happens.</summary>
        private void PlayFrom(AudioSource source, SoundKind kind, float loud, float spread)
        {
            if (!clips.TryGetValue(kind, out AudioClip clip)) return;
            source.pitch = 1f + Vary(spread);
            source.PlayOneShot(clip, loud);
            counts[kind] = TimesPlayed(kind) + 1;
        }

        /// <summary>A number between minus and plus "most".</summary>
        private float Vary(float most) => (float)(random.NextDouble() * 2 - 1) * most;

        private void Update()
        {
            int minute = game.Clock.MinuteOfDay;
            UpdateAmbience(minute);
            UpdateStreet();
            UpdateMusic();
            Fade(broom, OwnerSweeps ? 1f : 0f, BroomFade);
            Fade(water, WaterVolume, WaterFade);
        }

        private void UpdateAmbience(int minute)
        {
            bool isWaiting = Time.timeScale == 0f; // The title and pause screen.
            calm = Mathf.MoveTowards(calm, isWaiting ? WaitingAmbience : 1f, CalmFade * Time.unscaledDeltaTime);

            UpdateRain(isWaiting);

            for (int i = 0; i < loops.Length; i++)
            {
                if (loops[i].clip == null) continue; // Not made yet.
                loopLevels[i] = Mathf.MoveTowards(loopLevels[i], Soundscape.LoopLevel(Soundscape.Loops[i], minute), LoopFade * Time.unscaledDeltaTime);
                loops[i].volume = loopLevels[i] * Soundscape.LoopInRain(Soundscape.Loops[i], rain.Level) * calm * UnderMusic;
                Keep(loops[i]);
            }
            for (int i = 0; i < visitors.Length; i++) visitors[i].volume = visitorLoudness[i] * (1f - rain.Level) * calm * UnderMusic;

            // Nobody new comes while the game waits, or while hours pass in seconds.
            if (isWaiting || game.IsSkipping) return;
            float passed = Mathf.Min(Time.unscaledDeltaTime, 0.1f); // The app may have been away for a long time.
            for (int i = 0; i < waits.Length; i++)
            {
                SoundKind kind = Soundscape.Visitors[i];
                float pause = Soundscape.Pause(kind, minute, rain);
                if (pause <= 0f || !clips.ContainsKey(kind)) waits[i] = -1f;
                else if (waits[i] < 0f) waits[i] = pause * (0.2f + (float)random.NextDouble() * 0.6f);
                else if ((waits[i] -= passed) <= 0f)
                {
                    Visit(kind);
                    waits[i] = pause * (0.6f + (float)random.NextDouble() * 0.9f);
                }
            }
        }

        /// <summary>The rain itself, thunder far away, and the drops that still fall afterwards.</summary>
        private void UpdateRain(bool isWaiting)
        {
            rain.Pass((float)game.RainStrength, Mathf.Min(Time.unscaledDeltaTime, LongestStep), isWaiting || game.IsSkipping);
            if (rainLoop.clip != null)
            {
                rainLoop.volume = rain.Level * calm;
                Keep(rainLoop);
            }
            thunder.volume = drops.volume = cat.volume = calm;
            if (rain.IsThunderDue)
            {
                thunder.panStereo = Vary(0.4f);
                PlayFrom(thunder, SoundKind.Thunder, 0.75f + (float)random.NextDouble() * 0.25f, 0.08f);
            }
            if (rain.IsDripDue)
            {
                drops.panStereo = Vary(0.7f);
                PlayFrom(drops, SoundKind.Drip, 0.4f + (float)random.NextDouble() * 0.6f, 0.22f);
            }
        }

        /// <summary>A bird, the motorbike, the tokek or the frogs: each time from a little elsewhere, nearer or further.</summary>
        private void Visit(SoundKind kind)
        {
            AudioSource source = visitors[nextVisitor];
            visitorLoudness[nextVisitor] = 0.65f + (float)random.NextDouble() * 0.35f;
            nextVisitor = (nextVisitor + 1) % visitors.Length;
            source.clip = clips[kind];
            source.pitch = 1f + Vary(kind == SoundKind.Gecko ? 0.03f : 0.08f);
            source.panStereo = Vary(0.6f);
            source.volume = visitorLoudness[Array.IndexOf(visitors, source)] * (1f - rain.Level) * calm;
            source.Play();
            counts[kind] = TimesPlayed(kind) + 1;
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
            Keep(source);
        }

        private static void Keep(AudioSource source)
        {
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

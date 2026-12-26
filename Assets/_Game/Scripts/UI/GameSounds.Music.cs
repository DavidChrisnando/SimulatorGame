using System.Collections;
using System.Threading.Tasks;
using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// The owner's song, dance and exercise at the daybed, the music and exercise on the street, and the tap in the yard. There is only
    /// one piece of music at a time. It runs along with the moves of the people, so whoever dances steps on the beat.
    /// </summary>
    public sealed partial class GameSounds
    {
        private const float MusicFade = 1.4f;
        private const float AmbienceUnderMusic = 0.45f; // What is left of it.
        private const float HumOnGuitar = 0.75f;
        private const int HumEvery = 3; // Rounds of the guitar.
        private const float MostLate = 0.15f; // Seconds. After a longer break the music fades and comes back in time.
        private const float HardlyLate = 0.04f;
        private const float CatchUp = 0.006f; // Of the speed, which nobody hears.

        private RestSpot rest;
        private WashSpot wash;
        private StreetGathering gathering;
        private Vector3 gatheringPlace;
        private AudioSource music;
        private AudioSource hum;
        private AudioSource handWater;
        private SoundKind? playing; // What the source of the music holds.
        private SoundKind? inWork;
        private float songBegan;
        private bool wasSinging;

        /// <summary>The music that can be heard now, or null. Only for tests.</summary>
        public SoundKind? MusicNow => music.isPlaying && music.volume > 0f ? playing : null;

        private float UnderMusic => 1f - (1f - AmbienceUnderMusic) * Mathf.Max(music.volume, hum.volume);

        private void StartMusic()
        {
            rest = FindFirstObjectByType<RestSpot>();
            wash = FindFirstObjectByType<WashSpot>();
            gathering = FindFirstObjectByType<StreetGathering>();
            var spot = FindFirstObjectByType<GatheringSpot>();
            if (spot != null) gatheringPlace = spot.transform.position;
            music = NewQuietLoop();
            hum = NewQuietLoop();
            handWater = NewQuietLoop();
        }

        private AudioSource NewQuietLoop()
        {
            AudioSource source = NewSource();
            source.loop = true;
            source.volume = 0f;
            return source;
        }

        private void UpdateMusic()
        {
            bool isWaiting = Time.timeScale == 0f;
            bool runs = !isWaiting && wash != null && wash.IsWaterRunning;
            if (handWater.clip != null) Fade(handWater, runs ? Nearness(wash.transform.position, HensSilentFrom) : 0f, WaterFade);

            bool sings = rest != null && rest.Now == Moment.Sing;
            if (sings && !wasSinging) songBegan = Time.time;
            wasSinging = sings;

            SoundKind? wanted = WantedMusic(out float loud, out float side);
            if (isWaiting) loud = 0f;
            if (wanted.HasValue) Prepare(wanted.Value);
            if (wanted == SoundKind.Guitar) Prepare(SoundKind.Song);

            // Another piece waits until the one before has faded.
            if (playing != wanted && music.volume <= 0f && wanted.HasValue && clips.TryGetValue(wanted.Value, out AudioClip clip))
            {
                music.Stop();
                music.clip = clip;
                playing = wanted;
            }
            // The owner's song begins with the owner. Everybody else moves by one clock, the same as in WalkMotion.
            PlayInTime(music, playing == wanted && wanted.HasValue ? loud : 0f, side, playing == SoundKind.Song ? Time.time - songBegan : Time.time);

            if (hum.clip == null && clips.TryGetValue(SoundKind.Song, out AudioClip song)) hum.clip = song;
            bool hums = playing == SoundKind.Guitar && wanted == playing && (int)(Time.time / SoundMaker.MusicSeconds) % HumEvery == 1;
            if (hum.clip != null) PlayInTime(hum, hums ? loud * HumOnGuitar : 0f, side, Time.time);
        }

        /// <summary>What the owner does comes before the people on the street.</summary>
        private SoundKind? WantedMusic(out float loud, out float side)
        {
            loud = 1f;
            side = 0f;
            if (game.IsSkipping) return null;
            switch (rest != null ? rest.Now : null)
            {
                case Moment.Sing: return SoundKind.Song;
                case Moment.Dance: return SoundKind.Dance;
                case Moment.Exercise: return SoundKind.Senam;
            }
            if (gathering == null || !gathering.HasStarted || gathering.Now == Gathering.None) return null;
            loud = Nearness(gatheringPlace, StreetSilentFrom);
            side = Side(gatheringPlace);
            if (loud <= 0f) return null;
            return gathering.Now == Gathering.Music ? SoundKind.Guitar : SoundKind.Senam;
        }

        /// <summary>Fades a loop in at the right place and keeps it there.</summary>
        private void PlayInTime(AudioSource source, float loud, float side, float seconds)
        {
            source.panStereo = side;
            if (source.clip == null) return;
            float length = source.clip.length;
            if (source.isPlaying)
            {
                float late = Mathf.Repeat(seconds - source.time + length / 2f, length) - length / 2f;
                if (Mathf.Abs(late) > MostLate) loud = 0f;
                source.pitch = 1f + (Mathf.Abs(late) > HardlyLate ? Mathf.Sign(late) * CatchUp : 0f);
            }
            bool wasSilent = !source.isPlaying;
            Fade(source, loud, MusicFade);
            if (!wasSilent || !source.isPlaying) return;
            source.pitch = 1f;
            source.time = Mathf.Min(Mathf.Repeat(seconds, length), length - 0.01f);
        }

        /// <summary>Made when it is first needed, beside the game, so the picture never stops for it.</summary>
        private void Prepare(SoundKind kind)
        {
            if (inWork.HasValue || clips.ContainsKey(kind)) return;
            inWork = kind;
            StartCoroutine(MakeMusic(kind));
        }

        private IEnumerator MakeMusic(SoundKind kind)
        {
            AudioClip recording = replacements != null ? replacements.Find(kind) : null;
            if (recording == null)
            {
                Task<float[]> work = Task.Run(() => SoundMaker.Make(kind));
                while (!work.IsCompleted) yield return null;
                recording = ClipOf(kind, work.Result);
            }
            clips[kind] = recording;
            inWork = null;
        }
    }
}

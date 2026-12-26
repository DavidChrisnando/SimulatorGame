using UnityEngine;

namespace HotelJuragan.Gameplay
{
    /// <summary>
    /// Someone who works in one place all day: they wave when the owner comes by and stretch now and then. It is only to look at.
    /// </summary>
    public sealed class Habits : MonoBehaviour
    {
        private const float SeesOwnerAt = 3.5f; // In metres.
        private const float ForgetsOwnerAt = 6f;
        private const float WaveSeconds = 2f;
        private const float SecondsBetweenWaves = 40f;
        private const float StretchSeconds = 4f;
        private const float ShortestPause = 18f;
        private const float LongestPause = 40f;

        [SerializeField] private HotelDirector director;

        private bool isOwnerNear;
        private float nextWaveAt;
        private float nextStretchAt;

        private void OnEnable() => nextStretchAt = Time.time + Random.Range(ShortestPause, LongestPause);

        private void Update()
        {
            if (director.Game.IsSkipping) return;
            float distance = Vector3.Distance(transform.position, director.OwnerPosition);
            bool comesNear = !isOwnerNear && distance < SeesOwnerAt;
            isOwnerNear = distance < (isOwnerNear ? ForgetsOwnerAt : SeesOwnerAt);
            if (comesNear && Time.time >= nextWaveAt)
            {
                nextWaveAt = Time.time + SecondsBetweenWaves;
                Play(PersonMove.Wave, WaveSeconds);
            }
            else if (Time.time >= nextStretchAt && !isOwnerNear) // Not while someone talks to them.
            {
                Play(PersonMove.Stretch, StretchSeconds);
                nextStretchAt = Time.time + Random.Range(ShortestPause, LongestPause);
            }
        }

        private void Play(PersonMove move, float seconds)
        {
            WalkMotion body = WalkMotion.Of(this);
            if (body != null) body.Play(move, seconds);
        }
    }
}

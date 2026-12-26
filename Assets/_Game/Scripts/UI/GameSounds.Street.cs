using HotelJuragan.Core;
using HotelJuragan.Gameplay;
using UnityEngine;

namespace HotelJuragan.UI
{
    /// <summary>
    /// What is heard only near by: the engine of whatever drives past, the bell of the becak and of a delivery that has to wait, the food
    /// seller's bowl and the hens. They are quiet, never two of the short ones at once, and they get softer with the distance to the owner.
    /// </summary>
    public sealed partial class GameSounds
    {
        private const float StreetFullWithin = 3f; // Metres.
        private const float StreetSilentFrom = 17f;
        private const float HensSilentFrom = 9f;
        private const float EngineLoud = 0.75f;
        private const float EngineFade = 1.6f;
        private const float CarPitch = 0.72f;
        private const float RingsEvery = 4f;
        private const float RestAfterShort = 2.2f; // Seconds without another short sound.

        private TrafficLife traffic;
        private DeliveryView deliveries;
        private OwnerBump bump;
        private AnimalLife animals;
        private AudioSource engine;
        private AudioSource nearby;
        private Transform ear;
        private float untilCluck = 4f;
        private float untilBowl;
        private float untilBell;
        private float untilRing;
        private float restLeft;

        private void StartStreet()
        {
            traffic = FindFirstObjectByType<TrafficLife>();
            animals = FindFirstObjectByType<AnimalLife>();
            deliveries = FindFirstObjectByType<DeliveryView>();
            bump = interactor.GetComponent<OwnerBump>();
            if (bump != null) bump.Happened += PlayBump;
            ear = Camera.main != null ? Camera.main.transform : transform;
            engine = NewSource();
            engine.loop = true;
            engine.volume = 0f;
            nearby = NewSource();
        }

        private void UpdateStreet()
        {
            bool isWaiting = Time.timeScale == 0f;
            UpdateEngine(isWaiting);
            nearby.volume = calm * (1f - 0.6f * rain.Level);
            if (isWaiting || game.IsSkipping) return;
            float passed = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            restLeft -= passed;
            untilCluck -= passed;
            untilBowl -= passed;
            untilBell -= passed;
            untilRing -= passed;
            if (restLeft > 0f) return;

            if (deliveries != null && untilRing <= 0f && deliveries.IsAskingToPass)
            {
                Vector3 place = deliveries.Current.position;
                PlayNear(SoundKind.BikeBell, place, Nearness(place, StreetSilentFrom), 0.02f);
                untilRing = RingsEvery;
            }
            else if (traffic != null && traffic.IsPassing(Ride.Becak) && untilBell <= 0f)
            {
                // Once when it comes, and again if someone stands in its way.
                float loud = Nearness(traffic.PlaceOf(Ride.Becak), StreetSilentFrom);
                if (loud > 0.25f || traffic.IsAskingToPass(Ride.Becak)) PlayNear(SoundKind.BikeBell, traffic.PlaceOf(Ride.Becak), loud, 0.02f);
                if (loud > 0.25f) untilBell = traffic.IsAskingToPass(Ride.Becak) ? 9f : 25f;
            }
            else if (traffic != null && traffic.IsPassing(Ride.FoodCart) && untilBowl <= 0f)
            {
                PlayNear(SoundKind.Bowl, traffic.PlaceOf(Ride.FoodCart), Nearness(traffic.PlaceOf(Ride.FoodCart), StreetSilentFrom), 0.03f);
                untilBowl = 5f + (float)random.NextDouble() * 5f;
            }
            else if (animals != null && animals.ChickensAreOut && untilCluck <= 0f)
            {
                float hen = Nearness(AnimalLife.HenPlace, HensSilentFrom), rooster = Nearness(AnimalLife.RoosterPlace, HensSilentFrom);
                PlayNear(SoundKind.Cluck, hen >= rooster ? AnimalLife.HenPlace : AnimalLife.RoosterPlace, Mathf.Max(hen, rooster) * 0.8f, 0.09f);
                untilCluck = 6f + (float)random.NextDouble() * 9f;
            }
        }

        private void PlayBump(Vector3 vehicle) => Play(SoundKind.Bump);

        /// <summary>One engine for all, which follows the loudest of them. It runs slower while the vehicle waits.</summary>
        private void UpdateEngine(bool isWaiting)
        {
            if (engine.clip == null) return; // Not made yet.
            float loudest = 0f;
            for (Ride ride = Ride.Motorbike; traffic != null && ride <= Ride.Car; ride++)
            {
                if (!traffic.IsPassing(ride) || !traffic.HasEngine(ride)) continue;
                float loud = Nearness(traffic.PlaceOf(ride), StreetSilentFrom) * (0.45f + 0.55f * traffic.SpeedOf(ride));
                if (loud <= loudest) continue;
                loudest = loud;
                engine.pitch = (ride == Ride.Car ? CarPitch : 1f) * (0.72f + 0.38f * traffic.SpeedOf(ride));
                engine.panStereo = Side(traffic.PlaceOf(ride));
            }
            float wanted = isWaiting ? 0f : loudest * EngineLoud * calm * (1f - 0.5f * rain.Level);
            Fade(engine, wanted, EngineFade);
        }

        private void PlayNear(SoundKind kind, Vector3 place, float loud, float spread)
        {
            if (loud < 0.03f) return;
            nearby.panStereo = Side(place);
            PlayFrom(nearby, kind, loud, spread);
            restLeft = RestAfterShort;
        }

        /// <summary>1 close to the owner, and 0 from this distance on.</summary>
        private float Nearness(Vector3 place, float silentFrom)
        {
            float near = Mathf.InverseLerp(silentFrom, StreetFullWithin, Vector3.Distance(interactor.transform.position, place));
            return near * near;
        }

        /// <summary>Left or right of the player's picture.</summary>
        private float Side(Vector3 place) => Mathf.Clamp(Vector3.Dot(place - interactor.transform.position, ear.right) / 12f, -0.7f, 0.7f);
    }
}

using System;

namespace HotelJuragan.Core
{
    /// <summary>
    /// What is heard of the rain: how loud it is, when it thunders far away and when a drop still falls afterwards.
    /// It counts real seconds, because in skipped time a whole rain passes in one or two of them. GameSounds does the playing.
    /// </summary>
    public sealed class RainSound
    {
        private const float Fade = 0.25f; // How much the loudness changes in a second.
        private const float Heavy = 0.9f;
        private const double NoThunder = 0.2; // Of all rains.
        private const double OneThunder = 0.75; // Up to here one, and above it two.
        private const float ShortestToThunder = 3f; // Seconds of heavy rain.
        private const float LongestToThunder = 10f;
        private const float ShortestBetween = 16f;
        private const float LongestBetween = 24f;
        private const float DripsFor = 20f; // Seconds after a long rain.
        private const float DripsUnder = 0.4f; // Before that, the rain hides them.
        private const float FreshFor = 45f;

        private readonly Func<double> random;
        private bool wasRaining;
        private int thunders;
        private float untilThunder;
        private float wet;
        private float untilDrip;
        private float freshLeft;

        /// <param name="random">Gives numbers from 0 to 1.</param>
        public RainSound(Func<double> random) => this.random = random ?? throw new ArgumentNullException(nameof(random));

        /// <summary>From 0 to 1: how loud the rain is.</summary>
        public float Level { get; private set; }

        /// <summary>True for one step.</summary>
        public bool IsThunderDue { get; private set; }

        /// <summary>True for one step.</summary>
        public bool IsDripDue { get; private set; }

        /// <summary>It has just rained, which the frogs like.</summary>
        public bool IsFresh => freshLeft > 0f;

        /// <param name="strength">HotelGame.RainStrength.</param>
        /// <param name="isHurried">The game waits, or hours pass in seconds. Then only the loudness changes.</param>
        public void Pass(float strength, float seconds, bool isHurried)
        {
            IsThunderDue = IsDripDue = false;
            float step = Fade * seconds;
            Level = Math.Max(Level - step, Math.Min(Level + step, strength));
            bool isRaining = strength > 0f;
            if (isRaining && !wasRaining) PlanThunder();
            wasRaining = isRaining;
            if (isRaining)
            {
                wet = Math.Max(wet, Level);
                untilDrip = 0f;
                freshLeft = wet > 0.5f ? FreshFor : 0f;
            }
            if (isHurried) return;
            if (isRaining) WaitForThunder(strength, seconds);
            else Dry(seconds);
        }

        private void PlanThunder()
        {
            double chance = random();
            thunders = chance < NoThunder ? 0 : chance < OneThunder ? 1 : 2;
            untilThunder = Between(ShortestToThunder, LongestToThunder);
        }

        private void WaitForThunder(float strength, float seconds)
        {
            if (thunders == 0 || Math.Min(strength, Level) < Heavy) return;
            untilThunder -= seconds;
            if (untilThunder > 0f) return;
            IsThunderDue = true;
            thunders--;
            untilThunder = Between(ShortestBetween, LongestBetween);
        }

        /// <summary>The drops come more and more seldom.</summary>
        private void Dry(float seconds)
        {
            freshLeft = Math.Max(0f, freshLeft - seconds);
            wet = Math.Max(0f, wet - seconds / DripsFor);
            if (wet <= 0f || Level > DripsUnder) return;
            untilDrip -= seconds;
            if (untilDrip > 0f) return;
            IsDripDue = true;
            untilDrip = (0.4f + 2.4f * (1f - wet)) * Between(0.6f, 1.4f);
        }

        private float Between(float least, float most) => least + (most - least) * (float)random();
    }
}

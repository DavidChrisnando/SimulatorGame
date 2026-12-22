using System;

namespace HotelJuragan.Core
{
    // Saved games store these as numbers, so add new ones only at the end.
    public enum Skill { Cleaning, Repair, Cooking, Laundry }
    public enum Worker { Owner, Sari }
    public enum JobKind { CleanRoom, MinorRepair, StandardRepair, MajorRepair, Breakfast, Laundry }

    /// <summary>One row of the table with all jobs: how long the job takes at each level, and what the worker learns from it.</summary>
    [Serializable]
    public sealed class JobTime
    {
        public JobKind kind;
        public Skill skill;
        /// <summary>For level 1, 2 and so on, in real seconds at normal speed.</summary>
        public int[] seconds;
        public int xp;
    }

    /// <summary>What one worker has learned. Each skill counts on its own, and only finished jobs add to it.</summary>
    [Serializable]
    public sealed class WorkerSkills
    {
        public Worker worker;
        /// <summary>One number for each skill, in the order of the Skill list.</summary>
        public int[] xp = new int[Enum.GetValues(typeof(Skill)).Length];

        public int XpOf(Skill skill) => (int)skill < xp.Length ? xp[(int)skill] : 0;

        internal void Add(Skill skill, int points, int most)
        {
            // An older save may know fewer skills.
            if (xp.Length <= (int)skill) Array.Resize(ref xp, (int)skill + 1);
            xp[(int)skill] = Math.Min(most, xp[(int)skill] + points);
        }

        internal WorkerSkills Copy() => new WorkerSkills { worker = worker, xp = (int[])xp.Clone() };
    }

    /// <summary>What a worker learned from one finished job.</summary>
    public readonly struct SkillGain
    {
        public readonly Worker Worker;
        public readonly Skill Skill;
        public readonly int Xp;
        public readonly int Level;
        public readonly bool IsNewLevel;
        /// <summary>The work that taught it.</summary>
        public readonly JobKind Job;

        public SkillGain(Worker worker, Skill skill, int xp, int level, bool isNewLevel, JobKind job)
        {
            Worker = worker;
            Skill = skill;
            Xp = xp;
            Level = level;
            IsNewLevel = isNewLevel;
            Job = job;
        }
    }
}

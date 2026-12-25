using System;
using System.Linq;

namespace HotelJuragan.Core
{
    /// <summary>
    /// One piece of work that takes time, such as cleaning a room. It remembers how much is done and by whom, so a worker
    /// can stop halfway and someone else can finish. At most one worker is busy with it.
    /// </summary>
    [Serializable]
    public sealed class Job
    {
        private const double AlmostNothing = 0.000001;

        public JobKind kind;
        /// <summary>0 for breakfast and the laundry, which aren't in a room.</summary>
        public int roomNumber;
        /// <summary>From 0 to 1.</summary>
        public double done;
        /// <summary>The sheet and soap for this job, or the soap for the laundry, were taken from the stock. It never takes a second set.</summary>
        public bool hasSet;
        /// <summary>That sheet replaces a dirty one, which goes to the laundry.</summary>
        public bool tookSheet;
        public bool isRunning;
        /// <summary>Who is busy with it. Only counts while it runs.</summary>
        public Worker worker;
        /// <summary>The part each worker did, in the order of the Worker list. Together they are the same as done.</summary>
        public double[] shares = new double[Enum.GetValues(typeof(Worker)).Length];

        public bool IsDone => done >= 1.0;

        public bool IsBusy(Worker someone) => isRunning && worker == someone;

        public void Start(Worker someone)
        {
            worker = someone;
            isRunning = true;
        }

        public void Pause() => isRunning = false;

        /// <summary>Adds the work of the current worker. The time is how long this worker would need for the whole job.</summary>
        public void Work(double seconds, double secondsForAll)
        {
            if (!isRunning || IsDone) return;
            double left = 1.0 - done;
            double part = secondsForAll <= 0 ? left : Math.Min(left, seconds / secondsForAll);
            shares[(int)worker] += part;
            done += part;
            if (1.0 - done < AlmostNothing) done = 1.0;
        }

        /// <summary>Divides the experience by what each worker did. The points that are left over go to the one who finished.</summary>
        public int[] Divide(int xp)
        {
            int[] points = shares.Select(share => (int)Math.Floor(xp * share + AlmostNothing)).ToArray();
            points[(int)worker] += xp - points.Sum();
            return points;
        }

        /// <summary>False if a damaged save holds numbers that can't be true.</summary>
        internal bool IsPossible()
        {
            // A cleaned room can wait for its bed to be made. Other work is gone as soon as it is done.
            return done >= 0 && (done < 1 || (done <= 1 && kind == JobKind.CleanRoom)) && Enum.IsDefined(typeof(Worker), worker) && Enum.IsDefined(typeof(JobKind), kind)
                && shares != null && shares.All(share => share >= 0) && Math.Abs(shares.Sum() - done) < 0.001;
        }

        public Job Copy()
        {
            var copy = (Job)MemberwiseClone();
            copy.shares = new double[Enum.GetValues(typeof(Worker)).Length];
            Array.Copy(shares, copy.shares, Math.Min(shares.Length, copy.shares.Length));
            return copy;
        }
    }
}

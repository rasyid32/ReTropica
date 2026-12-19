using System;

namespace ReTropica.Restoration
{
    public sealed class RestorationTimer
    {
        internal RestorationTimer(double startedAt, int durationSeconds)
        {
            StartedAt = startedAt;
            DurationSeconds = durationSeconds;
        }

        public double StartedAt { get; }
        public int DurationSeconds { get; }
        public double Elapsed { get; private set; }
        public double Remaining => DurationSeconds - Elapsed;
        public float Progress => (float)(Elapsed / DurationSeconds);
        public bool IsElapsed => Elapsed >= DurationSeconds;

        internal void Sample(double gameTime)
        {
            Elapsed = Math.Max(Elapsed, Math.Min(DurationSeconds, gameTime - StartedAt));
        }
    }
}

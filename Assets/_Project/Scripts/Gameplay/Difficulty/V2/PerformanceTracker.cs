using System;

namespace SkyBlock.Difficulty
{
    public sealed class PerformanceTracker
    {
        private readonly DdaSettings settings;
        private readonly float[] recent = new float[10];
        private readonly bool[] recentClears = new bool[10];
        private int count, next, previousDeadCells;

        public int Turns { get; private set; }
        public int NoClearStreak { get; private set; }
        public int RecentCombos { get; private set; }
        public float RecentClearRate { get; private set; }
        public float Value { get; private set; }

        public PerformanceTracker(DdaSettings settings)
        {
            this.settings = settings;
            Reset();
        }

        public void Reset()
        {
            count = next = Turns = previousDeadCells = NoClearStreak = RecentCombos = 0;
            RecentClearRate = 0f;
            Value = settings.StartPerformance;
            Array.Clear(recentClears, 0, recentClears.Length);
        }

        public void NoteBoard(BoardMetrics board) => previousDeadCells = board.DeadCells;

        public void Record(int lines, int combo, BoardMetrics board, int catalogPositions, double seconds = -1)
        {
            if (lines > 0)
            {
                NoClearStreak = 0;
                RecentCombos = combo;
            }
            else
            {
                NoClearStreak++;
                if (NoClearStreak >= 3) RecentCombos = 0;
            }

            float mobility = DdaMath.Unit(board.TotalLegal / (float)Math.Max(1, catalogPositions));
            float deadAvoidance = board.DeadCells > previousDeadCells ? 0f : 1f;
            var s = settings;
            float combined = (lines > 0 ? s.ClearWeight : 0f) + (lines > 1 ? s.MultiClearWeight : 0f) +
                s.ComboWeight * DdaMath.Unit(combo / s.ComboReference) + s.MobilityWeight * mobility +
                s.DeadCellWeight * deadAvoidance;
            combined /= s.ClearWeight + s.MultiClearWeight + s.ComboWeight + s.MobilityWeight + s.DeadCellWeight;
            if (s.UseTimingSignal && seconds >= 0)
            {
                float bounded = (float)Math.Min(s.MaxTimingSeconds, seconds);
                float speed = DdaMath.Unit(s.FastSeconds / Math.Max(s.FastSeconds, bounded));
                combined = DdaMath.Lerp(combined, speed, s.TimingWeight);
            }

            recent[next] = DdaMath.Unit(combined);
            recentClears[next] = lines > 0;
            next = (next + 1) % recent.Length;
            count = Math.Min(s.PerformanceWindow, count + 1);
            Turns++;
            NoteBoard(board);

            int clearHits = 0;
            float ema = s.StartPerformance;
            float step = 2f / (s.EmaTurns + 1);
            for (int i = count; i > 0; i--)
            {
                int idx = (recent.Length + next - i) % recent.Length;
                ema = DdaMath.Lerp(ema, recent[idx], step);
                if (recentClears[idx]) clearHits++;
            }
            RecentClearRate = count > 0 ? clearHits / (float)count : 0f;
            Value = ema;
        }
    }

    public sealed class ScoreHistory
    {
        private readonly int[] scores = new int[10];
        public int CompletedRuns { get; private set; }
        public int Count { get; private set; }
        public int GetNewest(int index) => scores[index];

        public void Restore(int completed, int[] newestFirst)
        {
            Count = Math.Min(scores.Length, newestFirst.Length);
            for (int i = 0; i < Count; i++)
                scores[i] = Math.Max(0, newestFirst[i]);
            CompletedRuns = Math.Max(Count, completed);
        }

        public void Complete(int score)
        {
            if (CompletedRuns < int.MaxValue) CompletedRuns++;
            Count = Math.Min(scores.Length, Count + 1);
            for (int i = Count - 1; i > 0; i--)
                scores[i] = scores[i - 1];
            scores[0] = Math.Max(0, score);
        }

        public int Percentile(DdaSettings s)
        {
            int length = Math.Min(Count, s.HistoryRuns);
            if (length == 0) return 0;
            Span<int> sorted = stackalloc int[10];
            for (int i = 0; i < length; i++)
            {
                int j = i;
                while (j > 0 && sorted[j - 1] > scores[i])
                {
                    sorted[j] = sorted[j - 1];
                    j--;
                }
                sorted[j] = scores[i];
            }
            int index = Math.Max(0, (int)Math.Ceiling(s.RecentReferencePercentile * length) - 1);
            return sorted[index];
        }
    }
}

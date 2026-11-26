using System;

namespace SkyBlock.Difficulty
{
    public struct DifficultyDecision
    {
        public float Ratio, ScoreProgress, Performance, Raw, Index, Effective, Pressure, Relief;
        public TierWeights Weights;
        public bool FirstRuns, RequiresClear, FreshBoardRelief, RescueActive;
        public int MaxHard, RescueRemaining, RescueCooldownRemaining;
    }

    public sealed class DifficultyEvaluator
    {
        private readonly DdaSettings settings;
        private readonly bool[] rescueWindow = new bool[50];
        private int highPressureStreak, rescueRemaining, rescueCooldown, rescueWindowIndex, rescueWindowCount;
        private float reliefBoost, index, reference;
        private bool firstRuns;
        public int BestAtStart { get; private set; }
        public float Reference => reference;

        public DifficultyEvaluator(DdaSettings settings) => this.settings = settings;

        public void Reset(int bestAtStart, ScoreHistory history)
        {
            var s = settings;
            BestAtStart = Math.Max(0, bestAtStart);
            int completed = history?.CompletedRuns ?? 0;
            reference = BestAtStart;
            if (s.UseBlendedReference && completed >= s.BlendAfterRuns && history.Count >= s.BlendAfterRuns)
                reference = DdaMath.Lerp(history.Percentile(s), BestAtStart, s.BestReferenceWeight);
            reference = Math.Max(s.MinReferenceScore, reference);
            firstRuns = completed < s.FirstRunCount || BestAtStart < s.MinReferenceScore;
            highPressureStreak = rescueRemaining = rescueCooldown = rescueWindowIndex = rescueWindowCount = 0;
            Array.Clear(rescueWindow, 0, rescueWindow.Length);
            index = reliefBoost = 0f;
        }

        public DifficultyDecision Evaluate(int score, PerformanceTracker tracker, BoardMetrics board,
            int totalVariants, int hardStreak)
        {
            var s = settings;
            float relativeRatio = Math.Max(0, score) / reference;
            float absoluteRatio = Math.Max(0, score) / (float)Math.Max(100, s.AbsoluteScoreReference);
            float blendedRatio = DdaMath.Lerp(relativeRatio, absoluteRatio, s.AbsoluteScoreBlend);

            float scoreProg = firstRuns
                ? Math.Max(Progress(absoluteRatio), s.FirstRunProgress * DdaMath.Unit(tracker.Turns / (float)s.FirstRunCurveTurns))
                : Progress(blendedRatio);
            float experience = DdaMath.Unit(tracker.Turns / (float)s.ExperienceTurns);
            float turnProg = DdaMath.Unit(tracker.Turns / (float)s.ProgressionTurnsReference);
            float progression = DdaMath.Lerp(scoreProg * experience, turnProg, s.TurnProgressionWeight);

            float raw = s.ScoreWeight * progression + (1f - s.ScoreWeight) * tracker.Value;
            if (firstRuns) raw = Math.Min(raw, s.FirstRunCap);
            index += DdaMath.Clamp(raw - index, -s.MaxDown, s.MaxUp);

            float pressure = Pressure(board, totalVariants, tracker.NoClearStreak);
            highPressureStreak = pressure > s.PressureHigh ? highPressureStreak + 1 : 0;
            reliefBoost = highPressureStreak >= s.HighPressureHands ? s.ReliefBoost : reliefBoost * s.ReliefDecay;

            bool rescueActive = UpdateRescueState(pressure, tracker.NoClearStreak, board.Occupied == 0 && tracker.Turns > 0);
            float t = DdaMath.Ramp(pressure, s.PressureLow, s.PressureHigh);
            bool freshBoardRelief = board.Occupied == 0 && tracker.Turns > 0;
            float reliefBase = rescueActive ? Math.Max(s.RescueStrength, s.ReliefStrength) : s.ReliefStrength;
            float relief = reliefBase * t * t * (3f - 2f * t) +
                Math.Max(reliefBoost, freshBoardRelief ? s.ReliefBoost : 0f);
            if (rescueActive) relief = Math.Max(relief, s.RescueStrength * 0.65f);

            float effective = DdaMath.Unit(index * (1f - DdaMath.Unit(relief)));
            int maxHard = effective < s.NoHardBelow ? 0 :
                effective < s.OneHardBelow ? 1 :
                effective > s.ThreeHardAbove && pressure < s.PressureLow && !rescueActive ? 3 : 2;
            if (hardStreak >= s.MaxHardStreak) maxHard = Math.Min(maxHard, 1);
            if (rescueActive) maxHard = Math.Min(maxHard, 1);

            var tierWeights = Weights(effective);
            if (rescueActive)
            {
                float cut = tierWeights.Hard * (1f - s.RescueHardMultiplier);
                tierWeights.Hard -= cut;
                tierWeights.Easy += cut * 0.6f;
                tierWeights.Medium += cut * 0.4f;
                tierWeights = tierWeights.Normalized(s.MinEasyWeight);
            }

            return new DifficultyDecision
            {
                Ratio = relativeRatio,
                ScoreProgress = progression,
                Performance = tracker.Value,
                Raw = raw,
                Index = index,
                Effective = effective,
                Pressure = pressure,
                Relief = relief,
                FirstRuns = firstRuns,
                RequiresClear = pressure >= s.PressureHigh || (rescueActive && board.ClearCapableVariants > 0),
                FreshBoardRelief = freshBoardRelief,
                RescueActive = rescueActive,
                MaxHard = maxHard,
                RescueRemaining = rescueRemaining,
                RescueCooldownRemaining = rescueCooldown,
                Weights = tierWeights
            };
        }

        private bool UpdateRescueState(float pressure, int noClearStreak, bool freshBoard)
        {
            var s = settings;
            int winLen = Math.Min(rescueWindow.Length, Math.Max(1, s.RescueWindowTrays));
            if (rescueWindow[rescueWindowIndex]) rescueWindowCount--;
            bool triggeredThisTray = false;

            if (freshBoard || pressure <= s.RescueRecoverThreshold)
            {
                rescueRemaining = 0;
            }
            else if (rescueRemaining > 0)
            {
                rescueRemaining--;
                if (rescueRemaining == 0) rescueCooldown = s.RescueCooldownTrays;
            }
            else if (rescueCooldown > 0)
            {
                rescueCooldown--;
            }
            else
            {
                bool struggling = pressure >= s.RescuePressureThreshold ||
                    (noClearStreak >= s.RescueNoClearTurns && pressure >= s.PressureLow);
                if (struggling && rescueWindowCount < s.MaxRescuesPerWindow)
                {
                    rescueRemaining = Math.Max(0, s.RescueDurationTrays - 1);
                    if (rescueRemaining == 0) rescueCooldown = s.RescueCooldownTrays;
                    triggeredThisTray = true;
                }
            }

            rescueWindow[rescueWindowIndex] = triggeredThisTray;
            if (triggeredThisTray) rescueWindowCount++;
            rescueWindowIndex = (rescueWindowIndex + 1) % winLen;
            return triggeredThisTray || rescueRemaining > 0;
        }

        public float Progress(float ratio)
        {
            var keys = settings.ScoreCurve;
            for (int i = 1; i < keys.Length; i++)
                if (ratio <= keys[i].Ratio)
                    return DdaMath.Lerp(keys[i - 1].Progress, keys[i].Progress, DdaMath.Ramp(ratio, keys[i - 1].Ratio, keys[i].Ratio));
            return keys[keys.Length - 1].Progress;
        }

        public TierWeights Weights(float effective)
        {
            var keys = settings.TierCurve;
            for (int i = 1; i < keys.Length; i++)
            {
                if (effective > keys[i].Index) continue;
                float t = DdaMath.Ramp(effective, keys[i - 1].Index, keys[i].Index);
                return TierWeights.Lerp(keys[i - 1].Weights.Normalized(), keys[i].Weights.Normalized(), t)
                    .Normalized(settings.MinEasyWeight);
            }
            return keys[keys.Length - 1].Weights.Normalized(settings.MinEasyWeight);
        }

        public float Pressure(BoardMetrics board, int variants, int noClearStreak = 0)
        {
            var s = settings;
            float o = s.OccupancyPressure * DdaMath.Ramp(board.Occupancy, s.OccupancyLow, s.OccupancyHigh);
            float v = s.ViabilityPressure * (1f - DdaMath.Ramp(board.ViableVariants / (float)Math.Max(1, variants), s.ViabilityLow, s.ViabilityHigh));
            float d = s.DeadPressure * DdaMath.Ramp(board.DeadFraction, s.DeadLow, s.DeadHigh);
            float f = s.FragmentationPressure * DdaMath.Ramp(board.Fragmentation, s.FragmentationLow, s.FragmentationHigh);
            float r = s.RectanglePressure * (1f - DdaMath.Ramp(board.LargestEmptyRectangle, s.RectangleLow, s.RectangleHigh));
            float totalWeight = s.OccupancyPressure + s.ViabilityPressure + s.DeadPressure + s.FragmentationPressure + s.RectanglePressure;
            float basePressure = (o + v + d + f + r) / Math.Max(0.001f, totalWeight);
            float clearDrought = noClearStreak >= s.RescueNoClearTurns ? 0.08f : 0f;
            return DdaMath.Unit(basePressure + clearDrought);
        }
    }
}

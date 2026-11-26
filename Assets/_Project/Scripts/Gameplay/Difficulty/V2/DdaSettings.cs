using System;

namespace SkyBlock.Difficulty
{
    [Serializable]
    public struct TierWeights
    {
        public float Easy, Medium, Hard;

        public TierWeights(float easy, float medium, float hard)
        {
            Easy = easy;
            Medium = medium;
            Hard = hard;
        }

        public float At(int tier) => tier == 0 ? Easy : tier == 1 ? Medium : Hard;

        public TierWeights Normalized(float easyFloor = 0)
        {
            float e = DdaMath.Nonnegative(Easy), m = DdaMath.Nonnegative(Medium), h = DdaMath.Nonnegative(Hard);
            float peak = Math.Max(e, Math.Max(m, h));
            if (peak <= 0) return new TierWeights(1, 0, 0);
            e /= peak;
            m /= peak;
            h /= peak;
            float sum = e + m + h;
            float easy = Math.Max(e / sum, DdaMath.Unit(easyFloor));
            return m + h > 0
                ? new TierWeights(easy, (1 - easy) * m / (m + h), (1 - easy) * h / (m + h))
                : new TierWeights(1, 0, 0);
        }

        internal static TierWeights Lerp(TierWeights a, TierWeights b, float t) =>
            new TierWeights(DdaMath.Lerp(a.Easy, b.Easy, t), DdaMath.Lerp(a.Medium, b.Medium, t), DdaMath.Lerp(a.Hard, b.Hard, t));
    }

    [Serializable]
    public struct ScoreKey
    {
        public float Ratio, Progress;
        public ScoreKey(float ratio, float progress) { Ratio = ratio; Progress = progress; }
    }

    [Serializable]
    public struct TierKey
    {
        public float Index;
        public TierWeights Weights;
        public TierKey(float index, float easy, float medium, float hard)
        {
            Index = index;
            Weights = new TierWeights(easy, medium, hard);
        }
    }

    [Serializable]
    public sealed class DdaSettings
    {
        // Difficulty Thresholds & Progression
        public int MinReferenceScore = 450;
        public int AbsoluteScoreReference = 1800;
        public float AbsoluteScoreBlend = 0.45f;
        public int ExperienceTurns = 12;
        public int ProgressionTurnsReference = 45;
        public float TurnProgressionWeight = 0.28f;
        public int FirstRunCount = 2;
        public int FirstRunCurveTurns = 40;
        public float FirstRunProgress = 0.60f;
        public float FirstRunCap = 0.65f;
        public bool UseBlendedReference = true;
        public int BlendAfterRuns = 5;
        public int HistoryRuns = 10;
        public float BestReferenceWeight = 0.50f;
        public float RecentReferencePercentile = 0.75f;
        [NonSerialized] public ScoreKey[] ScoreCurve = DefaultScoreKeys();

        // Performance & Combo Tracking
        public int PerformanceWindow = 8;
        public int EmaTurns = 6;
        public float StartPerformance = 0.30f;
        public float ClearWeight = 0.32f;
        public float MultiClearWeight = 0.14f;
        public float ComboWeight = 0.18f;
        public float MobilityWeight = 0.20f;
        public float DeadCellWeight = 0.16f;
        public float ComboReference = 6f;
        public bool UseTimingSignal;
        public float TimingWeight = 0.05f;
        public float FastSeconds = 4.2f;
        public float MaxTimingSeconds = 30f;

        // Difficulty Adjustment Speed
        public float ScoreWeight = 0.55f;
        public float MaxUp = 0.08f;
        public float MaxDown = 0.12f;

        // Board Pressure Thresholds
        public float OccupancyLow = 0.30f;
        public float OccupancyHigh = 0.72f;
        public float ViabilityLow = 0.35f;
        public float ViabilityHigh = 0.85f;
        public float DeadLow = 0.02f;
        public float DeadHigh = 0.18f;
        public float FragmentationLow = 0.20f;
        public float FragmentationHigh = 0.70f;
        public float RectangleLow = 3f;
        public float RectangleHigh = 9f;
        public float OccupancyPressure = 0.30f;
        public float ViabilityPressure = 0.28f;
        public float DeadPressure = 0.14f;
        public float FragmentationPressure = 0.16f;
        public float RectanglePressure = 0.12f;
        public float PressureLow = 0.38f;
        public float PressureHigh = 0.68f;
        public int NearLineCells = 6;

        // Single Cell (1x1) Control
        public float SingleNormalRate = 0.035f;
        public float SingleHardRate = 0.10f;
        public int SingleCooldownTrays = 4;
        public int SingleHistoryWindow = 10;
        public int SingleMaxInWindowNormal = 2;
        public int SingleMaxInWindowHard = 3;
        public int MaxSinglePerTray = 1;

        // Rescue Thresholds & Cooldown
        public float RescuePressureThreshold = 0.62f;
        public float RescueRecoverThreshold = 0.42f;
        public int RescueNoClearTurns = 5;
        public float RescueStrength = 0.45f;
        public float ReliefStrength = 0.45f;
        public float ReliefBoost = 0.10f;
        public float ReliefDecay = 0.50f;
        public int HighPressureHands = 2;
        public int RescueDurationTrays = 2;
        public int RescueCooldownTrays = 4;
        public int RescueWindowTrays = 15;
        public int MaxRescuesPerWindow = 3;
        public float RescueHardMultiplier = 0.35f;
        public float RescueSmallBlockBoost = 1.65f;

        // Shape Weights & Tray Constraints
        public float MinEasyWeight = 0.10f;
        public TierKey[] TierCurve = DefaultTierKeys();
        public float NoHardBelow = 0.15f;
        public float OneHardBelow = 0.45f;
        public float ThreeHardAbove = 0.85f;
        public float NoAllEasyAbove = 0.22f;
        public int MaxSameSourcePerTray = 1;
        public int MaxSameVariant = 1;
        public int MaxHardStreak = 2;
        public int MaxConsecutiveClearTrays = 2;

        // Spawn History Limit
        public int RecencyHands = 3;
        public float RecencyPenalty = 0.45f;

        // Simulation Budget & Scoring
        public float RequireAllBelow = 0.22f;
        public float PreferAllThrough = 0.60f;
        public float PreferAllChance = 0.50f;
        public int CandidateCount = 18;
        public int RetryCandidates = 5;
        public int CandidateNodes = 3500;
        public int TrayNodes = 36000;
        public int SolutionCap = 64;
        public int MinSolutions = 1;
        public float MaxMilliseconds = 6f;
        public float Temperature = 0.28f;
        public float RetryHardMultiplier = 0.35f;
        public float ClearPreference = 0.12f;
        public float RarityPreference = 0.18f;
        public float DiversityBonus = 0.18f;
        public float FragmentationPenalty = 0.35f;
        public float ImmediateClearPenalty = 0.25f;
        public float IncompletePenalty = 0.65f;
        public float MinSolutionsPenalty = 0.50f;
        public float SafeClearBias = 0.25f;

        private static ScoreKey[] DefaultScoreKeys() => new[]
        {
            new ScoreKey(0f, 0f),
            new ScoreKey(0.40f, 0.25f),
            new ScoreKey(0.70f, 0.50f),
            new ScoreKey(0.95f, 0.72f),
            new ScoreKey(1.15f, 0.88f),
            new ScoreKey(1.45f, 1f)
        };

        private static TierKey[] DefaultTierKeys() => new[]
        {
            new TierKey(0.00f, 0.60f, 0.35f, 0.05f),
            new TierKey(0.25f, 0.40f, 0.45f, 0.15f),
            new TierKey(0.50f, 0.25f, 0.45f, 0.30f),
            new TierKey(0.75f, 0.15f, 0.40f, 0.45f),
            new TierKey(1.00f, 0.10f, 0.35f, 0.55f)
        };

        internal DdaSettings Snapshot()
        {
            var copy = (DdaSettings)MemberwiseClone();
            copy.ScoreCurve = ScoreCurve == null ? null : (ScoreKey[])ScoreCurve.Clone();
            copy.TierCurve = TierCurve == null ? null : (TierKey[])TierCurve.Clone();
            copy.Validate();
            return copy;
        }

        // Returns whether any malformed input was repaired; call only at import or initialization.
        public bool Validate()
        {
            bool corrected = false;
            void Int(ref int value, int min, int max)
            {
                int next = Math.Max(min, Math.Min(max, value));
                if (next != value) corrected = true;
                value = next;
            }
            void Float(ref float value, float min, float max)
            {
                float next = DdaMath.Clamp(value, min, max);
                if (next != value) corrected = true;
                value = next;
            }
            void Range(ref float low, ref float high, float min, float max)
            {
                Float(ref low, min, max - 0.01f);
                Float(ref high, low + 0.01f, max);
            }

            Int(ref MinReferenceScore, 1, int.MaxValue);
            Int(ref AbsoluteScoreReference, 100, int.MaxValue);
            Float(ref AbsoluteScoreBlend, 0f, 1f);
            Int(ref ExperienceTurns, 1, 1000);
            Int(ref ProgressionTurnsReference, 1, 1000);
            Float(ref TurnProgressionWeight, 0f, 1f);
            Int(ref FirstRunCount, 0, 1000);
            Int(ref FirstRunCurveTurns, 1, 1000);
            Float(ref FirstRunProgress, 0f, 1f);
            Float(ref FirstRunCap, 0f, 1f);
            Int(ref HistoryRuns, 1, 10);
            Int(ref BlendAfterRuns, 1, HistoryRuns);
            Float(ref BestReferenceWeight, 0f, 1f);
            Float(ref RecentReferencePercentile, 0f, 1f);

            Int(ref PerformanceWindow, 6, 10);
            Int(ref EmaTurns, 1, 10);
            Float(ref StartPerformance, 0f, 1f);
            Float(ref ClearWeight, 0f, 1f);
            Float(ref MultiClearWeight, 0f, 1f);
            Float(ref ComboWeight, 0f, 1f);
            Float(ref MobilityWeight, 0f, 1f);
            Float(ref DeadCellWeight, 0f, 1f);
            if (ClearWeight + MultiClearWeight + ComboWeight + MobilityWeight + DeadCellWeight == 0)
            { ClearWeight = 1f; corrected = true; }
            Float(ref ComboReference, 1f, 1000f);
            Float(ref TimingWeight, 0f, 0.1f);
            Float(ref MaxTimingSeconds, 0.1f, 30f);
            Float(ref FastSeconds, 0.01f, MaxTimingSeconds);

            Float(ref ScoreWeight, 0f, 1f);
            Float(ref MaxUp, 0.01f, 1f);
            Float(ref MaxDown, 0.01f, 1f);

            Range(ref OccupancyLow, ref OccupancyHigh, 0f, 1f);
            Range(ref ViabilityLow, ref ViabilityHigh, 0f, 1f);
            Range(ref DeadLow, ref DeadHigh, 0f, 1f);
            Range(ref FragmentationLow, ref FragmentationHigh, 0f, 1f);
            Range(ref RectangleLow, ref RectangleHigh, 0f, 64f);
            Float(ref OccupancyPressure, 0f, 1f);
            Float(ref ViabilityPressure, 0f, 1f);
            Float(ref DeadPressure, 0f, 1f);
            Float(ref FragmentationPressure, 0f, 1f);
            Float(ref RectanglePressure, 0f, 1f);
            if (OccupancyPressure + ViabilityPressure + DeadPressure + FragmentationPressure + RectanglePressure == 0)
            { OccupancyPressure = 1f; corrected = true; }
            Range(ref PressureLow, ref PressureHigh, 0f, 1f);
            Int(ref NearLineCells, 1, 7);

            Float(ref SingleNormalRate, 0f, 0.5f);
            Float(ref SingleHardRate, SingleNormalRate, 0.5f);
            Int(ref SingleCooldownTrays, 0, 20);
            Int(ref SingleHistoryWindow, 1, 30);
            Int(ref SingleMaxInWindowNormal, 0, SingleHistoryWindow);
            Int(ref SingleMaxInWindowHard, SingleMaxInWindowNormal, SingleHistoryWindow);
            Int(ref MaxSinglePerTray, 0, 1);

            Range(ref RescueRecoverThreshold, ref RescuePressureThreshold, 0f, 1f);
            Int(ref RescueNoClearTurns, 1, 30);
            Float(ref RescueStrength, 0f, 1f);
            Float(ref ReliefStrength, 0f, 1f);
            Float(ref ReliefBoost, 0f, 1f);
            Float(ref ReliefDecay, 0f, 1f);
            Int(ref HighPressureHands, 1, 20);
            Int(ref RescueDurationTrays, 1, 10);
            Int(ref RescueCooldownTrays, 0, 20);
            Int(ref RescueWindowTrays, 1, 50);
            Int(ref MaxRescuesPerWindow, 0, RescueWindowTrays);
            Float(ref RescueHardMultiplier, 0f, 1f);
            Float(ref RescueSmallBlockBoost, 1f, 5f);

            Float(ref MinEasyWeight, 0f, 1f);
            Float(ref NoHardBelow, 0f, 1f);
            Float(ref OneHardBelow, NoHardBelow, 1f);
            Float(ref ThreeHardAbove, OneHardBelow, 1f);
            Float(ref NoAllEasyAbove, 0f, 1f);
            Int(ref MaxSameSourcePerTray, 1, 3);
            Int(ref MaxSameVariant, 1, 2);
            Int(ref MaxHardStreak, 0, 20);
            Int(ref MaxConsecutiveClearTrays, 1, 10);
            Int(ref RecencyHands, 1, 10);
            Float(ref RecencyPenalty, 0.01f, 1f);

            Range(ref RequireAllBelow, ref PreferAllThrough, 0f, 1f);
            Float(ref PreferAllChance, 0f, 1f);
            Int(ref CandidateCount, 1, 128);
            Int(ref RetryCandidates, 0, 32);
            Int(ref CandidateNodes, 1, 40000);
            Int(ref TrayNodes, CandidateNodes, 200000);
            Int(ref SolutionCap, 2, 512);
            Int(ref MinSolutions, 1, SolutionCap);
            Float(ref MaxMilliseconds, 0.05f, 50f);
            Float(ref Temperature, 0.01f, 5f);
            Float(ref RetryHardMultiplier, 0f, 1f);
            Float(ref ClearPreference, 0f, 2f);
            Float(ref RarityPreference, 0f, 2f);
            Float(ref DiversityBonus, 0f, 2f);
            Float(ref FragmentationPenalty, 0f, 2f);
            Float(ref ImmediateClearPenalty, 0f, 2f);
            Float(ref IncompletePenalty, 0f, 2f);
            Float(ref MinSolutionsPenalty, 0f, 2f);
            Float(ref SafeClearBias, 0f, 1f);

            bool validScore = ScoreCurve != null && ScoreCurve.Length >= 2 && ScoreCurve[0].Ratio == 0;
            if (validScore)
                for (int i = 1; i < ScoreCurve.Length; i++)
                    validScore &= ScoreCurve[i].Ratio > ScoreCurve[i - 1].Ratio && ScoreCurve[i].Ratio < float.MaxValue;
            if (!validScore) { ScoreCurve = DefaultScoreKeys(); corrected = true; }
            for (int i = 0; i < ScoreCurve.Length; i++)
                Float(ref ScoreCurve[i].Progress, i == 0 ? 0f : ScoreCurve[i - 1].Progress, 1f);

            bool validTier = TierCurve != null && TierCurve.Length >= 2 && TierCurve[0].Index == 0 &&
                TierCurve[TierCurve.Length - 1].Index == 1;
            if (validTier)
                for (int i = 1; i < TierCurve.Length; i++)
                    validTier &= TierCurve[i].Index > TierCurve[i - 1].Index;
            if (!validTier) { TierCurve = DefaultTierKeys(); corrected = true; }
            for (int i = 0; i < TierCurve.Length; i++)
            {
                var weights = TierCurve[i].Weights;
                if (!(weights.Easy >= 0 && weights.Medium >= 0 && weights.Hard >= 0) ||
                    float.IsInfinity(weights.Easy + weights.Medium + weights.Hard) || weights.Easy + weights.Medium + weights.Hard == 0)
                {
                    corrected = true;
                    TierCurve[i].Weights = weights.Normalized();
                }
            }
            return corrected;
        }
    }

    internal static class DdaMath
    {
        internal static float Nonnegative(float value) => float.IsNaN(value) || float.IsInfinity(value) ? 0f : Math.Max(0f, value);
        internal static float Clamp(float value, float min, float max) =>
            float.IsNaN(value) ? min : Math.Max(min, Math.Min(max, value));
        internal static float Unit(float value) => Clamp(value, 0f, 1f);
        internal static float Ramp(float value, float low, float high) => high <= low ? (value >= high ? 1f : 0f) : Unit((value - low) / (high - low));
        internal static float Lerp(float a, float b, float t) => a + (b - a) * t;
    }
}

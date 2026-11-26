using System;
using System.Diagnostics;

namespace SkyBlock.Difficulty
{
    public interface IRandom
    {
        double NextDouble();
        int Next(int exclusiveMax);
    }

    public sealed class SeededRandom : IRandom
    {
        private readonly Random random;
        public SeededRandom(int seed) => random = new Random(seed);
        public double NextDouble() => random.NextDouble();
        public int Next(int exclusiveMax) => random.Next(exclusiveMax);
    }

    public enum SpawnFallback { None, SofterWeights, RelaxedRequirement, SafeLibrary, NoLegalVariant, LegacyOnException }

    public enum SelectionReason
    {
        Balanced,
        HighChallenge,
        RescueRelief,
        SingleHardshipGate,
        FallbackSofter,
        FallbackRelaxed,
        FallbackSafe,
        NoMoves
    }

    public struct TraySelection
    {
        public VariantHand Hand;
        public BoardMetrics Board;
        public DifficultyDecision Decision;
        public SimulationProof Proof;
        public ViabilityLevel Requested;
        public int Attempts, Nodes;
        public SpawnFallback Fallback;
        public SelectionReason Reason;
        public bool DeadlineHit, ContainsSingle;
        public int SingleCooldownRemaining, SingleWindowCount;
        public double Milliseconds;
    }

    public sealed class TrayCandidateSelector
    {
        private struct Candidate
        {
            public VariantHand Hand;
            public SimulationProof Proof;
            public float Score;
        }

        private readonly ShapeCatalog catalog;
        private readonly DdaSettings settings;
        private readonly TraySimulator simulator;
        private readonly VariantMetrics[] variants;
        private readonly Candidate[] candidates;
        private readonly int[] recent, recentCounts;
        private readonly bool[] singleHistory = new bool[30];
        private readonly float[] sourceWeights;
        private readonly int[] tierCounts = new int[3];
        private readonly int totalCatalogPositions;
        private IRandom random;
        private int hardStreak, recentIndex, singleCooldownRemaining, singleHistoryIndex, singleWindowCount, consecutiveClearTrays;
        public PerformanceTracker Performance { get; }
        public DifficultyEvaluator Evaluator { get; }
        public int SingleCooldownRemaining => singleCooldownRemaining;
        public int SingleInWindowCount => singleWindowCount;

        public TrayCandidateSelector(ShapeCatalog catalog, DdaSettings settings)
        {
            if (catalog.VariantCount == 0) throw new ArgumentException("The shape library is empty.", nameof(catalog));
            this.catalog = catalog;
            settings = this.settings = settings.Snapshot();
            simulator = new TraySimulator(catalog);
            variants = new VariantMetrics[catalog.VariantCount];
            candidates = new Candidate[settings.CandidateCount + settings.RetryCandidates];
            recent = new int[settings.RecencyHands * 3];
            recentCounts = new int[catalog.SourceCount];
            sourceWeights = new float[catalog.SourceCount];
            Performance = new PerformanceTracker(settings);
            Evaluator = new DifficultyEvaluator(settings);
            for (int i = 0; i < catalog.VariantCount; i++)
                totalCatalogPositions += catalog.Variants[i].PositionCount;
            for (int i = 0; i < catalog.SourceCount; i++)
                if (catalog.Start[i] != catalog.End[i] && !catalog.IsSingleSource(i))
                    tierCounts[(int)catalog.Tier(catalog.Start[i])]++;
            // If a tiny test catalog only contains Single in Easy, still count it so tier redistribution stays valid.
            if (tierCounts[0] == 0)
                for (int i = 0; i < catalog.SourceCount; i++)
                    if (catalog.Start[i] != catalog.End[i] && catalog.Tier(catalog.Start[i]) == DifficultyTier.Easy)
                        tierCounts[0]++;
            Reset(0, new SeededRandom(0), null);
        }

        public void Reset(int bestAtStart, IRandom generator, ScoreHistory history)
        {
            random = generator ?? throw new ArgumentNullException(nameof(generator));
            hardStreak = recentIndex = singleCooldownRemaining = singleHistoryIndex = singleWindowCount = consecutiveClearTrays = 0;
            Array.Clear(recentCounts, 0, recentCounts.Length);
            Array.Clear(singleHistory, 0, singleHistory.Length);
            for (int i = 0; i < recent.Length; i++) recent[i] = -1;
            Performance.Reset();
            Evaluator.Reset(bestAtStart, history);
        }

        public void Record(BitBoard boardAfter, int lines, int combo, double seconds = -1) =>
            Performance.Record(lines, combo, BoardMetrics.Measure(boardAfter, catalog, null, measureGeometry: false),
                totalCatalogPositions, seconds);

        public TraySelection Select(BitBoard board, int score, bool useWallClock = true)
        {
            long start = Stopwatch.GetTimestamp();
            long duration = (long)(settings.MaxMilliseconds * Stopwatch.Frequency / 1000d);
            long deadline = useWallClock ? start + duration : long.MaxValue;
            long firstDeadline = useWallClock ? start + duration * (settings.RetryCandidates > 0 ? 4 : 5) / 5 : long.MaxValue;
            var result = new TraySelection { Board = BoardMetrics.Measure(board, catalog, variants, settings.NearLineCells) };
            Performance.NoteBoard(result.Board);
            result.Decision = Evaluator.Evaluate(score, Performance, result.Board, catalog.VariantCount, hardStreak);
            var decision = result.Decision;
            result.Decision.Weights = Redistribute(decision.Weights, decision.MaxHard > 0);

            if (result.Board.TotalLegal == 0)
            {
                result.Hand = new VariantHand(catalog.SmallestFirst[0], catalog.SmallestFirst[Math.Min(1, variants.Length - 1)],
                    catalog.SmallestFirst[Math.Min(2, variants.Length - 1)]);
                result.Fallback = SpawnFallback.NoLegalVariant;
                result.Reason = SelectionReason.NoMoves;
                return Complete(result, start, deadline);
            }

            // Decide 1x1 Single eligibility strictly at tray level before candidate generation.
            bool singleAllowedByGate = CanOfferSingleThisTray(decision, out float singleProb);
            bool rollAllowsSingle = singleAllowedByGate && random.NextDouble() < singleProb;
            bool allowAllEasy = decision.Effective <= settings.NoAllEasyAbove || decision.RescueActive;
            bool requireClear = decision.RequiresClear;
            bool all = decision.FirstRuns || decision.Effective < settings.RequireAllBelow || requireClear || decision.FreshBoardRelief ||
                (decision.Effective <= settings.PreferAllThrough && random.NextDouble() < settings.PreferAllChance);
            result.Requested = all ? ViabilityLevel.All3 : ViabilityLevel.Two;
            result.Reason = decision.RescueActive
                ? (rollAllowsSingle ? SelectionReason.SingleHardshipGate : SelectionReason.RescueRelief)
                : (decision.Effective >= 0.65f ? SelectionReason.HighChallenge : SelectionReason.Balanced);

            int available = 0;
            EvaluatePool(board, result.Decision.Weights, settings.CandidateCount, firstDeadline, requireClear,
                rollAllowsSingle, allowAllEasy, decision.RescueActive, ref result, ref available);
            int picked = Sample(available, result.Requested, requireClear);

            if (picked < 0 && settings.RetryCandidates > 0)
            {
                var weights = result.Decision.Weights;
                float transfer = weights.Hard * (1 - settings.RetryHardMultiplier);
                weights.Hard -= transfer;
                weights.Easy += transfer;
                weights = Redistribute(weights, decision.MaxHard > 0);
                // Do not unlock Single during softer retry unless cooldown/window allow AND non-single failed.
                bool allowSingleInRetry = singleAllowedByGate && decision.RescueActive;
                EvaluatePool(board, weights, settings.RetryCandidates, deadline, requireClear,
                    allowSingleInRetry, true, decision.RescueActive, ref result, ref available);
                picked = Sample(available, result.Requested, requireClear);
                if (picked >= 0)
                {
                    result.Fallback = SpawnFallback.SofterWeights;
                    result.Reason = SelectionReason.FallbackSofter;
                    result.Decision.Weights = weights;
                }
            }

            if (picked < 0)
            {
                if (requireClear)
                    picked = Sample(available, ViabilityLevel.All3, false);
                if (picked < 0)
                    picked = Sample(available, result.Requested == ViabilityLevel.All3 ? ViabilityLevel.Two : ViabilityLevel.One, false);
                if (picked >= 0)
                {
                    result.Fallback = SpawnFallback.RelaxedRequirement;
                    result.Reason = SelectionReason.FallbackRelaxed;
                }
            }

            if (picked >= 0)
            {
                result.Hand = candidates[picked].Hand;
                result.Proof = candidates[picked].Proof;
            }
            else
            {
                result.Fallback = SpawnFallback.SafeLibrary;
                result.Reason = SelectionReason.FallbackSafe;
                result.Hand = SafeHand(decision.MaxHard, singleAllowedByGate);
                result.Proof = simulator.Check(board, result.Hand,
                    Math.Min(settings.CandidateNodes, settings.TrayNodes - result.Nodes), settings.MinSolutions, deadline, requireClear);
                result.Nodes += result.Proof.Nodes;
                if (result.Proof.Level == ViabilityLevel.None)
                    result.Proof = ImmediateProof(board, result.Hand, result.Proof);
            }
            return Complete(result, start, deadline);
        }

        private bool CanOfferSingleThisTray(in DifficultyDecision decision, out float probability)
        {
            probability = 0f;
            if (!catalog.HasSingle || settings.MaxSinglePerTray <= 0 || singleCooldownRemaining > 0)
                return false;

            bool genuineHardship = decision.RescueActive ||
                (decision.Pressure >= settings.RescuePressureThreshold && Performance.NoClearStreak >= 2);
            int maxInWindow = genuineHardship ? settings.SingleMaxInWindowHard : settings.SingleMaxInWindowNormal;
            if (singleWindowCount >= maxInWindow)
                return false;

            probability = genuineHardship ? settings.SingleHardRate : settings.SingleNormalRate;
            return probability > 0f;
        }

        private TraySelection Complete(TraySelection result, long start, long deadline)
        {
            int hard = 0;
            bool hasSingle = false;
            for (int i = 0; i < 3; i++)
            {
                int variant = result.Hand[i], source = catalog.Variants[variant].Source;
                int previous = recent[recentIndex];
                if (previous >= 0) recentCounts[previous]--;
                recent[recentIndex] = source;
                recentCounts[source]++;
                recentIndex = (recentIndex + 1) % recent.Length;
                if (catalog.Tier(variant) == DifficultyTier.Hard) hard++;
                if (catalog.Variants[variant].IsSingle) hasSingle = true;
            }

            hardStreak = hard >= 2 ? hardStreak + 1 : 0;
            consecutiveClearTrays = result.Proof.ClearOpportunity > 0 ? consecutiveClearTrays + 1 : 0;

            int winLen = Math.Min(singleHistory.Length, Math.Max(1, settings.SingleHistoryWindow));
            if (singleHistory[singleHistoryIndex]) singleWindowCount--;
            singleHistory[singleHistoryIndex] = hasSingle;
            if (hasSingle) singleWindowCount++;
            singleHistoryIndex = (singleHistoryIndex + 1) % winLen;

            if (hasSingle) singleCooldownRemaining = settings.SingleCooldownTrays;
            else if (singleCooldownRemaining > 0) singleCooldownRemaining--;

            result.ContainsSingle = hasSingle;
            result.SingleCooldownRemaining = singleCooldownRemaining;
            result.SingleWindowCount = singleWindowCount;
            long end = Stopwatch.GetTimestamp();
            result.DeadlineHit = end >= deadline;
            result.Milliseconds = (end - start) * 1000d / Stopwatch.Frequency;
            return result;
        }

        private void EvaluatePool(BitBoard board, TierWeights weights, int attempts, long deadline, bool clearFirst,
            bool allowSingle, bool allowAllEasy, bool rescueActive, ref TraySelection result, ref int available)
        {
            for (int i = 0; i < attempts && Stopwatch.GetTimestamp() < deadline && result.Nodes < settings.TrayNodes; i++)
            {
                result.Attempts++;
                var hand = new VariantHand(-1, -1, -1);
                int hard = 0, easy = 0, singleCount = 0, initialLegal = 0;
                // When the tray-level Single roll succeeded, give Single a clean chance in half the pool without forcing it.
                int singleTargetSlot = allowSingle && (i % 2 == 0) ? random.Next(3) : -1;
                for (int slot = 0; slot < 3; slot++)
                {
                    bool slotAllowHard = hard < result.Decision.MaxHard;
                    bool slotAllowEasy = allowAllEasy || easy < 2;
                    bool slotAllowSingle = allowSingle && singleCount < settings.MaxSinglePerTray && slotAllowEasy;
                    int piece = slot == singleTargetSlot && slotAllowSingle
                        ? PickSingleVariant()
                        : PickVariant(weights, slotAllowHard, slotAllowEasy, slotAllowSingle, rescueActive, hand, slot);
                    if (piece < 0 && !slotAllowEasy)
                        piece = PickVariant(weights, slotAllowHard, true, false, rescueActive, hand, slot);
                    if (piece < 0) break;
                    hand[slot] = piece;
                    if (variants[piece].Legal > 0) initialLegal++;
                    var tier = catalog.Tier(piece);
                    if (tier == DifficultyTier.Hard) hard++;
                    else if (tier == DifficultyTier.Easy) easy++;
                    if (catalog.Variants[piece].IsSingle) singleCount++;
                }
                if (hand.Third < 0 || initialLegal == 0) continue;

                // If Single was allowed for this tray's roll, ensure at least one candidate tests without suppressing diversity.
                SimulationProof proof = simulator.Check(board, hand,
                    Math.Min(settings.CandidateNodes, settings.TrayNodes - result.Nodes), settings.SolutionCap, deadline, clearFirst);
                result.Nodes += proof.Nodes;
                if (proof.Level == ViabilityLevel.None) proof = ImmediateProof(board, hand, proof);
                candidates[available++] = new Candidate
                {
                    Hand = hand,
                    Proof = proof,
                    Score = Rate(hand, proof, result.Decision.Effective, result.Board.DeadCells, rescueActive)
                };
            }
        }

        private int PickSingleVariant()
        {
            for (int i = 0; i < catalog.VariantCount; i++)
                if (catalog.Variants[i].IsSingle) return i;
            return -1;
        }

        private int PickVariant(TierWeights weights, bool allowHard, bool allowEasy, bool allowSingle, bool rescueActive,
            VariantHand hand, int slot)
        {
            Span<double> totals = stackalloc double[3];
            totals.Clear();
            int distinctNonSingleSources = 0;
            for (int s = 0; s < catalog.SourceCount; s++)
            {
                int start = catalog.Start[s], end = catalog.End[s];
                sourceWeights[s] = 0;
                if (start == end) continue;
                bool isSingle = catalog.IsSingleSource(s);
                if (isSingle && !allowSingle) continue;
                int tier = (int)catalog.Tier(start);
                if (tier == 2 && !allowHard) continue;
                if (tier == 0 && !allowEasy) continue;

                if (!BelowSourceDuplicateLimit(s, hand, slot)) continue;
                bool eligible = false;
                for (int v = start; v < end; v++)
                    if (BelowDuplicateLimit(v, hand, slot)) { eligible = true; break; }
                if (!eligible) continue;

                float weight = catalog.Sources[s].BaseWeight * (recentCounts[s] > 0 ? settings.RecencyPenalty : 1f);
                if (rescueActive && !isSingle && catalog.Variants[start].IsSmallNonSingle)
                    weight *= settings.RescueSmallBlockBoost;
                if (!isSingle) distinctNonSingleSources++;
                sourceWeights[s] = weight;
                totals[tier] += weight;
            }

            // Relax source duplicate cap if the library itself is too small (e.g., 2-source test catalogs).
            if (distinctNonSingleSources == 0 && totals[0] + totals[1] + totals[2] <= 0)
            {
                for (int s = 0; s < catalog.SourceCount; s++)
                {
                    int start = catalog.Start[s], end = catalog.End[s];
                    if (start == end) continue;
                    if (catalog.IsSingleSource(s) && !allowSingle) continue;
                    int tier = (int)catalog.Tier(start);
                    if (tier == 2 && !allowHard) continue;
                    if (tier == 0 && !allowEasy) continue;
                    float weight = catalog.Sources[s].BaseWeight;
                    sourceWeights[s] = weight;
                    totals[tier] += weight;
                }
            }

            double tierTotal = 0;
            for (int i = 0; i < 3; i++) if (totals[i] > 0) tierTotal += weights.At(i);
            double value = random.NextDouble() * tierTotal;
            int drawnTier = -1;
            for (int i = 0; i < 3; i++)
            {
                if (totals[i] <= 0 || (tierTotal > 0 && weights.At(i) <= 0)) continue;
                drawnTier = i;
                value -= weights.At(i);
                if (value <= 0) break;
            }
            if (drawnTier < 0) return -1;

            double sourceRoll = random.NextDouble() * totals[drawnTier];
            int selected = -1;
            for (int s = 0; s < catalog.SourceCount; s++)
            {
                if (sourceWeights[s] <= 0 || (int)catalog.Tier(catalog.Start[s]) != drawnTier) continue;
                selected = s;
                sourceRoll -= sourceWeights[s];
                if (sourceRoll <= 0) break;
            }
            if (selected < 0) return -1;

            int selection = -1, count = 0;
            for (int v = catalog.Start[selected]; v < catalog.End[selected]; v++)
                if ((BelowSourceDuplicateLimit(selected, hand, slot) ? BelowDuplicateLimit(v, hand, slot) : true) &&
                    random.Next(++count) == 0)
                    selection = v;
            return selection;
        }

        private TierWeights Redistribute(TierWeights w, bool allowHard)
        {
            Span<float> effective = stackalloc float[3];
            effective.Clear();
            for (int tier = 0; tier < 3; tier++)
            {
                if (tier == 2 && !allowHard) continue;
                int closest = -1, distance = int.MaxValue;
                for (int i = 0; i < (allowHard ? 3 : 2); i++)
                    if (tierCounts[i] > 0 && Math.Abs(i - tier) < distance)
                    {
                        closest = i;
                        distance = Math.Abs(i - tier);
                    }
                if (closest >= 0) effective[closest] += w.At(tier);
            }
            float sum = effective[0] + effective[1] + effective[2];
            return sum <= 0 ? default : new TierWeights(effective[0] / sum, effective[1] / sum, effective[2] / sum);
        }

        private int Sample(int count, ViabilityLevel level, bool requiresClear)
        {
            float best = float.NegativeInfinity;
            for (int i = 0; i < count; i++)
                if (Eligible(candidates[i], level, requiresClear)) best = Math.Max(best, candidates[i].Score);
            if (float.IsNegativeInfinity(best)) return -1;
            double total = 0;
            int selected = -1;
            for (int i = 0; i < count; i++)
            {
                if (!Eligible(candidates[i], level, requiresClear)) continue;
                double weight = Math.Exp((candidates[i].Score - best) / settings.Temperature);
                total += weight;
                if (random.NextDouble() * total < weight) selected = i;
            }
            return selected;
        }

        private static bool Eligible(Candidate candidate, ViabilityLevel level, bool requiresClear) =>
            candidate.Proof.Level >= level && (!requiresClear ||
                (candidate.Proof.Level == ViabilityLevel.All3 && candidate.Proof.ClearOpportunity > 0));

        private float Rate(VariantHand hand, SimulationProof proof, float effective, int holesBefore, bool rescueActive)
        {
            float target = DdaMath.Lerp(settings.SolutionCap, settings.MinSolutions, effective);
            float closeness = 1f - (float)(Math.Abs(Math.Log(1 + proof.Solutions) - Math.Log(1 + target)) / Math.Log(1 + settings.SolutionCap));
            if (proof.Level == ViabilityLevel.All3 && proof.Solutions < settings.MinSolutions)
                closeness -= settings.MinSolutionsPenalty;

            float effDiff = (catalog.EffectiveShapeDifficulty(hand.First, variants[hand.First]) +
                catalog.EffectiveShapeDifficulty(hand.Second, variants[hand.Second]) +
                catalog.EffectiveShapeDifficulty(hand.Third, variants[hand.Third])) / 3f;

            // Diversity across cell counts and sources inside the 3-piece tray.
            var v0 = catalog.Variants[hand.First];
            var v1 = catalog.Variants[hand.Second];
            var v2 = catalog.Variants[hand.Third];
            int distinctSources = 1 + (v1.Source != v0.Source ? 1 : 0) + (v2.Source != v0.Source && v2.Source != v1.Source ? 1 : 0);
            int minCells = Math.Min(v0.Cells, Math.Min(v1.Cells, v2.Cells));
            int maxCells = Math.Max(v0.Cells, Math.Max(v1.Cells, v2.Cells));
            float diversity = ((distinctSources - 1) / 2f) * 0.6f + DdaMath.Clamp((maxCells - minCells) / 5f, 0f, 1f) * 0.4f;

            // Penalize consecutive effortless line-clear trays during normal/challenging play.
            float clearTerm = rescueActive
                ? settings.ClearPreference * 1.5f * Math.Min(2, proof.ClearOpportunity)
                : consecutiveClearTrays >= settings.MaxConsecutiveClearTrays && proof.ClearOpportunity > 0
                    ? -settings.ImmediateClearPenalty
                    : settings.ClearPreference * Math.Min(2, proof.ClearOpportunity) * (1f - 0.5f * effective);

            // Penalize trays whose best placement still worsens board fragmentation when not pushing late-game pressure.
            int extraHoles = Math.Max(0, proof.MinPostIsolatedHoles - holesBefore);
            float fragPenalty = settings.FragmentationPenalty * DdaMath.Clamp(extraHoles / 4f, 0f, 1f) * (1f - 0.5f * effective);

            float incompletePenalty = settings.IncompletePenalty * (1f - 0.55f * effective);
            return closeness + clearTerm +
                settings.RarityPreference * (1f - Math.Abs(effDiff - effective)) +
                settings.DiversityBonus * diversity -
                fragPenalty -
                incompletePenalty * (3 - (int)proof.Level);
        }

        private bool BelowSourceDuplicateLimit(int source, VariantHand hand, int filled)
        {
            int duplicates = 0;
            for (int i = 0; i < filled; i++)
                if (catalog.Variants[hand[i]].Source == source) duplicates++;
            return duplicates < settings.MaxSameSourcePerTray;
        }

        private bool BelowDuplicateLimit(int variant, VariantHand hand, int filled)
        {
            int duplicates = 0;
            for (int i = 0; i < filled; i++) if (hand[i] == variant) duplicates++;
            return duplicates < settings.MaxSameVariant;
        }

        private VariantHand SafeHand(int hardLimit, bool allowSingle)
        {
            var hand = new VariantHand(-1, -1, -1);
            int hard = 0;
            for (int slot = 0; slot < 3; slot++)
            {
                float best = float.NegativeInfinity;
                int pick = -1, ties = 0;
                for (int i = 0; i < variants.Length; i++)
                {
                    int variant = catalog.SmallestFirst[i];
                    var v = catalog.Variants[variant];
                    if (v.IsSingle && !allowSingle) continue;
                    var metric = variants[variant];
                    if ((slot == 0 && metric.Legal == 0) || !BelowSourceDuplicateLimit(v.Source, hand, slot) ||
                        (catalog.Tier(variant) == DifficultyTier.Hard && hard >= hardLimit)) continue;
                    float value = metric.Legal + (slot > 0 && metric.CanClearLine ? 64 * settings.SafeClearBias : 0);
                    if (value > best) { best = value; pick = variant; ties = 1; }
                    else if (value == best && random.Next(++ties) == 0) pick = variant;
                }
                if (pick < 0)
                {
                    // Last resort: check non-single shapes before ever falling back to Single.
                    for (int pass = 0; pass < 2 && pick < 0; pass++)
                    {
                        bool permitSingleNow = pass == 1;
                        for (int i = 0; i < variants.Length; i++)
                        {
                            int candidate = catalog.SmallestFirst[i];
                            var v = catalog.Variants[candidate];
                            if (v.IsSingle && !permitSingleNow && !allowSingle) continue;
                            if ((slot == 0 && variants[candidate].Legal == 0) || !BelowDuplicateLimit(candidate, hand, slot)) continue;
                            pick = candidate;
                            break;
                        }
                    }
                }
                hand[slot] = pick >= 0 ? pick : catalog.SmallestFirst[0];
                if (catalog.Tier(hand[slot]) == DifficultyTier.Hard) hard++;
            }
            return hand;
        }

        private SimulationProof ImmediateProof(BitBoard board, VariantHand hand, SimulationProof proof)
        {
            for (int slot = 0; slot < 3; slot++)
                foreach (var p in catalog.Variants[hand[slot]].Positions)
                    if (board.TryPlace(p.Mask, out _, out int cleared))
                    {
                        proof.Level = ViabilityLevel.One;
                        proof.ClearOpportunity = cleared;
                        proof.first = new ProvenMove(slot, p);
                        return proof;
                    }
            return proof;
        }
    }
}

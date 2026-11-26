using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using BlockBlast.Data;
using BlockBlast.Grid;
using SkyBlock.Difficulty;
using UnityEngine;

namespace BlockBlast.Difficulty
{
    public interface IDifficultyTelemetry
    {
        void RunStart(int seed, int bestAtStart, float reference);
        void TraySpawned(in TraySelection selection, DifficultyTier first, DifficultyTier second, DifficultyTier third);
        void RunEnd(int score, int turns, string reason);
    }

    internal sealed class DdaSpawnAdapter
    {
        private sealed class NoTelemetry : IDifficultyTelemetry
        {
            internal static readonly NoTelemetry Instance = new NoTelemetry();
            public void RunStart(int seed, int bestAtStart, float reference) { }
            public void TraySpawned(in TraySelection selection, DifficultyTier first, DifficultyTier second, DifficultyTier third) { }
            public void RunEnd(int score, int turns, string reason) { }
        }

        private const string ScoresKey = "DDA.V2.RecentScores";
        private const string CountKey = "DDA.V2.CompletedRuns";
        private readonly DifficultyConfig config;
        private readonly ShapeRuntimeData[] variants;
        private readonly ShapeCatalog catalog;
        private readonly TrayCandidateSelector picker;
        private readonly bool useTimingSignal;
        private readonly ScoreHistory history = new ScoreHistory();
        private readonly IDifficultyTelemetry telemetry;
        private readonly HandSelection compatibility = new HandSelection
        {
            hand = new ShapeRuntimeData[3], path = new PlacementStep[3],
            board = new BoardOpportunity(), decision = new DifficultyDecision { tier = "DDA v2" }
        };
        private readonly System.Random seeds = new System.Random();
        private int run = -1, score, traysSpawned, singleTraysSpawned;
        private bool timingInvalid;
        private double turnStarted;
        internal TraySelection Last { get; private set; }
        internal int Seed { get; private set; }
        internal int Turns => picker.Performance.Turns;
        internal int BestAtStart => picker.Evaluator.BestAtStart;
        internal bool HasSelection { get; private set; }

        internal DdaSpawnAdapter(IReadOnlyList<ShapeData> shapes, DifficultyConfig config, IDifficultyTelemetry telemetry = null)
        {
            this.config = config;
            this.telemetry = telemetry ?? NoTelemetry.Instance;
            if (config.PrepareV2()) Debug.LogWarning("DDA v2 repaired invalid settings before use.", config);
            useTimingSignal = config.v2.UseTimingSignal;

            var definitions = new List<ShapeDefinition>(shapes.Count);
            var runtime = new List<List<ShapeRuntimeData>>(shapes.Count);
            var seen = new HashSet<ShapeData>();
            foreach (var shape in shapes)
            {
                if (shape == null || !seen.Add(shape)) continue;
                var directions = shape.Variants();
                if (directions.Count == 0) continue;
                var patterns = new ulong[directions.Count];
                for (int i = 0; i < directions.Count; i++)
                    foreach (var cell in directions[i].Cells)
                        patterns[i] |= 1UL << (cell.x * 8 + cell.y);
                var tier = (DifficultyTier)shape.difficulty;
                if ((uint)tier > 2)
                {
                    Debug.LogWarning("DDA v2: missing/invalid tier for " + shape.name + ". Using Medium.", shape);
                    tier = DifficultyTier.Medium;
                }
                definitions.Add(new ShapeDefinition(tier, patterns, config.WeightFor(shape)));
                runtime.Add(directions);
            }

            catalog = new ShapeCatalog(definitions.ToArray());
            variants = new ShapeRuntimeData[catalog.VariantCount];
            int tiers = 0;
            for (int i = 0; i < variants.Length; i++)
            {
                var v = catalog.GetVariant(i);
                variants[i] = runtime[v.Source][v.Orientation];
                tiers |= 1 << (int)catalog.Tier(i);
            }
            if (tiers != 7) Debug.LogWarning("DDA v2: at least one tier is empty. Its weight is transferred to an available tier.", config);
            picker = new TrayCandidateSelector(catalog, config.v2);
            // Compile hot paths before the first timed choice on Unity's Mono backend.
            // The private warm-up board and seed are discarded by BeginRun.
            picker.Select(default, 0, useWallClock: false);
            LoadHistory();
        }

        internal void BeginRun(int sequence, int best)
        {
            if (sequence == run) return;
            FinishRun("replay");
            run = sequence;
            score = traysSpawned = singleTraysSpawned = 0;
            Seed = seeds.Next();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (config.debugSeed >= 0) Seed = config.debugSeed;
#endif
            HasSelection = false;
            picker.Reset(best, new SeededRandom(Seed), history);
            MarkTurnStart();
            telemetry.RunStart(Seed, picker.Evaluator.BestAtStart, picker.Evaluator.Reference);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (config.logDecisions || config.showDebugOverlay)
                Debug.Log($"[DDA v2] run_start seed={Seed} best={best} R={picker.Evaluator.Reference:F0}", config);
#endif
        }

        internal HandSelection PickTray(BoardModel board, int currentScore)
        {
            score = currentScore;
            Last = picker.Select(Snapshot(board), score);
            HasSelection = true;
            traysSpawned++;
            if (Last.ContainsSingle) singleTraysSpawned++;
            MarkTurnStart();
            var chosen = Last.Hand;
            telemetry.TraySpawned(Last, catalog.Tier(chosen.First), catalog.Tier(chosen.Second), catalog.Tier(chosen.Third));
            for (int i = 0; i < 3; i++)
            {
                compatibility.hand[i] = variants[chosen[i]];
                var move = Last.Proof.Move(i);
                compatibility.path[i] = new PlacementStep { piece = move.Slot, row = move.Position.Row, column = move.Position.Column };
            }
            compatibility.board.occupancy = Last.Board.Occupancy;
            compatibility.board.totalLegal = Last.Board.TotalLegal;
            compatibility.board.largestEmptyRegion = Last.Board.LargestEmptyRectangle;
            compatibility.board.danger = Last.Decision.Pressure;
            compatibility.decision.progress = Last.Decision.ScoreProgress;
            compatibility.decision.index = Last.Decision.Index;
            compatibility.decision.performance = Last.Decision.Performance;
            var w = Last.Decision.Weights;
            compatibility.decision.weights = new Vector3(w.Easy, w.Medium, w.Hard);
            compatibility.complete = Last.Proof.Level == ViabilityLevel.All3;
            compatibility.fallback = Last.Fallback != SpawnFallback.None;
            compatibility.noLegalMoves = Last.Board.TotalLegal == 0;
            compatibility.policyRelaxed = Last.Fallback == SpawnFallback.RelaxedRequirement || Last.Fallback == SpawnFallback.SafeLibrary;
            compatibility.searchNodes = Last.Nodes;
            compatibility.milliseconds = Last.Milliseconds;
            return compatibility;
        }

        internal void Record(BoardModel board, int currentScore, int lines, int combo)
        {
            score = currentScore;
            double seconds = useTimingSignal && !timingInvalid && Application.isFocused && Time.timeScale > 0
                ? Time.realtimeSinceStartupAsDouble - turnStarted : -1;
            picker.Record(Snapshot(board), lines, combo, seconds);
            MarkTurnStart();
        }

        internal void IgnoreTurnTime() => timingInvalid = true;

        private void MarkTurnStart()
        {
            turnStarted = Time.realtimeSinceStartupAsDouble;
            timingInvalid = !Application.isFocused || Time.timeScale <= 0;
        }

        internal void FinishRun(string reason)
        {
            if (run < 0) return;
            run = -1;
            if (Turns == 0) return;
            history.Complete(score);
            var values = new StringBuilder();
            for (int i = 0; i < history.Count; i++)
            {
                if (i > 0) values.Append(',');
                values.Append(history.GetNewest(i).ToString(CultureInfo.InvariantCulture));
            }
            PlayerPrefs.SetInt(CountKey, history.CompletedRuns);
            PlayerPrefs.SetString(ScoresKey, values.ToString());
            PlayerPrefs.Save();
            telemetry.RunEnd(score, Turns, reason);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (config.logDecisions)
                Debug.Log($"[DDA v2] run_end score={score} turns={Turns} reason={reason}", config);
#endif
        }

        private void LoadHistory()
        {
            var parts = PlayerPrefs.GetString(ScoresKey, "").Split(',');
            var valid = new List<int>(10);
            foreach (string part in parts)
            {
                if (valid.Count == 10) break;
                if (int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out int value)) valid.Add(value);
            }
            history.Restore(PlayerPrefs.GetInt(CountKey, 0), valid.ToArray());
        }

        internal static BitBoard Snapshot(BoardModel board)
        {
            if (board.Size != 8) throw new ArgumentException("DDA v2 requires an 8×8 board.", nameof(board));
            ulong occupied = 0;
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    if (board.Occupied(r, c)) occupied |= 1UL << (r * 8 + c);
            return new BitBoard(occupied);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal string DebugSummary()
        {
            var d = Last.Decision;
            var b = Last.Board;
            var w = d.Weights;
            var h = Last.Hand;
            float singlePct = traysSpawned > 0 ? 100f * singleTraysSpawned / traysSpawned : 0f;
            string p0 = variants[h.First] != null ? variants[h.First].Source.name : "?";
            string p1 = variants[h.Second] != null ? variants[h.Second].Source.name : "?";
            string p2 = variants[h.Third] != null ? variants[h.Third].Source.name : "?";
            string rescueInfo = d.RescueActive ? $"ACTIVE(rem={d.RescueRemaining})" : $"off(cd={d.RescueCooldownRemaining})";
            return $"seed {Seed}  turn {Turns}  tray {traysSpawned}  R {picker.Evaluator.Reference:F0}\n" +
                $"DDI {d.Index:F2}->{d.Effective:F2}  Prog {d.ScoreProgress:F2}  Perf {d.Performance:F2}  B {d.Pressure:F2} (Occ {b.Occupancy:P0}, Frag {b.Fragmentation:F2}, Dead {b.DeadCells})\n" +
                $"W {w.Easy:P0}/{w.Medium:P0}/{w.Hard:P0} | [{p0}, {p1}, {p2}] ({catalog.Tier(h.First)}/{catalog.Tier(h.Second)}/{catalog.Tier(h.Third)})\n" +
                $"1x1: {singleTraysSpawned}/{traysSpawned} ({singlePct:F1}%) win={Last.SingleWindowCount}/{config.v2.SingleHistoryWindow} cd={Last.SingleCooldownRemaining} | Rescue {rescueInfo}\n" +
                $"Reason {Last.Reason} | {Last.Proof.Level}/{Last.Requested}, sol={Last.Proof.Solutions}, {Last.Fallback}, {Last.Milliseconds:F2} ms";
        }
#endif
    }
}

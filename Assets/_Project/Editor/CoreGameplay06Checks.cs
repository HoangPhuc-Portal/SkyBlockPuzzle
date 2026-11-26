using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using BlockBlast.Core;
using BlockBlast.Core.StateMachine;
using BlockBlast.Data;
using BlockBlast.Grid;
using BlockBlast.Managers;
using UnityEditor;
using UnityEngine;

// Isolated characterization for TASK 06. Never sets or deletes a PlayerPrefs key.
public static class CoreGameplay06Checks
{
    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;
    const string RecordKey = "BlockBlast_HighScore";
    const int InitialScore = -1000000000;

    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    static void Set(object target, string name, object value) => target.GetType().GetField(name, Fields).SetValue(target, value);
    static T Get<T>(object target, string name) => (T)target.GetType().GetField(name, Fields).GetValue(target);
    static void Property(object target, string name, object value) => target.GetType().GetProperty(name).SetValue(target, value);

    sealed class EventScope : IDisposable
    {
        readonly Dictionary<FieldInfo, object> saved = new Dictionary<FieldInfo, object>();
        public EventScope()
        {
            foreach (var field in typeof(GameEvents).GetFields(BindingFlags.Public | BindingFlags.Static))
                if (typeof(Delegate).IsAssignableFrom(field.FieldType))
                {
                    saved.Add(field, field.GetValue(null));
                    field.SetValue(null, null);
                }
        }
        public void Dispose() { foreach (var pair in saved) pair.Key.SetValue(null, pair.Value); }
    }

    sealed class Fixture : IDisposable
    {
        public readonly GameObject root;
        public readonly GridBoard board;
        public readonly GridCell[,] cells = new GridCell[8, 8];
        public readonly GameManager score;
        readonly GameManager previousScore = GameManager.Instance;
        readonly GridBoard previousBoard = GridBoard.Instance;
        readonly EventScope events;
        readonly bool hadRecord = PlayerPrefs.HasKey(RecordKey);
        readonly int record = PlayerPrefs.GetInt(RecordKey);

        public Fixture(bool bind = true)
        {
            Check(!Application.isPlaying, "Characterization requires Edit Mode");
            events = new EventScope();
            root = new GameObject("TASK 06 isolated fixture");
            root.SetActive(false);
            score = root.AddComponent<GameManager>();
            typeof(GameManager).GetProperty("Instance").SetValue(null, score);
            Set(score, "<HighScore>k__BackingField", record);
            Set(score, "<RoundStartHighScore>k__BackingField", record);
            Set(score, "<CurrentScore>k__BackingField", InitialScore);
            board = root.AddComponent<GridBoard>();
            typeof(GridBoard).GetProperty("Instance").SetValue(null, board);
            Property(board, "Model", new BoardModel(8));
            var prefab = AssetDatabase.LoadAssetAtPath<GridCell>("Assets/_Project/_Assets/SkyIslandGameplay/Prefabs/GameplayCell.prefab");
            Check(prefab != null, "Actual gameplay cell prefab not found");
            for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++)
            {
                cells[r, c] = UnityEngine.Object.Instantiate(prefab, root.transform);
                cells[r, c].Init(r, c);
                cells[r, c].transform.position = board.CellPosition(r, c);
                if (bind) cells[r, c].BindModel(board.Model);
            }
            Set(board, "grid", cells);
        }

        public void Reset()
        {
            board.ResetBoard();
            Set(score, "<CurrentScore>k__BackingField", InitialScore);
            Set(score, "<CurrentCombo>k__BackingField", 0);
            Set(score, "<ConsecutiveNoClearTurns>k__BackingField", 0);
            Set(score, "<LastScoreGain>k__BackingField", 0);
            Set(score, "<Coins>k__BackingField", 0);
        }

        public void AssertConsistent()
        {
            for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++)
                Check(cells[r, c].IsOccupied == board.Model.Occupied(r, c), "Cell/model mismatch at " + r + "," + c);
        }

        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(root);
            typeof(GameManager).GetProperty("Instance").SetValue(null, previousScore);
            typeof(GridBoard).GetProperty("Instance").SetValue(null, previousBoard);
            events.Dispose();
            Check(PlayerPrefs.HasKey(RecordKey) == hadRecord && PlayerPrefs.GetInt(RecordKey) == record, "Real BEST changed");
        }
    }

    static bool[,] Matrix(ShapeRuntimeData shape)
    {
        var result = new bool[shape.rows, shape.columns];
        foreach (var cell in shape.Cells) result[cell.x, cell.y] = true;
        return result;
    }

    static bool Fits(bool[,] occupied, bool[,] shape, int row, int col)
    {
        bool any = false;
        for (int r = 0; r < shape.GetLength(0); r++) for (int c = 0; c < shape.GetLength(1); c++)
            if (shape[r, c])
            {
                any = true;
                int y = row + r, x = col + c;
                if (y < 0 || x < 0 || y >= 8 || x >= 8 || occupied[y, x]) return false;
            }
        return any;
    }

    static int Lines(bool[,] occupied, bool[,] shape, int row, int col, bool touchedOnly, out bool[,] next)
    {
        next = (bool[,])occupied.Clone();
        if (!Fits(occupied, shape, row, col)) return -1;
        var touchedRows = new HashSet<int>(); var touchedCols = new HashSet<int>();
        for (int r = 0; r < shape.GetLength(0); r++) for (int c = 0; c < shape.GetLength(1); c++)
            if (shape[r, c]) { next[row + r, col + c] = true; touchedRows.Add(row + r); touchedCols.Add(col + c); }
        var rows = new HashSet<int>(); var cols = new HashSet<int>();
        var placed = next;
        for (int r = 0; r < 8; r++) if (Enumerable.Range(0, 8).All(c => placed[r, c]) && (!touchedOnly || touchedRows.Contains(r))) rows.Add(r);
        for (int c = 0; c < 8; c++) if (Enumerable.Range(0, 8).All(r => placed[r, c]) && (!touchedOnly || touchedCols.Contains(c))) cols.Add(c);
        for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++) if (rows.Contains(r) || cols.Contains(c)) next[r, c] = false;
        return rows.Count + cols.Count;
    }

    static bool Same(BoardModel model, bool[,] expected)
    {
        for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++) if (model.Occupied(r, c) != expected[r, c]) return false;
        return true;
    }

    public static string Model()
    {
        var random = new System.Random(6060201);
        int cases = 0;
        for (int sample = 0; sample < 96; sample++)
        {
            var occupied = new bool[8, 8]; var model = new BoardModel(8);
            float density = (sample % 4) / 3f;
            for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++) model.Set(r, c, occupied[r, c] = random.NextDouble() < density);
            for (int choice = 0; choice < 2; choice++)
            {
                var shape = new bool[random.Next(0, 6), random.Next(0, 6)];
                for (int r = 0; r < shape.GetLength(0); r++) for (int c = 0; c < shape.GetLength(1); c++) shape[r, c] = random.NextDouble() < .6;
                for (int row = -3; row <= 8; row++) for (int col = -3; col <= 8; col++)
                {
                    bool fits = Fits(occupied, shape, row, col);
                    Check(model.CanPlace(shape, row, col) == fits, "Model validation differs from oracle");
                    bool[,] unused, next;
                    Check(model.CompletedBy(shape, row, col) == Lines(occupied, shape, row, col, true, out unused), "Touched-line forecast differs");
                    int count = Lines(occupied, shape, row, col, false, out next);
                    var copy = model.Clone();
                    Check(copy.PlaceAndClear(shape, row, col) == count && Same(copy, next), "Simulation clear differs from oracle");
                    Check(Same(model, occupied), "Simulation mutated source board");
                    cases++;
                }
            }
        }
        return "PASS: " + cases + " seeded board/shape/coordinate cases; valid/invalid atomicity, touched forecast, all-axis clear and clone independence";
    }

    public static string Cell()
    {
        using (var f = new Fixture())
        {
            var cell = f.cells[1, 2];
            cell.SetOccupied(true, Color.red);
            Check(f.board.Model.Occupied(1, 2), "Cell write did not reach model");
            f.board.Model.Set(1, 2, false);
            Check(!cell.IsOccupied, "Bound cell did not read model");
            cell.SetStatePreview(Color.green); cell.SetStateHighlightLine(); cell.SetStateInvalidPreview(); cell.SetStateNormal();
            Check(!cell.IsOccupied && !f.board.Model.Occupied(1, 2), "Visual state changed occupancy");
            f.board.SyncModel();
            Check(!cell.IsOccupied, "Sync overwrote authoritative model");
            cell.BindModel(null);
            Check(cell.IsOccupied, "Legacy local fallback changed");
            cell.SetOccupied(false);
            f.board.SyncModel();
            Check(!f.board.Model.Occupied(1, 2), "Unbound fallback not synchronized");
            cell.BindModel(f.board.Model);
            f.AssertConsistent();
        }
        return "PASS: bound model ownership, unbound compatibility, preview/highlight non-mutation and sync";
    }

    public static string Placement()
    {
        int cases = 0;
        var variants = ShapeLibraryRebuild.Load().SelectMany(s => s.Variants()).ToArray();
        foreach (bool bound in new[] { false, true }) using (var f = new Fixture(bound))
        {
            foreach (var shape in variants)
            {
                f.Reset();
                var matrix = Matrix(shape);
                foreach (var corner in new[] { new Vector2Int(0, 0), new Vector2Int(8 - shape.rows, 8 - shape.columns), new Vector2Int(-1, 0), new Vector2Int(0, -1), new Vector2Int(8, 0), new Vector2Int(0, 8) })
                {
                    bool valid = Fits(new bool[8, 8], matrix, corner.x, corner.y);
                    var point = f.board.CellPosition(corner.x, corner.y);
                    Check(f.board.IsValid(shape, point) == valid, "World validation disagrees");
                    f.board.UpdateDragPreview(shape, point);
                    Check(f.cells.Cast<GridCell>().All(c => !c.IsOccupied), "Preview changed board");
                    cases++;
                }
                f.board.ClearPreviewAndHighlights();
                Check(f.board.TryPlaceShape(shape, f.board.CellPosition(0, 0)), "Valid shape rejected");
                f.AssertConsistent();
                int score = f.score.CurrentScore;
                Check(!f.board.TryPlaceShape(shape, f.board.CellPosition(0, 0)) && f.score.CurrentScore == score, "Overlap changed board/score");
            }
        }
        return "PASS: " + cases + " actual GridBoard edge/corner/rotation previews; bound/unbound parity, placement and invalid overlap";
    }

    public static string ClearAndEvents()
    {
        using (var f = new Fixture())
        {
            var one = ShapeLibraryRebuild.Load()[0].Variants()[0];
            var trace = new List<string>();
            int count = -1; IReadOnlyList<ClearedCellInfo> snapshots = null;
            GameEvents.OnShapePlaced += () => trace.Add("placed:" + f.cells.Cast<GridCell>().Count(c => c.IsOccupied));
            GameEvents.OnComboChanged += c => trace.Add("combo:" + c);
            GameEvents.OnScoreChanged += s => trace.Add("score:" + (s - InitialScore));
            GameEvents.OnCoinsChanged += c => trace.Add("coins:" + c);
            GameEvents.OnLinesCleared += n => { count = n; trace.Add("lines:" + n); };
            GameEvents.OnCellsCleared += (board, cells) => { snapshots = cells; trace.Add("cells:" + cells.Count); Check(f.cells.Cast<GridCell>().All(c => !c.IsOccupied), "Effects observed occupied cells"); };
            foreach (var cell in f.cells) if ((cell.Row == 2 || cell.Col == 3) && !(cell.Row == 2 && cell.Col == 3)) cell.SetOccupied(true, Color.red);
            f.board.UpdateDragPreview(one, f.board.CellPosition(2, 3));
            Check(Get<List<GridCell>>(f.board, "currentHighlightedLineCells").Count == 15, "Cross highlight union differs");
            Check(f.board.TryPlaceShape(one, f.board.CellPosition(2, 3)), "Cross rejected");
            Check(count == 2 && snapshots.Count == 15, "Cross clear duplicated/missed cells");
            Check(string.Join(",", trace) == "placed:15,combo:1,score:341,coins:30,lines:2,cells:15", "Event/score order changed: " + string.Join(",", trace));
            Check(snapshots.Select(s => s.Row * 8 + s.Col).SequenceEqual(snapshots.Select(s => s.Row * 8 + s.Col).OrderBy(x => x)), "VFX snapshot order changed");
            f.AssertConsistent();
            Check(f.board.TryPlaceShape(one, f.board.CellPosition(2, 3)), "Cleared cell not reusable");
            f.Reset(); trace.Clear(); count = -1; snapshots = null;
            foreach (var cell in f.cells) if (!(cell.Row == 0 && cell.Col == 0)) cell.SetOccupied(true, Color.white);
            Check(f.board.CanPlaceShapeAnywhere(one), "Last legal move lost");
            Check(f.board.TryPlaceShape(one, f.board.CellPosition(0, 0)), "Last legal placement rejected");
            Check(count == 16 && snapshots.Count == 64 && f.score.CurrentScore == InitialScore + 2861, "Full board cross-axis clear differs");
            foreach (var cell in f.cells) cell.SetOccupied(true);
            Check(!f.board.CanPlaceShapeAnywhere(one), "Full board has a legal single-cell move");
            bool resetBeforeClear = false;
            GameEvents.OnBoardReset += b => resetBeforeClear = f.cells.Cast<GridCell>().All(c => c.IsOccupied);
            f.board.ResetBoard();
            Check(resetBeforeClear && f.cells.Cast<GridCell>().All(c => !c.IsOccupied), "Reset event/state order changed");
            f.AssertConsistent();
        }
        return "PASS: cross/16-line clear, unique sorted snapshots, score-before-VFX event order, reuse, full-board availability and reset";
    }

    public static string ClearParity()
    {
        int cases = 0;
        var random = new System.Random(6060601);
        var variants = ShapeLibraryRebuild.Load().SelectMany(s => s.Variants()).ToArray();
        foreach (bool bound in new[] { false, true }) using (var f = new Fixture(bound))
        {
            for (int sample = 0; sample < 128; sample++)
            {
                f.Reset();
                var shape = variants[sample % variants.Length];
                var matrix = Matrix(shape);
                int row = sample % (9 - shape.rows), col = (sample * 3) % (9 - shape.columns);
                var initial = new bool[8, 8];
                for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++)
                    initial[r, c] = random.NextDouble() < .35 ||
                        (sample % 4 >= 1 && r == row) || (sample % 4 >= 2 && c == col) ||
                        (sample % 4 == 3 && r == row + shape.rows - 1);
                foreach (var cell in shape.Cells) initial[row + cell.x, col + cell.y] = false;
                for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++) f.cells[r, c].SetOccupied(initial[r, c], Color.white);
                bool[,] next, forecast;
                int lines = Lines(initial, matrix, row, col, false, out next);
                Lines(initial, matrix, row, col, true, out forecast);
                var placed = (bool[,])initial.Clone();
                foreach (var cell in shape.Cells) placed[row + cell.x, col + cell.y] = true;
                var clearCells = new HashSet<Vector2Int>(); var highlight = new HashSet<Vector2Int>();
                for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++)
                {
                    if (placed[r, c] && !next[r, c]) clearCells.Add(new Vector2Int(r, c));
                    if (placed[r, c] && !forecast[r, c]) highlight.Add(new Vector2Int(r, c));
                }
                IReadOnlyList<ClearedCellInfo> snapshots = null;
                GameEvents.OnCellsCleared = (b, values) => snapshots = values;
                f.board.UpdateDragPreview(shape, f.board.CellPosition(row, col));
                Check(highlight.SetEquals(Get<List<GridCell>>(f.board, "currentHighlightedLineCells").Select(c => new Vector2Int(c.Row, c.Col))), "Touched forecast differs from oracle");
                Check(f.board.TryPlaceShape(shape, f.board.CellPosition(row, col)), "Seeded valid placement rejected");
                Check(Same(f.board.Model, next), "Actual clear differs from model oracle");
                Check(lines == 0 ? snapshots == null : snapshots != null && clearCells.SetEquals(snapshots.Select(c => new Vector2Int(c.Row, c.Col))), "Clear snapshot union differs");
                int gain = shape.Cells.Count + 10 * lines * lines + (lines > 0 && !next.Cast<bool>().Any(v => v) ? 300 : 0);
                Check(f.score.CurrentScore == InitialScore + gain && f.score.LastClearedLines == lines, "Seeded actual score/clear differs");
                f.AssertConsistent(); cases++;
            }
        }
        return "PASS: " + cases + " seeded actual clears, both bound/unbound adapters, touched preview vs all-full actual lines, snapshots and score parity";
    }

    public static string LineDetectionOwnership()
    {
        var model = new BoardModel(8);
        for (int i = 0; i < 8; i++) { model.Set(1, i, true); model.Set(5, i, true); model.Set(i, 3, true); }
        var before = model.Clone();
        var rows = new List<int> { 99 }; var columns = new List<int> { 99 };
        var find = typeof(BoardModel).GetMethod("FindCompletedLines", Fields);
        find.Invoke(model, new object[] { rows, columns });
        Check(rows.SequenceEqual(new[] { 1, 5 }) && columns.SequenceEqual(new[] { 3 }), "Line order/results differ");
        for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++) Check(model.Occupied(r, c) == before.Occupied(r, c), "Detection changed occupancy");
        model.Set(1, 0, false);
        find.Invoke(model, new object[] { rows, columns });
        Check(rows.SequenceEqual(new[] { 5 }) && columns.SequenceEqual(new[] { 3 }), "Reusable detection retained stale flags/results");
        rows.Clear(); columns.Clear();
        Check(model.Occupied(5, 0) && model.Occupied(0, 3), "Caller result mutation changed occupancy");
        return "PASS: ascending completed axes, non-mutating detection, reusable lists/flags and caller-owned results";
    }

    public static string Shapes()
    {
        var random = UnityEngine.Random.state;
        try
        {
            var sources = ShapeLibraryRebuild.Load();
            Check(sources.Length == 17, "Catalog changed");
            int total = 0;
            var records = new List<object>();
            UnityEngine.Random.InitState(60604);
            foreach (var source in sources)
            {
                var variants = source.Variants(); total += variants.Count;
                Check(variants.Select(v => v.Key).Distinct().Count() == variants.Count, "Unique rotations contain duplicates");
                int count = variants[0].Cells.Count;
                foreach (var v in variants)
                {
                    Check(v.Cells.Count == count && v.Cells.All(c => c.x >= 0 && c.x < v.rows && c.y >= 0 && c.y < v.columns), "Rotated cells invalid");
                    Check(v.Cells.Min(c => c.x) == 0 && v.Cells.Min(c => c.y) == 0 && v.Cells.Max(c => c.x) == v.rows - 1 && v.Cells.Max(c => c.y) == v.columns - 1, "Shape bounds not normalized");
                    Check(ShapeRuntimeData.Connected(Matrix(v), source.allowCornerConnections), "Rotated shape disconnected");
                }
                for (int i = 0; i < 100; i++)
                {
                    var runtime = source.CreateRuntime();
                    Check(variants.Any(v => v.Key == runtime.Key), "Spawn chose unknown rotation");
                }
                records.Add(new { source = source.name, keys = variants.Select(v => new { v.Key, v.Rotation }).ToArray() });
            }
            Check(total == 41, "Orientation count changed");
            return "PASS: 17 original assets / 41 normalized unique rotations, connectivity, cell counts and 1700 runtime samples; " + Newtonsoft.Json.JsonConvert.SerializeObject(records);
        }
        finally { UnityEngine.Random.state = random; }
    }

    static void Score(GameManager score, int cells, int lines, bool empty) => typeof(GameManager).GetMethod("ScorePlacement", Fields).Invoke(score, new object[] { cells, lines, empty });

    public static string Scores()
    {
        int cases = 0;
        using (var f = new Fixture())
        {
            for (int combo = 0; combo <= 8; combo++) for (int grace = 0; grace <= 3; grace++)
            for (int cells = 1; cells <= 9; cells++) for (int lines = 0; lines <= 16; lines++) foreach (bool empty in new[] { false, true })
            {
                Set(f.score, "<CurrentScore>k__BackingField", InitialScore);
                Set(f.score, "<CurrentCombo>k__BackingField", combo);
                Set(f.score, "<ConsecutiveNoClearTurns>k__BackingField", grace);
                int nextGrace = lines > 0 ? 0 : Math.Min(3, grace + 1);
                int nextCombo = lines > 0 ? Math.Min(8, combo + 1) : nextGrace == 3 ? 0 : combo;
                bool perfect = lines > 0 && empty;
                int gain = cells + 10 * lines * lines * nextCombo + (perfect ? 300 : 0);
                Score(f.score, cells, lines, empty);
                Check(f.score.CurrentCombo == nextCombo && f.score.ConsecutiveNoClearTurns == nextGrace && f.score.LastPerfectClear == perfect && f.score.LastScoreGain == gain && f.score.CurrentScore == InitialScore + gain, "Score progression differs");
                cases++;
            }
            int before = f.score.CurrentScore;
            Score(f.score, 0, 1, true); Score(f.score, -1, 1, true); Score(f.score, 1, -1, true);
            f.score.RewardModalOpen = true; Score(f.score, 1, 1, true); f.score.RewardModalOpen = false;
            Check(f.score.CurrentScore == before, "Invalid/locked placement scored");
        }
        return "PASS: " + cases + " score/combo/grace/perfect-clear cases; invalid and modal-lock guards; real PlayerPrefs unchanged";
    }

    public static string ScoreValue()
    {
        var type = typeof(GameManager).Assembly.GetType("BlockBlast.Managers.PlacementScore", true);
        Check(type.IsValueType && type.GetFields(Fields).All(f => f.IsInitOnly), "Score result not immutable value data");
        var calculate = type.GetMethod("Calculate", BindingFlags.Static | BindingFlags.NonPublic);
        foreach (int combo in new[] { 0, 7, 8 }) foreach (int grace in new[] { 0, 2, 3 })
        foreach (int lines in new[] { 0, 1, 2, 16 }) foreach (bool empty in new[] { false, true })
        {
            int expectedGrace = lines > 0 ? 0 : Math.Min(3, grace + 1);
            int expectedCombo = lines > 0 ? Math.Min(8, combo + 1) : expectedGrace == 3 ? 0 : combo;
            bool perfect = lines > 0 && empty;
            var result = calculate.Invoke(null, new object[] { 4, lines, empty, combo, grace });
            Check((int)type.GetProperty("Combo", Fields).GetValue(result) == expectedCombo &&
                (int)type.GetProperty("NoClearTurns", Fields).GetValue(result) == expectedGrace &&
                (bool)type.GetProperty("PerfectClear", Fields).GetValue(result) == perfect &&
                (int)type.GetProperty("Gain", Fields).GetValue(result) == 4 + 10 * lines * lines * expectedCombo + (perfect ? 300 : 0), "Pure score result differs");
        }
        return "PASS: immutable score value, 72 pure boundary cases without a GameObject, singleton, event or persistence dependency";
    }

    public static string States()
    {
        var priorState = GameStateManager.Instance; float priorScale = Time.timeScale;
        using (var f = new Fixture()) try
        {
            var state = f.root.AddComponent<GameStateManager>();
            typeof(GameStateManager).GetProperty("Instance").SetValue(null, state);
            typeof(GameManager).GetMethod("OnEnable", Fields).Invoke(f.score, null);
            int events = 0; GameEvents.OnGameOver += () => events++;
            Check(f.score.ConfirmGameOver() && !f.score.ConfirmGameOver() && events == 1 && f.score.IsInputLocked && state.CurrentState == GameState.GameOver, "GameOver idempotence/lock changed");
            int score = f.score.CurrentScore, record = f.score.HighScore, run = f.score.RunSequence;
            f.score.PrepareRevive(); f.score.UnlockNewRound();
            Check(!f.score.IsGameOver && !f.score.IsInputLocked && f.score.CurrentScore == score && f.score.HighScore == record && f.score.RunSequence == run, "Continue changed score/record/run");
            state.ChangeState(GameState.Paused); Check(Time.timeScale == 0, "Pause time changed");
            state.ChangeState(GameState.Gameplay); Check(Time.timeScale == 1, "Resume time changed");
            f.score.ResetRound(); Check(f.score.IsInputLocked && f.score.CurrentScore == 0 && f.score.RunSequence == run + 1 && f.score.HighScore == record, "Replay model reset changed");
            f.score.UnlockNewRound(); Check(!f.score.IsInputLocked && state.CurrentState == GameState.Gameplay, "New round not unlocked");
        }
        finally { typeof(GameStateManager).GetProperty("Instance").SetValue(null, priorState); Time.timeScale = priorScale; }
        return "PASS: GameOver idempotence/lock, Continue model semantics, pause/resume and Replay model reset without changing saved BEST";
    }

    public static object AvailabilityBenchmark()
    {
        using (var f = new Fixture())
        {
            foreach (var cell in f.cells) cell.SetOccupied(true);
            var one = ShapeLibraryRebuild.Load()[0].Variants()[0];
            for (int i = 0; i < 10; i++) f.board.CanPlaceShapeAnywhere(one);
            var times = new List<double>();
            for (int sample = 0; sample < 5; sample++)
            {
                var watch = Stopwatch.StartNew();
                for (int i = 0; i < 500; i++) Check(!f.board.CanPlaceShapeAnywhere(one), "Full board accepted move");
                times.Add(watch.Elapsed.TotalMilliseconds);
            }
            return new { scene = "isolated inactive cells", callsPerSample = 500, samplesMilliseconds = times, medianMilliseconds = times.OrderBy(t => t).ElementAt(2) };
        }
    }
}

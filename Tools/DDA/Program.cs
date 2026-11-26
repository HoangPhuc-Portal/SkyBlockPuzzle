using System.Text.RegularExpressions;
using BlockBlast.Grid;
using BlockBlast.Managers;
using SkyBlock.Difficulty;

string root = args.FirstOrDefault(a => Directory.Exists(Path.Combine(a, "Assets"))) ?? Directory.GetCurrentDirectory();
int games = int.TryParse(args.FirstOrDefault(a => a.StartsWith("--games="))?[8..], out int requested) ? requested : 1000;
var catalogue = BuildCatalogue(root);
var settings = new DdaSettings();
settings.Validate();
RunAssertions(catalogue, settings);
if (args.Contains("--checks-only")) return;
foreach (var bot in Enum.GetValues<Bot>())
{
    RunBot(bot, false, games, catalogue, settings);
    RunBot(bot, true, games, catalogue, settings);
}

static ShapeCatalog BuildCatalogue(string root)
{
    string scene = File.ReadAllText(Path.Combine(root, "Assets/Scenes/GamePlay.unity"));
    string shapes = Regex.Match(scene, @"(?s)  availableShapes:\s*(.*?)  spriteSet:").Groups[1].Value;
    var files = Directory.EnumerateFiles(Path.Combine(root, "Assets/_Project/ScriptableObjects/Shapes"), "*.asset.meta", SearchOption.AllDirectories)
        .ToDictionary(f => Regex.Match(File.ReadAllText(f), @"(?m)^guid: (\w+)").Groups[1].Value);
    var sources = new List<ShapeDefinition>();
    foreach (Match reference in Regex.Matches(shapes, @"guid: (\w+)"))
    {
        string data = File.ReadAllText(files[reference.Groups[1].Value][..^5]);
        string Read(string key) => Regex.Match(data, @"(?m)^  " + key + @": (.*)$").Groups[1].Value.Trim();
        int size = int.Parse(Read("designSize"));
        var bytes = Convert.FromHexString(Read("cells"));
        var patterns = new ulong[int.Parse(Read("rotationPolicy")) == 1 ? 1 : 4];
        for (int rot = 0; rot < patterns.Length; rot++)
        {
            for (int row = 0; row < size; row++)
                for (int col = 0; col < size; col++)
                    if (bytes[row * size + col] != 0)
                        patterns[rot] |= 1UL << ((size - 1 - row) * 8 + col);
            var turned = new byte[bytes.Length];
            for (int row = 0; row < size; row++)
                for (int col = 0; col < size; col++)
                    turned[col * size + size - 1 - row] = bytes[row * size + col];
            bytes = turned;
        }
        sources.Add(new ShapeDefinition((DifficultyTier)int.Parse(Read("difficulty")), patterns));
    }
    return new ShapeCatalog(sources.ToArray());
}

static bool Near(float a, float b) => Math.Abs(a - b) < .00001f;

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static void RunAssertions(ShapeCatalog catalog, DdaSettings settings)
{
    Require(catalog.SourceCount == 17 && catalog.VariantCount == 41, "unexpected Unity catalogue");
    Require(new ShapeCatalog(new[] { new ShapeDefinition(DifficultyTier.Easy, new ulong[] { 1, 1, 1UL << 63 }) }).VariantCount == 1,
        "normalized orientation deduplication");
    var invalid = new DdaSettings { OccupancyLow = .9f, OccupancyHigh = .1f, CandidateCount = 0,
        ScoreCurve = new[] { new ScoreKey(1, 0), new ScoreKey(0, 1) }, TierCurve = null, UseTimingSignal = true, TimingWeight = .9f };
    Require(invalid.Validate() && !invalid.Validate() && invalid.OccupancyHigh > invalid.OccupancyLow &&
        invalid.TimingWeight <= .1f && invalid.CandidateCount == 1, "config repair");
    var repairedWeights = new TierWeights(-1, 0, 0).Normalized(.1f);
    Require(Near(repairedWeights.Easy, 1) && repairedWeights.Hard == 0, "zero/negative weights");
    var history = new ScoreHistory();
    var tracker = new PerformanceTracker(settings);
    var eval = new DifficultyEvaluator(settings);
    eval.Reset(0, history);
    Require(eval.Reference == 450 && tracker.Value == .3f, "onboarding reference");
    eval.Reset(15, history);
    Require(eval.Reference == 450, "low record floor");
    history.Restore(5, new[] { 300, 500, 400, 300, 600 });
    eval.Reset(5000, history);
    Require(eval.BestAtStart == 5000 && eval.Reference == 2750, "outlier reference");
    Require(Near(eval.Progress(.95f), .72f) && Near(eval.Progress(1.15f), .88f), "curve keyframes");
    float previous = 0;
    var emptyBoard = BoardMetrics.Measure(default, catalog, null);
    for (int i = 0; i < 30; i++)
    {
        tracker.Record(2, 8, emptyBoard, emptyBoard.TotalLegal);
        var d = eval.Evaluate(50000, tracker, emptyBoard, catalog.VariantCount, 0);
        Require(d.Index - previous <= settings.MaxUp + .00001f && eval.BestAtStart == 5000 && eval.Reference == 2750,
            "smoothed index / fixed reference");
        Require(Near(d.Weights.Easy + d.Weights.Medium + d.Weights.Hard, 1) && d.Weights.Easy >= .1f, "normalized tier weights");
        previous = d.Index;
    }
    tracker.Reset();
    Require(previous - eval.Evaluate(0, tracker, emptyBoard, catalog.VariantCount, 0).Index <= settings.MaxDown + .00001f, "max down");

    ulong[] examples = { 0, 0x0000000018000000, 0xaa55aa55aa55aa55, ulong.MaxValue,
        0x00000000007f7f7f, ulong.MaxValue ^ (1UL << 63) };
    int[] rectangles = { 64, 32, 1, 0, 40, 1 };
    for (int i = 0; i < examples.Length; i++)
    {
        var metrics = BoardMetrics.Measure(new BitBoard(examples[i]), catalog, null);
        int expectedDead = i == 5 ? 1 : 0;
        Require(metrics.DeadCells == expectedDead && metrics.LargestEmptyRectangle == rectangles[i], "board geometry fixture " + i);
        if (i == 2) Require(metrics.Fragmentation > .4f, "fragmentation fixture 2");
        if (i == 3) Require(metrics.TotalLegal == 0, "full board has legal placement");
        if (i == 4) Require(metrics.NearFullLines == 3, "near full rows");
        if (i == 5) Require(metrics.TotalLegal == 1, "one legal placement");
    }
    var dominoOnly = new ShapeCatalog(new[] { new ShapeDefinition(DifficultyTier.Medium, new ulong[] { 3 }) });
    Require(BoardMetrics.Measure(new BitBoard(ulong.MaxValue ^ 1), dominoOnly, null).DeadCells == 1, "dead cell on a reduced catalogue");
    var crossing = new BitBoard(0x01010101010101ffUL ^ 1);
    Require(crossing.TryPlace(1, out var empty, out int lines) && lines == 2 && empty.Occupied == 0 && !crossing.CanPlace(2),
        "cross-clear or overlap");

    var rng = new Random(18439);
    int legalCases = 0;
    for (int i = 0; i < 10000; i++)
    {
        ulong occupied = 0;
        var real = new BoardModel(8);
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                if (rng.NextDouble() < (i % 21) / 20d)
                {
                    occupied |= 1UL << (r * 8 + c);
                    real.Set(r, c, true);
                }
        var shape = catalog.GetVariant(rng.Next(catalog.VariantCount));
        var mask = new bool[shape.Height, shape.Width];
        for (int r = 0; r < shape.Height; r++)
            for (int c = 0; c < shape.Width; c++)
                mask[r, c] = (shape.Pattern & (1UL << (r * 8 + c))) != 0;
        var position = shape.GetPosition(rng.Next(shape.PositionCount));
        var board = new BitBoard(occupied);
        bool legal = board.TryPlace(position.Mask, out var after, out int clear);
        int reference = real.PlaceAndClear(mask, position.Row, position.Column);
        legalCases += legal ? 1 : 0;
        Require(board.Occupied == occupied && (reference >= 0) == legal && (!legal || reference == clear), "BoardModel parity");
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                Require(real.Occupied(r, c) == ((after.Occupied >> (r * 8 + c) & 1) != 0), "BoardModel occupancy parity");
    }

    var a = new TrayCandidateSelector(catalog, settings);
    var b = new TrayCandidateSelector(catalog, settings);
    a.Reset(200, new SeededRandom(1976), history);
    b.Reset(200, new SeededRandom(1976), history);
    for (int i = 0; i < 240; i++)
    {
        ulong input = unchecked((ulong)rng.NextInt64()) | ((ulong)rng.Next(2) << 63);
        var board = new BitBoard(input);
        var one = a.Select(board, i * 12, false);
        var two = b.Select(board, i * 12, false);
        Require(one.Hand.First == two.Hand.First && one.Hand.Second == two.Hand.Second && one.Hand.Third == two.Hand.Third &&
            one.Proof.Solutions == two.Proof.Solutions, "same seed/node budget");
        Require(board.Occupied == input, "mutated board");
        Require(one.Nodes <= settings.TrayNodes, "total node budget");
        if (one.Board.TotalLegal != 0) Require(HasMove(catalog, board, one.Hand), "F1");
        else Require(one.Fallback == SpawnFallback.NoLegalVariant, "no-move fallback");
    }
    var tight = new DdaSettings { CandidateNodes = 1, TrayNodes = 1, MaxMilliseconds = .05f };
    var safety = new TrayCandidateSelector(catalog, tight);
    var oneCell = new BitBoard(ulong.MaxValue ^ (1UL << 63));
    Require(HasMove(catalog, oneCell, safety.Select(oneCell, 0).Hand), "bounded fallback must satisfy F1");
    var noHard = new ShapeCatalog(new[] { new ShapeDefinition(DifficultyTier.Easy, new ulong[] { 1, 3 }),
        new ShapeDefinition(DifficultyTier.Medium, new ulong[] { 7 }) });
    var missingTier = new TrayCandidateSelector(noHard, settings).Select(default, 5000, false);
    Require(Near(missingTier.Decision.Weights.Easy + missingTier.Decision.Weights.Medium, 1) && missingTier.Decision.Weights.Hard == 0,
        "empty tier redistribution");
    for (int i = 0; i < 500; i++) a.Select(new BitBoard(examples[i % examples.Length]), 120);
    long bytes = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < 2000; i++) a.Select(new BitBoard(examples[i % examples.Length]), 120);
    long allocated = GC.GetAllocatedBytesForCurrentThread() - bytes;
    Require(allocated == 0, "allocator regression: " + allocated);
    RunTenScenarios(catalog, settings, history);
    Console.WriteLine($"PASS Unity catalogue 17/41; config, evaluator, 6 board fixtures; 10 DDA scenarios; parity 10000 ({legalCases} legal); " +
        $"240 same-seed cases and tiny budget; warm GC {allocated} B / 2000 selections");
}

static void RunTenScenarios(ShapeCatalog catalog, DdaSettings settings, ScoreHistory history)
{
    var sel = new TrayCandidateSelector(catalog, settings);
    // 1. Empty board
    sel.Reset(500, new SeededRandom(11), history);
    var s1 = sel.Select(default, 0, false);
    Require(s1.Board.Occupied == 0 && s1.Board.Fragmentation == 0f && s1.Proof.Level == ViabilityLevel.All3, "scenario 1 empty");

    // 2. Spacious board (~12% occupied in one corner)
    ulong spaciousMask = 0b00000111UL | (0b00000111UL << 8);
    var s2 = sel.Select(new BitBoard(spaciousMask), 200, false);
    Require(s2.Board.Occupancy < 0.2f && s2.Board.Fragmentation < 0.35f && HasMove(catalog, new BitBoard(spaciousMask), s2.Hand), "scenario 2 spacious");

    // 3. Heavily fragmented board (checkerboard)
    var fragBoard = new BitBoard(0xaa55aa55aa55aa55UL);
    var s3 = sel.Select(fragBoard, 600, false);
    Require(s3.Board.Fragmentation > 0.4f && s3.Decision.Pressure > 0.35f && HasMove(catalog, fragBoard, s3.Hand), "scenario 3 fragmented");

    // 4. Near-full board (scattered remaining empty pockets -> high occupancy & board pressure)
    ulong nearFullMask = ulong.MaxValue ^ (0b00000011UL | (0b00000011UL << 8) | (0b00000111UL << 32) | (1UL << 54) | (1UL << 55));
    var s4 = sel.Select(new BitBoard(nearFullMask), 800, false);
    Require(s4.Board.Occupancy > 0.8f && s4.Decision.Pressure > 0.6f && HasMove(catalog, new BitBoard(nearFullMask), s4.Hand), "scenario 4 near-full");

    // 5. Continuous combos vs 6. Consecutive no-clear turns (simulate 3 trays = 9 placements)
    var comboSel = new TrayCandidateSelector(catalog, settings);
    comboSel.Reset(1000, new SeededRandom(22), history);
    TraySelection s5 = default;
    for (int i = 0; i < 9; i++)
    {
        comboSel.Record(new BitBoard(spaciousMask), 2, Math.Min(8, i + 1));
        if ((i + 1) % 3 == 0) s5 = comboSel.Select(new BitBoard(spaciousMask), 300 * (i / 3 + 1), false);
    }

    var drySel = new TrayCandidateSelector(catalog, settings);
    drySel.Reset(1000, new SeededRandom(22), history);
    TraySelection s6 = default;
    for (int i = 0; i < 9; i++)
    {
        drySel.Record(new BitBoard(spaciousMask), 0, 0);
        if ((i + 1) % 3 == 0) s6 = drySel.Select(new BitBoard(spaciousMask), 100 * (i / 3 + 1), false);
    }
    Require(s5.Decision.Performance > s6.Decision.Performance && s5.Decision.Index > s6.Decision.Index, "scenarios 5 & 6 combo vs no-clear");

    // 7. High score progression across trays
    var highSel = new TrayCandidateSelector(catalog, settings);
    highSel.Reset(1200, new SeededRandom(33), history);
    TraySelection s7 = default;
    for (int i = 0; i < 45; i++)
    {
        highSel.Record(new BitBoard(spaciousMask), i % 2 == 0 ? 1 : 0, 3);
        if ((i + 1) % 3 == 0) s7 = highSel.Select(new BitBoard(spaciousMask), (i + 1) * 100, false);
    }
    Require(s7.Decision.Effective > 0.60f && s7.Decision.Weights.Hard > s7.Decision.Weights.Easy, "scenario 7 high score challenge");

    // 8. Single 1x1 cooldown check: test 10,000 isolated hands with high Single rate to verify strict cooldown and <=1 per tray
    var singleTestSettings = settings.Snapshot();
    singleTestSettings.SingleNormalRate = 0.50f;
    singleTestSettings.SingleHardRate = 0.50f;
    singleTestSettings.SingleCooldownTrays = 4;
    singleTestSettings.SingleHistoryWindow = 10;
    singleTestSettings.SingleMaxInWindowNormal = 2;
    singleTestSettings.SingleMaxInWindowHard = 2;
    var cdSel = new TrayCandidateSelector(catalog, singleTestSettings);
    cdSel.Reset(1000, new SeededRandom(44), history);
    int prevSingleTray = -100;
    for (int t = 0; t < 200; t++)
    {
        var st = cdSel.Select(default, 500, false);
        int singlesInHand = 0;
        for (int k = 0; k < 3; k++) if (catalog.GetVariant(st.Hand[k]).IsSingle) singlesInHand++;
        Require(singlesInHand <= 1, "scenario 8 max 1 single per tray");
        if (singlesInHand > 0)
        {
            Require(t - prevSingleTray > singleTestSettings.SingleCooldownTrays, "scenario 8 single cooldown violated");
            prevSingleTray = t;
        }
        Require(st.SingleWindowCount <= 2, "scenario 8 rolling window max 2 violated");
    }

    // 9. Only 1x1 fits on the board (one single isolated empty cell)
    var onlyOneCell = new BitBoard(ulong.MaxValue ^ (1UL << 63));
    var s9 = sel.Select(onlyOneCell, 500, false);
    Require(HasMove(catalog, onlyOneCell, s9.Hand) &&
        (catalog.GetVariant(s9.Hand.First).IsSingle || catalog.GetVariant(s9.Hand.Second).IsSingle || catalog.GetVariant(s9.Hand.Third).IsSingle),
        "scenario 9 only 1x1 legal");

    // 10. True Game Over (full board, 0 legal moves)
    var fullBoard = new BitBoard(ulong.MaxValue);
    var s10 = sel.Select(fullBoard, 500, false);
    Require(s10.Board.TotalLegal == 0 && s10.Fallback == SpawnFallback.NoLegalVariant, "scenario 10 true game over");
}

static bool HasMove(ShapeCatalog catalog, BitBoard board, VariantHand hand)
{
    for (int i = 0; i < 3; i++)
        if (AnyPlacement(catalog.GetVariant(hand[i]), board))
            return true;
    return false;
}

static bool AnyPlacement(ShapeVariant v, BitBoard board)
{
    for (int i = 0; i < v.PositionCount; i++)
        if (board.CanPlace(v.GetPosition(i).Mask)) return true;
    return false;
}

static void RunBot(Bot bot, bool useDda, int games, ShapeCatalog catalog, DdaSettings settings)
{
    const int maxTurns = 180;
    var selection = new TrayCandidateSelector(catalog, settings);
    var simulation = new TraySimulator(catalog);
    var times = new List<double>();
    var scores = new int[games];
    var length = new int[games];
    var viability = new int[4];
    var tiers = new int[3];
    var targets = new double[3];
    var fallbacks = new int[7];
    var profile = new ScoreHistory();
    var indexGroups = new int[2];
    var solutionSum = new long[2];
    int best = 0, censored = 0, hands = 0, timeouts = 0, noneWithMove = 0;
    int mediumHands = 0, mediumAll3 = 0;
    int singleTrays = 0, singlePieces = 0, maxSingleInTray = 0, singleCooldownViolations = 0, rescueTrays = 0;
    long allocated = 0;
    float maxRise = 0, maxFall = 0;
    for (int run = 0; run < games; run++)
    {
        int seed = 801199 + run * 7919;
        var random = new SeededRandom(seed);
        var pieces = new SeededRandom(seed ^ 0x13af);
        selection.Reset(best, pieces, profile);
        var board = new BitBoard(0);
        int score = 0, used = 7, turns = 0, combo = 0, noClear = 0, lastSingleHand = -100, runHand = 0;
        float prior = 0;
        VariantHand hand = default;
        while (turns < maxTurns)
        {
            if (used == 7)
            {
                used = 0;
                hands++;
                runHand++;
                SimulationProof proof;
                if (useDda)
                {
                    long before = GC.GetAllocatedBytesForCurrentThread();
                    var pick = selection.Select(board, score);
                    allocated += GC.GetAllocatedBytesForCurrentThread() - before;
                    hand = pick.Hand;
                    proof = pick.Proof;
                    times.Add(pick.Milliseconds);
                    fallbacks[(int)pick.Fallback]++;
                    timeouts += pick.DeadlineHit ? 1 : 0;
                    if (pick.Decision.RescueActive) rescueTrays++;
                    if (pick.Board.TotalLegal > 0 && (proof.Level == ViabilityLevel.None || !HasMove(catalog, board, hand))) noneWithMove++;
                    float diff = pick.Decision.Index - prior;
                    maxRise = Math.Max(diff, maxRise);
                    maxFall = Math.Max(-diff, maxFall);
                    prior = pick.Decision.Index;
                    int group = pick.Decision.Effective > .7f ? 1 : pick.Decision.Effective < .3f ? 0 : -1;
                    if (group >= 0 && proof.Level == ViabilityLevel.All3)
                    {
                        indexGroups[group]++;
                        solutionSum[group] += proof.Solutions;
                    }
                    if (!pick.Decision.FirstRuns && pick.Decision.Effective >= .3f && pick.Decision.Effective <= .7f)
                    {
                        mediumHands++;
                        mediumAll3 += proof.Level == ViabilityLevel.All3 ? 1 : 0;
                    }
                    for (int i = 0; i < 3; i++) targets[i] += pick.Decision.Weights.At(i) * 3;
                }
                else
                {
                    int Draw()
                    {
                        int source = pieces.Next(catalog.SourceCount);
                        int start = catalog.FirstVariant(source);
                        return start + pieces.Next(catalog.VariantEnd(source) - start);
                    }
                    long start = System.Diagnostics.Stopwatch.GetTimestamp();
                    hand = new VariantHand(Draw(), Draw(), Draw());
                    times.Add((System.Diagnostics.Stopwatch.GetTimestamp() - start) * 1000d / System.Diagnostics.Stopwatch.Frequency);
                    proof = simulation.Check(board, hand, settings.CandidateNodes, settings.SolutionCap);
                    if (proof.Level == ViabilityLevel.None &&
                        Enumerable.Range(0, catalog.VariantCount).Any(v => AnyPlacement(catalog.GetVariant(v), board)))
                        noneWithMove++;
                }
                viability[(int)proof.Level]++;
                int handSingles = 0;
                for (int i = 0; i < 3; i++)
                {
                    tiers[(int)catalog.Tier(hand[i])]++;
                    if (catalog.GetVariant(hand[i]).IsSingle) handSingles++;
                }
                if (handSingles > 0)
                {
                    singleTrays++;
                    singlePieces += handSingles;
                    maxSingleInTray = Math.Max(maxSingleInTray, handSingles);
                    if (useDda && runHand - lastSingleHand <= settings.SingleCooldownTrays &&
                        BoardMetrics.Measure(board, catalog, null, measureGeometry: false).TotalLegal > 0)
                    {
                        // Ignore emergency-only board where literally no non-single block fits
                        bool anyNonSingleFits = false;
                        for (int v = 0; v < catalog.VariantCount; v++)
                            if (!catalog.GetVariant(v).IsSingle && AnyPlacement(catalog.GetVariant(v), board)) { anyNonSingleFits = true; break; }
                        if (anyNonSingleFits) singleCooldownViolations++;
                    }
                    lastSingleHand = runHand;
                }
            }
            if (!PickMove(bot, catalog, board, hand, used, random, out int slot, out var next, out int cleared))
                break;
            int cells = catalog.GetVariant(hand[slot]).Cells;
            var points = PlacementScore.Calculate(cells, cleared, next.Occupied == 0, combo, noClear);
            combo = points.Combo;
            noClear = points.NoClearTurns;
            score += points.Gain;
            turns++;
            board = next;
            used |= 1 << slot;
            if (useDda) selection.Record(board, cleared, combo);
        }
        scores[run] = score;
        length[run] = turns;
        if (turns == maxTurns) censored++;
        profile.Complete(score);
        best = Math.Max(best, score);
    }

    Array.Sort(length);
    Array.Sort(scores);
    times.Sort();
    string Quantiles(int[] data) => string.Join('/', new[] { .10, .50, .90 }.Select(p => data[(int)((data.Length - 1) * p)]));
    string SolutionMean(int group) => indexGroups[group] > 0 ? (solutionSum[group] / (double)indexGroups[group]).ToString("F2") : "N/A";
    Console.WriteLine($"{bot} {(useDda ? "DDA" : "old-random")} n={games} hands={hands}; score p10/50/90={Quantiles(scores)}; " +
        $"turns p10/50/90={Quantiles(length)}, mean={length.Average():F2}, capped={censored}; " +
        $"E/M/H [{string.Join('/', tiers)}], target [{string.Join('/', targets.Select(x => x.ToString("F0")))}]; " +
        $"None/One/Two/All3 [{string.Join('/', viability)}]; fallback [{string.Join('/', fallbacks)}]; " +
        $"p50/p95={times[times.Count / 2]:F3}/{times[(int)((times.Count - 1) * .95)]:F3} ms, GC={allocated} B, " +
        $"timeouts={timeouts}, F1 failures={noneWithMove}, max rise/fall={maxRise:F3}/{maxFall:F3}; " +
        $"medium All3={mediumAll3}/{mediumHands}; mean proof count low/high={SolutionMean(0)}/{SolutionMean(1)} [{indexGroups[0]}/{indexGroups[1]}]; " +
        $"1x1 trays={singleTrays}/{hands} ({100.0 * singleTrays / Math.Max(1, hands):F2}%), pieces={singlePieces}/{hands * 3} ({100.0 * singlePieces / Math.Max(1, hands * 3):F2}%), maxInTray={maxSingleInTray}, cdViolations={singleCooldownViolations}, rescueTrays={rescueTrays}");
    if (useDda) Require(noneWithMove == 0 && allocated == 0 && singleCooldownViolations == 0 && maxSingleInTray <= 1, "DDA benchmark failed invariant");
}

static bool PickMove(Bot bot, ShapeCatalog catalog, BitBoard board, VariantHand hand, int used, IRandom rng,
    out int slot, out BitBoard after, out int cleared)
{
    if (bot == Bot.Lookahead)
        return Lookahead(catalog, board, hand, used, out slot, out after, out cleared) > float.NegativeInfinity;
    slot = -1;
    after = default;
    cleared = 0;
    int ties = 0;
    for (int i = 0; i < 3; i++)
    {
        if ((used & (1 << i)) != 0) continue;
        var v = catalog.GetVariant(hand[i]);
        for (int pos = 0; pos < v.PositionCount; pos++)
        {
            if (!board.TryPlace(v.GetPosition(pos).Mask, out var next, out int lines)) continue;
            if (bot == Bot.Greedy && slot >= 0 && lines < cleared) continue;
            bool better = bot == Bot.Greedy && (slot < 0 || lines > cleared);
            if (better) ties = 0;
            if (rng.Next(++ties) != 0) continue;
            slot = i;
            after = next;
            cleared = lines;
        }
    }
    return slot >= 0;
}

static float Lookahead(ShapeCatalog catalog, BitBoard board, VariantHand hand, int used,
    out int slot, out BitBoard after, out int cleared)
{
    slot = -1;
    after = default;
    cleared = 0;
    if (used == 7) return 0;
    float best = float.NegativeInfinity;
    // Try every remaining piece order, keeping the two best placements per piece and depth.
    Span<SearchMove> beam = stackalloc SearchMove[2];
    for (int i = 0; i < 3; i++)
    {
        if ((used & (1 << i)) != 0) continue;
        var v = catalog.GetVariant(hand[i]);
        beam[0] = beam[1] = new SearchMove(default, 0, float.NegativeInfinity);
        for (int p = 0; p < v.PositionCount; p++)
        {
            if (!board.TryPlace(v.GetPosition(p).Mask, out var next, out int lines)) continue;
            float value = Heuristic(next, lines);
            if (value > beam[0].Value)
            {
                beam[1] = beam[0];
                beam[0] = new SearchMove(next, lines, value);
            }
            else if (value > beam[1].Value) beam[1] = new SearchMove(next, lines, value);
        }
        for (int z = 0; z < beam.Length; z++)
        {
            var move = beam[z];
            if (float.IsNegativeInfinity(move.Value)) break;
            float future = Lookahead(catalog, move.Board, hand, used | (1 << i), out _, out _, out _);
            float value = move.Value + (float.IsNegativeInfinity(future) ? -100 : .82f * future);
            if (value <= best) continue;
            slot = i;
            after = move.Board;
            cleared = move.Lines;
            best = value;
        }
    }
    return best;
}

static float Heuristic(BitBoard board, int lines)
{
    ulong occupied = board.Occupied;
    int holes = BitBoard.Count(~occupied & (occupied << 1) & (occupied >> 1) & (occupied << 8) & (occupied >> 8));
    int continuity = 0;
    for (int i = 0; i < 8; i++)
    {
        int row = BitBoard.Count((occupied >> (i * 8)) & 0xff);
        int col = BitBoard.Count(occupied & (0x0101010101010101UL << i));
        continuity += row * row + col * col;
    }
    return 16 * lines + (occupied == 0 ? 20 : 0) - .38f * BitBoard.Count(occupied) - 1.8f * holes + .025f * continuity;
}

enum Bot { RandomLegal, Greedy, Lookahead }
readonly record struct SearchMove(BitBoard Board, int Lines, float Value);

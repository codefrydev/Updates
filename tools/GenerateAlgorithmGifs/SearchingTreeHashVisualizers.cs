using System.Globalization;
using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class SearchingTreeHashVisualizers
{
    private static readonly SKColor PanelDark = SKColor.Parse("#0B1220");
    private static readonly SKColor SlateFill = SKColor.Parse("#1E293B");
    private static readonly SKColor ActiveFill = SKColor.Parse("#164E63");
    private static readonly SKColor GoodFill = SKColor.Parse("#064E3B");
    private static readonly SKColor WarnFill = SKColor.Parse("#78350F");
    private static readonly SKColor BadFill = SKColor.Parse("#4C0519");
    private static readonly SKColor VioletFill = SKColor.Parse("#3B0764");

    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("linear-search", "linear-search.gif", GenerateLinearSearch),
        new("interpolation-search", "interpolation-search.gif", GenerateInterpolationSearch),
        new("ternary-search", "ternary-search.gif", GenerateTernarySearch),
        new("nearest-neighbor-search", "nearest-neighbor-search.gif", GenerateNearestNeighborSearch),
        new("binary-search-tree", "binary-search-tree.gif", GenerateBinarySearchTree),
        new("k-d-tree", "k-d-tree.gif", GenerateKdTree),
        new("segment-tree", "segment-tree.gif", GenerateSegmentTree),
        new("fenwick-tree", "fenwick-tree.gif", GenerateFenwickTree),
        new("treap", "treap.gif", GenerateTreap),
        new("vantage-point-tree", "vantage-point-tree.gif", GenerateVantagePointTree),
        new("stern-brocot-tree", "stern-brocot-tree.gif", GenerateSternBrocotTree),
        new("calkin-wilf-tree", "calkin-wilf-tree.gif", GenerateCalkinWilfTree),
        new("pq-tree", "pq-tree.gif", GeneratePqTree),
        new("longest-palindromic-substring", "longest-palindromic-substring.gif", GenerateLongestPalindromicSubstring),
        new("w-shingling", "w-shingling.gif", GenerateWShingling),
        new("concatenation", "concatenation.gif", GenerateConcatenation),
        new("reservoir-sampling", "reservoir-sampling.gif", GenerateReservoirSampling),
        new("jackknife-resampling", "jackknife-resampling.gif", GenerateJackknifeResampling),
        new("random-permutation", "random-permutation.gif", GenerateRandomPermutation),
        new("universal-hashing", "universal-hashing.gif", GenerateUniversalHashing),
        new("sponge-function", "sponge-function.gif", GenerateSpongeFunction),
        new("fast-syndrome-based-hash", "fast-syndrome-based-hash.gif", GenerateFastSyndromeBasedHash),
        new("rainbow-table", "rainbow-table.gif", GenerateRainbowTable),
        new("luhn-algorithm", "luhn-algorithm.gif", GenerateLuhnAlgorithm),
        new("verhoeff-algorithm", "verhoeff-algorithm.gif", GenerateVerhoeffAlgorithm),
        new("bch-code", "bch-code.gif", GenerateBchCode),
        new("bcjr-algorithm", "bcjr-algorithm.gif", GenerateBcjrAlgorithm),
        new("robinson-schensted-correspondence", "robinson-schensted-correspondence.gif", GenerateRobinsonSchensted),
        new("c3-linearization", "c3-linearization.gif", GenerateC3Linearization),
        new("decision-table", "decision-table.gif", GenerateDecisionTable),
        new("searching-trees-and-data-structures", "searching-trees-and-data-structures.gif", GenerateSearchingTreesOverview),
    ];

    private static string F(double v, string fmt = "0.##") =>
        v.ToString(fmt, CultureInfo.InvariantCulture);

    // 1. Linear search
    private static void GenerateLinearSearch(string outputPath)
    {
        int[] arr = [14, 27, 8, 42, 19, 35, 51, 23];
        const int target = 35;

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        var states = new BarCellState[arr.Length];
        const int totalStepsPlanned = 7;

        // Frame 1: Init
        steps.Add((1100, (canvas, _, _) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Linear Search", 0, totalStepsPlanned, "Initialize Scan", $"Scan sequentially from index 0 to {arr.Length - 1} looking for {target}.");
            var mainPanel = new SKRect(24, 88, 600, 448);
            var infoPanel = new SKRect(616, 88, 876, 448);
            RenderHelpers.DrawRoundedPanel(canvas, mainPanel, 10);
            RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, mainPanel, "Unsorted Array Scan", $"Target = {target}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawBarArray(canvas, mainPanel, arr, 55, new BarCellState[arr.Length]);
            VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Probe Trace");
            VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 134f,
            [
                ("Target T", target.ToString(), RenderHelpers.Cyan),
                ("Current i", "0", RenderHelpers.Amber),
                ("Checks", $"0 / {arr.Length}", RenderHelpers.TextPrimary),
                ("Rule", "Check A[i] == T sequentially", RenderHelpers.TextMuted),
                ("Complexity", "O(n) worst, O(1) space", RenderHelpers.TextMuted)
            ], 34f);
            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.NodeDefault, "Unchecked"),
                (RenderHelpers.Amber, "Current Probe"),
                (RenderHelpers.Rose, "Mismatch"),
                (RenderHelpers.Emerald, "Target Match")
            ]);
        }));

        int idx = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            states[i] = BarCellState.Active;
            bool match = arr[i] == target;
            if (match)
                states[i] = BarCellState.Sorted;

            int frameIdx = idx + 1;
            int checks = i + 1;
            int curI = i;
            var snap = (BarCellState[])states.Clone();
            steps.Add((match ? 2400 : 850, (canvas, _, _) =>
            {
                string title = match ? $"Match Found at i={curI}" : $"Check i={curI}: A[{curI}]={arr[curI]}";
                string detail = match
                    ? $"A[{curI}] == {target}! Return index {curI} after {checks} comparisons."
                    : $"A[{curI}] = {arr[curI]} != {target}. Advance i -> {curI + 1}.";
                VisualizerPrimitives.DrawTitleHeader(canvas, "Linear Search", frameIdx, totalStepsPlanned, title, detail);

                var mainPanel = new SKRect(24, 88, 600, 448);
                var infoPanel = new SKRect(616, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, mainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, mainPanel, "Unsorted Array Scan", $"Target = {target}", RenderHelpers.Cyan);
                var tags = new string?[arr.Length];
                tags[curI] = match ? "HIT" : "i";
                VisualizerPrimitives.DrawBarArray(canvas, mainPanel, arr, 55, snap, tags);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Probe Trace");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 134f,
                [
                    ("Target T", target.ToString(), RenderHelpers.Cyan),
                    ("Current i", curI.ToString(), RenderHelpers.Amber),
                    ("Value A[i]", arr[curI].ToString(), match ? RenderHelpers.Emerald : RenderHelpers.Rose),
                    ("Checks", $"{checks} / {arr.Length}", RenderHelpers.TextPrimary),
                    ("Compare", $"{arr[curI]} {(match ? "==" : "!=")} {target}", match ? RenderHelpers.Emerald : RenderHelpers.Rose),
                    ("Action", match ? $"Return {curI}" : $"Step -> {curI + 1}", match ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("Complexity", "O(n) worst, O(1) space", RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Unchecked"),
                    (RenderHelpers.Amber, "Current Probe"),
                    (RenderHelpers.Rose, "Mismatch"),
                    (RenderHelpers.Emerald, "Target Match")
                ]);
            }));

            if (match)
                break;
            states[i] = BarCellState.Swap;
            idx++;
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 2. Interpolation search
    private static void GenerateInterpolationSearch(string outputPath)
    {
        int[] arr = [4, 11, 19, 25, 34, 41, 48, 56, 63, 71, 85, 110];
        const int target = 71;

        var snapshots = new List<(string Title, string Detail, int Lo, int Hi, int? Pos, string Formula, bool Found, int DelayMs)>();
        int lo = 0, hi = arr.Length - 1;
        snapshots.Add(("Initialize Bounds", $"Sorted array of {arr.Length} items, target T={target}.", lo, hi, null, "pos = lo + (T-A[lo])*(hi-lo)/(A[hi]-A[lo])", false, 1200));

        int probes = 0;
        while (lo <= hi && target >= arr[lo] && target <= arr[hi])
        {
            int pos = lo == hi
                ? lo
                : lo + (int)((long)(target - arr[lo]) * (hi - lo) / (arr[hi] - arr[lo]));
            probes++;
            string formula = $"pos = {lo} + ({target}-{arr[lo]})*({hi}-{lo})/({arr[hi]}-{arr[lo]}) = {pos}";
            snapshots.Add(($"Probe pos={pos}", $"Linearly interpolate within [{lo}..{hi}] -> pos={pos} (A[{pos}]={arr[pos]}).", lo, hi, pos, formula, false, 1100));

            if (arr[pos] == target)
            {
                snapshots.Add(($"Found {target} at pos={pos}", $"A[{pos}] == {target}! Found in {probes} probes.", lo, hi, pos, $"A[{pos}] == {target} -> Match", true, 2500));
                break;
            }
            if (arr[pos] < target)
            {
                int nextLo = pos + 1;
                snapshots.Add(($"A[{pos}]={arr[pos]} < {target}", $"Target is larger: narrow lo from {lo} -> {nextLo}.", nextLo, hi, pos, $"{arr[pos]} < {target} => lo = {nextLo}", false, 950));
                lo = nextLo;
            }
            else
            {
                int nextHi = pos - 1;
                snapshots.Add(($"A[{pos}]={arr[pos]} > {target}", $"Target is smaller: narrow hi from {hi} -> {nextHi}.", lo, nextHi, pos, $"{arr[pos]} > {target} => hi = {nextHi}", false, 950));
                hi = nextHi;
            }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int s = 0; s < snapshots.Count; s++)
        {
            var snap = snapshots[s];
            int stepIdx = s;
            int total = snapshots.Count;
            steps.Add((snap.DelayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Interpolation Search", stepIdx, total, snap.Title, snap.Detail);

                var topPanel = new SKRect(24, 88, 876, 336);
                var botPanel = new SKRect(24, 348, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Sorted Array", $"Active [{snap.Lo}..{snap.Hi}]  T={target}", RenderHelpers.Cyan);

                var states = new BarCellState[arr.Length];
                var tags = new string?[arr.Length];
                for (int i = 0; i < arr.Length; i++)
                {
                    if (i < snap.Lo || i > snap.Hi)
                        states[i] = BarCellState.Default;
                    else
                        states[i] = BarCellState.Compare;
                }
                if (snap.Lo <= snap.Hi)
                {
                    tags[snap.Lo] = "lo";
                    tags[snap.Hi] = snap.Lo == snap.Hi ? "lo,hi" : "hi";
                }
                if (snap.Pos.HasValue)
                {
                    states[snap.Pos.Value] = snap.Found ? BarCellState.Sorted : BarCellState.Active;
                    tags[snap.Pos.Value] = snap.Found ? "HIT" : "pos";
                }

                VisualizerPrimitives.DrawBarArray(canvas, topPanel, arr, 115, states, tags, (snap.Lo, snap.Hi));

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Interpolation Formula & Progress");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 386f,
                [
                    ("Estimate", snap.Formula, snap.Found ? RenderHelpers.Emerald : RenderHelpers.Cyan),
                    ("Complexity", "O(log log n) on uniform distributions, O(n) worst case", RenderHelpers.TextMuted)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Discarded"),
                    (VisualizerPrimitives.Violet, "Active Window"),
                    (RenderHelpers.Amber, "Interpolated pos"),
                    (RenderHelpers.Emerald, "Target Match")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 3. Ternary search
    private static void GenerateTernarySearch(string outputPath)
    {
        static double Func(double x) => -(x - 6.3) * (x - 6.3) + 40.0;

        var curvePts = new List<(double X, double Y)>();
        for (int i = 0; i <= 100; i++)
        {
            double x = i * 0.1;
            curvePts.Add((x, Func(x)));
        }

        var frames = new List<(string Title, string Detail, double L, double R, double? M1, double? M2, string Decision, int DelayMs)>();
        double l = 0.0, r = 10.0;
        frames.Add(("Initialize Bracket", "Unimodal f(x) on [0.00, 10.00]. Goal: maximize f(x).", l, r, null, null, "Start interval [0.00, 10.00]", 1100));

        for (int iter = 0; iter < 5; iter++)
        {
            double m1 = l + (r - l) / 3.0;
            double m2 = r - (r - l) / 3.0;
            double f1 = Func(m1), f2 = Func(m2);
            string dec = f1 < f2
                ? $"f(m1)={F(f1)} < f(m2)={F(f2)} -> discard [l, m1]"
                : $"f(m1)={F(f1)} >= f(m2)={F(f2)} -> discard [m2, r]";
            frames.Add(($"Iter {iter + 1}: Split 1/3 & 2/3", $"m1={F(m1)}, m2={F(m2)}. Compare heights to drop 1/3 of interval.", l, r, m1, m2, dec, 1100));
            if (f1 < f2) l = m1; else r = m2;
        }
        double bestX = (l + r) * 0.5;
        frames.Add(("Converged to Maximum", $"Interval width {F(r - l)}, peak estimate x*={F(bestX)}, f(x*)={F(Func(bestX))}.", l, r, bestX, null, $"Peak at x*={F(bestX)} (true 6.30)", 2400));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var fr = frames[i];
            int idx = i;
            int total = frames.Count;
            steps.Add((fr.DelayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Ternary Search", idx, total, fr.Title, fr.Detail);
                var plotPanel = new SKRect(24, 88, 600, 448);
                var infoPanel = new SKRect(616, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, plotPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, plotPanel, "Unimodal Objective f(x)", $"[{F(fr.L)}, {F(fr.R)}]", RenderHelpers.Cyan);
                var vp = new PlotViewport(new SKRect(56, 132, 578, 412), 0.0, 10.0, -5.0, 45.0);

                // Shade active bracket [l, r]
                float bx1 = vp.MapX(fr.L);
                float bx2 = vp.MapX(fr.R);
                using (var shade = new SKPaint { Color = RenderHelpers.Cyan.WithAlpha(28), IsAntialias = true })
                    canvas.DrawRect(new SKRect(bx1, vp.Bounds.Top, bx2, vp.Bounds.Bottom), shade);

                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "f(x)");
                VisualizerPrimitives.DrawCurve(canvas, vp, curvePts, RenderHelpers.Cyan, 2.6f);

                // Bracket vertical lines
                VisualizerPrimitives.DrawCurve(canvas, vp, [(fr.L, -5), (fr.L, 45)], RenderHelpers.Emerald, 1.8f, true);
                VisualizerPrimitives.DrawCurve(canvas, vp, [(fr.R, -5), (fr.R, 45)], RenderHelpers.Emerald, 1.8f, true);

                var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                if (fr.M1.HasValue && fr.M2.HasValue)
                {
                    pts.Add((fr.M1.Value, Func(fr.M1.Value), RenderHelpers.Amber, 6.5f, $"m1={F(fr.M1.Value)}"));
                    pts.Add((fr.M2.Value, Func(fr.M2.Value), VisualizerPrimitives.Violet, 6.5f, $"m2={F(fr.M2.Value)}"));
                }
                else if (fr.M1.HasValue)
                {
                    pts.Add((fr.M1.Value, Func(fr.M1.Value), RenderHelpers.Emerald, 7.5f, $"x*={F(fr.M1.Value)}"));
                }
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Bracket State");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Left l", F(fr.L, "0.000"), RenderHelpers.Emerald),
                    ("Right r", F(fr.R, "0.000"), RenderHelpers.Emerald),
                    ("Width", F(fr.R - fr.L, "0.000"), RenderHelpers.TextPrimary),
                    ("m1", fr.M1.HasValue ? $"{F(fr.M1.Value)} -> f={F(Func(fr.M1.Value))}" : "-", RenderHelpers.Amber),
                    ("m2", fr.M2.HasValue ? $"{F(fr.M2.Value)} -> f={F(Func(fr.M2.Value))}" : "-", VisualizerPrimitives.Violet),
                    ("Action", fr.Decision, RenderHelpers.Cyan),
                    ("Rate", "(2/3)^k interval shrink", RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "f(x) Curve"),
                    (RenderHelpers.Emerald, "Active Bracket [l, r]"),
                    (RenderHelpers.Amber, "Probe m1"),
                    (VisualizerPrimitives.Violet, "Probe m2")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 4. Nearest neighbor search
    private static void GenerateNearestNeighborSearch(string outputPath)
    {
        (string Name, double X, double Y)[] pts =
        [
            ("P1", 1.5, 7.2), ("P2", 3.0, 2.2), ("P3", 4.6, 6.2),
            ("P4", 6.2, 4.9), ("P5", 7.8, 7.6), ("P6", 8.6, 2.4), ("P7", 5.3, 4.2)
        ];
        const double qx = 5.0, qy = 5.0;

        static double Dist(double x1, double y1, double x2, double y2) =>
            Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        double bestDist = double.PositiveInfinity;
        int bestIdx = -1;
        var checkedSet = new HashSet<int>();
        var prunedSet = new HashSet<int>();

        // Order of inspection: P1, P2, P3, P4, P7, P5(pruned), P6(pruned)
        int[] order = [0, 1, 2, 3, 6, 4, 5];

        void Record(int stepIdx, int total, string title, string detail, int? activeIdx, bool isFinal, int delayMs)
        {
            var snapChecked = new HashSet<int>(checkedSet);
            var snapPruned = new HashSet<int>(prunedSet);
            double snapBest = bestDist;
            int snapBestIdx = bestIdx;

            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Nearest Neighbor Search", stepIdx, total, title, detail);
                var plotPanel = new SKRect(24, 88, 590, 448);
                var infoPanel = new SKRect(606, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, plotPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, plotPanel, "2D Metric Space", $"Query Q=({F(qx)}, {F(qy)})", RenderHelpers.Cyan);
                var vp = new PlotViewport(new SKRect(56, 132, 568, 412), 0, 10, 0, 10);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y", false);

                if (!double.IsInfinity(snapBest))
                {
                    float cx = vp.MapX(qx);
                    float cy = vp.MapY(qy);
                    float rx = Math.Abs(vp.MapX(qx + snapBest) - cx);
                    float ry = Math.Abs(vp.MapY(qy + snapBest) - cy);
                    using var circleFill = new SKPaint { Color = RenderHelpers.Emerald.WithAlpha(24), IsAntialias = true };
                    using var circleStroke = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2f };
                    canvas.DrawOval(cx, cy, rx, ry, circleFill);
                    canvas.DrawOval(cx, cy, rx, ry, circleStroke);
                }

                if (activeIdx.HasValue)
                {
                    var ap = pts[activeIdx.Value];
                    VisualizerPrimitives.DrawPolyline(canvas, vp, [(qx, qy), (ap.X, ap.Y)], RenderHelpers.Amber, 2f);
                }
                else if (isFinal && snapBestIdx >= 0)
                {
                    var bp = pts[snapBestIdx];
                    VisualizerPrimitives.DrawPolyline(canvas, vp, [(qx, qy), (bp.X, bp.Y)], RenderHelpers.Emerald, 2.5f);
                }

                var scatter = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                for (int i = 0; i < pts.Length; i++)
                {
                    SKColor col = RenderHelpers.NodeDefault;
                    if (i == activeIdx) col = RenderHelpers.Amber;
                    else if (i == snapBestIdx) col = RenderHelpers.Emerald;
                    else if (snapPruned.Contains(i)) col = RenderHelpers.Rose;
                    else if (snapChecked.Contains(i)) col = VisualizerPrimitives.Slate;
                    scatter.Add((pts[i].X, pts[i].Y, col, i == snapBestIdx ? 8f : 6.5f, pts[i].Name));
                }
                scatter.Add((qx, qy, RenderHelpers.Cyan, 8f, "Q"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, scatter);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Radius & Pruning");
                string bestStr = double.IsInfinity(snapBest) ? "inf" : $"{pts[snapBestIdx].Name} (r={F(snapBest, "0.00")})";
                string curStr = activeIdx.HasValue
                    ? $"{pts[activeIdx.Value].Name}: d={F(Dist(qx, qy, pts[activeIdx.Value].X, pts[activeIdx.Value].Y), "0.00")}"
                    : "-";
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Query Q", $"({F(qx)}, {F(qy)})", RenderHelpers.Cyan),
                    ("Current", curStr, RenderHelpers.Amber),
                    ("Best r*", bestStr, RenderHelpers.Emerald),
                    ("Pruned", snapPruned.Count > 0 ? string.Join(", ", snapPruned.Select(k => pts[k].Name)) : "None yet", RenderHelpers.Rose),
                    ("Rule", "|x_i - Q_x| > r* => prune", RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Query Q"),
                    (RenderHelpers.Amber, "Candidate"),
                    (RenderHelpers.Emerald, "Best NN & Radius"),
                    (RenderHelpers.Rose, "Bound Pruned")
                ]);
            }));
        }

        int totalSteps = 8;
        Record(0, totalSteps, "Initialize Query Point", "Start with best radius r* = inf; evaluate candidate points around Q(5,5).", null, false, 1050);

        for (int k = 0; k < order.Length; k++)
        {
            int idx = order[k];
            double d = Dist(qx, qy, pts[idx].X, pts[idx].Y);
            double xBound = Math.Abs(pts[idx].X - qx);

            if (k >= 5 && xBound > bestDist)
            {
                prunedSet.Add(idx);
                Record(k + 1, totalSteps, $"Prune {pts[idx].Name} via Bound", $"|x - Q_x| = {F(xBound, "0.00")} > r* = {F(bestDist, "0.00")}; skip exact distance.", idx, false, 950);
            }
            else if (d < bestDist)
            {
                bestDist = d;
                bestIdx = idx;
                checkedSet.Add(idx);
                Record(k + 1, totalSteps, $"Tighten Radius at {pts[idx].Name}", $"d(Q, {pts[idx].Name}) = {F(d, "0.00")} < previous r*. Shrink search circle!", idx, false, 1050);
            }
            else
            {
                checkedSet.Add(idx);
                Record(k + 1, totalSteps, $"Reject {pts[idx].Name}", $"d(Q, {pts[idx].Name}) = {F(d, "0.00")} >= r* = {F(bestDist, "0.00")}. Keep current NN.", idx, false, 900);
            }
        }

        // Replace last or append final lock
        steps[^1] = (2300, (canvas, regular, bold) =>
        {
            // Render final state cleanly
            VisualizerPrimitives.DrawTitleHeader(canvas, "Nearest Neighbor Search", totalSteps - 1, totalSteps, $"Nearest Neighbor: {pts[bestIdx].Name}", $"Confirmed {pts[bestIdx].Name}({F(pts[bestIdx].X)}, {F(pts[bestIdx].Y)}) at min distance r*={F(bestDist, "0.00")}.");
            var plotPanel = new SKRect(24, 88, 590, 448);
            var infoPanel = new SKRect(606, 88, 876, 448);
            RenderHelpers.DrawRoundedPanel(canvas, plotPanel, 10);
            RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, plotPanel, "2D Metric Space", $"NN = {pts[bestIdx].Name}", RenderHelpers.Emerald);
            var vp = new PlotViewport(new SKRect(56, 132, 568, 412), 0, 10, 0, 10);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y", false);

            float cx = vp.MapX(qx);
            float cy = vp.MapY(qy);
            float rx = Math.Abs(vp.MapX(qx + bestDist) - cx);
            float ry = Math.Abs(vp.MapY(qy + bestDist) - cy);
            using (var circleFill = new SKPaint { Color = RenderHelpers.Emerald.WithAlpha(28), IsAntialias = true })
            using (var circleStroke = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2.2f })
            {
                canvas.DrawOval(cx, cy, rx, ry, circleFill);
                canvas.DrawOval(cx, cy, rx, ry, circleStroke);
            }

            VisualizerPrimitives.DrawPolyline(canvas, vp, [(qx, qy), (pts[bestIdx].X, pts[bestIdx].Y)], RenderHelpers.Emerald, 2.8f);
            var scatter = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
            for (int i = 0; i < pts.Length; i++)
            {
                SKColor col = i == bestIdx ? RenderHelpers.Emerald : (prunedSet.Contains(i) ? RenderHelpers.Rose : VisualizerPrimitives.Slate);
                scatter.Add((pts[i].X, pts[i].Y, col, i == bestIdx ? 8.5f : 6.5f, pts[i].Name));
            }
            scatter.Add((qx, qy, RenderHelpers.Cyan, 8f, "Q"));
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, scatter);

            VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Search Summary");
            VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
            [
                ("Query Q", $"({F(qx)}, {F(qy)})", RenderHelpers.Cyan),
                ("Nearest", $"{pts[bestIdx].Name} ({F(pts[bestIdx].X)}, {F(pts[bestIdx].Y)})", RenderHelpers.Emerald),
                ("Distance r*", F(bestDist, "0.000"), RenderHelpers.Emerald),
                ("Pruned", string.Join(", ", prunedSet.Select(k => pts[k].Name)), RenderHelpers.Rose),
                ("Speedup", "Avoided full scan via bounds", RenderHelpers.TextMuted)
            ], 36f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Query Q"),
                (RenderHelpers.Amber, "Candidate"),
                (RenderHelpers.Emerald, "Best NN & Radius"),
                (RenderHelpers.Rose, "Bound Pruned")
            ]);
        });

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 5. Binary search tree
    private static void GenerateBinarySearchTree(string outputPath)
    {
        // Fixed coordinates for 7-node balanced BST: 45, 25, 68, 15, 36, 55, 80
        var coords = new (int Key, float X, float Y, int? Parent, string? Edge)[]
        {
            (45, 312, 146, null, null),
            (25, 192, 240, 0, "<45"),
            (68, 432, 240, 0, ">45"),
            (15, 122, 344, 1, "<25"),
            (36, 262, 344, 1, ">25"),
            (55, 372, 344, 2, "<68"),
            (80, 492, 344, 2, ">68")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 9;

        void AddTreeStep(int stepIdx, int count, int activeNode, int[] pathNodes, string title, string detail, string op, string cmp, int delayMs)
        {
            var pathSet = new HashSet<int>(pathNodes);
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Binary Search Tree", stepIdx, totalFrames, title, detail);
                var treePanel = new SKRect(24, 88, 590, 448);
                var infoPanel = new SKRect(606, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "BST Structure (Left < Node < Right)");
                var treeNodes = new List<TreeNodeVis>(count);
                for (int i = 0; i < count; i++)
                {
                    var st = NodeVisState.Default;
                    if (i == activeNode) st = NodeVisState.Active;
                    else if (pathSet.Contains(i)) st = NodeVisState.Path;
                    treeNodes.Add(new TreeNodeVis(coords[i].X, coords[i].Y, coords[i].Key.ToString(), null, st, coords[i].Parent, coords[i].Edge));
                }
                VisualizerPrimitives.DrawTree(canvas, treePanel, treeNodes, 21f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "BST Operations");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Operation", op, RenderHelpers.Cyan),
                    ("Comparison", cmp, RenderHelpers.Amber),
                    ("Node Count", $"{count} / 7", RenderHelpers.TextPrimary),
                    ("Invariant", "left.key < node.key < right.key", RenderHelpers.TextMuted),
                    ("In-Order", "15, 25, 36, 45, 55, 68, 80", RenderHelpers.Emerald)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Tree Node"),
                    (RenderHelpers.Cyan, "Active Node"),
                    (RenderHelpers.Emerald, "Search / Insert Path")
                ]);
            }));
        }

        AddTreeStep(0, 1, 0, [0], "Insert Root 45", "Tree is empty; 45 becomes root.", "Insert(45)", "root = 45", 950);
        AddTreeStep(1, 2, 1, [0], "Insert 25", "25 < 45 -> place as left child of 45.", "Insert(25)", "25 < 45 -> Left", 900);
        AddTreeStep(2, 3, 2, [0], "Insert 68", "68 > 45 -> place as right child of 45.", "Insert(68)", "68 > 45 -> Right", 900);
        AddTreeStep(3, 5, 4, [0, 1], "Insert 15 & 36", "15 < 25 (left), 36 > 25 (right) under subtree 25.", "Insert(15, 36)", "Compare vs 45, then 25", 950);
        AddTreeStep(4, 7, 6, [0, 2], "Insert 55 & 80", "55 < 68 (left), 80 > 68 (right) completes 7-node BST.", "Insert(55, 80)", "Compare vs 45, then 68", 950);
        AddTreeStep(5, 7, 0, [], "Search(36): Start at Root", "Begin Search(36) at root node 45.", "Search(36)", "36 < 45 -> go Left", 950);
        AddTreeStep(6, 7, 1, [0], "Search(36): Visit 25", "At 25: 36 > 25 -> follow right pointer.", "Search(36)", "36 > 25 -> go Right", 950);
        AddTreeStep(7, 7, 4, [0, 1], "Search(36): Found!", "At 36: 36 == 36 -> target found at depth 2.", "Search(36)", "36 == 36 -> MATCH", 1300);
        AddTreeStep(8, 7, -1, [0, 1, 4], "Search Path Verified", "Path 45 -> 25 -> 36 took O(h) = 3 comparisons.", "Complete", "Depth = 2, Sorted via in-order", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 6. K-d tree
    private static void GenerateKdTree(string outputPath)
    {
        // Points: A(5,5) root x=5; Left x<5: B(2,6) y=6, D(1,3), E(3,8); Right x>5: C(8,4) y=4, F(7,2), G(9,7)
        var pts = new (string Name, double X, double Y)[]
        {
            ("A", 5.0, 5.0), ("B", 2.0, 6.0), ("C", 8.0, 4.0),
            ("D", 1.0, 3.0), ("E", 3.0, 8.0), ("F", 7.0, 2.0), ("G", 9.0, 7.0)
        };
        var treeCoords = new (int PtIdx, float X, float Y, int? Parent, string? Edge)[]
        {
            (0, 705, 148, null, null),
            (1, 615, 224, 0, "x<5"),
            (2, 795, 224, 0, "x>5"),
            (3, 575, 304, 1, "y<6"),
            (4, 655, 304, 1, "y>6"),
            (5, 755, 304, 2, "y<4"),
            (6, 835, 304, 2, "y>4")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        void AddKdFrame(int idx, int visibleSplits, int[] activeTreeNodes, int[] pathTreeNodes, bool showQuery, bool showPrune, string title, string detail, int delayMs)
        {
            var actSet = new HashSet<int>(activeTreeNodes);
            var pathSet = new HashSet<int>(pathTreeNodes);
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "K-d Tree (k=2)", idx, totalFrames, title, detail);
                var spacePanel = new SKRect(24, 88, 512, 448);
                var treePanel = new SKRect(528, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, spacePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, spacePanel, "2D Space Partition", showQuery ? "Q=(2.2, 7.5)" : "Alternating x/y", RenderHelpers.Cyan);
                var vp = new PlotViewport(new SKRect(54, 132, 492, 412), 0, 10, 0, 10);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y", false);

                if (showPrune)
                {
                    float rx = vp.MapX(5.0);
                    using var prunePaint = new SKPaint { Color = RenderHelpers.Rose.WithAlpha(24), IsAntialias = true };
                    canvas.DrawRect(new SKRect(rx, vp.Bounds.Top, vp.Bounds.Right, vp.Bounds.Bottom), prunePaint);
                }

                // Draw split hyperplanes
                if (visibleSplits >= 1)
                    VisualizerPrimitives.DrawPolyline(canvas, vp, [(5, 0), (5, 10)], RenderHelpers.Cyan, 2.4f); // A: x=5
                if (visibleSplits >= 2)
                    VisualizerPrimitives.DrawPolyline(canvas, vp, [(0, 6), (5, 6)], RenderHelpers.Amber, 2.2f); // B: y=6
                if (visibleSplits >= 3)
                    VisualizerPrimitives.DrawPolyline(canvas, vp, [(5, 4), (10, 4)], RenderHelpers.Amber, 2.2f); // C: y=4

                if (showQuery)
                {
                    double qx = 2.2, qy = 7.5;
                    double r = Math.Sqrt((3.0 - qx) * (3.0 - qx) + (8.0 - qy) * (8.0 - qy)); // E(3,8) -> 0.94
                    float cx = vp.MapX(qx);
                    float cy = vp.MapY(qy);
                    float rad = Math.Abs(vp.MapX(qx + r) - cx);
                    using var cStroke = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2f };
                    canvas.DrawCircle(cx, cy, rad, cStroke);
                }

                var sc = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                for (int i = 0; i < pts.Length; i++)
                {
                    SKColor col = RenderHelpers.NodeDefault;
                    if (actSet.Contains(i)) col = RenderHelpers.Amber;
                    else if (pathSet.Contains(i)) col = RenderHelpers.Emerald;
                    else if (showPrune && pts[i].X >= 5.0 && i != 0) col = RenderHelpers.Rose;
                    sc.Add((pts[i].X, pts[i].Y, col, 6.5f, $"{pts[i].Name}({F(pts[i].X)},{F(pts[i].Y)})"));
                }
                if (showQuery)
                    sc.Add((2.2, 7.5, RenderHelpers.Cyan, 7.5f, "Q"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, sc);

                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "K-d Tree (x / y / x)");
                var tNodes = new List<TreeNodeVis>();
                int nodeCount = visibleSplits == 0 ? 1 : (visibleSplits == 1 ? 3 : 7);
                for (int i = 0; i < nodeCount; i++)
                {
                    var st = NodeVisState.Default;
                    if (actSet.Contains(i)) st = NodeVisState.Active;
                    else if (pathSet.Contains(i)) st = NodeVisState.Path;
                    else if (showPrune && (i == 2 || i == 5 || i == 6)) st = NodeVisState.Rejected;
                    var p = pts[treeCoords[i].PtIdx];
                    string? sub = i == 0 ? "x=5" : (i is 1 or 2 ? $"y={F(p.Y)}" : null);
                    tNodes.Add(new TreeNodeVis(treeCoords[i].X, treeCoords[i].Y, p.Name, sub, st, treeCoords[i].Parent, treeCoords[i].Edge));
                }
                VisualizerPrimitives.DrawTree(canvas, treePanel, tNodes, 17f);

                VisualizerPrimitives.DrawKeyValueLines(canvas, treePanel, 372f,
                [
                    ("Axis Rule", "depth % 2 == 0 ? X : Y", RenderHelpers.TextMuted),
                    ("Status", showPrune ? "Right x>5 pruned (|5-2.2|=2.8 > 0.94)" : "Building median splits", showPrune ? RenderHelpers.Emerald : RenderHelpers.Cyan)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "X-split / Query"),
                    (RenderHelpers.Amber, "Y-split / Active"),
                    (RenderHelpers.Emerald, "Best NN"),
                    (RenderHelpers.Rose, "Pruned Halfspace")
                ]);
            }));
        }

        AddKdFrame(0, 1, [0], [], false, false, "Depth 0: Split on X", "Median X is A(5,5). Partition plane into x < 5 and x > 5.", 1000);
        AddKdFrame(1, 2, [1], [0], false, false, "Depth 1 (Left): Split on Y", "Median Y on left is B(2,6). Horizontal line y = 6.", 1000);
        AddKdFrame(2, 3, [2], [0], false, false, "Depth 1 (Right): Split on Y", "Median Y on right is C(8,4). Leaves D, E, F, G placed.", 1050);
        AddKdFrame(3, 3, [0, 1], [], true, false, "NN Query Q(2.2, 7.5): Descend", "2.2 < 5 (go Left to B), then 7.5 > 6 (go Right to E).", 1050);
        AddKdFrame(4, 3, [4], [0, 1, 4], true, false, "Reach Leaf E(3, 8)", "Best candidate E(3,8) sets search radius r* = 0.94.", 1050);
        AddKdFrame(5, 3, [], [4], true, true, "Backtrack & Prune x > 5", "Distance to split x=5 is |5 - 2.2| = 2.8 > r*=0.94 -> prune right subtree!", 1200);
        AddKdFrame(6, 3, [], [0, 1, 4], true, true, "Nearest Neighbor Confirmed", "E(3, 8) is nearest to Q(2.2, 7.5) without checking C, F, or G.", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 7. Segment tree
    private static void GenerateSegmentTree(string outputPath)
    {
        int[] baseArr = [2, 5, 1, 4, 9, 3];
        // Build segment tree indices 0..10 (11 nodes in tree diagram)
        // Root 0:[0..5]=24 -> L 1:[0..2]=8, R 2:[3..5]=16
        // 1:[0..2]=8 -> 3:[0..1]=7, 4:[2..2]=1
        // 2:[3..5]=16 -> 5:[3..4]=13, 6:[5..5]=3
        // 3:[0..1]=7 -> 7:[0]=2, 8:[1]=5
        // 5:[3..4]=13 -> 9:[3]=4, 10:[4]=9
        var layout = new (float X, float Y, int? Parent, string Range)[]
        {
            (325, 134, null, "0..5"),
            (185, 206, 0, "0..2"),
            (465, 206, 0, "3..5"),
            (115, 286, 1, "0..1"),
            (245, 286, 1, "2"),
            (405, 286, 2, "3..4"),
            (525, 286, 2, "5"),
            (75, 372, 3, "0"),
            (155, 372, 3, "1"),
            (365, 372, 5, "3"),
            (445, 372, 5, "4")
        };

        static int[] ComputeSums(int[] a) =>
        [
            a[0] + a[1] + a[2] + a[3] + a[4] + a[5],
            a[0] + a[1] + a[2],
            a[3] + a[4] + a[5],
            a[0] + a[1],
            a[2],
            a[3] + a[4],
            a[5],
            a[0],
            a[1],
            a[3],
            a[4]
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 8;

        void AddSegStep(int idx, int[] arr, int[] active, int[] path, int[] rejected, string title, string detail, string opStr, string sumStr, int delayMs)
        {
            var sums = ComputeSums(arr);
            var actSet = new HashSet<int>(active);
            var pathSet = new HashSet<int>(path);
            var rejSet = new HashSet<int>(rejected);
            var snapArr = (int[])arr.Clone();

            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Segment Tree", idx, totalFrames, title, detail);
                var treePanel = new SKRect(24, 88, 626, 448);
                var infoPanel = new SKRect(642, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Range-Sum Segment Tree", $"Array: [{string.Join(", ", snapArr)}]", RenderHelpers.Cyan);
                var nodes = new List<TreeNodeVis>(layout.Length);
                for (int i = 0; i < layout.Length; i++)
                {
                    var st = NodeVisState.Default;
                    if (actSet.Contains(i)) st = NodeVisState.Active;
                    else if (pathSet.Contains(i)) st = NodeVisState.Path;
                    else if (rejSet.Contains(i)) st = NodeVisState.Rejected;
                    nodes.Add(new TreeNodeVis(layout[i].X, layout[i].Y, sums[i].ToString(), layout[i].Range, st, layout[i].Parent));
                }
                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 18f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Query & Update");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Operation", opStr, RenderHelpers.Cyan),
                    ("Result", sumStr, RenderHelpers.Emerald),
                    ("Base Array", $"[{string.Join(",", snapArr)}]", RenderHelpers.TextPrimary),
                    ("Build", "O(n) bottom-up", RenderHelpers.TextMuted),
                    ("Query/Update", "O(log n) per op", RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Tree Node"),
                    (RenderHelpers.Cyan, "Visited / Updated"),
                    (RenderHelpers.Emerald, "Covered Range"),
                    (RenderHelpers.Rose, "Out of Range")
                ]);
            }));
        }

        AddSegStep(0, baseArr, [7, 8, 4, 9, 10, 6], [], [], "Build Leaves", "Place base array [2, 5, 1, 4, 9, 3] at tree leaves.", "Build", "6 leaves initialized", 1000);
        AddSegStep(1, baseArr, [0, 1, 2, 3, 5], [7, 8, 4, 9, 10, 6], [], "Build Internal Sums", "Bottom-up merge: parent = left + right up to root sum 24.", "Build", "Root [0..5] = 24", 1000);
        AddSegStep(2, baseArr, [0, 1, 2], [], [], "Query Sum [1..4]: Descend", "Root [0..5] partially overlaps [1..4]; recurse into [0..2] and [3..5].", "Query(1, 4)", "Checking children", 1000);
        AddSegStep(3, baseArr, [3], [4, 5], [7, 6], "Query Sum [1..4]: Decompose", "Skip [0] and [5] (disjoint). Take [2]=1 and [3..4]=13 fully!", "Query(1, 4)", "Take [2], [3..4]", 1050);
        AddSegStep(4, baseArr, [], [8, 4, 5], [7, 6], "Query Sum [1..4] = 19", "Take leaf [1]=5. Sum = A[1] + A[2] + [3..4] = 5 + 1 + 13 = 19.", "Query(1, 4)", "Sum = 5+1+13 = 19", 1300);

        int[] updated = [2, 5, 7, 4, 9, 3];
        AddSegStep(5, updated, [4], [], [], "Point Update A[2] <- 7", "Change leaf [2] from 1 to 7 (+6 delta).", "Update(2, 7)", "A[2]: 1 -> 7", 1000);
        AddSegStep(6, updated, [1, 0], [4], [], "Propagate Update Upward", "Recompute ancestors: [0..2] = 7+7 = 14, root [0..5] = 14+16 = 30.", "Update(2, 7)", "[0..2]=14, [0..5]=30", 1100);
        AddSegStep(7, updated, [], [8, 4, 5], [], "Re-Query Sum [1..4] = 25", "Updated range sum [1..4] = 5 + 7 + 13 = 25 in O(log n).", "Query(1, 4)", "New Sum = 25", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 8. Fenwick tree
    private static void GenerateFenwickTree(string outputPath)
    {
        int[] a = [0, 3, 2, 5, 1, 4, 6, 2, 7]; // 1-indexed
        int[] bit = new int[9];
        for (int i = 1; i <= 8; i++)
        {
            int idx = i;
            while (idx <= 8)
            {
                bit[idx] += a[i];
                idx += idx & -idx;
            }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 8;

        void AddBitFrame(int stepIdx, int[] curBit, int[] activeIdx, int[] doneIdx, string title, string detail, string opName, string traceLine, string sumVal, int delayMs)
        {
            var snapBit = (int[])curBit.Clone();
            var actSet = new HashSet<int>(activeIdx);
            var doneSet = new HashSet<int>(doneIdx);

            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Fenwick Tree (BIT)", stepIdx, totalFrames, title, detail);
                var mainPanel = new SKRect(24, 88, 876, 336);
                var botPanel = new SKRect(24, 348, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, mainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, mainPanel, "1-Indexed BIT[] Array (lsb = i & -i)", opName, RenderHelpers.Cyan);

                string[] labels = new string[8];
                SKColor[] fills = new SKColor[8];
                string[] topTags = new string[8];
                string[] botTags = new string[8];
                for (int i = 1; i <= 8; i++)
                {
                    labels[i - 1] = snapBit[i].ToString();
                    topTags[i - 1] = $"i={i} ({Convert.ToString(i, 2).PadLeft(4, '0')})";
                    int lsb = i & -i;
                    botTags[i - 1] = $"[{i - lsb + 1}..{i}]";
                    fills[i - 1] = actSet.Contains(i) ? RenderHelpers.Amber : (doneSet.Contains(i) ? RenderHelpers.Emerald : RenderHelpers.NodeDefault);
                }

                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 146, 858, 254), labels, fills, topTags, botTags);

                // Also show original array below cell strip
                string[] aLabels = Enumerable.Range(1, 8).Select(i => a[i].ToString()).ToArray();
                SKColor[] aFills = Enumerable.Range(1, 8).Select(_ => PanelDark).ToArray();
                string[] aTags = Enumerable.Range(1, 8).Select(i => $"A[{i}]").ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 266, 858, 324), aLabels, aFills, null, aTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Bitwise Jump Trace");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 386f,
                [
                    ("Step Trace", traceLine, RenderHelpers.Cyan),
                    ("Accumulator", sumVal, RenderHelpers.Emerald)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "BIT Cell"),
                    (RenderHelpers.Amber, "Current Index i"),
                    (RenderHelpers.Emerald, "Accumulated / Updated")
                ]);
            }));
        }

        AddBitFrame(0, bit, [], [], "Initial BIT Structure", "Each BIT[i] stores sum of range [i - (i & -i) + 1 .. i].", "Ready", "lsb(i) = i & -i determines span", "Array A[1..8] loaded", 1050);

        // PrefixSum(6)
        AddBitFrame(1, bit, [6], [], "PrefixSum(6): Start i=6", "6 = 0110b, lsb=2. Add BIT[6] = 10 covering [5..6].", "Query(6)", "sum += BIT[6] (10); i = 6 - 2 = 4", "sum = 10", 1050);
        AddBitFrame(2, bit, [4], [6], "PrefixSum(6): Jump i=4", "4 = 0100b, lsb=4. Add BIT[4] = 11 covering [1..4].", "Query(6)", "sum += BIT[4] (11); i = 4 - 4 = 0", "sum = 21", 1100);
        AddBitFrame(3, bit, [], [4, 6], "PrefixSum(6) = 21", "Loop ends at i=0. Sum(1..6) = 3+2+5+1+4+6 = 21 in 2 steps.", "Query(6)", "Done in O(log n)", "PrefixSum(6) = 21", 1300);

        // Update(3, +4)
        a[3] += 4;
        bit[3] += 4;
        AddBitFrame(4, bit, [3], [], "Add(3, +4): Start i=3", "3 = 0011b, lsb=1. Update BIT[3] += 4 -> 9.", "Update(3, +4)", "BIT[3] += 4; next i = 3 + 1 = 4", "A[3] is now 9", 1000);
        bit[4] += 4;
        AddBitFrame(5, bit, [4], [3], "Add(3, +4): Jump i=4", "4 = 0100b, lsb=4. Update BIT[4] += 4 -> 15.", "Update(3, +4)", "BIT[4] += 4; next i = 4 + 4 = 8", "BIT[4] = 15", 1000);
        bit[8] += 4;
        AddBitFrame(6, bit, [8], [3, 4], "Add(3, +4): Jump i=8", "8 = 1000b, lsb=8. Update BIT[8] += 4 -> 34.", "Update(3, +4)", "BIT[8] += 4; next i = 16 > 8 (stop)", "BIT[8] = 34", 1050);
        AddBitFrame(7, bit, [], [4, 6], "Verify PrefixSum(6) = 25", "Query(6) reads BIT[6]+BIT[4] = 10 + 15 = 25 reflecting +4 update!", "Query(6)", "Both Update & Query take <= 3 jumps", "New PrefixSum(6) = 25", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 9. Treap
    private static void GenerateTreap(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        void AddTreapFrame(int idx, IReadOnlyList<TreeNodeVis> nodes, string title, string detail, string op, string rule, int delayMs)
        {
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Treap (Tree + Max-Heap)", idx, totalFrames, title, detail);
                var treePanel = new SKRect(24, 88, 600, 448);
                var infoPanel = new SKRect(616, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Nodes (key / priority)");
                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 22f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Treap Invariants");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Action", op, RenderHelpers.Cyan),
                    ("Check", rule, RenderHelpers.Amber),
                    ("BST Rule", "left.key < node.key < right.key", RenderHelpers.TextPrimary),
                    ("Heap Rule", "parent.prio >= child.prio", RenderHelpers.Emerald),
                    ("Expected Height", "O(log n) with random prio", RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Valid Node"),
                    (RenderHelpers.Cyan, "Inserted / Active"),
                    (RenderHelpers.Rose, "Heap Violation"),
                    (RenderHelpers.Emerald, "Rotated / Satisfied")
                ]);
            }));
        }

        // Start with (30, p=75) root, (15, p=45) left, (50, p=60) right, then insert (20, p=90) to rotate up.
        AddTreapFrame(0,
            [new(312, 150, "30", "p=75", NodeVisState.Path)],
            "Insert Root (30, p=75)", "Root node 30 with random priority 75.", "Insert(30, p=75)", "Root established", 900);

        AddTreapFrame(1,
            [
                new(312, 150, "30", "p=75", NodeVisState.Default),
                new(196, 246, "15", "p=45", NodeVisState.Active, 0, "<30"),
                new(428, 246, "50", "p=60", NodeVisState.Active, 0, ">30")
            ],
            "Insert (15, p=45) & (50, p=60)", "Both keys follow BST order; priorities 45, 60 <= 75 satisfy max-heap.", "Insert 15, 50", "75 >= 45 and 75 >= 60 (OK)", 1000);

        AddTreapFrame(2,
            [
                new(312, 150, "30", "p=75", NodeVisState.Default),
                new(196, 246, "15", "p=45", NodeVisState.Default, 0, "<30"),
                new(428, 246, "50", "p=60", NodeVisState.Default, 0, ">30"),
                new(266, 346, "20", "p=90", NodeVisState.Rejected, 1, ">15")
            ],
            "BST Insert (20, p=90) -> Heap Violation!", "20 > 15 goes right of 15, but prio 90 > parent 45!", "Insert(20, p=90)", "90 > 45: Rotate Left at 15!", 1250);

        AddTreapFrame(3,
            [
                new(312, 150, "30", "p=75", NodeVisState.Default),
                new(196, 246, "20", "p=90", NodeVisState.Rejected, 0, "<30"),
                new(428, 246, "50", "p=60", NodeVisState.Default, 0, ">30"),
                new(126, 346, "15", "p=45", NodeVisState.Path, 1, "<20")
            ],
            "Left Rotate at 15 -> 20 Moves Up", "15 becomes left child of 20. Still 90 > parent 75!", "RotateLeft(15)", "90 > 75: Rotate Right at 30!", 1200);

        AddTreapFrame(4,
            [
                new(312, 150, "20", "p=90", NodeVisState.Active),
                new(196, 246, "15", "p=45", NodeVisState.Default, 0, "<20"),
                new(428, 246, "30", "p=75", NodeVisState.Path, 0, ">20"),
                new(506, 346, "50", "p=60", NodeVisState.Default, 2, ">30")
            ],
            "Right Rotate at 30 -> 20 Becomes Root!", "30 becomes right child of 20. Max-heap and BST both hold!", "RotateRight(30)", "90 >= 45 and 90 >= 75 (Valid)", 1250);

        AddTreapFrame(5,
            [
                new(312, 150, "20", "p=90", NodeVisState.Default),
                new(196, 246, "15", "p=45", NodeVisState.Default, 0, "<20"),
                new(428, 246, "30", "p=75", NodeVisState.Default, 0, ">20"),
                new(358, 346, "25", "p=55", NodeVisState.Active, 2, "<30"),
                new(506, 346, "50", "p=60", NodeVisState.Default, 2, ">30")
            ],
            "Insert (25, p=55)", "20 < 25 < 30 -> left child of 30. Prio 55 <= 75, no rotation.", "Insert(25, p=55)", "75 >= 55 (No rotation needed)", 1100);

        AddTreapFrame(6,
            [
                new(312, 150, "20", "p=90", NodeVisState.Path),
                new(196, 246, "15", "p=45", NodeVisState.Path, 0, "<20"),
                new(428, 246, "30", "p=75", NodeVisState.Path, 0, ">20"),
                new(358, 346, "25", "p=55", NodeVisState.Path, 2, "<30"),
                new(506, 346, "50", "p=60", NodeVisState.Path, 2, ">30")
            ],
            "Balanced Randomized Treap Ready", "In-order keys: [15, 20, 25, 30, 50]; heap priorities strictly decrease.", "Complete", "Both BST & Heap invariants hold", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 10. Vantage-point tree
    private static void GenerateVantagePointTree(string outputPath)
    {
        // Vantage point P0=(5, 5), points with distances:
        // P1(4.2, 5.4) d=0.89, P2(6.3, 4.4) d=1.43, P3(3.2, 5.0) d=1.80 (median mu=1.80)
        // P4(8.2, 6.2) d=3.42, P5(1.8, 2.5) d=3.91, P6(7.5, 1.8) d=4.06
        var pts = new (string Name, double X, double Y, double D)[]
        {
            ("VP", 5.0, 5.0, 0.0),
            ("A", 4.2, 5.4, 0.89),
            ("B", 6.3, 4.4, 1.43),
            ("C", 3.2, 5.0, 1.80),
            ("D", 8.2, 6.2, 3.42),
            ("E", 1.8, 2.5, 3.91),
            ("F", 7.5, 1.8, 4.06)
        };
        const double mu = 1.90;
        const double qx = 4.6, qy = 5.5; // near VP & A: d(Q, VP) = 0.64, tau = 0.50 -> d(Q,VP)+tau = 1.14 < mu=1.90 => prune outer!

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        void AddVpFrame(int idx, bool showCircle, bool showQuery, bool showTau, bool pruneOuter, string title, string detail, string stat, int delayMs)
        {
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Vantage-Point Tree", idx, totalFrames, title, detail);
                var plotPanel = new SKRect(24, 88, 560, 448);
                var infoPanel = new SKRect(576, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, plotPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, plotPanel, "Metric Hypersphere Partition", $"mu = {F(mu, "0.00")}", RenderHelpers.Cyan);
                var vp = new PlotViewport(new SKRect(56, 132, 538, 412), 0, 10, 0, 10);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y", false);

                if (showCircle)
                {
                    float cx = vp.MapX(5.0);
                    float cy = vp.MapY(5.0);
                    float rx = Math.Abs(vp.MapX(5.0 + mu) - cx);
                    float ry = Math.Abs(vp.MapY(5.0 + mu) - cy);
                    using var innerFill = new SKPaint { Color = RenderHelpers.Cyan.WithAlpha(24), IsAntialias = true };
                    using var ring = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2.2f };
                    canvas.DrawOval(cx, cy, rx, ry, innerFill);
                    canvas.DrawOval(cx, cy, rx, ry, ring);
                }

                if (showTau)
                {
                    float qcx = vp.MapX(qx);
                    float qcy = vp.MapY(qy);
                    double tau = 0.55;
                    float qrx = Math.Abs(vp.MapX(qx + tau) - qcx);
                    float qry = Math.Abs(vp.MapY(qy + tau) - qcy);
                    using var qStroke = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2f };
                    canvas.DrawOval(qcx, qcy, qrx, qry, qStroke);
                }

                var scatter = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                for (int i = 0; i < pts.Length; i++)
                {
                    SKColor col = RenderHelpers.NodeDefault;
                    if (i == 0) col = RenderHelpers.Cyan;
                    else if (showCircle && pts[i].D <= mu) col = RenderHelpers.Emerald;
                    else if (pruneOuter && pts[i].D > mu) col = RenderHelpers.Rose;
                    else if (showCircle && pts[i].D > mu) col = RenderHelpers.Amber;
                    scatter.Add((pts[i].X, pts[i].Y, col, i == 0 ? 8f : 6.5f, pts[i].Name));
                }
                if (showQuery)
                    scatter.Add((qx, qy, VisualizerPrimitives.Violet, 7.5f, "Q"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, scatter);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Triangle Inequality");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Vantage Point", "VP = (5.0, 5.0)", RenderHelpers.Cyan),
                    ("Median Radius", $"mu = {F(mu, "0.00")}", RenderHelpers.Cyan),
                    ("Inner (d<=mu)", "{A, B, C}", RenderHelpers.Emerald),
                    ("Outer (d>mu)", "{D, E, F}", pruneOuter ? RenderHelpers.Rose : RenderHelpers.Amber),
                    ("Query Q", showQuery ? $"(4.6, 5.5), d(Q,VP)=0.64" : "Pending", VisualizerPrimitives.Violet),
                    ("Decision", stat, pruneOuter ? RenderHelpers.Emerald : RenderHelpers.TextPrimary)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Vantage Point / Ball"),
                    (RenderHelpers.Emerald, "Inner / Best NN"),
                    (RenderHelpers.Amber, "Outer Points"),
                    (RenderHelpers.Rose, "Pruned Outer")
                ]);
            }));
        }

        AddVpFrame(0, false, false, false, false, "Select Vantage Point VP", "Choose vantage point VP=(5,5) and compute distances d(VP, p_i).", "Ready to partition", 950);
        AddVpFrame(1, true, false, false, false, "Median Split at mu = 1.90", "Sort distances [0.89, 1.43, 1.80 | 3.42, 3.91, 4.06].", "3 inner, 3 outer", 1100);
        AddVpFrame(2, true, true, false, false, "Query Q(4.6, 5.5) Arrives", "Compute d(Q, VP) = 0.64 <= mu = 1.90 -> explore inner ball first.", "Enter inner subtree", 1050);
        AddVpFrame(3, true, true, true, false, "Find Inner Candidate A", "d(Q, A) = 0.41 sets search radius tau = 0.41.", "tau = 0.41 at point A", 1100);
        AddVpFrame(4, true, true, true, false, "Check Outer Ball Bound", "Triangle inequality: d(Q,VP) + tau = 0.64 + 0.41 = 1.05 < mu (1.90)!", "1.05 < 1.90 -> safe to prune", 1150);
        AddVpFrame(5, true, true, true, true, "Prune Entire Outer Subtree", "No point with d(VP, p) > 1.90 can be within 0.41 of Q!", "Skipped D, E, F", 1200);
        AddVpFrame(6, true, true, true, true, "Exact Nearest Neighbor: A", "Confirmed A(4.2, 5.4) with d=0.41 using metric-only distances.", "Complete", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 11. Stern-Brocot tree
    private static void GenerateSternBrocotTree(string outputPath)
    {
        // Target 5/7: path from 1/1 -> L (1/2) -> R (2/3) -> R (3/4) -> R (4/5)? Wait:
        // Let's trace exact Stern-Brocot mediants for 5/7 (0.7143):
        // Start bounds L=0/1, R=1/0 => med = 1/1. 5/7 < 1/1 -> go L: L=0/1, R=1/1 -> med = 1/2 (0.5).
        // 5/7 > 1/2 -> go R: L=1/2, R=1/1 -> med = 2/3 (0.667).
        // 5/7 > 2/3 -> go R: L=2/3, R=1/1 -> med = 3/4 (0.75).
        // 5/7 < 3/4 -> go L: L=2/3, R=3/4 -> med = 5/7! Exact hit in 4 steps!
        // Path: 1/1 -> L(1/2) -> R(2/3) -> R(3/4) -> L(5/7). Awesome!
        var trace = new (int Ln, int Ld, int Mn, int Md, int Rn, int Rd, string Dir, string Cmp)[]
        {
            (0, 1, 1, 1, 1, 0, "Start", "5/7 < 1/1 -> go Left"),
            (0, 1, 1, 2, 1, 1, "L", "5/7 > 1/2 -> go Right"),
            (1, 2, 2, 3, 1, 1, "LR", "5/7 > 2/3 -> go Right"),
            (2, 3, 3, 4, 1, 1, "LRR", "5/7 < 3/4 -> go Left"),
            (2, 3, 5, 7, 3, 4, "LRRL", "5/7 == 5/7 -> EXACT MATCH!")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        for (int s = 0; s <= trace.Length; s++)
        {
            int idx = s;
            int activeTrace = Math.Min(s, trace.Length - 1);
            bool done = s == trace.Length;
            int delay = done ? 2400 : 1150;

            steps.Add((delay, (canvas, _, _) =>
            {
                var tr = trace[activeTrace];
                string title = done ? "Reached 5/7 via Path LRRL" : $"Step {idx + 1}: Mediant {tr.Mn}/{tr.Md}";
                string detail = done
                    ? "Mediant (2+3)/(3+4) = 5/7 generated with gcd(5,7)=1 in 4 tree moves."
                    : $"Bracket ({tr.Ln}/{tr.Ld}, {tr.Rn}/{tr.Rd}) -> mediant ({tr.Ln}+{tr.Rn})/({tr.Ld}+{tr.Rd}) = {tr.Mn}/{tr.Md}.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Stern-Brocot Tree", idx, totalFrames, title, detail);
                var treePanel = new SKRect(24, 88, 596, 448);
                var infoPanel = new SKRect(612, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Mediant Search Tree for 5/7", $"Path: {tr.Dir}", RenderHelpers.Cyan);

                // Build visible tree path + siblings
                var nodes = new List<TreeNodeVis>
                {
                    new(310, 144, "1/1", "root", activeTrace == 0 && !done ? NodeVisState.Active : NodeVisState.Path)
                };
                if (activeTrace >= 1 || done)
                    nodes.Add(new(190, 212, "1/2", null, activeTrace == 1 && !done ? NodeVisState.Active : NodeVisState.Path, 0, "L"));
                if (activeTrace >= 1 || done)
                    nodes.Add(new(430, 212, "2/1", null, NodeVisState.Default, 0, "R"));
                if (activeTrace >= 2 || done)
                {
                    nodes.Add(new(120, 282, "1/3", null, NodeVisState.Default, 1, "L"));
                    nodes.Add(new(270, 282, "2/3", null, activeTrace == 2 && !done ? NodeVisState.Active : NodeVisState.Path, 1, "R"));
                }
                if (activeTrace >= 3 || done)
                {
                    nodes.Add(new(210, 352, "3/5", null, NodeVisState.Default, 4, "L"));
                    nodes.Add(new(340, 352, "3/4", null, activeTrace == 3 && !done ? NodeVisState.Active : NodeVisState.Path, 4, "R"));
                }
                if (activeTrace >= 4 || done)
                {
                    nodes.Add(new(290, 414, "5/7", "HIT", NodeVisState.Path, 6, "L"));
                    nodes.Add(new(400, 414, "4/5", null, NodeVisState.Default, 6, "R"));
                }

                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 18f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Mediant Arithmetic");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Target", "5/7 = 0.7143", RenderHelpers.Cyan),
                    ("Left Bound", $"{tr.Ln}/{tr.Ld}", RenderHelpers.Amber),
                    ("Right Bound", $"{tr.Rn}/{tr.Rd}", RenderHelpers.Amber),
                    ("Mediant", $"({tr.Ln}+{tr.Rn})/({tr.Ld}+{tr.Rd}) = {tr.Mn}/{tr.Md}", RenderHelpers.Emerald),
                    ("Compare", tr.Cmp, done ? RenderHelpers.Emerald : RenderHelpers.TextPrimary),
                    ("Encoding", $"Path = {tr.Dir}", RenderHelpers.TextMuted)
                ], 35f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Sibling Mediant"),
                    (RenderHelpers.Cyan, "Current Mediant"),
                    (RenderHelpers.Emerald, "Path to 5/7")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 12. Calkin-Wilf tree
    private static void GenerateCalkinWilfTree(string outputPath)
    {
        // Tree BFS nodes: (num, den, x, y, parentIdx, edge)
        var cwNodes = new (int N, int D, float X, float Y, int? P, string? E)[]
        {
            (1, 1, 320, 146, null, null),
            (1, 2, 180, 232, 0, "a/(a+b)"),
            (2, 1, 460, 232, 0, "(a+b)/b"),
            (1, 3, 110, 336, 1, "L"),
            (3, 2, 250, 336, 1, "R"),
            (2, 3, 390, 336, 2, "L"),
            (3, 1, 530, 336, 2, "R")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        for (int s = 0; s < totalFrames; s++)
        {
            int idx = s;
            int delay = s == totalFrames - 1 ? 2300 : 1050;
            steps.Add((delay, (canvas, _, _) =>
            {
                int revealedCount = Math.Min(cwNodes.Length, idx + 1);
                var cur = cwNodes[revealedCount - 1];
                string title = idx == totalFrames - 1
                    ? "BFS Enumerates Every Positive Rational Once"
                    : $"BFS Visit #{revealedCount}: {cur.N}/{cur.D}";
                string detail = idx == 0
                    ? "Start at root 1/1. Left child = a/(a+b), Right child = (a+b)/b."
                    : $"Emit {cur.N}/{cur.D} in level-order -> next fraction via Stern's diatomic sequence.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Calkin-Wilf Tree", idx, totalFrames, title, detail);
                var treePanel = new SKRect(24, 88, 626, 360);
                var infoPanel = new SKRect(642, 88, 876, 360);
                var seqPanel = new SKRect(24, 372, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, seqPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Calkin-Wilf Binary Tree");
                var tList = new List<TreeNodeVis>(revealedCount);
                for (int i = 0; i < revealedCount; i++)
                {
                    var st = i == revealedCount - 1 ? NodeVisState.Active : NodeVisState.Path;
                    tList.Add(new TreeNodeVis(cwNodes[i].X, cwNodes[i].Y, $"{cwNodes[i].N}/{cwNodes[i].D}", null, st, cwNodes[i].P, cwNodes[i].E));
                }
                VisualizerPrimitives.DrawTree(canvas, treePanel, tList, 19f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Branching Rules");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 134f,
                [
                    ("Node a/b", $"{cur.N}/{cur.D}", RenderHelpers.Cyan),
                    ("Left Child", $"{cur.N}/{cur.N + cur.D}", RenderHelpers.Emerald),
                    ("Right Child", $"{cur.N + cur.D}/{cur.D}", RenderHelpers.Amber),
                    ("Coprime", $"gcd({cur.N},{cur.D}) = 1", RenderHelpers.TextPrimary),
                    ("Count", $"{revealedCount} / 7 shown", RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawPanelTitle(canvas, seqPanel, "BFS Enumeration Order (Q+)");
                var stripLabels = cwNodes.Take(revealedCount).Select(n => $"{n.N}/{n.D}").ToArray();
                var stripFills = Enumerable.Range(0, revealedCount).Select(i => i == revealedCount - 1 ? RenderHelpers.Cyan : RenderHelpers.Emerald).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(230, 384, 860, 440), stripLabels, stripFills);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Current BFS Fraction"),
                    (RenderHelpers.Emerald, "Enumerated Q+"),
                    (RenderHelpers.Amber, "Right Child Formula")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 13. PQ tree
    private static void GeneratePqTree(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        void AddPqFrame(int idx, IReadOnlyList<TreeNodeVis> nodes, string title, string detail, string constraint, string frontier, int perms, int delayMs)
        {
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "PQ Tree", idx, totalFrames, title, detail);
                var treePanel = new SKRect(24, 88, 600, 448);
                var infoPanel = new SKRect(616, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "P-Node (Any Perm) / Q-Node (Rev Only)");
                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 20f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Reduction State");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Universe", "{A, B, C, D, E}", RenderHelpers.TextPrimary),
                    ("Constraint", constraint, RenderHelpers.Cyan),
                    ("Frontier", frontier, RenderHelpers.Emerald),
                    ("Valid Orders", $"{perms} permutations", RenderHelpers.Amber),
                    ("P-node", "Permute children freely", RenderHelpers.TextMuted),
                    ("Q-node", "Forward or reverse only", RenderHelpers.TextMuted)
                ], 35f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active / Reduced Node"),
                    (VisualizerPrimitives.Violet, "Q-node (Ordered)"),
                    (RenderHelpers.Emerald, "Constrained Leaves")
                ]);
            }));
        }

        // Frame 0: Universal P-node over A, B, C, D, E (5! = 120 perms)
        AddPqFrame(0,
            [
                new(312, 154, "P", "root", NodeVisState.Active),
                new(112, 290, "A", null, NodeVisState.Default, 0),
                new(212, 290, "B", null, NodeVisState.Default, 0),
                new(312, 290, "C", null, NodeVisState.Default, 0),
                new(412, 290, "D", null, NodeVisState.Default, 0),
                new(512, 290, "E", null, NodeVisState.Default, 0)
            ],
            "Universal P-Tree", "Single P-node allows all 5! = 120 permutations of {A, B, C, D, E}.", "None", "[A, B, C, D, E]", 120, 1050);

        // Frame 1: Highlight constraint S1 = {B, C, D}
        AddPqFrame(1,
            [
                new(312, 154, "P", "root", NodeVisState.Active),
                new(112, 290, "A", null, NodeVisState.Default, 0),
                new(212, 290, "B", "in S1", NodeVisState.Path, 0),
                new(312, 290, "C", "in S1", NodeVisState.Path, 0),
                new(412, 290, "D", "in S1", NodeVisState.Path, 0),
                new(512, 290, "E", null, NodeVisState.Default, 0)
            ],
            "Apply Constraint S1 = {B, C, D}", "Require {B, C, D} to appear consecutively in the leaf frontier.", "S1 = {B, C, D}", "[A, (B,C,D), E]", 120, 1100);

        // Frame 2: Group S1 under inner P-node (3! * 3! = 36 perms)
        AddPqFrame(2,
            [
                new(312, 146, "P", "root", NodeVisState.Default),
                new(140, 246, "A", null, NodeVisState.Default, 0),
                new(312, 246, "P1", "S1", NodeVisState.Active, 0),
                new(484, 246, "E", null, NodeVisState.Default, 0),
                new(232, 354, "B", null, NodeVisState.Path, 2),
                new(312, 354, "C", null, NodeVisState.Path, 2),
                new(392, 354, "D", null, NodeVisState.Path, 2)
            ],
            "Reduce S1 -> Inner P1-Node", "Factor {B, C, D} into child P1. Valid orders drop 120 -> 3! * 3! = 36.", "S1 = {B, C, D}", "[A, P(B,C,D), E]", 36, 1200);

        // Frame 3: Highlight constraint S2 = {C, D, E}
        AddPqFrame(3,
            [
                new(312, 146, "P", "root", NodeVisState.Default),
                new(140, 246, "A", null, NodeVisState.Default, 0),
                new(312, 246, "P1", "partial", NodeVisState.Queued, 0),
                new(484, 246, "E", "in S2", NodeVisState.Path, 0),
                new(232, 354, "B", null, NodeVisState.Default, 2),
                new(312, 354, "C", "in S2", NodeVisState.Path, 2),
                new(392, 354, "D", "in S2", NodeVisState.Path, 2)
            ],
            "Apply Constraint S2 = {C, D, E}", "S2 overlaps {C,D} inside P1 and E outside! Must lock relative order.", "S2 = {C, D, E}", "Overlap {C, D} with E", 36, 1150);

        // Frame 4: Convert partial overlap to Q-node [B, P(C,D), E] -> valid orders = 2 * 2 * 2 = 8
        AddPqFrame(4,
            [
                new(312, 146, "P", "root", NodeVisState.Default),
                new(152, 244, "A", null, NodeVisState.Default, 0),
                new(362, 244, "Q", "ordered", NodeVisState.Highlight, 0),
                new(232, 344, "B", null, NodeVisState.Default, 2),
                new(362, 344, "P2", "C,D", NodeVisState.Active, 2),
                new(492, 344, "E", null, NodeVisState.Path, 2),
                new(322, 416, "C", null, NodeVisState.Path, 4),
                new(402, 416, "D", null, NodeVisState.Path, 4)
            ],
            "Create Q-Node [B, P(C,D), E]", "Q-node locks B opposite E while {C, D} stay adjacent between them.", "S2 = {C, D, E}", "[A, Q(B, P(C,D), E)]", 8, 1250);

        // Frame 5: Final reduced PQ-tree
        AddPqFrame(5,
            [
                new(312, 146, "P", "root", NodeVisState.Path),
                new(152, 244, "A", null, NodeVisState.Default, 0),
                new(362, 244, "Q", "rev only", NodeVisState.Highlight, 0),
                new(232, 344, "B", null, NodeVisState.Path, 2),
                new(362, 344, "P2", "C,D", NodeVisState.Path, 2),
                new(492, 344, "E", null, NodeVisState.Path, 2),
                new(322, 416, "C", null, NodeVisState.Path, 4),
                new(402, 416, "D", null, NodeVisState.Path, 4)
            ],
            "Consecutive-Ones Reduced (8 Valid Orders)", "Example frontier: A-B-C-D-E or E-D-C-B-A. Linear O(n + |S|) reduction!", "S1 & S2 Satisfied", "[A, B, C, D, E]", 8, 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 14. Longest palindromic substring (Manacher's algorithm)
    private static void GenerateLongestPalindromicSubstring(string outputPath)
    {
        // Input: "ababa" -> transformed T = "#a#b#a#b#a#" (len 11)
        const string raw = "ababa";
        string[] t = ["#", "a", "#", "b", "#", "a", "#", "b", "#", "a", "#"];
        int n = t.Length;
        int[] p = new int[n];
        int c = 0, r = 0;

        var snapshots = new List<(int CurI, int C, int R, int? Mirror, int[] P, string Title, string Detail, string Rule, int DelayMs)>();
        snapshots.Add((-1, 0, 0, null, (int[])p.Clone(), "Transform with Sentinels '#'", $"Expand \"{raw}\" into {n} chars \"#a#b#a#b#a#\" to unify odd/even lengths.", "C=0, R=0, P[] = 0", 1050));

        for (int i = 1; i < n - 1; i++)
        {
            int mirror = 2 * c - i;
            if (i < r)
                p[i] = Math.Min(r - i, p[mirror]);

            int before = p[i];
            while (i + 1 + p[i] < n && i - 1 - p[i] >= 0 && t[i + 1 + p[i]] == t[i - 1 - p[i]])
                p[i]++;

            bool expandedC = false;
            if (i + p[i] > r)
            {
                c = i;
                r = i + p[i];
                expandedC = true;
            }

            // Record key representative frames (skip trivial '#' with p[i]==0 unless informative, keep >=7 total frames)
            if (t[i] != "#" || i == 2 || i == 4 || i == 5)
            {
                string rule = i < r && before > 0
                    ? $"Mirror i'={mirror}, init P[{i}]=min({r - i}, {p[mirror]})={before} -> expand to {p[i]}"
                    : $"Expand around i={i} ('{t[i]}') -> radius P[{i}] = {p[i]}";
                string title = expandedC
                    ? $"i={i} ('{t[i]}'): Expand C={c}, R={r}"
                    : $"i={i} ('{t[i]}'): Mirror Reuse P[{i}]={p[i]}";
                string detail = $"Palindrome radius P[{i}] = {p[i]} (length {p[i]} in \"{raw}\").";
                snapshots.Add((i, c, r, mirror >= 0 && mirror < n ? mirror : null, (int[])p.Clone(), title, detail, rule, 1050));
            }
        }

        int bestIdx = Array.IndexOf(p, p.Max());
        snapshots.Add((bestIdx, bestIdx, bestIdx + p[bestIdx], null, (int[])p.Clone(), $"Longest Palindrome: \"{raw}\" (len {p[bestIdx]})", $"Max P[{bestIdx}] = {p[bestIdx]} in O(n) linear time!", $"Center i={bestIdx}, radius={p[bestIdx]}", 2300));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int s = 0; s < snapshots.Count; s++)
        {
            var snap = snapshots[s];
            int idx = s;
            int total = snapshots.Count;
            steps.Add((snap.DelayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Manacher's Algorithm (LPS)", idx, total, snap.Title, snap.Detail);
                var stripPanel = new SKRect(24, 88, 876, 336);
                var infoPanel = new SKRect(24, 348, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, stripPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, stripPanel, "Transformed String T & Radius Array P[]", $"Center C={snap.C}, Right R={snap.R}", RenderHelpers.Cyan);

                var charFills = new SKColor[n];
                var topTags = new string?[n];
                var pLabels = new string[n];
                var pFills = new SKColor[n];
                var botTags = new string?[n];

                int loPal = snap.CurI >= 0 ? snap.CurI - snap.P[snap.CurI] : -1;
                int hiPal = snap.CurI >= 0 ? snap.CurI + snap.P[snap.CurI] : -1;

                for (int i = 0; i < n; i++)
                {
                    charFills[i] = RenderHelpers.NodeDefault;
                    pFills[i] = PanelDark;
                    if (i >= loPal && i <= hiPal && snap.CurI >= 0)
                        charFills[i] = GoodFill;
                    if (i == snap.CurI)
                    {
                        charFills[i] = RenderHelpers.Cyan;
                        pFills[i] = RenderHelpers.Cyan;
                    }
                    else if (i == snap.Mirror)
                    {
                        charFills[i] = VisualizerPrimitives.Violet;
                        pFills[i] = VisualizerPrimitives.Violet;
                    }

                    if (i == snap.C && i == snap.R) topTags[i] = "C,R";
                    else if (i == snap.C) topTags[i] = "C";
                    else if (i == snap.R) topTags[i] = "R";
                    else if (i == snap.Mirror) topTags[i] = "i'";

                    pLabels[i] = snap.P[i].ToString();
                    botTags[i] = $"P[{i}]";
                }

                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 140, 858, 224), t, charFills, topTags, null);
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 240, 858, 316), pLabels, pFills, null, botTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Symmetry & Expansion Step");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 386f,
                [
                    ("Step Rule", snap.Rule, RenderHelpers.Cyan),
                    ("Best Found", $"max P = {snap.P.Max()} -> \"{raw}\"", RenderHelpers.Emerald)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Current i"),
                    (VisualizerPrimitives.Violet, "Mirror i' = 2C - i"),
                    (GoodFill, "Active Palindrome Span")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 15. W-shingling
    private static void GenerateWShingling(string outputPath)
    {
        string[] docA = ["the", "cat", "sat", "on", "mat"];
        string[] docB = ["a", "cat", "sat", "on", "mat"];
        // w = 3 shingles:
        // A: "the cat sat", "cat sat on", "sat on mat"
        // B: "a cat sat", "cat sat on", "sat on mat"
        string[] shA = ["the cat sat", "cat sat on", "sat on mat"];
        string[] shB = ["a cat sat", "cat sat on", "sat on mat"];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        for (int s = 0; s < totalFrames; s++)
        {
            int idx = s;
            int delay = s == totalFrames - 1 ? 2300 : 1050;
            steps.Add((delay, (canvas, _, _) =>
            {
                string title = idx switch
                {
                    0 => "Tokenize Input Documents",
                    1 => "Slide w=3 Window on Doc A",
                    2 => "Slide w=3 Window on Doc B",
                    3 => "Compute Set Intersection S(A) & S(B)",
                    4 => "Compute Set Union S(A) | S(B)",
                    _ => "Jaccard Similarity J(A, B) = 0.50"
                };
                string detail = idx switch
                {
                    0 => "Compare Doc A and Doc B using w=3 word shingles.",
                    1 => "Extract 3-word contiguous tuples from Doc A -> 3 shingles.",
                    2 => "Extract 3-word contiguous tuples from Doc B -> 3 shingles.",
                    3 => "Shared shingles: {\"cat sat on\", \"sat on mat\"} -> |A & B| = 2.",
                    4 => "Distinct shingles across both docs: 4 unique 3-shingles.",
                    _ => "Similarity J(A,B) = |A & B| / |A | B| = 2 / 4 = 0.50 (50%)."
                };

                VisualizerPrimitives.DrawTitleHeader(canvas, "W-Shingling (w=3)", idx, totalFrames, title, detail);

                var docPanel = new SKRect(24, 88, 876, 224);
                var setPanel = new SKRect(24, 236, 560, 448);
                var resPanel = new SKRect(576, 236, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, docPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, setPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, resPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, docPanel, "Tokenized Documents (w = 3)");
                var fillsA = Enumerable.Range(0, docA.Length).Select(i => idx == 1 && i < 3 ? RenderHelpers.Cyan : (idx >= 3 && i >= 1 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)).ToArray();
                var fillsB = Enumerable.Range(0, docB.Length).Select(i => idx == 2 && i >= 1 && i <= 3 ? RenderHelpers.Amber : (idx >= 3 && i >= 1 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 122, 858, 166), docA, fillsA);
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 172, 858, 216), docB, fillsB);

                VisualizerPrimitives.DrawPanelTitle(canvas, setPanel, "3-Shingle Sets S(A) & S(B)");
                var rows = new List<(string Label, string Value, SKColor? Color)>();
                if (idx >= 1)
                    rows.Add(("S(A)", string.Join(" | ", shA), RenderHelpers.Cyan));
                if (idx >= 2)
                    rows.Add(("S(B)", string.Join(" | ", shB), RenderHelpers.Amber));
                if (idx >= 3)
                    rows.Add(("A & B", "\"cat sat on\", \"sat on mat\" (size 2)", RenderHelpers.Emerald));
                if (idx >= 4)
                    rows.Add(("A | B", "4 distinct 3-shingles", RenderHelpers.TextPrimary));
                if (rows.Count == 0)
                    rows.Add(("Status", "Ready to slide w=3 token window", RenderHelpers.TextMuted));
                VisualizerPrimitives.DrawKeyValueLines(canvas, setPanel, 286f, rows, 34f);

                VisualizerPrimitives.DrawPanelTitle(canvas, resPanel, "Jaccard Metric");
                VisualizerPrimitives.DrawKeyValueLines(canvas, resPanel, 286f,
                [
                    ("Window w", "3 words", RenderHelpers.TextPrimary),
                    ("|A & B|", idx >= 3 ? "2" : "-", RenderHelpers.Emerald),
                    ("|A | B|", idx >= 4 ? "4" : "-", RenderHelpers.Cyan),
                    ("J(A, B)", idx >= 5 ? "2 / 4 = 0.50" : "Pending", idx >= 5 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Doc A Shingles"),
                    (RenderHelpers.Amber, "Doc B Shingles"),
                    (RenderHelpers.Emerald, "Shared Intersection")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 16. Concatenation
    private static void GenerateConcatenation(string outputPath)
    {
        string[] chunks = ["al", "go", "ri", "th", "ms", "!"];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        int naiveCopies = 0;
        int builderCopies = 0;
        int cap = 4;
        int curLen = 0;
        string built = "";

        for (int s = 0; s < totalFrames; s++)
        {
            if (s > 0 && s <= chunks.Length)
            {
                string chunk = chunks[s - 1];
                int newLen = curLen + chunk.Length;
                naiveCopies += newLen; // immutable copy of old + chunk
                if (newLen > cap)
                {
                    cap *= 2;
                    builderCopies += newLen; // resize copy
                }
                else
                {
                    builderCopies += chunk.Length; // append in-place
                }
                curLen = newLen;
                built += chunk;
            }

            int idx = s;
            int snapCap = cap;
            int snapLen = curLen;
            int snapNaive = naiveCopies;
            int snapBuilder = builderCopies;
            string snapBuilt = built;
            bool resized = idx > 0 && snapLen == 6 && snapCap == 8; // chunk 3 ("ri") triggers 4->8 resize; chunk 5 ("ms") triggers 8->16
            if (idx == 5) resized = true;

            int delay = s == totalFrames - 1 ? 2300 : 1000;
            steps.Add((delay, (canvas, _, _) =>
            {
                string title = idx == 0
                    ? "Compare Immutable Copy vs Amortized Buffer"
                    : $"Append \"{chunks[idx - 1]}\" (len={snapLen}, cap={snapCap})";
                string detail = idx == 0
                    ? "Concatenating 6 chunks of 2 chars each: immutable O(n^2) vs doubling buffer O(n)."
                    : resized
                        ? $"Capacity exceeded -> double buffer capacity to {snapCap}, copy {snapLen} chars."
                        : $"Fits inside capacity {snapCap}: write 2 chars in O(1) without reallocating.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "String Concatenation", idx, totalFrames, title, detail);

                var bufPanel = new SKRect(24, 88, 876, 266);
                var cmpPanel = new SKRect(24, 278, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, bufPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, cmpPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, bufPanel, $"Doubling Buffer (len={snapLen}, cap={snapCap})", resized ? "RESIZE 2x!" : "In-place append", resized ? RenderHelpers.Amber : RenderHelpers.Emerald);

                var slots = new string[snapCap];
                var fills = new SKColor[snapCap];
                for (int i = 0; i < snapCap; i++)
                {
                    if (i < snapBuilt.Length)
                    {
                        slots[i] = snapBuilt[i].ToString();
                        fills[i] = i >= snapLen - (idx > 0 ? chunks[idx - 1].Length : 0) ? RenderHelpers.Cyan : RenderHelpers.Emerald;
                    }
                    else
                    {
                        slots[i] = "_";
                        fills[i] = PanelDark;
                    }
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 146, 858, 224), slots, fills);

                VisualizerPrimitives.DrawPanelTitle(canvas, cmpPanel, "Cumulative Character Writes (Lower is Better)");
                VisualizerPrimitives.DrawBarArray(canvas, cmpPanel, [Math.Max(1, snapNaive), Math.Max(1, snapBuilder)], 50,
                    [BarCellState.Swap, BarCellState.Sorted],
                    [$"Immutable: {snapNaive} chars", $"Buffer: {snapBuilder} chars"]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Existing Buffer Chars"),
                    (RenderHelpers.Cyan, "Appended Chunk"),
                    (RenderHelpers.Rose, "Naive O(n^2) Writes"),
                    (RenderHelpers.Emerald, "Amortized O(n) Writes")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 17. Reservoir sampling
    private static void GenerateReservoirSampling(string outputPath)
    {
        string[] stream = ["A", "B", "C", "D", "E", "F", "G", "H"];
        const int k = 3;
        // Deterministic seeded choices for i=3..7 (0-indexed stream items 4th..8th):
        // i=3 (D): rand(0..3)=1 -> replace R[1] (B -> D)
        // i=4 (E): rand(0..4)=4 -> >=3, reject
        // i=5 (F): rand(0..5)=0 -> replace R[0] (A -> F)
        // i=6 (G): rand(0..6)=5 -> >=3, reject
        // i=7 (H): rand(0..7)=2 -> replace R[2] (C -> H)
        int[] draws = [0, 1, 2, 1, 4, 0, 5, 2];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        var reservoir = new string[k];
        const int totalFrames = 7;

        // Frame 0: Fill initial k=3 items A, B, C
        for (int i = 0; i < k; i++) reservoir[i] = stream[i];
        void AddResFrame(int stepIdx, int curStreamIdx, string[] resSnap, int? replacedSlot, int drawJ, bool accepted, string title, string detail, int delayMs)
        {
            var snapR = (string[])resSnap.Clone();
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Reservoir Sampling (Algorithm R)", stepIdx, totalFrames, title, detail);

                var streamPanel = new SKRect(24, 88, 876, 232);
                var resPanel = new SKRect(24, 244, 480, 448);
                var infoPanel = new SKRect(496, 244, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, streamPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, resPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, streamPanel, "Unknown-Length Data Stream", $"Item #{curStreamIdx + 1}", RenderHelpers.Cyan);
                var sFills = new SKColor[stream.Length];
                var sTags = new string?[stream.Length];
                for (int i = 0; i < stream.Length; i++)
                {
                    sTags[i] = $"i={i + 1}";
                    if (i == curStreamIdx)
                        sFills[i] = accepted ? RenderHelpers.Emerald : RenderHelpers.Rose;
                    else if (i < curStreamIdx)
                        sFills[i] = SlateFill;
                    else
                        sFills[i] = RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 134, 858, 214), stream, sFills, sTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, resPanel, $"Reservoir Buffer (k = {k})");
                var rFills = new SKColor[k];
                var rTags = new string[k];
                for (int i = 0; i < k; i++)
                {
                    rTags[i] = $"R[{i}]";
                    rFills[i] = i == replacedSlot ? RenderHelpers.Emerald : RenderHelpers.Cyan;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(48, 296, 456, 396), snapR, rFills, rTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Probability & Swap");
                int itemNum = curStreamIdx + 1;
                string prob = itemNum <= k ? "1.00 (initial fill)" : $"{k}/{itemNum} = {F((double)k / itemNum, "0.00")}";
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 292f,
                [
                    ("Accept Prob", prob, RenderHelpers.Cyan),
                    ("Random j", itemNum <= k ? "fill R[i-1]" : $"rand(0..{curStreamIdx}) = {drawJ}", RenderHelpers.Amber),
                    ("Decision", itemNum <= k ? "Fill initial reservoir" : (accepted ? $"j={drawJ} < {k} -> R[{drawJ}] = {stream[curStreamIdx]}" : $"j={drawJ} >= {k} -> Skip"), accepted ? RenderHelpers.Emerald : RenderHelpers.Rose),
                    ("Invariant", $"Each seen item kept w/ prob {k}/{itemNum}", RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Reservoir Slot"),
                    (RenderHelpers.Emerald, "Accepted into R"),
                    (RenderHelpers.Rose, "Rejected (j >= k)")
                ]);
            }));
        }

        AddResFrame(0, 2, reservoir, null, 0, true, "Fill First k=3 Items", "Initialize R[0..2] = [A, B, C] deterministically with probability 1.", 1100);

        for (int i = k; i < stream.Length; i++)
        {
            int j = draws[i];
            bool acc = j < k;
            int? rep = acc ? j : null;
            if (acc) reservoir[j] = stream[i];

            int stepIdx = i - k + 1;
            string title = acc ? $"Stream #{i + 1} ({stream[i]}): Replace R[{j}]" : $"Stream #{i + 1} ({stream[i]}): Skip";
            string detail = acc
                ? $"Draw j={j} in [0..{i}] < k=3 (prob 3/{i + 1}) -> replace R[{j}] with {stream[i]}."
                : $"Draw j={j} in [0..{i}] >= k=3 -> keep existing reservoir unchanged.";
            AddResFrame(stepIdx, i, reservoir, rep, j, acc, title, detail, 1050);
        }

        // Final summary frame
        AddResFrame(6, 7, reservoir, null, 2, true, $"Final Uniform Sample: [{string.Join(", ", reservoir)}]", "Every item A..H had exact probability 3/8 = 0.375 in O(n) single pass!", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 18. Jackknife resampling
    private static void GenerateJackknifeResampling(string outputPath)
    {
        double[] data = [12.0, 15.0, 14.0, 18.0, 21.0]; // mean = 80 / 5 = 16.0
        int n = data.Length;
        double fullMean = data.Average();

        double[] looMeans = new double[n];
        for (int i = 0; i < n; i++)
        {
            double sum = 0;
            for (int j = 0; j < n; j++)
                if (i != j) sum += data[j];
            looMeans[i] = sum / (n - 1);
        }
        double jackMean = looMeans.Average();
        double sumSq = looMeans.Sum(m => (m - jackMean) * (m - jackMean));
        double jackSe = Math.Sqrt(((double)(n - 1) / n) * sumSq);

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        for (int s = 0; s < totalFrames; s++)
        {
            int idx = s;
            int delay = s == totalFrames - 1 ? 2300 : 1050;
            int? omitIdx = (s >= 1 && s <= n) ? s - 1 : null;
            int computedCount = Math.Clamp(s, 0, n);

            steps.Add((delay, (canvas, _, _) =>
            {
                string title = idx == 0
                    ? "Compute Full-Sample Statistic theta"
                    : idx <= n
                        ? $"Leave-One-Out #{idx}: Omit x[{idx - 1}] = {F(data[idx - 1], "0")}"
                        : $"Jackknife SE = {F(jackSe, "0.00")} & Bias Estimate";
                string detail = idx == 0
                    ? "Sample [12, 15, 14, 18, 21] has full mean theta = 16.00."
                    : idx <= n
                        ? $"Recompute mean without x[{idx - 1}]: theta(-{idx}) = {F(looMeans[idx - 1], "0.00")}."
                        : $"Aggregate n={n} leave-one-out replicates: jack mean={F(jackMean, "0.00")}, SE={F(jackSe, "0.00")}.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Jackknife Resampling", idx, totalFrames, title, detail);

                var topPanel = new SKRect(24, 88, 876, 232);
                var botLeft = new SKRect(24, 244, 536, 448);
                var botRight = new SKRect(552, 244, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botLeft, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botRight, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Original Sample (n = 5)", $"theta_full = {F(fullMean, "0.00")}", RenderHelpers.Cyan);
                var dLabels = data.Select(x => F(x, "0")).ToArray();
                var dFills = Enumerable.Range(0, n).Select(i => i == omitIdx ? RenderHelpers.Rose : RenderHelpers.Cyan).ToArray();
                var dTags = Enumerable.Range(0, n).Select(i => i == omitIdx ? "OMIT" : $"x[{i}]").ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(60, 134, 840, 214), dLabels, dFills, dTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botLeft, "Leave-One-Out Replicates theta(-i)");
                var rLabels = new string[n];
                var rFills = new SKColor[n];
                var rTags = new string[n];
                for (int i = 0; i < n; i++)
                {
                    rTags[i] = $"theta(-{i + 1})";
                    if (i < computedCount)
                    {
                        rLabels[i] = F(looMeans[i], "0.00");
                        rFills[i] = i == omitIdx ? RenderHelpers.Amber : RenderHelpers.Emerald;
                    }
                    else
                    {
                        rLabels[i] = "?";
                        rFills[i] = PanelDark;
                    }
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 296, 518, 396), rLabels, rFills, rTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botRight, "Jackknife Estimates");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botRight, 292f,
                [
                    ("Full Mean", F(fullMean, "0.00"), RenderHelpers.Cyan),
                    ("Replicates", $"{computedCount} / {n}", RenderHelpers.Amber),
                    ("Jack Mean", computedCount == n ? F(jackMean, "0.00") : "Pending", RenderHelpers.Emerald),
                    ("Bias", computedCount == n ? F((n - 1) * (jackMean - fullMean), "0.000") : "Pending", RenderHelpers.TextPrimary),
                    ("Std Error", computedCount == n ? F(jackSe, "0.000") : "Pending", RenderHelpers.Emerald)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Included Observation"),
                    (RenderHelpers.Rose, "Omitted x[i]"),
                    (RenderHelpers.Amber, "Current theta(-i)"),
                    (RenderHelpers.Emerald, "Completed Replicate")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 19. Random permutation (Fisher-Yates)
    private static void GenerateRandomPermutation(string outputPath)
    {
        int[] arr = [1, 2, 3, 4, 5, 6, 7, 8];
        // Deterministic seeded Fisher-Yates backward j in [0..i]
        int[] chosenJ = [0, 0, 2, 1, 4, 2, 5, 3]; // for i=7..1: i=7->j=3, i=6->j=5, i=5->j=2, i=4->j=4, i=3->j=1, i=2->j=2, i=1->j=0

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 9;

        void AddFyFrame(int stepIdx, int[] snapArr, int curI, int? swapJ, int lockedFrom, string title, string detail, int delayMs)
        {
            var copy = (int[])snapArr.Clone();
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Fisher-Yates Shuffle", stepIdx, totalFrames, title, detail);
                var mainPanel = new SKRect(24, 88, 876, 356);
                var infoPanel = new SKRect(24, 368, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, mainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, mainPanel, "In-Place Backwards Swap (i = n-1 down to 1)", lockedFrom < arr.Length ? $"Locked suffix [{lockedFrom}..7]" : "Initial [1..8]", RenderHelpers.Cyan);

                var states = new BarCellState[copy.Length];
                var tags = new string?[copy.Length];
                for (int k = 0; k < copy.Length; k++)
                {
                    if (k >= lockedFrom) states[k] = BarCellState.Sorted;
                    if (k == curI || k == swapJ) states[k] = BarCellState.Swap;
                    if (k == curI && k == swapJ) tags[k] = "i=j";
                    else if (k == curI) tags[k] = "i";
                    else if (k == swapJ) tags[k] = "j";
                }
                VisualizerPrimitives.DrawBarArray(canvas, mainPanel, copy, 9, states, tags, curI > 0 ? (0, curI) : null);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Uniform Permutation Progress");
                string permStr = "[" + string.Join(", ", copy) + "]";
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 404f,
                [
                    ("Current State", $"{permStr}  |  O(n) time, O(1) space, all n! = 40320 permutations equally likely", RenderHelpers.Emerald)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Unshuffled [0..i]"),
                    (RenderHelpers.Rose, "Swapped (i <-> j)"),
                    (RenderHelpers.Emerald, "Locked Suffix")
                ]);
            }));
        }

        AddFyFrame(0, arr, 7, null, 8, "Initialize Sorted Array [1..8]", "Start from i = 7 down to 1, picking uniform j in [0..i].", 950);

        for (int i = 7; i >= 1; i--)
        {
            int j = chosenJ[i];
            int stepIdx = 8 - i;
            int valI = arr[i], valJ = arr[j];
            (arr[i], arr[j]) = (arr[j], arr[i]);
            string title = j == i ? $"i={i}: Pick j={j} (Self-Swap)" : $"i={i}: Pick j={j} -> Swap ({valI} <-> {valJ})";
            string detail = $"Sample j in [0..{i}] -> j={j}. Swap A[{i}] and A[{j}], locking index {i}.";
            AddFyFrame(stepIdx, arr, i, j, i, title, detail, 900);
        }

        AddFyFrame(8, arr, -1, null, 0, "Uniform Random Permutation Complete", $"Final permutation: [{string.Join(", ", arr)}] generated in exactly 7 swaps.", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 20. Universal hashing
    private static void GenerateUniversalHashing(string outputPath)
    {
        int[] keys = [7, 14, 21, 28, 35, 42];
        const int m = 7;
        const int p = 13;
        // Bad deterministic hash: x mod 7 -> all 6 keys map to bucket 0!
        // Universal hashes: h_{a,b}(x) = ((a*x + b) mod 13) mod 7
        // Pair 1: a=3, b=2 -> ((3*x + 2) % 13) % 7
        // Pair 2: a=5, b=4 -> ((5*x + 4) % 13) % 7
        static int Hash(int a, int b, int x) => ((a * x + b) % p) % m;

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        void AddHashFrame(int idx, int a, int b, bool isFixed, string title, string detail, int delayMs)
        {
            var buckets = new List<int>[m];
            for (int i = 0; i < m; i++) buckets[i] = [];
            foreach (int k in keys)
            {
                int h = isFixed ? (k % m) : Hash(a, b, k);
                buckets[h].Add(k);
            }
            int maxLoad = buckets.Max(bk => bk.Count);
            int collisions = keys.Length - buckets.Count(bk => bk.Count > 0);

            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Universal Hashing", idx, totalFrames, title, detail);
                var tablePanel = new SKRect(24, 88, 600, 448);
                var infoPanel = new SKRect(616, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, tablePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                string formula = isFixed ? "h(x) = x mod 7 (Fixed)" : $"h(x) = (({a}*x + {b}) mod 13) mod 7";
                VisualizerPrimitives.DrawPanelTitle(canvas, tablePanel, "Hash Table Buckets (m = 7)", formula, isFixed ? RenderHelpers.Rose : RenderHelpers.Emerald);

                var labels = new string[m];
                var fills = new SKColor[m];
                var topTags = new string[m];
                for (int i = 0; i < m; i++)
                {
                    topTags[i] = $"B[{i}]";
                    labels[i] = buckets[i].Count == 0 ? "-" : string.Join(",", buckets[i]);
                    fills[i] = buckets[i].Count switch
                    {
                        0 => PanelDark,
                        1 => RenderHelpers.Emerald,
                        2 => RenderHelpers.Amber,
                        _ => RenderHelpers.Rose
                    };
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(42, 190, 582, 310), labels, fills, topTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Collision Analysis");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Adversarial Keys", "7, 14, 21, 28, 35, 42", RenderHelpers.TextPrimary),
                    ("Chosen (a, b)", isFixed ? "Fixed (x mod 7)" : $"a = {a}, b = {b} (random)", isFixed ? RenderHelpers.Rose : RenderHelpers.Cyan),
                    ("Max Bucket Load", maxLoad.ToString(), maxLoad > 2 ? RenderHelpers.Rose : RenderHelpers.Emerald),
                    ("Collisions", collisions.ToString(), collisions > 2 ? RenderHelpers.Rose : RenderHelpers.Emerald),
                    ("Guarantee", "Pr[h(x)==h(y)] <= 1/m", RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Load = 1 (No Collision)"),
                    (RenderHelpers.Amber, "Load = 2"),
                    (RenderHelpers.Rose, "Heavy Collision (Load >= 3)")
                ]);
            }));
        }

        AddHashFrame(0, 0, 0, true, "Fixed Hash Attacked by Multiples of 7", "Keys {7, 14, 21, 28, 35, 42} all collide into bucket B[0]!", 1250);
        AddHashFrame(1, 3, 2, false, "Sample Universal Function (a=3, b=2)", "Pick random a in [1..12], b in [0..12]: h(x) = ((3x + 2) mod 13) mod 7.", 1100);
        AddHashFrame(2, 5, 4, false, "Resample Parameters (a=5, b=4)", "Every key scatters across buckets! Adversarial pattern broken.", 1100);
        AddHashFrame(3, 8, 1, false, "Check Another Seed (a=8, b=1)", "Load remains balanced; expected collisions per pair <= 1/7.", 1100);
        AddHashFrame(4, 11, 6, false, "Check Seed (a=11, b=6)", "Multiples of 7 cannot force O(n) worst-case when (a,b) is secret.", 1100);
        AddHashFrame(5, 5, 4, false, "O(1) Expected Lookup Guaranteed", "Randomized family H ensures E[collisions] <= n/m for ANY input set.", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 21. Sponge function
    private static void GenerateSpongeFunction(string outputPath)
    {
        // 4-bit rate r, 4-bit capacity c -> 8-bit state [r | c]
        int[][] pBlocks =
        [
            [1, 0, 1, 1],
            [0, 1, 1, 0]
        ];
        int[] stateR = [0, 0, 0, 0];
        int[] stateC = [0, 0, 0, 0];

        static void Permute(int[] r, int[] c)
        {
            // Deterministic bijective toy permutation mixing r and c
            int[] all = [r[0], r[1], r[2], r[3], c[0], c[1], c[2], c[3]];
            int[] next = new int[8];
            for (int i = 0; i < 8; i++)
                next[i] = all[(i * 3 + 1) % 8] ^ all[(i + 5) % 8];
            for (int i = 0; i < 4; i++) { r[i] = next[i]; c[i] = next[i + 4]; }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        void AddSpongeFrame(int idx, string phase, int[] r, int[] c, string? inputStr, string? outputStr, string title, string detail, int delayMs)
        {
            var sr = (int[])r.Clone();
            var sc = (int[])c.Clone();
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Cryptographic Sponge Function", idx, totalFrames, title, detail);

                var pipePanel = new SKRect(24, 88, 876, 226);
                var statePanel = new SKRect(24, 238, 560, 448);
                var ioPanel = new SKRect(576, 238, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, statePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, ioPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "Sponge Construction Pipeline", phase, RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("Init State", "0000 | 0000", idx == 0, idx > 0),
                    ("Absorb P0", "XOR + f()", idx is 1 or 2, idx > 2),
                    ("Absorb P1", "XOR + f()", idx is 3 or 4, idx > 4),
                    ("Squeeze Z0", "Read r-bits", idx == 5, idx > 5),
                    ("Squeeze Z1", "f() + Read r", idx == 6, idx == 6)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, statePanel, "Internal State = Rate (r=4) | Capacity (c=4)");
                var bits = sr.Concat(sc).Select(b => b.ToString()).ToArray();
                var fills = Enumerable.Range(0, 8).Select(i => i < 4 ? RenderHelpers.Cyan : VisualizerPrimitives.Violet).ToArray();
                var tags = Enumerable.Range(0, 8).Select(i => i < 4 ? $"r{i}" : $"c{i - 4}").ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(48, 296, 536, 396), bits, fills, tags);

                VisualizerPrimitives.DrawPanelTitle(canvas, ioPanel, "Input / Output Blocks");
                VisualizerPrimitives.DrawKeyValueLines(canvas, ioPanel, 286f,
                [
                    ("Phase", phase, RenderHelpers.Amber),
                    ("Rate Input", inputStr ?? "-", RenderHelpers.Cyan),
                    ("Digest Out", outputStr ?? "(absorbing...)", RenderHelpers.Emerald),
                    ("Security", "c never exposed directly", RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Rate r (XOR & Output)"),
                    (VisualizerPrimitives.Violet, "Capacity c (Hidden State)"),
                    (RenderHelpers.Emerald, "Squeezed Digest")
                ]);
            }));
        }

        AddSpongeFrame(0, "Initialize", stateR, stateC, null, null, "Initialize Zero State", "State S = r (4 bits) || c (4 bits) initialized to all zeros.", 950);

        for (int i = 0; i < 4; i++) stateR[i] ^= pBlocks[0][i];
        AddSpongeFrame(1, "Absorb P0 (XOR)", stateR, stateC, "P0 = 1011", null, "Absorb P0: XOR into Rate r", "XOR message block P0=1011 into rate r; capacity c stays untouched.", 950);
        Permute(stateR, stateC);
        AddSpongeFrame(2, "Absorb P0 (f-perm)", stateR, stateC, "P0 = 1011", null, "Apply Permutation f(S)", "Mix rate r and capacity c via bijective permutation f.", 950);

        for (int i = 0; i < 4; i++) stateR[i] ^= pBlocks[1][i];
        AddSpongeFrame(3, "Absorb P1 (XOR)", stateR, stateC, "P1 = 0110", null, "Absorb P1: XOR into Rate r", "XOR second block P1=0110 into rate r.", 950);
        Permute(stateR, stateC);
        AddSpongeFrame(4, "Absorb P1 (f-perm)", stateR, stateC, "P1 = 0110", null, "Apply Permutation f(S)", "Permutation spreads P1 entropy across both r and c.", 950);

        string z0 = string.Concat(stateR);
        AddSpongeFrame(5, "Squeeze Z0", stateR, stateC, "Done", $"Z0 = {z0}", $"Squeeze Z0 = {z0}", "Read r-bits directly as first output block Z0.", 1100);

        Permute(stateR, stateC);
        string z1 = string.Concat(stateR);
        AddSpongeFrame(6, "Squeeze Z1", stateR, stateC, "Done", $"Z0||Z1 = {z0} {z1}", $"Permute f & Squeeze Z1 = {z1}", $"Arbitrary-length digest: {z0}{z1} (basis of SHA-3 / Keccak).", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 22. Fast syndrome-based hash (FSB)
    private static void GenerateFastSyndromeBasedHash(string outputPath)
    {
        // Toy regular parity matrix H (5 rows x 8 cols, 2 blocks of 4 cols)
        int[,] hMat =
        {
            {1, 0, 1, 1, 0, 1, 0, 1},
            {0, 1, 1, 0, 1, 1, 0, 0},
            {1, 1, 0, 0, 1, 0, 1, 1},
            {0, 0, 1, 1, 0, 0, 1, 1},
            {1, 0, 0, 1, 1, 1, 1, 0}
        };
        // Message bits -> regular word chooses col 1 from block 0 [0..3] and col 6 from block 1 [4..7]
        int[] selectedCols = [1, 6];
        int[] syndrome = new int[5];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        void AddFsbFrame(int idx, int? activeCol, int[] synSnap, bool showCol0Done, bool showCol1Done, string title, string detail, int delayMs)
        {
            var synCopy = (int[])synSnap.Clone();
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Fast Syndrome-Based Hash (FSB)", idx, totalFrames, title, detail);
                var matPanel = new SKRect(24, 88, 590, 448);
                var synPanel = new SKRect(606, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, matPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, synPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, matPanel, "Parity Matrix H (5 x 8 GF(2))", "Regular w=2", RenderHelpers.Cyan);
                string[] colHdr = ["c0", "c1", "c2", "c3", "c4", "c5", "c6", "c7"];
                string[] rowHdr = ["r0", "r1", "r2", "r3", "r4"];
                var cells = new string[5, 8];
                var fills = new SKColor[5, 8];
                for (int r = 0; r < 5; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        cells[r, c] = hMat[r, c].ToString();
                        if (c == activeCol) fills[r, c] = RenderHelpers.Amber;
                        else if ((c == 1 && showCol0Done) || (c == 6 && showCol1Done)) fills[r, c] = RenderHelpers.Emerald;
                        else fills[r, c] = PanelDark;
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, matPanel, rowHdr, colHdr, cells, fills);

                VisualizerPrimitives.DrawPanelTitle(canvas, synPanel, "Syndrome Digest H * x");
                var sLabels = synCopy.Select(v => v.ToString()).ToArray();
                var sFills = synCopy.Select(v => v == 1 ? RenderHelpers.Cyan : RenderHelpers.NodeDefault).ToArray();
                var sTags = Enumerable.Range(0, 5).Select(r => $"s{r}").ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(624, 146, 858, 224), sLabels, sFills, sTags);

                VisualizerPrimitives.DrawKeyValueLines(canvas, synPanel, 260f,
                [
                    ("Message Bits", "01 | 10 -> cols (1, 6)", RenderHelpers.Cyan),
                    ("Active Col", activeCol.HasValue ? $"H[:, {activeCol.Value}]" : "-", RenderHelpers.Amber),
                    ("Operation", "Syndrome = XOR of selected cols", RenderHelpers.TextPrimary),
                    ("Digest", string.Concat(synCopy), RenderHelpers.Emerald)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Active Selected Column"),
                    (RenderHelpers.Emerald, "XORed Column"),
                    (RenderHelpers.Cyan, "Syndrome Bit = 1")
                ]);
            }));
        }

        AddFsbFrame(0, null, syndrome, false, false, "Initialize Parity Matrix H", "Split message into regular weight-w=2 indices: pick 1 column per 4-col block.", 1000);
        AddFsbFrame(1, 1, syndrome, false, false, "Select Column c1 from Block 0", "Message bits '01' map to column 1 of H: [0, 1, 1, 0, 0]^T.", 1000);
        for (int r = 0; r < 5; r++) syndrome[r] ^= hMat[r, 1];
        AddFsbFrame(2, 1, syndrome, true, false, "XOR H[:, 1] into Syndrome", $"Syndrome becomes [{string.Concat(syndrome)}] mod 2.", 1050);

        AddFsbFrame(3, 6, syndrome, true, false, "Select Column c6 from Block 1", "Message bits '10' map to column 6 (offset +2 in block 1): [0, 0, 1, 1, 1]^T.", 1000);
        for (int r = 0; r < 5; r++) syndrome[r] ^= hMat[r, 6];
        AddFsbFrame(4, 6, syndrome, true, true, "XOR H[:, 6] into Syndrome", $"New syndrome = {string.Join("", syndrome)} (only 2 column XORs needed!).", 1100);
        AddFsbFrame(5, null, syndrome, true, true, $"FSB Digest = {string.Concat(syndrome)}", "Provably hard as Syndrome Decoding; fast bit-parallel XOR compression.", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 23. Rainbow table
    private static void GenerateRainbowTable(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        void AddRtFrame(int idx, string title, string detail, GraphNode[] nodes, GraphEdge[] edges, (string L, string V, SKColor? C)[] info, int delayMs)
        {
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Rainbow Table", idx, totalFrames, title, detail);
                var graphPanel = new SKRect(24, 88, 600, 448);
                var infoPanel = new SKRect(616, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, graphPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, graphPanel, "Precomputed Chains (Start -> End Stored)");
                VisualizerPrimitives.DrawGraph(canvas, graphPanel, nodes, edges, 24f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Time-Memory Tradeoff");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f, info, 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Discarded Link"),
                    (RenderHelpers.Cyan, "Active Lookup / Replay"),
                    (RenderHelpers.Amber, "Target Hash H*"),
                    (RenderHelpers.Emerald, "Recovered Password")
                ]);
            }));
        }

        // Chain 0: p0="cat" -> h0="9a" -> R1 -> p1="dog" -> h1="4f" -> R2 -> end="fox"
        // Target hash H* = "9a" (which is h0, wait let's crack H*="9a":
        // Try R2("9a")="zed" (no match in table endpoints {"fox", "sun"})
        // Try R1("9a")="dog" -> H("dog")="4f" -> R2("4f")="fox" -> MATCH endpoint "fox"!
        // Replay chain starting at "cat": H("cat") == "9a" == H* -> Cracked "cat"!)
        GraphNode[] baseNodes =
        [
            new("p0", 88, 200, "cat", "start", NodeVisState.Default),
            new("h0", 206, 200, "9a", "H(cat)", NodeVisState.Default),
            new("p1", 324, 200, "dog", "R1(9a)", NodeVisState.Default),
            new("h1", 442, 200, "4f", "H(dog)", NodeVisState.Default),
            new("end", 548, 200, "fox", "stored", NodeVisState.Default),
            new("h*", 206, 350, "9a", "Target H*", NodeVisState.Queued)
        ];
        GraphEdge[] baseEdges =
        [
            new(0, 1, "H", EdgeVisState.Default),
            new(1, 2, "R1", EdgeVisState.Default),
            new(2, 3, "H", EdgeVisState.Default),
            new(3, 4, "R2", EdgeVisState.Default)
        ];

        AddRtFrame(0, "Precompute Rainbow Chains", "Store only chain (start=\"cat\", end=\"fox\") in table; discard middle values.",
            [
                baseNodes[0] with { State = NodeVisState.Path },
                baseNodes[1], baseNodes[2], baseNodes[3],
                baseNodes[4] with { State = NodeVisState.Path }
            ],
            baseEdges,
            [
                ("Stored Pair", "\"cat\" -> \"fox\"", RenderHelpers.Emerald),
                ("Memory Saved", "3x (only endpoints stored)", RenderHelpers.Cyan),
                ("Reductions", "R1, R2 avoid chain merges", RenderHelpers.TextMuted)
            ], 1150);

        AddRtFrame(1, "Receive Target Hash H* = 9a", "Try last reduction R2(9a) = \"zed\": not in stored endpoints {\"fox\", \"sun\"}.",
            [
                baseNodes[0], baseNodes[1], baseNodes[2], baseNodes[3], baseNodes[4],
                new("h*", 206, 350, "9a", "H*", NodeVisState.Queued),
                new("zed", 548, 350, "zed", "miss", NodeVisState.Rejected)
            ],
            [.. baseEdges, new(5, 6, "R2", EdgeVisState.Rejected)],
            [
                ("Target H*", "9a", RenderHelpers.Amber),
                ("Try R2(H*)", "\"zed\" not an endpoint", RenderHelpers.Rose),
                ("Next Step", "Back up 1 step: apply R1 then H, R2", RenderHelpers.Cyan)
            ], 1150);

        AddRtFrame(2, "Step Forward: R1(9a) -> H -> R2", "Compute R1(9a)=\"dog\", H(\"dog\")=4f, R2(4f)=\"fox\" -> Endpoint Hit!",
            [
                baseNodes[0], baseNodes[1],
                baseNodes[2] with { State = NodeVisState.Active },
                baseNodes[3] with { State = NodeVisState.Active },
                baseNodes[4] with { State = NodeVisState.Path },
                baseNodes[5]
            ],
            [
                baseEdges[0], baseEdges[1],
                baseEdges[2] with { State = EdgeVisState.Active },
                baseEdges[3] with { State = EdgeVisState.Active },
                new(5, 2, "R1", EdgeVisState.Active)
            ],
            [
                ("Target H*", "9a", RenderHelpers.Amber),
                ("R1(9a)", "\"dog\"", RenderHelpers.Cyan),
                ("R2(H(dog))", "\"fox\" -> MATCH!", RenderHelpers.Emerald)
            ], 1200);

        AddRtFrame(3, "Look Up Chain Start \"cat\"", "Table maps endpoint \"fox\" back to starting plaintext \"cat\".",
            [
                baseNodes[0] with { State = NodeVisState.Active },
                baseNodes[1], baseNodes[2], baseNodes[3],
                baseNodes[4] with { State = NodeVisState.Path }
            ],
            [.. baseEdges, new(4, 0, "lookup", EdgeVisState.Path, true, -78f)],
            [
                ("Table Hit", "\"fox\" => start=\"cat\"", RenderHelpers.Emerald),
                ("Next Step", "Replay chain from \"cat\" to verify", RenderHelpers.Cyan)
            ], 1100);

        AddRtFrame(4, "Replay Chain from \"cat\"", "Compute H(\"cat\") = 9a == target H*! Preimage located.",
            [
                baseNodes[0] with { State = NodeVisState.Path },
                baseNodes[1] with { State = NodeVisState.Active },
                baseNodes[2], baseNodes[3], baseNodes[4]
            ],
            [baseEdges[0] with { State = EdgeVisState.Path }, baseEdges[1], baseEdges[2], baseEdges[3]],
            [
                ("Replay", "H(\"cat\") = 9a", RenderHelpers.Cyan),
                ("Target H*", "9a", RenderHelpers.Amber),
                ("Status", "Exact match verified!", RenderHelpers.Emerald)
            ], 1100);

        AddRtFrame(5, "Password Cracked: \"cat\"", "Salted hashes defeat rainbow tables by making every hash require its own table.",
            [
                baseNodes[0] with { State = NodeVisState.Path },
                baseNodes[1] with { State = NodeVisState.Path },
                baseNodes[2], baseNodes[3], baseNodes[4]
            ],
            [baseEdges[0] with { State = EdgeVisState.Path }, baseEdges[1], baseEdges[2], baseEdges[3]],
            [
                ("Cracked", "H(\"cat\") == 9a", RenderHelpers.Emerald),
                ("Defense", "Use unique per-user salts", RenderHelpers.TextMuted)
            ], 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 24. Luhn algorithm
    private static void GenerateLuhnAlgorithm(string outputPath)
    {
        // Valid 8-digit payload: 4 5 3 2 1 9 8 2? Let's compute:
        // From right to left (index 7..0):
        // idx 7 (odd pos from right = 1st): 2 -> 2
        // idx 6 (2nd from right, double): 8*2=16 -> 16-9=7
        // idx 5 (3rd): 9 -> 9
        // idx 4 (4th, double): 1*2=2 -> 2
        // idx 3 (5th): 2 -> 2
        // idx 2 (6th, double): 3*2=6 -> 6
        // idx 1 (7th): 5 -> 5
        // idx 0 (8th, double): 4*2=8 -> 8
        // Sum = 2 + 7 + 9 + 2 + 2 + 6 + 5 + 8 = 41 -> adjust idx 7 from 2 to 1 => sum = 40!
        // Let's verify 4 5 3 2 1 9 8 1:
        // idx7=1 (1), idx6=8 (16->7), idx5=9 (9), idx4=1 (2), idx3=2 (2), idx2=3 (6), idx1=5 (5), idx0=4 (8)
        // Sum = 1 + 7 + 9 + 2 + 2 + 6 + 5 + 8 = 40. 40 % 10 == 0! Valid!
        int[] digits = [4, 5, 3, 2, 1, 9, 8, 1];
        int[] weighted = [8, 5, 6, 2, 2, 9, 7, 1];
        bool[] doubled = [true, false, true, false, true, false, true, false];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        // Steps: frame 0 init, frame 1..4 process pairs right-to-left (7&6, 5&4, 3&2, 1&0), frame 5 final mod 10 check
        for (int s = 0; s < totalFrames; s++)
        {
            int idx = s;
            int delay = s == totalFrames - 1 ? 2300 : 1050;
            int processedFrom = s == 0 ? 8 : Math.Max(0, 8 - s * 2);
            if (s == 5) processedFrom = 0;

            int runningSum = 0;
            for (int k = processedFrom; k < 8; k++) runningSum += weighted[k];

            steps.Add((delay, (canvas, _, _) =>
            {
                string title = idx switch
                {
                    0 => "Scan Digits Right-to-Left",
                    1 => "Process Digits [7..6]: 1, 8 (2*8=16 -> 7)",
                    2 => "Process Digits [5..4]: 9, 1 (2*1=2)",
                    3 => "Process Digits [3..2]: 2, 3 (2*3=6)",
                    4 => "Process Digits [1..0]: 5, 4 (2*4=8)",
                    _ => "Sum = 40 -> 40 mod 10 == 0 (VALID!)"
                };
                string detail = idx == 0
                    ? "Double every second digit from the right; if >= 10, subtract 9 (sum its digits)."
                    : idx < 5
                        ? $"Accumulate weighted digits from right: running sum = {runningSum}."
                        : "Total Luhn sum = 40 is divisible by 10 -> valid check digit!";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Luhn Checksum Algorithm", idx, totalFrames, title, detail);

                var stripPanel = new SKRect(24, 88, 876, 336);
                var botPanel = new SKRect(24, 348, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, stripPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, stripPanel, "Digits & Luhn Weights (Right-to-Left)", $"Sum = {runningSum}", idx == 5 ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                var dLabels = digits.Select(d => d.ToString()).ToArray();
                var dFills = new SKColor[8];
                var topTags = new string[8];
                var wLabels = new string[8];
                var wFills = new SKColor[8];
                var botTags = new string[8];

                for (int i = 0; i < 8; i++)
                {
                    topTags[i] = doubled[i] ? "x2" : "x1";
                    botTags[i] = $"w[{i}]";
                    bool isCur = idx is >= 1 and <= 4 && (i == processedFrom || i == processedFrom + 1);
                    bool isDone = i >= processedFrom;

                    dFills[i] = isCur ? RenderHelpers.Amber : (isDone ? RenderHelpers.Emerald : RenderHelpers.NodeDefault);
                    wLabels[i] = isDone ? weighted[i].ToString() : "?";
                    wFills[i] = isCur ? RenderHelpers.Cyan : (isDone ? GoodFill : PanelDark);
                }

                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(60, 140, 840, 218), dLabels, dFills, topTags);
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(60, 236, 840, 314), wLabels, wFills, null, botTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Modulo 10 Verification");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 386f,
                [
                    ("Running Sum", $"{runningSum}  (weights: 8+5+6+2+2+9+7+1)", RenderHelpers.Cyan),
                    ("Check", idx == 5 ? "40 % 10 == 0 -> VALID CHECKSUM" : "Processing right-to-left...", idx == 5 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Pending Digit"),
                    (RenderHelpers.Amber, "Current Pair"),
                    (RenderHelpers.Cyan, "Computed Weight"),
                    (RenderHelpers.Emerald, "Verified Sum")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 25. Verhoeff algorithm
    private static void GenerateVerhoeffAlgorithm(string outputPath)
    {
        int[,] d =
        {
            {0, 1, 2, 3, 4, 5, 6, 7, 8, 9},
            {1, 2, 3, 4, 0, 6, 7, 8, 9, 5},
            {2, 3, 4, 0, 1, 7, 8, 9, 5, 6},
            {3, 4, 0, 1, 2, 8, 9, 5, 6, 7},
            {4, 0, 1, 2, 3, 9, 5, 6, 7, 8},
            {5, 9, 8, 7, 6, 0, 4, 3, 2, 1},
            {6, 5, 9, 8, 7, 1, 0, 4, 3, 2},
            {7, 6, 5, 9, 8, 2, 1, 0, 4, 3},
            {8, 7, 6, 5, 9, 3, 2, 1, 0, 4},
            {9, 8, 7, 6, 5, 4, 3, 2, 1, 0}
        };
        int[,] p =
        {
            {0, 1, 2, 3, 4, 5, 6, 7, 8, 9},
            {1, 5, 7, 6, 2, 8, 3, 0, 9, 4},
            {5, 8, 0, 3, 7, 9, 6, 1, 4, 2},
            {8, 9, 1, 6, 0, 4, 3, 5, 2, 7},
            {9, 4, 5, 3, 1, 2, 6, 8, 7, 0},
            {4, 2, 8, 6, 5, 7, 3, 9, 0, 1},
            {2, 7, 9, 3, 8, 0, 6, 4, 1, 5},
            {7, 0, 4, 6, 9, 1, 3, 2, 5, 8}
        };
        int[] inv = [0, 4, 3, 2, 1, 5, 6, 7, 8, 9];

        // Compute check digit for "236" -> "2363", then test transposed "2633"
        int[] payload = [2, 3, 6];
        int cGen = 0;
        for (int i = 0; i < payload.Length; i++)
        {
            int digit = payload[payload.Length - 1 - i];
            cGen = d[cGen, p[(i + 1) % 8, digit]];
        }
        int checkDigit = inv[cGen]; // 3

        int[] validCode = [2, 3, 6, checkDigit];
        int[] swappedCode = [2, 6, 3, checkDigit];

        var traceValid = new List<(int PosI, int Digit, int PVal, int PrevC, int NewC)>();
        int cv = 0;
        for (int i = 0; i < validCode.Length; i++)
        {
            int dig = validCode[validCode.Length - 1 - i];
            int pv = p[i % 8, dig];
            int nc = d[cv, pv];
            traceValid.Add((i, dig, pv, cv, nc));
            cv = nc;
        }

        int cs = 0;
        var traceSwapped = new List<(int PosI, int Digit, int PVal, int PrevC, int NewC)>();
        for (int i = 0; i < swappedCode.Length; i++)
        {
            int dig = swappedCode[swappedCode.Length - 1 - i];
            int pv = p[i % 8, dig];
            int nc = d[cs, pv];
            traceSwapped.Add((i, dig, pv, cs, nc));
            cs = nc;
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        void AddVerFrame(int idx, int[] code, int doneSteps, bool isSwapTest, string title, string detail, int delayMs)
        {
            var curTrace = isSwapTest ? traceSwapped : traceValid;
            int activeRightPos = doneSteps - 1;
            int currentC = doneSteps == 0 ? 0 : curTrace[doneSteps - 1].NewC;

            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Verhoeff Checksum (D5 Group)", idx, totalFrames, title, detail);
                var topPanel = new SKRect(24, 88, 560, 290);
                var infoPanel = new SKRect(576, 88, 876, 290);
                var tablePanel = new SKRect(24, 302, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, tablePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, isSwapTest ? "Transposed Input: 2-6-3-3" : "Valid Codeword: 2-3-6-3", $"c = {currentC}", isSwapTest && doneSteps == 4 ? RenderHelpers.Rose : RenderHelpers.Cyan);

                var labels = code.Select(x => x.ToString()).ToArray();
                var fills = new SKColor[4];
                var topTags = new string[4];
                var botTags = new string[4];
                for (int k = 0; k < 4; k++)
                {
                    int rightIdx = 3 - k;
                    topTags[k] = rightIdx == 0 ? "chk (i=0)" : $"i={rightIdx}";
                    if (rightIdx == activeRightPos)
                    {
                        fills[k] = isSwapTest ? RenderHelpers.Rose : RenderHelpers.Amber;
                        botTags[k] = $"c->{currentC}";
                    }
                    else if (rightIdx < doneSteps)
                    {
                        fills[k] = isSwapTest && (k == 1 || k == 2) ? WarnFill : RenderHelpers.Emerald;
                        botTags[k] = $"c={curTrace[rightIdx].NewC}";
                    }
                    else
                    {
                        fills[k] = RenderHelpers.NodeDefault;
                        botTags[k] = "pending";
                    }
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(56, 148, 528, 250), labels, fills, topTags, botTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "D5 State Lookup");
                string stepExpr = activeRightPos >= 0
                    ? $"d[{curTrace[activeRightPos].PrevC}, p[{activeRightPos},{curTrace[activeRightPos].Digit}]={curTrace[activeRightPos].PVal}] = {currentC}"
                    : "Start c = 0";
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 134f,
                [
                    ("Step Expr", stepExpr, RenderHelpers.Cyan),
                    ("State c", currentC.ToString(), currentC == 0 && doneSteps == 4 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    ("Result", doneSteps < 4 ? "Processing right-to-left" : (currentC == 0 ? "c == 0 -> VALID" : $"c = {currentC} != 0 -> ERROR!"), doneSteps == 4 ? (currentC == 0 ? RenderHelpers.Emerald : RenderHelpers.Rose) : RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawPanelTitle(canvas, tablePanel, "Trace Summary: c_next = d[c, p[i, digit]]");
                var tCols = new[] { "i=0", "i=1", "i=2", "i=3" };
                var tRows = new[] { "p[i,dig]", "c_next" };
                var cells = new string[2, 4];
                var cFills = new SKColor[2, 4];
                for (int col = 0; col < 4; col++)
                {
                    if (col < doneSteps)
                    {
                        cells[0, col] = curTrace[col].PVal.ToString();
                        cells[1, col] = curTrace[col].NewC.ToString();
                        cFills[0, col] = col == activeRightPos ? ActiveFill : SlateFill;
                        cFills[1, col] = col == activeRightPos ? (isSwapTest ? BadFill : GoodFill) : SlateFill;
                    }
                    else
                    {
                        cells[0, col] = "-";
                        cells[1, col] = "-";
                        cFills[0, col] = PanelDark;
                        cFills[1, col] = PanelDark;
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, tablePanel, tRows, tCols, cells, cFills);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Active Digit Lookup"),
                    (RenderHelpers.Emerald, "Valid State Chain"),
                    (RenderHelpers.Rose, "Transposition Detected (c != 0)")
                ]);
            }));
        }

        AddVerFrame(0, validCode, 0, false, "Initialize Verhoeff Check on 2363", "Use non-abelian dihedral group D5 table d and position permutation p.", 950);
        AddVerFrame(1, validCode, 1, false, "i=0 (check=3): p[0,3]=3 -> c=3", "Rightmost check digit 3 sets c = d[0, 3] = 3.", 950);
        AddVerFrame(2, validCode, 2, false, "i=1 (dig=6): p[1,6]=3 -> c=1", "Apply d[3, 3] = 1.", 950);
        AddVerFrame(3, validCode, 3, false, "i=2 (dig=3): p[2,3]=3 -> c=4", "Apply d[1, 3] = 4.", 950);
        AddVerFrame(4, validCode, 4, false, "i=3 (dig=2): p[3,2]=1 -> c=0 (VALID)", "Final c = d[4, 1] = 0 -> 2363 passes Verhoeff verification!", 1300);
        AddVerFrame(5, swappedCode, 2, true, "Test Transposition 2-6-3-3 (Swap 3<->6)", "Swap adjacent digits 3 and 6: at i=1, p[1,3]=6 -> c = d[3, 6] = 9.", 1150);
        AddVerFrame(6, swappedCode, 4, true, "Transposition Caught! Final c = 3 != 0", "Non-commutativity of D5 catches 100% of adjacent transpositions!", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 26. BCH code ((7, 4) binary BCH with g(x) = x^3 + x + 1)
    private static void GenerateBchCode(string outputPath)
    {
        // Message m = [1, 0, 1, 1] (MSB x^3..1 -> 1011)
        // Generator g(x) = x^3 + x + 1 -> [1, 0, 1, 1] (deg 3)
        int[] msg = [1, 0, 1, 1];
        int[] gen = [1, 0, 1, 1];

        static int[] Mod2Rem(int[] poly, int[] g)
        {
            var rem = (int[])poly.Clone();
            int n = rem.Length;
            int gDeg = g.Length - 1;
            for (int i = 0; i < n - gDeg; i++)
            {
                if (rem[i] == 1)
                {
                    for (int j = 0; j < g.Length; j++)
                        rem[i + j] ^= g[j];
                }
            }
            return rem[(n - gDeg)..];
        }

        int[] shifted = [msg[0], msg[1], msg[2], msg[3], 0, 0, 0];
        int[] parity = Mod2Rem(shifted, gen); // [1, 0, 0] or whatever Mod2Rem gives
        int[] codeword = [msg[0], msg[1], msg[2], msg[3], parity[0], parity[1], parity[2]];

        // Corrupt bit index 2
        int[] received = (int[])codeword.Clone();
        const int errPos = 2;
        received[errPos] ^= 1;
        int[] syndrome = Mod2Rem(received, gen);

        // Find matching single-bit error position by testing e_k mod g(x)
        int detectedPos = -1;
        for (int k = 0; k < 7; k++)
        {
            var e = new int[7];
            e[k] = 1;
            var s = Mod2Rem(e, gen);
            if (s[0] == syndrome[0] && s[1] == syndrome[1] && s[2] == syndrome[2])
            {
                detectedPos = k;
                break;
            }
        }
        int[] corrected = (int[])received.Clone();
        if (detectedPos >= 0) corrected[detectedPos] ^= 1;

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        void AddBchFrame(int idx, int[] bits, int[] highlightPos, bool isErrorPos, string phase, string synStr, string title, string detail, int delayMs)
        {
            var snapBits = (int[])bits.Clone();
            var hl = new HashSet<int>(highlightPos);
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "BCH Error-Correcting Code (7, 4)", idx, totalFrames, title, detail);

                var pipePanel = new SKRect(24, 88, 876, 224);
                var bitsPanel = new SKRect(24, 236, 876, 360);
                var infoPanel = new SKRect(24, 372, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, bitsPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "Encoding & Decoding Pipeline", phase, RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("Message m(x)", "1011", idx == 0, idx > 0),
                    ("Parity r(x)", string.Concat(parity), idx == 1, idx > 1),
                    ("Channel Noise", $"Flip b[{errPos}]", idx == 2, idx > 2),
                    ("Syndrome s(x)", string.Concat(syndrome), idx is 3 or 4, idx > 4),
                    ("Corrected c(x)", string.Concat(corrected), idx == 5, idx == 5)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, bitsPanel, "7-Bit Word (Bits b[0..3] Data | b[4..6] Parity)", "g(x) = x^3 + x + 1", RenderHelpers.Amber);
                var bLabels = snapBits.Select(b => b.ToString()).ToArray();
                var bFills = new SKColor[snapBits.Length];
                var bTags = new string[snapBits.Length];
                for (int i = 0; i < snapBits.Length; i++)
                {
                    bTags[i] = i < 4 ? $"d{i}" : $"p{i - 4}";
                    if (hl.Contains(i))
                        bFills[i] = isErrorPos ? RenderHelpers.Rose : RenderHelpers.Emerald;
                    else
                        bFills[i] = i < 4 ? RenderHelpers.Cyan : VisualizerPrimitives.Violet;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(120, 286, 780, 348), bLabels, bFills, bTags);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "GF(2) Polynomial Arithmetic");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 408f,
                [
                    ("Syndrome", synStr, isErrorPos ? RenderHelpers.Rose : RenderHelpers.Emerald)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Data Bits (k=4)"),
                    (VisualizerPrimitives.Violet, "Parity Bits (n-k=3)"),
                    (RenderHelpers.Rose, "Corrupted Bit"),
                    (RenderHelpers.Emerald, "Valid / Repaired Bit")
                ]);
            }));
        }

        AddBchFrame(0, msg, [], false, "Input", "Waiting for parity division", "Input 4-Bit Message m = 1011", "Represent message as m(x) = x^3 + x + 1, shift left by deg(g)=3.", 1000);
        AddBchFrame(1, codeword, [4, 5, 6], false, "Encode", $"r(x) = (x^3 * m(x)) mod g(x) = {string.Concat(parity)}", $"Compute Parity Bits {string.Concat(parity)}", $"Append remainder {string.Concat(parity)} -> systematic codeword {string.Concat(codeword)}.", 1100);
        AddBchFrame(2, received, [errPos], true, "Channel Error", $"Bit b[{errPos}] flipped: {codeword[errPos]} -> {received[errPos]}", $"Channel Flips Bit b[{errPos}]", $"Received noisy word {string.Concat(received)} has 1-bit error.", 1150);
        AddBchFrame(3, received, [errPos], true, "Syndrome", $"s(x) = R(x) mod g(x) = {string.Concat(syndrome)} != 000", $"Compute Syndrome s = {string.Concat(syndrome)}", "Non-zero remainder proves an error occurred during transmission.", 1150);
        AddBchFrame(4, received, [detectedPos], true, "Locate Error", $"s = {string.Concat(syndrome)} matches error pattern at index {detectedPos}", $"Locate Error at Position b[{detectedPos}]", $"Syndrome {string.Concat(syndrome)} uniquely identifies bit position {detectedPos}.", 1150);
        AddBchFrame(5, corrected, [detectedPos], false, "Decoded", $"Corrected word = {string.Concat(corrected)} (syndrome = 000)", "Flip Error Bit -> Exact Recovery!", $"Recovered original message {string.Concat(corrected[..4])} with zero bit errors.", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 27. BCJR algorithm (MAP trellis decoding)
    private static void GenerateBcjrAlgorithm(string outputPath)
    {
        // 2-state trellis over t = 0..3 (states 0 and 1 at each t):
        // Transitions: state s in {0,1} -> next s' in {0,1}.
        // Input u=0 keeps state (0->0, 1->1); input u=1 toggles (0->1, 1->0).
        // Let's assign clean normalized branch weights gamma[t, s, s']
        double[,,] gamma = new double[3, 2, 2]
        {
            { {0.80, 0.20}, {0.15, 0.85} }, // t=0->1: strong 0->0
            { {0.25, 0.75}, {0.70, 0.30} }, // t=1->2: strong 0->1
            { {0.75, 0.25}, {0.20, 0.80} }  // t=2->3: strong 1->1
        };

        // Forward alpha[t, s]
        double[,] alpha = new double[4, 2];
        alpha[0, 0] = 1.0; alpha[0, 1] = 0.0;
        for (int t = 0; t < 3; t++)
        {
            for (int s2 = 0; s2 < 2; s2++)
                alpha[t + 1, s2] = alpha[t, 0] * gamma[t, 0, s2] + alpha[t, 1] * gamma[t, 1, s2];
            double norm = alpha[t + 1, 0] + alpha[t + 1, 1];
            alpha[t + 1, 0] /= norm;
            alpha[t + 1, 1] /= norm;
        }

        // Backward beta[t, s]
        double[,] beta = new double[4, 2];
        beta[3, 0] = 0.5; beta[3, 1] = 0.5;
        for (int t = 2; t >= 0; t--)
        {
            for (int s1 = 0; s1 < 2; s1++)
                beta[t, s1] = beta[t + 1, 0] * gamma[t, s1, 0] + beta[t + 1, 1] * gamma[t, s1, 1];
            double norm = beta[t, 0] + beta[t, 1];
            beta[t, 0] /= norm;
            beta[t, 1] /= norm;
        }

        // Posterior P(u_t=1) vs P(u_t=0) and LLR = ln(P1/P0)
        double[] llr = new double[3];
        for (int t = 0; t < 3; t++)
        {
            double p0 = alpha[t, 0] * gamma[t, 0, 0] * beta[t + 1, 0] + alpha[t, 1] * gamma[t, 1, 1] * beta[t + 1, 1];
            double p1 = alpha[t, 0] * gamma[t, 0, 1] * beta[t + 1, 1] + alpha[t, 1] * gamma[t, 1, 0] * beta[t + 1, 0];
            llr[t] = Math.Log(p1 / p0);
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        void AddBcjrFrame(int idx, int alphaReadyT, int betaReadyT, bool showLlr, string title, string detail, int delayMs)
        {
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "BCJR MAP Trellis Decoding", idx, totalFrames, title, detail);
                var trellisPanel = new SKRect(24, 88, 600, 448);
                var infoPanel = new SKRect(616, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, trellisPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, trellisPanel, "4-Stage Trellis (States s=0, s=1)");

                var nodes = new List<GraphNode>();
                for (int t = 0; t < 4; t++)
                {
                    float x = 86f + t * 148f;
                    for (int s = 0; s < 2; s++)
                    {
                        float y = s == 0 ? 194f : 344f;
                        var st = NodeVisState.Default;
                        if (showLlr)
                        {
                            double pMax = (alpha[t, s] * beta[t, s]);
                            double other = (alpha[t, 1 - s] * beta[t, 1 - s]);
                            st = pMax >= other ? NodeVisState.Path : NodeVisState.Default;
                        }
                        else if (t == alphaReadyT && betaReadyT > 3) st = NodeVisState.Active;
                        else if (t == betaReadyT) st = NodeVisState.Queued;
                        else if (t <= alphaReadyT || t >= betaReadyT) st = NodeVisState.Visited;

                        string sub = "";
                        if (t <= alphaReadyT) sub += $"a={F(alpha[t, s], "0.00")}";
                        if (t >= betaReadyT) sub += (sub.Length > 0 ? " " : "") + $"b={F(beta[t, s], "0.00")}";
                        nodes.Add(new GraphNode($"t{t}s{s}", x, y, $"s{s}", sub.Length > 0 ? sub : null, st));
                    }
                }

                var edges = new List<GraphEdge>();
                for (int t = 0; t < 3; t++)
                {
                    for (int s1 = 0; s1 < 2; s1++)
                    {
                        for (int s2 = 0; s2 < 2; s2++)
                        {
                            int from = t * 2 + s1;
                            int to = (t + 1) * 2 + s2;
                            var eSt = EdgeVisState.Default;
                            if (showLlr && ((t == 0 && s1 == 0 && s2 == 0) || (t == 1 && s1 == 0 && s2 == 1) || (t == 2 && s1 == 1 && s2 == 1)))
                                eSt = EdgeVisState.Path;
                            else if (t + 1 == alphaReadyT)
                                eSt = EdgeVisState.Active;
                            else if (t == betaReadyT)
                                eSt = EdgeVisState.Relaxed;

                            string lbl = s1 == s2 ? "0" : "1";
                            edges.Add(new GraphEdge(from, to, lbl, eSt, true, 0f));
                        }
                    }
                }

                VisualizerPrimitives.DrawGraph(canvas, trellisPanel, nodes, edges, 20f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Forward / Backward / LLR");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Pass", showLlr ? "Combine a*gamma*b" : (betaReadyT <= 3 ? "Backward beta" : "Forward alpha"), RenderHelpers.Cyan),
                    ("alpha(t=3)", $"({F(alpha[3, 0], "0.00")}, {F(alpha[3, 1], "0.00")})", RenderHelpers.Cyan),
                    ("beta(t=0)", betaReadyT == 0 ? $"({F(beta[0, 0], "0.00")}, {F(beta[0, 1], "0.00")})" : "Pending", RenderHelpers.Amber),
                    ("LLR(u0)", showLlr ? $"{F(llr[0], "+0.00;-0.00")} -> bit 0" : "-", RenderHelpers.Emerald),
                    ("LLR(u1)", showLlr ? $"{F(llr[1], "+0.00;-0.00")} -> bit 1" : "-", RenderHelpers.Emerald),
                    ("LLR(u2)", showLlr ? $"{F(llr[2], "+0.00;-0.00")} -> bit 0" : "-", RenderHelpers.Emerald)
                ], 35f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Forward alpha"),
                    (RenderHelpers.Amber, "Backward beta"),
                    (RenderHelpers.Emerald, "MAP Posterior Path")
                ]);
            }));
        }

        AddBcjrFrame(0, 0, 99, false, "Initialize Forward Boundary alpha_0", "Set alpha_0(s0)=1.0, alpha_0(s1)=0.0 at t=0.", 950);
        AddBcjrFrame(1, 2, 99, false, "Forward Recursion alpha_t", "Sum incoming alpha_{t-1}*gamma transitions forward to t=2.", 1050);
        AddBcjrFrame(2, 3, 99, false, "Complete Forward Pass alpha_3", $"Normalized forward probs at t=3: ({F(alpha[3, 0], "0.00")}, {F(alpha[3, 1], "0.00")}).", 1050);
        AddBcjrFrame(3, 3, 2, false, "Backward Recursion beta_t", "Initialize beta_3=(0.5, 0.5) and propagate backward to t=2.", 1050);
        AddBcjrFrame(4, 3, 0, false, "Complete Backward Pass beta_0", $"Backward state metrics reach t=0: ({F(beta[0, 0], "0.00")}, {F(beta[0, 1], "0.00")}).", 1100);
        AddBcjrFrame(5, 3, 0, true, "Compute Soft LLR = ln(P1 / P0)", "Combine alpha*gamma*beta -> soft bit decisions [0, 1, 0] maximizing bit MAP!", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 28. Robinson-Schensted correspondence
    private static void GenerateRobinsonSchensted(string outputPath)
    {
        int[] seq = [3, 1, 4, 2, 5];

        var pRows = new List<List<int>>();
        var qRows = new List<List<int>>();
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        static void SnapshotGrid(List<List<int>> rows, out string[,] cells, out SKColor[,] fills, int? highlightVal)
        {
            cells = new string[3, 3];
            fills = new SKColor[3, 3];
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (r < rows.Count && c < rows[r].Count)
                    {
                        int v = rows[r][c];
                        cells[r, c] = v.ToString();
                        fills[r, c] = v == highlightVal ? RenderHelpers.Amber : RenderHelpers.Cyan;
                    }
                    else
                    {
                        cells[r, c] = "";
                        fills[r, c] = PanelDark;
                    }
                }
            }
        }

        void AddRsFrame(int idx, int insertedCount, int? activeVal, string bumpNote, string title, string detail, int delayMs)
        {
            SnapshotGrid(pRows, out var pCells, out var pFills, activeVal);
            SnapshotGrid(qRows, out var qCells, out var qFills, insertedCount > 0 ? insertedCount : null);

            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Robinson-Schensted Correspondence", idx, totalFrames, title, detail);

                var pPanel = new SKRect(24, 88, 440, 344);
                var qPanel = new SKRect(460, 88, 876, 344);
                var botPanel = new SKRect(24, 356, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, qPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, pPanel, "Insertion Tableau P (Values)", "Row-sorted", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawMatrixGrid(canvas, pPanel, ["R0", "R1", "R2"], ["C0", "C1", "C2"], pCells, pFills);

                VisualizerPrimitives.DrawPanelTitle(canvas, qPanel, "Recording Tableau Q (Time Step)", "Same Shape", RenderHelpers.Emerald);
                VisualizerPrimitives.DrawMatrixGrid(canvas, qPanel, ["R0", "R1", "R2"], ["C0", "C1", "C2"], qCells, qFills);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Input Permutation [3, 1, 4, 2, 5]");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 392f,
                [
                    ("Bumping Trace", bumpNote, RenderHelpers.Amber),
                    ("Bijection", $"Processed {insertedCount}/5 -> identical Young diagram shape lambda", RenderHelpers.Emerald)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Existing Tableau Entry"),
                    (RenderHelpers.Amber, "Newly Placed / Bumped")
                ]);
            }));
        }

        AddRsFrame(0, 0, null, "Start with empty Young tableaux P = (), Q = ()", "Initialize Empty Tableaux (P, Q)", "Insert elements of [3, 1, 4, 2, 5] left-to-right via Schensted row-bumping.", 950);

        for (int step = 0; step < seq.Length; step++)
        {
            int x = seq[step];
            int timeIdx = step + 1;
            int cur = x;
            int r = 0;
            var bumpedList = new List<string>();

            while (true)
            {
                if (r == pRows.Count)
                {
                    pRows.Add([cur]);
                    qRows.Add([timeIdx]);
                    bumpedList.Add($"append {cur} to row {r}");
                    break;
                }
                int bumpIdx = -1;
                for (int c = 0; c < pRows[r].Count; c++)
                {
                    if (pRows[r][c] > cur)
                    {
                        bumpIdx = c;
                        break;
                    }
                }
                if (bumpIdx == -1)
                {
                    pRows[r].Add(cur);
                    qRows[r].Add(timeIdx);
                    bumpedList.Add($"append {cur} to row {r}");
                    break;
                }
                int evicted = pRows[r][bumpIdx];
                pRows[r][bumpIdx] = cur;
                bumpedList.Add($"{cur} bumps {evicted} in row {r}");
                cur = evicted;
                r++;
            }

            string trace = string.Join(" -> ", bumpedList);
            int delay = step == seq.Length - 1 ? 2300 : 1150;
            AddRsFrame(step + 1, timeIdx, x, trace, $"Insert {x} (Step t={timeIdx})", $"Schensted bump: {trace}. Record t={timeIdx} at same cell in Q.", delay);
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 29. C3 linearization (MRO)
    private static void GenerateC3Linearization(string outputPath)
    {
        // Class hierarchy: O; A(O); B(O); C(O); X(A,B); Y(B,C); Z(X,Y)
        // L[O]=[O], L[A]=[A,O], L[B]=[B,O], L[C]=[C,O]
        // L[X] = [X] + merge([A,O], [B,O], [A,B]) = [X, A, B, O]
        // L[Y] = [Y] + merge([B,O], [C,O], [B,C]) = [Y, B, C, O]
        // L[Z] = [Z] + merge([X,A,B,O], [Y,B,C,O], [X,Y])
        // Let's trace L[Z] genuinely with C3 merge in C#!
        var lists = new List<List<string>>
        {
            new(["X", "A", "B", "O"]),
            new(["Y", "B", "C", "O"]),
            new(["X", "Y"])
        };

        static bool InAnyTail(string candidate, List<List<string>> seqs) =>
            seqs.Any(seq => seq.Skip(1).Contains(candidate));

        var mro = new List<string> { "Z" };
        var mergeSteps = new List<(string Picked, string[] RemainingLists, string[] MroSnap, string Reason)>();
        mergeSteps.Add(("Z", lists.Select(l => "[" + string.Join(",", l) + "]").ToArray(), [.. mro], "Prepend Z, then merge(L[X], L[Y], [X,Y])"));

        while (lists.Any(l => l.Count > 0))
        {
            string? picked = null;
            string reason = "";
            foreach (var seq in lists)
            {
                if (seq.Count == 0) continue;
                string h = seq[0];
                if (!InAnyTail(h, lists))
                {
                    picked = h;
                    reason = $"Head '{h}' is not in any tail -> select '{h}'";
                    break;
                }
            }
            if (picked is null) break;
            mro.Add(picked);
            foreach (var seq in lists) seq.RemoveAll(x => x == picked);
            mergeSteps.Add((picked, lists.Select(l => "[" + string.Join(",", l) + "]").ToArray(), [.. mro], reason));
        }

        // DAG nodes: O(0), A(1), B(2), C(3), X(4), Y(5), Z(6)
        GraphNode[] dagBase =
        [
            new("O", 270, 128, "O", null),
            new("A", 130, 212, "A", null),
            new("B", 270, 212, "B", null),
            new("C", 410, 212, "C", null),
            new("X", 200, 306, "X", null),
            new("Y", 340, 306, "Y", null),
            new("Z", 270, 398, "Z", "target")
        ];
        GraphEdge[] dagEdges =
        [
            new(6, 4, null, EdgeVisState.Default), new(6, 5, null, EdgeVisState.Default),
            new(4, 1, null, EdgeVisState.Default), new(4, 2, null, EdgeVisState.Default),
            new(5, 2, null, EdgeVisState.Default), new(5, 3, null, EdgeVisState.Default),
            new(1, 0, null, EdgeVisState.Default), new(2, 0, null, EdgeVisState.Default), new(3, 0, null, EdgeVisState.Default)
        ];

        // Select ~7 key frames from mergeSteps (step 0, 1, 2, 3, 4, 5, 7)
        int[] pickIndices = [0, 1, 2, 3, 4, 5, mergeSteps.Count - 1];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int f = 0; f < pickIndices.Length; f++)
        {
            var ms = mergeSteps[pickIndices[f]];
            int frameIdx = f;
            int total = pickIndices.Length;
            bool isFinal = f == pickIndices.Length - 1;
            int delay = isFinal ? 2300 : 1050;
            var doneSet = new HashSet<string>(ms.MroSnap);

            steps.Add((delay, (canvas, _, _) =>
            {
                string title = isFinal
                    ? $"C3 MRO Complete: [{string.Join(" -> ", ms.MroSnap)}]"
                    : $"Select Head '{ms.Picked}'";
                VisualizerPrimitives.DrawTitleHeader(canvas, "C3 Linearization (MRO)", frameIdx, total, title, ms.Reason);

                var dagPanel = new SKRect(24, 88, 536, 448);
                var mergePanel = new SKRect(552, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, dagPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, mergePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, dagPanel, "Inheritance DAG (Arrow -> Base)");
                var nodes = dagBase.Select(n =>
                {
                    var st = n.Id == ms.Picked ? NodeVisState.Active : (doneSet.Contains(n.Id) ? NodeVisState.Path : NodeVisState.Default);
                    return n with { State = st };
                }).ToArray();
                VisualizerPrimitives.DrawGraph(canvas, dagPanel, nodes, dagEdges, 19f);

                VisualizerPrimitives.DrawPanelTitle(canvas, mergePanel, "C3 Merge Queues");
                VisualizerPrimitives.DrawKeyValueLines(canvas, mergePanel, 134f,
                [
                    ("L[X] rem", ms.RemainingLists[0], RenderHelpers.Cyan),
                    ("L[Y] rem", ms.RemainingLists[1], RenderHelpers.Cyan),
                    ("Bases rem", ms.RemainingLists[2], RenderHelpers.Amber),
                    ("Selected", ms.Picked, RenderHelpers.Emerald),
                    ("MRO(Z)", string.Join(" -> ", ms.MroSnap), RenderHelpers.Emerald),
                    ("Rule", "Pick 1st head not in any tail", RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Pending Class"),
                    (RenderHelpers.Cyan, "Selected Head"),
                    (RenderHelpers.Emerald, "Linearized into MRO(Z)")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 30. Decision table
    private static void GenerateDecisionTable(string outputPath)
    {
        // Insurance discount / approval decision table:
        // Conditions:
        // C1: Age < 25       | Y | Y | N | N
        // C2: Clean Record   | Y | N | Y | N
        // C3: Member         | - | - | Y | -
        // Actions:
        // A1: Approve        | X | - | X | -
        // A2: Standard Rate  | X | - | - | -
        // A3: 15% Discount   | - | - | X | -
        // A4: Manual Review  | - | X | - | X
        string[] rowHdr = ["C1: Age<25", "C2: Clean", "C3: Member", "A1: Approve", "A2: StdRate", "A3: 15% Off", "A4: Review"];
        string[] colHdr = ["R1", "R2", "R3", "R4"];
        string[,] table =
        {
            {"Y", "Y", "N", "N"},
            {"Y", "N", "Y", "N"},
            {"-", "-", "Y", "-"},
            {"X", "-", "X", "-"},
            {"X", "-", "-", "-"},
            {"-", "-", "X", "-"},
            {"-", "X", "-", "X"}
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 6;

        void AddDtFrame(int idx, int? activeCol, int[] rejectedCols, int? matchedCol, string inputDesc, string title, string detail, int delayMs)
        {
            var rej = new HashSet<int>(rejectedCols);
            steps.Add((delayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Decision Table Evaluation", idx, totalFrames, title, detail);
                var matPanel = new SKRect(24, 88, 600, 448);
                var infoPanel = new SKRect(616, 88, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, matPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, matPanel, "Condition & Action Matrix", "4 Rule Columns", RenderHelpers.Cyan);
                var fills = new SKColor[7, 4];
                for (int r = 0; r < 7; r++)
                {
                    for (int c = 0; c < 4; c++)
                    {
                        if (c == matchedCol) fills[r, c] = r >= 3 && table[r, c] == "X" ? RenderHelpers.Emerald : GoodFill;
                        else if (c == activeCol) fills[r, c] = ActiveFill;
                        else if (rej.Contains(c)) fills[r, c] = BadFill;
                        else fills[r, c] = r < 3 ? SlateFill : PanelDark;
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, matPanel, rowHdr, colHdr, table, fills);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Input Evaluation");
                string actionOut = matchedCol switch
                {
                    2 => "Approve + 15% Discount",
                    0 => "Approve + Standard Rate",
                    _ => "Scanning rules..."
                };
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Input Tuple", inputDesc, RenderHelpers.Cyan),
                    ("Testing Col", activeCol.HasValue ? $"Rule R{activeCol.Value + 1}" : "-", RenderHelpers.Amber),
                    ("Rejected", rej.Count > 0 ? string.Join(", ", rej.Select(c => $"R{c + 1}")) : "None", RenderHelpers.Rose),
                    ("Matched Rule", matchedCol.HasValue ? $"Rule R{matchedCol.Value + 1}" : "Pending", RenderHelpers.Emerald),
                    ("Actions Fired", actionOut, matchedCol.HasValue ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (ActiveFill, "Testing Column"),
                    (BadFill, "Condition Mismatch"),
                    (RenderHelpers.Emerald, "Matched Rule & Actions")
                ]);
            }));
        }

        const string input = "(Age=34->N, Clean=Y, Member=Y)";
        AddDtFrame(0, null, [], null, input, "Receive Input Conditions", "Evaluate tuple (Age<25=N, Clean=Y, Member=Y) against rule columns R1..R4.", 950);
        AddDtFrame(1, 0, [0], null, input, "Test Rule R1: Mismatch on C1", "R1 requires C1=Y (Age<25), input has N -> reject R1.", 950);
        AddDtFrame(2, 1, [0, 1], null, input, "Test Rule R2: Mismatch on C1 & C2", "R2 requires C1=Y, C2=N -> reject R2.", 950);
        AddDtFrame(3, 2, [0, 1], null, input, "Test Rule R3: All Conditions Match!", "C1=N (match), C2=Y (match), C3=Y (match) -> Rule R3 fires!", 1150);
        AddDtFrame(4, null, [0, 1], 2, input, "Execute Action Stubs in Column R3", "Rows with 'X' in R3 trigger A1 (Approve) and A3 (15% Discount).", 1200);
        AddDtFrame(5, null, [0, 1], 2, input, "Decision Complete: Approve + 15% Off", "Declarative table separates complex multi-condition logic from control flow.", 2300);

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 31. Category guide: searching-trees-and-data-structures
    private static void GenerateSearchingTreesOverview(string outputPath)
    {
        // Multi-stage synchronized simulation across 4 pillars:
        // 1) Search Probe (Binary/Interpolation on [10, 20, 30, 40, 50, 60, 70], target 50)
        // 2) Tree Query (BST/Segment path 40 -> 60 -> 50)
        // 3) Hash Bucket (h(50) = (3*50+1)%7 = 4)
        // 4) Checksum Verify (Luhn/Parity valid)
        int[] sorted = [10, 20, 30, 40, 50, 60, 70];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        const int totalFrames = 7;

        for (int s = 0; s < totalFrames; s++)
        {
            int idx = s;
            int delay = s == totalFrames - 1 ? 2300 : 1050;
            steps.Add((delay, (canvas, _, _) =>
            {
                string title = idx switch
                {
                    0 => "Four Pillars of Data Access & Verification",
                    1 => "Stage 1: Sorted Probe (lo=0, hi=6 -> mid=3)",
                    2 => "Stage 1: Narrow Right -> Hit A[4] = 50",
                    3 => "Stage 2: Balanced Tree Lookup (40 -> 60 -> 50)",
                    4 => "Stage 3: Universal Hash Lookup h(50) = Bucket 4",
                    5 => "Stage 4: Checksum / Syndrome Verification",
                    _ => "End-to-End Lookup & Integrity Summary"
                };
                string detail = idx switch
                {
                    0 => "Compare array probing, hierarchical trees, O(1) hashing, and error-detecting codes.",
                    1 => "Check midpoint A[3]=40 < 50 -> discard left half [0..3].",
                    2 => "Probe A[4]=50 (or midpoint of [4..6]) -> target found in O(log n).",
                    3 => "Tree maintains dynamic O(log n) search + range updates (BST, Segment, Fenwick, K-d).",
                    4 => "Universal hash h(50)=((3*50+1) mod 13) mod 7 = 4 maps directly in O(1) expected time.",
                    5 => "Luhn / Verhoeff / BCH verify payload integrity before committing lookup result.",
                    _ => "Choosing the right structure balances query speed, dynamism, and fault tolerance."
                };

                VisualizerPrimitives.DrawTitleHeader(canvas, "Searching, Trees, Hashing & Data Structures", idx, totalFrames, title, detail);

                var pipePanel = new SKRect(24, 88, 876, 198);
                var leftPanel = new SKRect(24, 210, 442, 448);
                var rightPanel = new SKRect(458, 210, 876, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "Data Operations Taxonomy Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. Array Search", idx >= 2 ? "Hit idx=4" : "Probe mid", idx is 1 or 2, idx > 2),
                    ("2. Tree Index", idx >= 3 ? "40->60->50" : "O(log n)", idx == 3, idx > 3),
                    ("3. Hash Map", idx >= 4 ? "Bucket [4]" : "O(1) exp", idx == 4, idx > 4),
                    ("4. Checksum", idx >= 5 ? "Valid c=0" : "Verify", idx == 5, idx >= 6)
                ]);

                // Left panel: live array search + hash bucket strip
                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Array Probe & Hash Bucket", "Target = 50", RenderHelpers.Cyan);
                var arrLabels = sorted.Select(v => v.ToString()).ToArray();
                var arrFills = new SKColor[sorted.Length];
                for (int i = 0; i < sorted.Length; i++)
                {
                    if (idx == 1 && i == 3) arrFills[i] = RenderHelpers.Amber;
                    else if (idx >= 2 && i == 4) arrFills[i] = RenderHelpers.Emerald;
                    else if (idx >= 2 && i < 4) arrFills[i] = PanelDark;
                    else arrFills[i] = RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(40, 260, 426, 324), arrLabels, arrFills,
                    ["0", "1", "2", "3", "4", "5", "6"]);

                string[] bLabels = ["-", "12", "-", "-", idx >= 4 ? "50" : "-", "29", "-"];
                var bFills = Enumerable.Range(0, 7).Select(b => idx >= 4 && b == 4 ? RenderHelpers.Emerald : (b is 1 or 5 ? SlateFill : PanelDark)).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(40, 354, 426, 426), bLabels, bFills,
                    ["B0", "B1", "B2", "B3", "B4", "B5", "B6"]);

                // Right panel: mini BST + summary metrics
                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Tree Path & Integrity Check");
                var tNodes = new List<TreeNodeVis>
                {
                    new(560, 266, "40", null, idx >= 3 ? NodeVisState.Path : NodeVisState.Default),
                    new(505, 336, "20", null, NodeVisState.Default, 0),
                    new(615, 336, "60", null, idx >= 3 ? NodeVisState.Path : NodeVisState.Default, 0),
                    new(570, 404, "50", "hit", idx >= 3 ? NodeVisState.Active : NodeVisState.Default, 2),
                    new(660, 404, "70", null, NodeVisState.Default, 2)
                };
                VisualizerPrimitives.DrawTree(canvas, new SKRect(466, 240, 690, 440), tNodes, 15f);

                VisualizerPrimitives.DrawKeyValueLines(canvas, new SKRect(686, 244, 870, 440), 268f,
                [
                    ("Search", "O(log n)", RenderHelpers.Cyan),
                    ("Tree", "Dynamic", RenderHelpers.Amber),
                    ("Hash", "O(1) avg", RenderHelpers.Emerald),
                    ("Check", idx >= 5 ? "0 err" : "Ready", idx >= 5 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Active Probe"),
                    (RenderHelpers.Cyan, "Found Tree Node"),
                    (RenderHelpers.Emerald, "Matched / Verified")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }
}

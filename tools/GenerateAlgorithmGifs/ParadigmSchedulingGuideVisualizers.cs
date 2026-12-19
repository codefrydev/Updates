using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class ParadigmSchedulingGuideVisualizers
{
    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("algorithm-design", "algorithm-design.gif", GenerateAlgorithmDesign),
        new("dynamic-programming", "dynamic-programming.gif", GenerateDynamicProgramming),
        new("divide-and-conquer-algorithm", "divide-and-conquer-algorithm.gif", GenerateDivideAndConquer),
        new("greedy-algorithm", "greedy-algorithm.gif", GenerateGreedyAlgorithm),
        new("recursion", "recursion.gif", GenerateRecursion),
        new("lazy-evaluation", "lazy-evaluation.gif", GenerateLazyEvaluation),
        new("streaming-algorithm", "streaming-algorithm.gif", GenerateStreamingAlgorithm),
        new("las-vegas-algorithm", "las-vegas-algorithm.gif", GenerateLasVegasAlgorithm),
        new("dichotomy", "dichotomy.gif", GenerateDichotomy),
        new("combinatorial-explosion", "combinatorial-explosion.gif", GenerateCombinatorialExplosion),
        new("pseudocode", "pseudocode.gif", GeneratePseudocode),
        new("dpll-algorithm", "dpll-algorithm.gif", GenerateDpllAlgorithm),
        new("conflict-driven-clause-learning", "conflict-driven-clause-learning.gif", GenerateCdclAlgorithm),
        new("markov-algorithm", "markov-algorithm.gif", GenerateMarkovAlgorithm),
        new("quantum-algorithm", "quantum-algorithm.gif", GenerateQuantumAlgorithm),
        new("identification-key", "identification-key.gif", GenerateIdentificationKey),
        new("perpetual-calendar", "perpetual-calendar.gif", GeneratePerpetualCalendar),
        new("medical-algorithm", "medical-algorithm.gif", GenerateMedicalAlgorithm),
        new("jeep-problem", "jeep-problem.gif", GenerateJeepProblem),
        new("the-art-of-computer-programming", "the-art-of-computer-programming.gif", GenerateTaocp),
        new("dictionary-of-algorithms-and-data-structures", "dictionary-of-algorithms-and-data-structures.gif", GenerateDads),
        new("paradigms-and-foundations", "paradigms-and-foundations.gif", GenerateParadigmsAndFoundations),
        new("round-robin-scheduling", "round-robin-scheduling.gif", GenerateRoundRobinScheduling),
        new("shortest-job-next", "shortest-job-next.gif", GenerateShortestJobNext),
        new("flow-shop-scheduling", "flow-shop-scheduling.gif", GenerateFlowShopScheduling),
        new("token-bucket", "token-bucket.gif", GenerateTokenBucket),
        new("nagles-algorithm", "nagles-algorithm.gif", GenerateNaglesAlgorithm),
        new("petersons-algorithm", "petersons-algorithm.gif", GeneratePetersonsAlgorithm),
        new("dekkers-algorithm", "dekkers-algorithm.gif", GenerateDekkersAlgorithm),
        new("lamport-timestamps", "lamport-timestamps.gif", GenerateLamportTimestamps),
        new("shadow-paging", "shadow-paging.gif", GenerateShadowPaging),
        new("scheduling-and-concurrency", "scheduling-and-concurrency.gif", GenerateSchedulingAndConcurrency)
    ];

    private static readonly SKColor DarkSurface = SKColor.Parse("#0F172A");

    private static void DrawCenteredText(
        SKCanvas canvas,
        string text,
        float x,
        float y,
        SKFont font,
        SKColor color,
        float maxWidth = 400f)
    {
        string fitted = VisualizerPrimitives.FitText(text, font, maxWidth);
        using var paint = new SKPaint { Color = color, IsAntialias = true };
        canvas.DrawText(fitted, x, y, SKTextAlign.Center, font, paint);
    }

    private static void DrawLeftText(
        SKCanvas canvas,
        string text,
        float x,
        float y,
        SKFont font,
        SKColor color,
        float maxWidth = 400f)
    {
        string fitted = VisualizerPrimitives.FitText(text, font, maxWidth);
        using var paint = new SKPaint { Color = color, IsAntialias = true };
        canvas.DrawText(fitted, x, y, SKTextAlign.Left, font, paint);
    }

    private static void DrawBox(
        SKCanvas canvas,
        SKRect rect,
        SKColor fill,
        SKColor border,
        float radius = 6f,
        float strokeWidth = 1.6f)
    {
        using var f = new SKPaint { Color = fill, IsAntialias = true };
        using var s = new SKPaint
        {
            Color = border,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = strokeWidth
        };
        canvas.DrawRoundRect(rect, radius, radius, f);
        canvas.DrawRoundRect(rect, radius, radius, s);
    }

    // -------------------------------------------------------------------------
    // 1. algorithm-design: Coin Change (Target=6, Coins={1,3,4}) across Greedy vs DP vs D&C
    // -------------------------------------------------------------------------
    private sealed record AlgDesignSnapshot(
        string StepTitle,
        string Detail,
        int[] GreedyPicks,
        int GreedyRem,
        int?[] DpTable,
        int DpActiveIdx,
        string DcStatus,
        int DcBest,
        int ActiveTab);

    private static void GenerateAlgorithmDesign(string outputPath)
    {
        int[] coins = [1, 3, 4];
        const int target = 6;
        var snaps = new List<AlgDesignSnapshot>();

        // Simulate Greedy
        int rem = target;
        var greedy = new List<int>();
        int?[] dp = new int?[target + 1];
        dp[0] = 0;

        snaps.Add(new("Problem Setup", "Target = 6, Coins = {1, 3, 4}: compare Greedy, DP, and D&C", [], target, (int?[])dp.Clone(), -1, "f(6) = ?", 99, 0));

        // Greedy step 1
        greedy.Add(4);
        rem -= 4;
        snaps.Add(new("Greedy Step 1", "Greedy commits largest coin 4 <= 6; remaining = 2", [.. greedy], rem, (int?[])dp.Clone(), -1, "Pending", 99, 0));

        // Greedy step 2
        greedy.Add(1);
        greedy.Add(1);
        rem = 0;
        snaps.Add(new("Greedy Finishes (3 Coins)", "Greedy outputs [4, 1, 1] = 3 coins (trapped by local choice!)", [.. greedy], rem, (int?[])dp.Clone(), -1, "Pending", 99, 0));

        // DP bottom-up simulation
        for (int a = 1; a <= target; a++)
        {
            int best = 99;
            foreach (int c in coins)
            {
                if (a - c >= 0 && dp[a - c].HasValue)
                    best = Math.Min(best, 1 + dp[a - c]!.Value);
            }
            dp[a] = best;
            if (a is 1 or 3 or 4 or 6)
            {
                string msg = a == 6
                    ? "dp[6] = min(1+dp[5], 1+dp[3], 1+dp[2]) = 2 via 3 + 3 (Optimal!)"
                    : $"dp[{a}] = {dp[a]} using coins <= {a}";
                snaps.Add(new($"DP Table a={a}", msg, [.. greedy], 0, (int?[])dp.Clone(), a, "Exploring f(6)", 99, 1));
            }
        }

        // D&C recursive expansion simulation
        int SolveDc(int amt)
        {
            if (amt == 0) return 0;
            int best = 99;
            foreach (int c in coins)
                if (amt - c >= 0) best = Math.Min(best, 1 + SolveDc(amt - c));
            return best;
        }
        int dcAns = SolveDc(target);
        snaps.Add(new("D&C Recursive Tree", $"D&C explores branches f(5), f(3), f(2) -> best = {dcAns} (recomputes overlaps)", [.. greedy], 0, (int?[])dp.Clone(), 6, "f(6) -> min(f(5), f(3), f(2)) = 2", dcAns, 2));
        snaps.Add(new("Paradigm Verdict", "Greedy: 3 coins (fast, wrong) | DP: 2 coins (O(n*k)) | D&C: 2 coins (exp without memo)", [.. greedy], 0, (int?[])dp.Clone(), 6, "Optimal: [3, 3] = 2 coins", dcAns, 1));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1250), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Algorithm Design Paradigms", idx, snaps.Count, s.StepTitle, s.Detail);

            var pGreedy = new SKRect(24, 90, 294, 444);
            var pDp = new SKRect(310, 90, 590, 444);
            var pDc = new SKRect(606, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pGreedy, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pDp, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pDc, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pGreedy, "1. Greedy", s.GreedyPicks.Length > 0 ? $"{s.GreedyPicks.Length} coins" : "Ready", RenderHelpers.Rose);
            VisualizerPrimitives.DrawPanelTitle(canvas, pDp, "2. Dynamic Prog.", s.DpTable[6].HasValue ? $"{s.DpTable[6]} coins" : "Filling", RenderHelpers.Emerald);
            VisualizerPrimitives.DrawPanelTitle(canvas, pDc, "3. Divide & Conquer", s.DcBest < 99 ? $"{s.DcBest} coins" : "Tree", RenderHelpers.Cyan);

            // Greedy pane
            var gLabels = new string[Math.Max(1, s.GreedyPicks.Length)];
            var gFills = new SKColor[gLabels.Length];
            if (s.GreedyPicks.Length == 0)
            {
                gLabels[0] = "rem=6";
                gFills[0] = RenderHelpers.NodeDefault;
            }
            else
            {
                for (int i = 0; i < s.GreedyPicks.Length; i++)
                {
                    gLabels[i] = s.GreedyPicks[i].ToString();
                    gFills[i] = i == 0 ? RenderHelpers.Amber : RenderHelpers.Rose;
                }
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pGreedy.Left + 14, 145, pGreedy.Right - 14, 210), gLabels, gFills);
            VisualizerPrimitives.DrawKeyValueLines(canvas, pGreedy, 240f,
            [
                ("Rule", "Pick max coin <= rem", null),
                ("Remaining", s.GreedyRem.ToString(), RenderHelpers.Amber),
                ("Result", s.GreedyRem == 0 ? "[4, 1, 1] -> 3 coins" : "In progress", s.GreedyRem == 0 ? RenderHelpers.Rose : RenderHelpers.TextMuted),
                ("Optimal?", s.GreedyRem == 0 ? "NO (suboptimal)" : "-", s.GreedyRem == 0 ? RenderHelpers.Rose : RenderHelpers.TextMuted)
            ]);

            // DP pane
            var dpLabels = new string[7];
            var dpTags = new string[7];
            var dpFills = new SKColor[7];
            for (int i = 0; i <= 6; i++)
            {
                dpLabels[i] = s.DpTable[i].HasValue ? s.DpTable[i]!.Value.ToString() : "-";
                dpTags[i] = i.ToString();
                dpFills[i] = i == s.DpActiveIdx
                    ? RenderHelpers.Cyan
                    : s.DpTable[i].HasValue
                        ? (i == 6 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)
                        : DarkSurface;
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pDp.Left + 12, 145, pDp.Right - 12, 215), dpLabels, dpFills, dpTags);
            VisualizerPrimitives.DrawKeyValueLines(canvas, pDp, 240f,
            [
                ("Recurrence", "1 + min dp[a-c]", null),
                ("Active a", s.DpActiveIdx >= 0 ? s.DpActiveIdx.ToString() : "-", RenderHelpers.Cyan),
                ("dp[3], dp[4]", $"{s.DpTable[3]?.ToString() ?? "-"}, {s.DpTable[4]?.ToString() ?? "-"}", RenderHelpers.TextPrimary),
                ("Optimal", s.DpTable[6].HasValue ? "[3, 3] -> 2 coins" : "Computing...", s.DpTable[6].HasValue ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
            ]);

            // D&C tree pane
            var dcNodes = new List<TreeNodeVis>
            {
                new(741, 165, "f(6)", s.DcBest < 99 ? "=2" : null, s.ActiveTab == 2 ? NodeVisState.Active : NodeVisState.Default),
                new(656, 238, "f(5)", "c=1", s.ActiveTab >= 2 ? NodeVisState.Visited : NodeVisState.Default, 0),
                new(741, 238, "f(3)", "=1", s.ActiveTab >= 2 ? NodeVisState.Path : NodeVisState.Default, 0),
                new(826, 238, "f(2)", "=2", s.ActiveTab >= 2 ? NodeVisState.Visited : NodeVisState.Default, 0),
                new(656, 308, "f(2)..", "dup!", s.ActiveTab >= 2 ? NodeVisState.Rejected : NodeVisState.Default, 1),
                new(741, 308, "f(0)", "0", s.ActiveTab >= 2 ? NodeVisState.Path : NodeVisState.Default, 2)
            };
            VisualizerPrimitives.DrawTree(canvas, new SKRect(pDc.Left + 6, 128, pDc.Right - 6, 342), dcNodes, 17f);
            VisualizerPrimitives.DrawKeyValueLines(canvas, pDc, 360f,
            [
                ("Subproblems", "Overlap at f(2), f(1)", RenderHelpers.Amber),
                ("Trace", s.DcStatus, RenderHelpers.Cyan)
            ]);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Amber, "Greedy Choice"),
                (RenderHelpers.Rose, "Suboptimal / Overlap"),
                (RenderHelpers.Cyan, "Active Subproblem"),
                (RenderHelpers.Emerald, "Optimal Solution")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 2. dynamic-programming: 0/1 Knapsack bottom-up table + backtrace
    // -------------------------------------------------------------------------
    private sealed record DpSnapshot(
        string StepTitle,
        string Detail,
        int[,] Table,
        (int R, int C)? ActiveCell,
        HashSet<(int R, int C)> BacktrackCells,
        int[] ChosenItems);

    private static void GenerateDynamicProgramming(string outputPath)
    {
        int[] weights = [1, 2, 3, 4];
        int[] values = [2, 3, 5, 6];
        const int n = 4;
        const int cap = 5;
        int[,] dp = new int[n + 1, cap + 1];
        var snaps = new List<DpSnapshot>();

        int[,] CloneTable() => (int[,])dp.Clone();

        snaps.Add(new("Initialize Base Row", "0/1 Knapsack: W=5, items (w,v)={(1,2),(2,3),(3,5),(4,6)}; dp[0,*]=0", CloneTable(), (0, 0), [], []));

        for (int i = 1; i <= n; i++)
        {
            int wi = weights[i - 1];
            int vi = values[i - 1];
            for (int w = 1; w <= cap; w++)
            {
                int skip = dp[i - 1, w];
                int take = w >= wi ? dp[i - 1, w - wi] + vi : -1;
                dp[i, w] = Math.Max(skip, take);
            }
            snaps.Add(new($"Fill Row i={i} (w={wi}, v={vi})", $"dp[{i}, w] = max(dp[{i - 1}, w], {vi} + dp[{i - 1}, w-{wi}]) -> dp[{i},5]={dp[i, cap]}", CloneTable(), (i, cap), [], []));
        }

        // Backtrack optimal items
        var bt = new HashSet<(int R, int C)>();
        var chosen = new List<int>();
        int remW = cap;
        for (int i = n; i >= 1; i--)
        {
            bt.Add((i, remW));
            if (dp[i, remW] != dp[i - 1, remW])
            {
                chosen.Add(i);
                remW -= weights[i - 1];
            }
        }
        bt.Add((0, remW));
        chosen.Reverse();

        snaps.Add(new("Backtrack Optimal Set", $"dp[4,5]={dp[n, cap]} != dp[3,5]=7 -> take Item 4(w=4,v=6) + Item 1(w=1,v=2)", CloneTable(), (n, cap), new HashSet<(int, int)>(bt), [.. chosen]));
        snaps.Add(new("Optimal Value Found", $"Max value = {dp[n, cap]} using items [{string.Join(", ", chosen)}] (total weight = 5/5)", CloneTable(), null, new HashSet<(int, int)>(bt), [.. chosen]));

        string[] rowHdrs = ["i=0", "i=1", "i=2", "i=3", "i=4"];
        string[] colHdrs = ["w=0", "w=1", "w=2", "w=3", "w=4", "w=5"];

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Dynamic Programming (0/1 Knapsack)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pLeft = new SKRect(24, 90, 586, 444);
            var pRight = new SKRect(602, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "DP Table dp[i, w]", "Capacity W = 5", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Items & Recurrence", $"Best = {s.Table[n, cap]}", RenderHelpers.Emerald);

            var cells = new string[n + 1, cap + 1];
            var fills = new SKColor[n + 1, cap + 1];
            for (int r = 0; r <= n; r++)
            {
                for (int c = 0; c <= cap; c++)
                {
                    cells[r, c] = s.Table[r, c].ToString();
                    if (s.BacktrackCells.Contains((r, c)))
                        fills[r, c] = RenderHelpers.Emerald;
                    else if (s.ActiveCell.HasValue && s.ActiveCell.Value.R == r && s.ActiveCell.Value.C == c)
                        fills[r, c] = RenderHelpers.Cyan;
                    else if (s.ActiveCell.HasValue && r == s.ActiveCell.Value.R)
                        fills[r, c] = SKColor.Parse("#164E63");
                    else if (s.Table[r, c] > 0)
                        fills[r, c] = SKColor.Parse("#334155");
                    else
                        fills[r, c] = DarkSurface;
                }
            }

            VisualizerPrimitives.DrawMatrixGrid(canvas, pLeft, rowHdrs, colHdrs, cells, fills, s.ActiveCell);

            var rows = new List<(string, string, SKColor?)>
            {
                ("Recurrence", "max(skip, val + rem)", RenderHelpers.Cyan),
                ("Item 1", "w=1, v=2" + (s.ChosenItems.Contains(1) ? " [PICK]" : ""), s.ChosenItems.Contains(1) ? (SKColor?)RenderHelpers.Emerald : null),
                ("Item 2", "w=2, v=3" + (s.ChosenItems.Contains(2) ? " [PICK]" : ""), s.ChosenItems.Contains(2) ? (SKColor?)RenderHelpers.Emerald : null),
                ("Item 3", "w=3, v=5" + (s.ChosenItems.Contains(3) ? " [PICK]" : ""), s.ChosenItems.Contains(3) ? (SKColor?)RenderHelpers.Emerald : null),
                ("Item 4", "w=4, v=6" + (s.ChosenItems.Contains(4) ? " [PICK]" : ""), s.ChosenItems.Contains(4) ? (SKColor?)RenderHelpers.Emerald : null),
                ("Complexity", "O(n * W) = 4*5 ops", RenderHelpers.TextMuted)
            };
            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 140f, rows, 28f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Active Cell"),
                (SKColor.Parse("#164E63"), "Current Row"),
                (RenderHelpers.Emerald, "Backtrack / Optimal")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 3. divide-and-conquer-algorithm: Array Maximum via recursive split & combine
    // -------------------------------------------------------------------------
    private sealed record DcSnapshot(
        string StepTitle,
        string Detail,
        int[] Arr,
        (int L, int R)? Bracket,
        int? SplitAfter,
        NodeVisState[] NodeStates,
        string[] NodeLabels);

    private static void GenerateDivideAndConquer(string outputPath)
    {
        int[] arr = [14, 7, 23, 9, 31, 18, 12, 27];
        // Tree of 7 nodes: 0:[0..7], 1:[0..3], 2:[4..7], 3:[0..1], 4:[2..3], 5:[4..5], 6:[6..7]
        var coords = new (float X, float Y, int? P, string? Edge)[]
        {
            (450, 145, null, null),
            (255, 225, 0, "L"),
            (645, 225, 0, "R"),
            (155, 310, 1, "L"),
            (355, 310, 1, "R"),
            (545, 310, 2, "L"),
            (745, 310, 2, "R")
        };

        string[] initLbls = ["[0..7]", "[0..3]", "[4..7]", "[0..1]", "[2..3]", "[4..5]", "[6..7]"];
        var snaps = new List<DcSnapshot>();

        void AddSnap(string title, string detail, (int, int)? bracket, int? split, int[] active, int[] done, string[] lbls)
        {
            var st = new NodeVisState[7];
            for (int i = 0; i < 7; i++)
                st[i] = Array.IndexOf(done, i) >= 0 ? NodeVisState.Path : (Array.IndexOf(active, i) >= 0 ? NodeVisState.Active : NodeVisState.Default);
            snaps.Add(new(title, detail, arr, bracket, split, st, (string[])lbls.Clone()));
        }

        string[] lbls = (string[])initLbls.Clone();
        AddSnap("Divide Root [0..7]", "Split 8-element array at mid = 3 into [0..3] and [4..7]", (0, 7), 3, [0], [], lbls);
        AddSnap("Recurse Left & Right", "Split [0..3] -> [0..1],[2..3] and [4..7] -> [4..5],[6..7]", (0, 3), 1, [1, 2], [], lbls);

        // Base pairs solved
        lbls[3] = "max=14";
        lbls[4] = "max=23";
        AddSnap("Conquer Left Base Pairs", "max(14, 7) = 14 and max(23, 9) = 23", (0, 3), 1, [3, 4], [3, 4], lbls);

        lbls[5] = "max=31";
        lbls[6] = "max=27";
        AddSnap("Conquer Right Base Pairs", "max(31, 18) = 31 and max(12, 27) = 27", (4, 7), 5, [5, 6], [3, 4, 5, 6], lbls);

        lbls[1] = "max=23";
        AddSnap("Combine Left Half", "Combine [0..1] and [2..3]: max(14, 23) = 23", (0, 3), 1, [1], [1, 3, 4, 5, 6], lbls);

        lbls[2] = "max=31";
        AddSnap("Combine Right Half", "Combine [4..5] and [6..7]: max(31, 27) = 31", (4, 7), 5, [2], [1, 2, 3, 4, 5, 6], lbls);

        lbls[0] = "max=31";
        AddSnap("Combine Root Result", "Final Combine: max(23, 31) = 31 in O(n) time, O(log n) depth", (0, 7), 3, [0], [0, 1, 2, 3, 4, 5, 6], lbls);

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2400 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Divide-and-Conquer Algorithm", idx, snaps.Count, s.StepTitle, s.Detail);

            var pTop = new SKRect(24, 86, 876, 235);
            var pBot = new SKRect(24, 248, 876, 448);
            RenderHelpers.DrawRoundedPanel(canvas, pTop, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pBot, 10);

            // Remap tree into pBot
            var barStates = new BarCellState[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                if (s.Bracket.HasValue && i >= s.Bracket.Value.L && i <= s.Bracket.Value.R)
                    barStates[i] = arr[i] == 31 && s.NodeStates[0] == NodeVisState.Path ? BarCellState.Sorted : BarCellState.Active;
                else
                    barStates[i] = BarCellState.Default;
            }
            VisualizerPrimitives.DrawBarArray(canvas, pTop, s.Arr, 35, barStates, null, s.Bracket, s.SplitAfter);

            // Shift tree coordinates nicely into pBot (248..448)
            var tNodes = new List<TreeNodeVis>(7);
            float[] ys = [285f, 342f, 405f];
            int[] yLvl = [0, 1, 1, 2, 2, 2, 2];
            for (int i = 0; i < 7; i++)
            {
                tNodes.Add(new TreeNodeVis(coords[i].X, ys[yLvl[i]], s.NodeLabels[i], null, s.NodeStates[i], coords[i].P, coords[i].Edge));
            }
            VisualizerPrimitives.DrawTree(canvas, pBot, tNodes, 22f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Active Divide/Combine"),
                (RenderHelpers.Emerald, "Solved Subproblem"),
                (RenderHelpers.Amber, "Active Array Bracket")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 4. greedy-algorithm: Activity Selection sorted by earliest finish time
    // -------------------------------------------------------------------------
    private sealed record Activity(string Name, int Start, int Finish);
    private sealed record GreedySnapshot(string StepTitle, string Detail, int CursorIdx, int LastFinish, int[] Status);

    private static void GenerateGreedyAlgorithm(string outputPath)
    {
        // Sorted by earliest finish time
        Activity[] acts =
        [
            new("A1 [1,4)", 1, 4),
            new("A2 [3,5)", 3, 5),
            new("A3 [0,6)", 0, 6),
            new("A4 [5,7)", 5, 7),
            new("A5 [3,9)", 3, 9),
            new("A6 [6,10)", 6, 10),
            new("A7 [8,11)", 8, 11)
        ];

        // Status: 0=pending, 1=selected, 2=rejected
        int[] status = new int[acts.Length];
        int lastFin = 0;
        var snaps = new List<GreedySnapshot>();
        snaps.Add(new("Sort by Earliest Finish", "Sort activities by f_i ascending; initialize lastFinish = 0", -1, 0, (int[])status.Clone()));

        for (int i = 0; i < acts.Length; i++)
        {
            if (acts[i].Start >= lastFin)
            {
                status[i] = 1;
                lastFin = acts[i].Finish;
                snaps.Add(new($"Select {acts[i].Name}", $"Start {acts[i].Start} >= lastFinish -> Commit! New lastFinish = {lastFin}", i, lastFin, (int[])status.Clone()));
            }
            else
            {
                status[i] = 2;
                snaps.Add(new($"Reject {acts[i].Name}", $"Start {acts[i].Start} < lastFinish ({lastFin}) -> Overlaps, discard", i, lastFin, (int[])status.Clone()));
            }
        }

        int totalPicked = status.Count(s => s == 1);
        snaps.Add(new("Maximum Compatible Set", $"Selected {totalPicked} non-overlapping activities: A1 -> A4 -> A7", -1, lastFin, (int[])status.Clone()));

        string[] rowLabels = acts.Select(a => a.Name).ToArray();
        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Greedy Activity Selection", idx, snaps.Count, s.StepTitle, s.Detail);

            var pLeft = new SKRect(24, 90, 620, 444);
            var pRight = new SKRect(636, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Activities Sorted by Finish Time", $"lastFinish = {s.LastFinish}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Greedy State", $"{s.Status.Count(x => x == 1)} selected", RenderHelpers.Emerald);

            var blocks = new List<(int Row, int Start, int End, string Label, SKColor Color)>();
            for (int i = 0; i < acts.Length; i++)
            {
                SKColor col = s.Status[i] == 1
                    ? RenderHelpers.Emerald
                    : s.Status[i] == 2
                        ? RenderHelpers.Rose.WithAlpha(165)
                        : (i == s.CursorIdx ? RenderHelpers.Cyan : RenderHelpers.NodeDefault);
                string tag = s.Status[i] == 1 ? "PICK" : (s.Status[i] == 2 ? "SKIP" : $"{acts[i].Start}..{acts[i].Finish}");
                blocks.Add((i, acts[i].Start, acts[i].Finish, tag, col));
            }
            VisualizerPrimitives.DrawGanttRows(canvas, pLeft, rowLabels, 12, s.LastFinish, blocks);

            var chosenNames = Enumerable.Range(0, acts.Length).Where(i => s.Status[i] == 1).Select(i => $"A{i + 1}").ToArray();
            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 140f,
            [
                ("Criterion", "Min finish time f_i", RenderHelpers.Cyan),
                ("lastFinish", s.LastFinish.ToString(), RenderHelpers.Amber),
                ("Checking", s.CursorIdx >= 0 ? acts[s.CursorIdx].Name : "Done", null),
                ("Chosen", chosenNames.Length > 0 ? string.Join(" -> ", chosenNames) : "-", RenderHelpers.Emerald),
                ("Complexity", "O(n log n) sort + O(n)", RenderHelpers.TextMuted)
            ], 28f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "Selected (Compatible)"),
                (RenderHelpers.Rose, "Rejected (Overlap)"),
                (RenderHelpers.Rose, "Red Line = lastFinish")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 5. recursion: Call stack push/unwind for factorial(5)
    // -------------------------------------------------------------------------
    private sealed record RecFrame(int N, string Pending, string? ReturnVal);
    private sealed record RecSnapshot(string StepTitle, string Detail, RecFrame[] Stack, bool Unwinding);

    private static void GenerateRecursion(string outputPath)
    {
        var snaps = new List<RecSnapshot>();
        var stack = new List<RecFrame>();

        void RunFact(int n)
        {
            stack.Add(new(n, n == 1 ? "base case" : $"{n} * fact({n - 1})", null));
            snaps.Add(new($"Push fact({n})", n == 1 ? "Base case n == 1 reached! Return 1" : $"Call fact({n}) pushed onto call stack; waiting for fact({n - 1})", [.. stack], false));
            if (n == 1)
            {
                stack[^1] = stack[^1] with { ReturnVal = "1" };
                return;
            }
            RunFact(n - 1);
            int sub = Enumerable.Range(1, n - 1).Aggregate(1, (a, b) => a * b);
            int res = n * sub;
            stack[^1] = stack[^1] with { ReturnVal = $"{n} * {sub} = {res}" };
            snaps.Add(new($"Unwind fact({n})", $"fact({n - 1}) returned {sub} -> fact({n}) computes {n} * {sub} = {res}", [.. stack], true));
            stack.RemoveAt(stack.Count - 1);
        }

        RunFact(5);
        snaps.Add(new("Recursion Complete", "All stack frames unwound -> fact(5) = 120 returned to caller", [new(5, "completed", "120")], true));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1050), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Recursion (Call Stack: fact(5))", idx, snaps.Count, s.StepTitle, s.Detail);

            var pLeft = new SKRect(24, 90, 500, 444);
            var pRight = new SKRect(516, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Call Stack (LIFO Frames)", $"Depth = {s.Stack.Length}", s.Unwinding ? RenderHelpers.Emerald : RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Execution Tree & State", s.Unwinding ? "UNWIND" : "PUSH", s.Unwinding ? RenderHelpers.Emerald : RenderHelpers.Amber);

            using var frameFont = new SKFont(bold, 13f);
            using var subFont = new SKFont(reg, 12f);

            // Draw stack bottom-up inside pLeft
            float boxW = pLeft.Width - 40f;
            float boxH = 48f;
            float gap = 10f;
            for (int i = 0; i < s.Stack.Length; i++)
            {
                float y = pLeft.Bottom - 20f - (i + 1) * boxH - i * gap;
                var rect = new SKRect(pLeft.Left + 20f, y, pLeft.Left + 20f + boxW, y + boxH);
                bool isTop = i == s.Stack.Length - 1;
                SKColor fill = isTop
                    ? (s.Stack[i].ReturnVal is not null ? SKColor.Parse("#064E3B") : SKColor.Parse("#164E63"))
                    : DarkSurface;
                SKColor border = isTop
                    ? (s.Stack[i].ReturnVal is not null ? RenderHelpers.Emerald : RenderHelpers.Cyan)
                    : RenderHelpers.PanelBorder;
                DrawBox(canvas, rect, fill, border, 7f, isTop ? 2.2f : 1.4f);

                var fr = s.Stack[i];
                string rightText = fr.ReturnVal is not null ? $"ret: {fr.ReturnVal}" : fr.Pending;
                DrawLeftText(canvas, $"fact({fr.N})", rect.Left + 14f, rect.MidY + 5f, frameFont, RenderHelpers.TextPrimary, 130f);
                DrawLeftText(canvas, rightText, rect.Left + 150f, rect.MidY + 5f, subFont, fr.ReturnVal is not null ? RenderHelpers.Emerald : RenderHelpers.Amber, boxW - 165f);
            }

            // Draw linear call chain on right
            var nodes = new List<GraphNode>();
            var edges = new List<GraphEdge>();
            for (int k = 5; k >= 1; k--)
            {
                int pos = 5 - k;
                float ny = 152f + pos * 56f;
                var inStack = s.Stack.FirstOrDefault(f => f.N == k);
                var st = inStack is null
                    ? (s.Unwinding ? NodeVisState.Visited : NodeVisState.Default)
                    : (inStack.ReturnVal is not null ? NodeVisState.Path : (pos == s.Stack.Length - 1 ? NodeVisState.Active : NodeVisState.Queued));
                string? sub = inStack?.ReturnVal is not null ? $"={inStack.ReturnVal}" : null;
                nodes.Add(new($"f{k}", 696f, ny, $"f({k})", sub, st));
                if (pos > 0)
                    edges.Add(new(pos - 1, pos, s.Unwinding ? "ret" : "call", st == NodeVisState.Active ? EdgeVisState.Active : EdgeVisState.Default, !s.Unwinding));
            }
            VisualizerPrimitives.DrawGraph(canvas, pRight, nodes, edges, 20f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Active Frame (Push)"),
                (RenderHelpers.Amber, "Waiting on Subcall"),
                (RenderHelpers.Emerald, "Returning / Unwound")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 6. lazy-evaluation: Thunk graph demanding take(3, map(x*x, filter(even, [1..])))
    // -------------------------------------------------------------------------
    private sealed record LazySnapshot(
        string StepTitle,
        string Detail,
        int StreamHead,
        string FilterAction,
        string MapAction,
        int[] Emitted,
        int ThunksForced,
        int ActiveStage);

    private static void GenerateLazyEvaluation(string outputPath)
    {
        // Demand-driven evaluation of take(3, map(x -> x*x, filter(even, nats(1))))
        var snaps = new List<LazySnapshot>();
        var emitted = new List<int>();
        int forced = 0;

        snaps.Add(new("Suspended Thunk Pipeline", "No elements computed yet; thunks sit dormant until take(3) demands head", 1, "THUNK", "THUNK", [], 0, -1));

        for (int n = 1; emitted.Count < 3; n++)
        {
            forced++;
            bool isEven = n % 2 == 0;
            if (!isEven)
            {
                snaps.Add(new($"Demand Pull -> n={n} (Odd)", $"take(3) pulls filter -> forces nats({n}); {n} is odd -> skipped", n, $"{n} odd (skip)", "THUNK", [.. emitted], forced, 1));
            }
            else
            {
                int sq = n * n;
                emitted.Add(sq);
                snaps.Add(new($"Demand Pull -> n={n} -> {sq}", $"nats({n}) -> filter({n} even!) -> map({n}^2={sq}) -> emitted!", n, $"{n} even!", $"{n}->{sq}", [.. emitted], forced, 2));
            }
        }

        snaps.Add(new("Demand Satisfied (3 Items)", "take(3) stops pulling! nats(7..inf) stays unevaluated in O(1) space", 7, "SUSPENDED", "SUSPENDED", [.. emitted], forced, 3));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Lazy Evaluation (Demand-Driven Thunks)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pFlow = new SKRect(24, 90, 876, 265);
            var pOut = new SKRect(24, 280, 560, 444);
            var pStats = new SKRect(576, 280, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pFlow, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pOut, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pStats, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pFlow, "Thunk Dependency Graph (Pull Direction: Right -> Left)", $"Forced = {s.ThunksForced}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pOut, "Materialized Output Buffer", $"take({s.Emitted.Length}/3)", RenderHelpers.Emerald);
            VisualizerPrimitives.DrawPanelTitle(canvas, pStats, "Evaluation Metrics", "Call-by-Need", RenderHelpers.Amber);

            VisualizerPrimitives.DrawPipelineFlow(canvas, pFlow,
            [
                ($"nats({s.StreamHead}..)", s.ActiveStage == 3 ? "THUNK (paused)" : $"head = {s.StreamHead}", s.ActiveStage == 0, s.ThunksForced > 0),
                ("filter(even)", s.FilterAction, s.ActiveStage == 1, s.Emitted.Length > 0),
                ("map(x -> x^2)", s.MapAction, s.ActiveStage == 2, s.Emitted.Length > 0),
                ("take(3)", $"[{string.Join(", ", s.Emitted)}]", s.ActiveStage == 3, s.Emitted.Length == 3)
            ]);

            var outLabels = new string[3];
            var outFills = new SKColor[3];
            for (int i = 0; i < 3; i++)
            {
                if (i < s.Emitted.Length)
                {
                    outLabels[i] = s.Emitted[i].ToString();
                    outFills[i] = RenderHelpers.Emerald;
                }
                else
                {
                    outLabels[i] = "THUNK";
                    outFills[i] = DarkSurface;
                }
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pOut.Left + 24, 338, pOut.Right - 24, 412), outLabels, outFills, ["[0]", "[1]", "[2]"]);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pStats, 330f,
            [
                ("Thunks Forced", $"{s.ThunksForced} / inf", RenderHelpers.Cyan),
                ("Suspended Tail", $"[{s.StreamHead}..inf)", RenderHelpers.Amber),
                ("Eager Cost", "Infinite loop!", RenderHelpers.Rose),
                ("Lazy Cost", "6 pulls total", RenderHelpers.Emerald)
            ], 25f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Active Demand"),
                (RenderHelpers.Emerald, "Forced & Memoized"),
                (RenderHelpers.Amber, "Suspended Thunk")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 7. streaming-algorithm: Misra-Gries heavy hitters (k=3, max 2 counters)
    // -------------------------------------------------------------------------
    private sealed record StreamSnapshot(
        string StepTitle,
        string Detail,
        int ProcessedCount,
        Dictionary<string, int> Counters,
        string ActionNote);

    private static void GenerateStreamingAlgorithm(string outputPath)
    {
        string[] stream = ["A", "B", "A", "C", "A", "D", "A", "B", "A", "E", "A", "A"];
        var counters = new Dictionary<string, int>();
        const int maxSlots = 2; // k=3 -> k-1=2 counters
        var snaps = new List<StreamSnapshot>();

        Dictionary<string, int> CloneC() => new(counters);

        snaps.Add(new("Empty O(1) Sketch (k=3)", "Stream has 12 items; Misra-Gries keeps only k-1 = 2 counters", 0, CloneC(), "Ready"));

        for (int i = 0; i < stream.Length; i++)
        {
            string sym = stream[i];
            string note;
            if (counters.ContainsKey(sym))
            {
                counters[sym]++;
                note = $"'{sym}' in table -> increment count";
            }
            else if (counters.Count < maxSlots)
            {
                counters[sym] = 1;
                note = $"Free slot -> insert '{sym}:1'";
            }
            else
            {
                var keys = counters.Keys.ToList();
                foreach (var k in keys)
                {
                    counters[k]--;
                    if (counters[k] == 0) counters.Remove(k);
                }
                note = $"Table full on '{sym}' -> decrement all counters by 1";
            }

            if (i is 0 or 1 or 3 or 5 or 7 or 9 or 11)
            {
                snaps.Add(new($"Read Item #{i + 1} ('{sym}')", note, i + 1, CloneC(), note));
            }
        }

        snaps.Add(new("Heavy Hitter Identified", "Stream ends: 'A' survives with count 3 (true freq 7/12 > 1/3) in O(1) RAM", stream.Length, CloneC(), "Candidate: A"));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1100), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Streaming Algorithm (Misra-Gries k=3)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pTop = new SKRect(24, 90, 876, 225);
            var pLeft = new SKRect(24, 240, 520, 444);
            var pRight = new SKRect(536, 240, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pTop, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pTop, "Unbounded Data Stream (One-Pass Scan)", $"{s.ProcessedCount}/{stream.Length} seen", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "O(k) Summary Counters (Max 2 Slots)", $"Used {s.Counters.Count}/2", RenderHelpers.Emerald);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Space Comparison", "Sublinear RAM", RenderHelpers.Amber);

            var sFills = new SKColor[stream.Length];
            var sTags = new string?[stream.Length];
            for (int i = 0; i < stream.Length; i++)
            {
                if (i == s.ProcessedCount - 1)
                {
                    sFills[i] = RenderHelpers.Cyan;
                    sTags[i] = "CUR";
                }
                else if (i < s.ProcessedCount)
                {
                    sFills[i] = SKColor.Parse("#064E3B");
                }
                else
                {
                    sFills[i] = DarkSurface;
                }
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pTop.Left + 16, 132, pTop.Right - 16, 212), stream, sFills, sTags);

            // Counter slots
            var kvList = s.Counters.ToList();
            var cLabels = new string[2];
            var cFills = new SKColor[2];
            for (int slot = 0; slot < 2; slot++)
            {
                if (slot < kvList.Count)
                {
                    cLabels[slot] = $"{kvList[slot].Key} : {kvList[slot].Value}";
                    cFills[slot] = kvList[slot].Key == "A" ? RenderHelpers.Emerald : RenderHelpers.Amber;
                }
                else
                {
                    cLabels[slot] = "[empty]";
                    cFills[slot] = DarkSurface;
                }
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pLeft.Left + 24, 290, pLeft.Right - 24, 370), cLabels, cFills, ["Slot 0", "Slot 1"]);
            VisualizerPrimitives.DrawKeyValueLines(canvas, pLeft, 398f, [("Update", s.ActionNote, RenderHelpers.Cyan)]);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 295f,
            [
                ("Exact Dict", "O(U) distinct keys (5+)", RenderHelpers.Rose),
                ("Misra-Gries", "O(k) = 2 counters only!", RenderHelpers.Emerald),
                ("Guarantee", "Any freq > N/k survives", RenderHelpers.Cyan),
                ("Survivor", kvList.Count > 0 ? string.Join(", ", kvList.Select(kv => $"{kv.Key}({kv.Value})")) : "None", RenderHelpers.Amber)
            ], 27f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Current Stream Item"),
                (RenderHelpers.Emerald, "Heavy Hitter Counter"),
                (RenderHelpers.Amber, "Secondary Slot")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 8. las-vegas-algorithm: Randomized Quicksort - random runtime, always exact
    // -------------------------------------------------------------------------
    private sealed record LasVegasSnapshot(
        string StepTitle,
        string Detail,
        int TrialNum,
        int[] Values,
        BarCellState[] States,
        int CompsRun1,
        int CompsRun2);

    private static void GenerateLasVegasAlgorithm(string outputPath)
    {
        int[] baseArr = [42, 17, 63, 8, 55, 29, 71, 14];
        var snaps = new List<LasVegasSnapshot>();

        BarCellState[] AllDefault(int n) => Enumerable.Repeat(BarCellState.Default, n).ToArray();

        // Trial 1: Unlucky pivot choices (8 -> 71 -> 14...) taking 21 comparisons
        int[] a1 = (int[])baseArr.Clone();
        var s0 = AllDefault(a1.Length);
        snaps.Add(new("Trial 1: Unlucky Pivot 8", "Las Vegas picks random pivot 8 (minimum) -> skewed 0 | 7 split!", 1, (int[])a1.Clone(), s0, 0, 0));

        // Partition around 8 -> [8, 17, 63, 42, 55, 29, 71, 14]
        a1 = [8, 17, 63, 42, 55, 29, 71, 14];
        var s1 = AllDefault(a1.Length);
        s1[0] = BarCellState.Sorted;
        snaps.Add(new("Trial 1: Skewed Partition (7 comps)", "Pivot 8 only shrinks problem by 1; next random pivot = 71 (max!)", 1, (int[])a1.Clone(), s1, 7, 0));

        a1 = [8, 17, 63, 42, 55, 29, 14, 71];
        var s2 = AllDefault(a1.Length);
        s2[0] = BarCellState.Sorted;
        s2[7] = BarCellState.Sorted;
        snaps.Add(new("Trial 1: Slow Finish (21 comps)", "More steps, yet output is 100% exact: [8,14,17,29,42,55,63,71]", 1, [8, 14, 17, 29, 42, 55, 63, 71], Enumerable.Repeat(BarCellState.Sorted, 8).ToArray(), 21, 0));

        // Trial 2: Lucky pivot choices (42 -> 17 & 55) taking 13 comparisons
        int[] a2 = (int[])baseArr.Clone();
        var s3 = AllDefault(a2.Length);
        s3[0] = BarCellState.Pivot;
        snaps.Add(new("Trial 2: Lucky Pivot 42", "Re-run Las Vegas on same input; random pivot 42 is near median!", 2, (int[])a2.Clone(), s3, 21, 0));

        a2 = [14, 17, 29, 8, 42, 55, 71, 63];
        var s4 = AllDefault(a2.Length);
        s4[4] = BarCellState.Sorted;
        for (int i = 0; i < 4; i++) s4[i] = BarCellState.Active;
        for (int i = 5; i < 8; i++) s4[i] = BarCellState.Compare;
        snaps.Add(new("Trial 2: Balanced Split (7 comps)", "Balanced 4 | 3 split! Recurse both sides concurrently", 2, (int[])a2.Clone(), s4, 21, 7));

        a2 = [8, 14, 17, 29, 42, 55, 63, 71];
        snaps.Add(new("Trial 2: Fast Exact Output (13 comps)", "Runtime varies (21 vs 13 comps), correctness is ALWAYS guaranteed!", 2, a2, Enumerable.Repeat(BarCellState.Sorted, 8).ToArray(), 21, 13));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Las Vegas Algorithm (Randomized Quicksort)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pLeft = new SKRect(24, 90, 586, 444);
            var pRight = new SKRect(602, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, $"Trial #{s.TrialNum} Array State", s.TrialNum == 1 ? "Bad Pivots" : "Good Pivots", s.TrialNum == 1 ? RenderHelpers.Amber : RenderHelpers.Emerald);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Guarantee vs Runtime", "Always Exact", RenderHelpers.Cyan);

            VisualizerPrimitives.DrawBarArray(canvas, pLeft, s.Values, 75, s.States);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 140f,
            [
                ("Correctness", "100% Deterministic", RenderHelpers.Emerald),
                ("Runtime", "Random variable T(n)", RenderHelpers.Amber),
                ("Trial 1 Comps", s.CompsRun1 > 0 ? $"{s.CompsRun1} (skewed)" : "running...", RenderHelpers.Rose),
                ("Trial 2 Comps", s.CompsRun2 > 0 ? $"{s.CompsRun2} (balanced)" : "pending", RenderHelpers.Cyan),
                ("Monte Carlo", "Fixed time, may err", RenderHelpers.TextMuted),
                ("Las Vegas", "May vary time, 0 err", RenderHelpers.Emerald)
            ], 28f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Chosen Pivot"),
                (RenderHelpers.Amber, "Left Partition"),
                (VisualizerPrimitives.Violet, "Right Partition"),
                (RenderHelpers.Emerald, "Exact Sorted")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 9. dichotomy: Binary domain partitioning on monotonic predicate x^2 >= 50
    // -------------------------------------------------------------------------
    private sealed record DichotomySnapshot(
        string StepTitle,
        string Detail,
        int Lo,
        int Hi,
        int? Mid,
        bool? MidPred,
        int? Found);

    private static void GenerateDichotomy(string outputPath)
    {
        const int n = 16; // 0..15; x^2 >= 50 is True for x >= 8
        var snaps = new List<DichotomySnapshot>();
        int lo = 0, hi = n - 1;

        snaps.Add(new("Monotonic Predicate P(x): x^2 >= 50", "Domain [0..15] splits cleanly into False prefix and True suffix", lo, hi, null, null, null));

        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            bool p = mid * mid >= 50;
            snaps.Add(new($"Test Midpoint x = {mid}", $"P({mid}): {mid}^2 = {mid * mid} >= 50 is {(p ? "TRUE -> keep [lo, mid]" : "FALSE -> keep [mid+1, hi]")}", lo, hi, mid, p, null));
            if (p)
                hi = mid;
            else
                lo = mid + 1;
        }

        snaps.Add(new($"Dichotomy Converged: x = {lo}", $"First True boundary found at x = {lo} ({lo}^2 = {lo * lo} >= 50) in 4 probes", lo, hi, lo, true, lo));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Dichotomy (Binary Domain Partitioning)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pTop = new SKRect(24, 90, 876, 285);
            var pBot = new SKRect(24, 300, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pTop, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pBot, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pTop, "Predicate Domain x in [0..15] (F...F | T...T)", $"Active: [{s.Lo}..{s.Hi}]", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pBot, "Halving Log", s.Found.HasValue ? $"Boundary = {s.Found}" : $"Size = {s.Hi - s.Lo + 1}", RenderHelpers.Emerald);

            var labels = new string[n];
            var fills = new SKColor[n];
            var topTags = new string?[n];
            var botTags = new string?[n];
            for (int x = 0; x < n; x++)
            {
                bool p = x * x >= 50;
                labels[x] = x.ToString();
                botTags[x] = p ? "T" : "F";
                if (x == s.Found)
                {
                    fills[x] = RenderHelpers.Emerald;
                    topTags[x] = "ANS";
                }
                else if (x == s.Mid)
                {
                    fills[x] = RenderHelpers.Cyan;
                    topTags[x] = "mid";
                }
                else if (x < s.Lo || x > s.Hi)
                {
                    fills[x] = DarkSurface;
                }
                else
                {
                    fills[x] = p ? SKColor.Parse("#065F46") : SKColor.Parse("#7F1D1D");
                }
                if (x == s.Lo && topTags[x] is null) topTags[x] = "lo";
                if (x == s.Hi && topTags[x] is null) topTags[x] = "hi";
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pTop.Left + 16, 145, pTop.Right - 16, 255), labels, fills, topTags, botTags);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pBot, 345f,
            [
                ("Rule", "Discard half on every predicate probe (log2 N steps)", RenderHelpers.Cyan),
                ("Current Interval", $"[{s.Lo}..{s.Hi}] (width = {s.Hi - s.Lo + 1})", RenderHelpers.Amber),
                ("Probe Result", s.Mid.HasValue ? $"x={s.Mid}, x^2={s.Mid.Value * s.Mid.Value} -> {s.MidPred}" : "Initializing", RenderHelpers.Emerald)
            ], 26f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (SKColor.Parse("#7F1D1D"), "False Half"),
                (SKColor.Parse("#065F46"), "True Half"),
                (RenderHelpers.Cyan, "Midpoint Probe"),
                (RenderHelpers.Emerald, "Found Boundary")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 10. combinatorial-explosion: Growth curves n log n vs n^2 vs 2^n vs n!
    // -------------------------------------------------------------------------
    private static void GenerateCombinatorialExplosion(string outputPath)
    {
        int[] nSteps = [2, 3, 4, 5, 6, 7, 8, 9];
        double Fact(int k) { double r = 1; for (int i = 2; i <= k; i++) r *= i; return r; }

        var steps = nSteps.Select((curN, idx) => ((idx == nSteps.Length - 1 ? 2500 : 1000), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            double fNlogN = curN * Math.Log2(curN);
            double fPow2 = Math.Pow(2, curN);
            double fFact = Fact(curN);
            string detail = $"At n={curN}: n*log2(n)={fNlogN:0.#}, 2^n={fPow2:0}, n!={fFact:0}";
            VisualizerPrimitives.DrawTitleHeader(canvas, "Combinatorial Explosion", idx, nSteps.Length, $"Scale Input n = {curN}", detail);

            var pLeft = new SKRect(24, 90, 565, 444);
            var pRight = new SKRect(581, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Log10(Operations) vs Input Size n", "10^6 = 1M ops", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, $"Exact Counts at n = {curN}", "Growth Gap", RenderHelpers.Rose);

            var vp = new PlotViewport(new SKRect(pLeft.Left + 46, 134, pLeft.Right - 20, 412), 1, 9.5, 0, 6.2);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "n", "log10(ops)", false);

            List<(double X, double Y)> MakePts(Func<int, double> fn) =>
                Enumerable.Range(1, curN).Select(x => ((double)x, Math.Log10(Math.Max(1.0, fn(x))))).ToList();

            var ptsNlogN = MakePts(x => Math.Max(1.0, x * Math.Log2(x)));
            var ptsN2 = MakePts(x => x * x);
            var pts2N = MakePts(x => Math.Pow(2, x));
            var ptsFact = MakePts(Fact);

            VisualizerPrimitives.DrawCurve(canvas, vp, ptsNlogN, RenderHelpers.Emerald, 2.8f);
            VisualizerPrimitives.DrawCurve(canvas, vp, ptsN2, RenderHelpers.Cyan, 2.8f);
            VisualizerPrimitives.DrawCurve(canvas, vp, pts2N, RenderHelpers.Amber, 2.8f);
            VisualizerPrimitives.DrawCurve(canvas, vp, ptsFact, RenderHelpers.Rose, 3.0f);

            VisualizerPrimitives.DrawScatterPoints(canvas, vp,
            [
                (curN, Math.Log10(Math.Max(1.0, fNlogN)), RenderHelpers.Emerald, 5f, "n log n"),
                (curN, Math.Log10(curN * (double)curN), RenderHelpers.Cyan, 5f, "n^2"),
                (curN, Math.Log10(fPow2), RenderHelpers.Amber, 5f, "2^n"),
                (curN, Math.Log10(fFact), RenderHelpers.Rose, 5.5f, "n!")
            ]);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 145f,
            [
                ("O(n log n)", $"{fNlogN:0.#} ops", RenderHelpers.Emerald),
                ("O(n^2)", $"{curN * curN} ops", RenderHelpers.Cyan),
                ("O(2^n)", $"{fPow2:0} states", RenderHelpers.Amber),
                ("O(n!)", $"{fFact:0} perms", RenderHelpers.Rose),
                ("Ratio n!/n^2", $"{(fFact / (curN * curN)):0.#}x larger", RenderHelpers.TextPrimary),
                ("Takeaway", curN >= 8 ? "Exhaustive search breaks!" : "Scaling rapidly...", curN >= 8 ? RenderHelpers.Rose : RenderHelpers.TextMuted)
            ], 30f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "O(n log n)"),
                (RenderHelpers.Cyan, "O(n^2)"),
                (RenderHelpers.Amber, "O(2^n)"),
                (RenderHelpers.Rose, "O(n!)")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 11. pseudocode: Step-by-step execution trace with PC & loop invariant
    // -------------------------------------------------------------------------
    private sealed record PseudoSnapshot(
        string StepTitle,
        string Detail,
        int PcLine,
        int IVal,
        int MaxVal,
        int MaxIdx,
        int? CompareIdx);

    private static void GeneratePseudocode(string outputPath)
    {
        int[] arr = [12, 35, 19, 44, 28];
        string[] codeLines =
        [
            "1: maxVal <- A[0]; idx <- 0",
            "2: for i <- 1 to n - 1 do",
            "3:   if A[i] > maxVal then",
            "4:     maxVal <- A[i]; idx <- i",
            "5: return idx, maxVal"
        ];

        var snaps = new List<PseudoSnapshot>();
        int maxVal = arr[0], maxIdx = 0;
        snaps.Add(new("Init State (Line 1)", "Set maxVal <- A[0]=12, idx <- 0; invariant holds for A[0..0]", 0, 0, maxVal, maxIdx, 0));

        for (int i = 1; i < arr.Length; i++)
        {
            snaps.Add(new($"Loop Check i={i} (Line 3)", $"Compare A[{i}] ({arr[i]}) > maxVal ({maxVal})?", 2, i, maxVal, maxIdx, i));
            if (arr[i] > maxVal)
            {
                maxVal = arr[i];
                maxIdx = i;
                snaps.Add(new($"Update maxVal (Line 4)", $"True! Update maxVal <- {maxVal}, idx <- {maxIdx}", 3, i, maxVal, maxIdx, i));
            }
        }
        snaps.Add(new("Return Result (Line 5)", $"Loop finished -> return idx={maxIdx}, maxVal={maxVal}", 4, arr.Length, maxVal, maxIdx, null));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1050), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Pseudocode Execution Trace", idx, snaps.Count, s.StepTitle, s.Detail);

            var pCode = new SKRect(24, 90, 480, 444);
            var pState = new SKRect(496, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pCode, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pState, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pCode, "FIND_MAX(A, n)", $"PC = Line {s.PcLine + 1}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pState, "Variables & Array A[]", $"max = {s.MaxVal}", RenderHelpers.Emerald);

            using var codeFont = new SKFont(reg, 13.5f);
            using var codeBold = new SKFont(bold, 13.5f);
            for (int l = 0; l < codeLines.Length; l++)
            {
                float ly = 148f + l * 48f;
                var rowRect = new SKRect(pCode.Left + 14f, ly - 22f, pCode.Right - 14f, ly + 14f);
                bool active = l == s.PcLine;
                DrawBox(canvas, rowRect, active ? SKColor.Parse("#164E63") : DarkSurface, active ? RenderHelpers.Cyan : RenderHelpers.PanelBorder, 6f, active ? 2f : 1f);
                string prefix = active ? ">> " : "   ";
                DrawLeftText(canvas, prefix + codeLines[l], rowRect.Left + 10f, ly, active ? codeBold : codeFont, active ? RenderHelpers.Cyan : RenderHelpers.TextPrimary, rowRect.Width - 20f);
            }

            // Array bars inside top half of pState
            var barStates = new BarCellState[arr.Length];
            var tags = new string?[arr.Length];
            for (int k = 0; k < arr.Length; k++)
            {
                if (k == s.CompareIdx) barStates[k] = BarCellState.Compare;
                else if (k == s.MaxIdx) barStates[k] = BarCellState.Sorted;
                else barStates[k] = BarCellState.Default;

                if (k == s.MaxIdx && k == s.CompareIdx) tags[k] = "max/i";
                else if (k == s.MaxIdx) tags[k] = "idx";
                else if (k == s.CompareIdx) tags[k] = "i";
            }
            VisualizerPrimitives.DrawBarArray(canvas, new SKRect(pState.Left + 10, 125, pState.Right - 10, 325), arr, 50, barStates, tags);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pState, 355f,
            [
                ("Vars", $"i = {s.IVal}, idx = {s.MaxIdx}, maxVal = {s.MaxVal}", RenderHelpers.Cyan),
                ("Invariant", "maxVal == max(A[0..i])", RenderHelpers.Emerald)
            ], 26f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Active Instruction (PC)"),
                (VisualizerPrimitives.Violet, "Compared A[i]"),
                (RenderHelpers.Emerald, "Current Best idx")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 12. dpll-algorithm: CNF unit propagation, conflict, backtrack -> SAT
    // -------------------------------------------------------------------------
    private sealed record DpllSnapshot(
        string StepTitle,
        string Detail,
        int? X1,
        int? X2,
        int? X3, // null=unassigned, 1=True, 0=False
        string[] ClauseStatus,
        string ActionTag,
        bool Conflict,
        bool Sat);

    private static void GenerateDpllAlgorithm(string outputPath)
    {
        // Clauses: C1:(x1 v x2), C2:(~x1 v x3), C3:(~x1 v ~x3), C4:(~x2 v x3)
        static string Eval(int?[] lits)
        {
            if (lits.Any(l => l == 1)) return "SAT";
            int unassigned = lits.Count(l => l is null);
            if (unassigned == 0) return "CONFLICT";
            if (unassigned == 1) return "UNIT";
            return "OPEN";
        }
        static int? Neg(int? v) => v.HasValue ? 1 - v.Value : null;

        DpllSnapshot MakeSnap(string title, string detail, int? x1, int? x2, int? x3, string tag, bool sat = false)
        {
            string[] cs =
            [
                Eval([x1, x2]),
                Eval([Neg(x1), x3]),
                Eval([Neg(x1), Neg(x3)]),
                Eval([Neg(x2), x3])
            ];
            return new(title, detail, x1, x2, x3, cs, tag, cs.Contains("CONFLICT"), sat);
        }

        var snaps = new List<DpllSnapshot>
        {
            MakeSnap("Initial CNF Formula", "4 clauses over {x1, x2, x3}; no unit clauses yet", null, null, null, "Start"),
            MakeSnap("Decide x1 = True", "Branch decision: assign x1 = T -> C2=(x3) & C3=(~x3) become UNIT!", 1, null, null, "Decide x1=T"),
            MakeSnap("Unit Prop x3 = True -> Conflict!", "C2 forces x3 = T, which falsifies C3 (~x1 v ~x3) -> CONFLICT!", 1, null, 1, "CONFLICT!"),
            MakeSnap("Backtrack & Flip x1 = False", "Undo x3, flip x1 = F -> C1 (x1 v x2) becomes UNIT (x2)", 0, null, null, "Backtrack"),
            MakeSnap("Unit Propagate x2 = True", "C1 forces x2 = T -> C4 (~x2 v x3) becomes UNIT (x3)", 0, 1, null, "Unit x2=T"),
            MakeSnap("Unit Propagate x3 = True -> SAT!", "C4 forces x3 = T -> all 4 clauses SAT! Model: {F, T, T}", 0, 1, 1, "SAT", true)
        };

        string[] clauseText = ["C1: (x1 v x2)", "C2: (~x1 v x3)", "C3: (~x1 v ~x3)", "C4: (~x2 v x3)"];

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1250), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "DPLL SAT Solver", idx, snaps.Count, s.StepTitle, s.Detail);

            var pLeft = new SKRect(24, 90, 500, 444);
            var pRight = new SKRect(516, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "CNF Clause Database", s.ActionTag, s.Conflict ? RenderHelpers.Rose : (s.Sat ? RenderHelpers.Emerald : RenderHelpers.Cyan));
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Assignment & Search Tree", s.Sat ? "SAT" : (s.Conflict ? "BACKTRACK" : "SEARCH"), s.Sat ? RenderHelpers.Emerald : RenderHelpers.Amber);

            // Variable strip
            string FmtVar(string nm, int? v) => v.HasValue ? $"{nm}={(v.Value == 1 ? "T" : "F")}" : $"{nm}=?";
            SKColor ColVar(int? v) => !v.HasValue ? DarkSurface : (s.Conflict ? RenderHelpers.Amber : RenderHelpers.Emerald);
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pLeft.Left + 18, 134, pLeft.Right - 18, 198),
                [FmtVar("x1", s.X1), FmtVar("x2", s.X2), FmtVar("x3", s.X3)],
                [ColVar(s.X1), ColVar(s.X2), ColVar(s.X3)]);

            // Clause rows
            using var cFont = new SKFont(bold, 13f);
            for (int c = 0; c < 4; c++)
            {
                float cy = 225f + c * 50f;
                var box = new SKRect(pLeft.Left + 18f, cy, pLeft.Right - 18f, cy + 40f);
                string st = s.ClauseStatus[c];
                SKColor bdr = st switch
                {
                    "SAT" => RenderHelpers.Emerald,
                    "UNIT" => RenderHelpers.Amber,
                    "CONFLICT" => RenderHelpers.Rose,
                    _ => RenderHelpers.PanelBorder
                };
                SKColor bg = st == "CONFLICT" ? SKColor.Parse("#4C0519") : (st == "SAT" ? SKColor.Parse("#064E3B") : DarkSurface);
                DrawBox(canvas, box, bg, bdr, 6f, 1.8f);
                DrawLeftText(canvas, clauseText[c], box.Left + 14f, box.MidY + 5f, cFont, RenderHelpers.TextPrimary, 240f);
                DrawCenteredText(canvas, st, box.Right - 52f, box.MidY + 5f, cFont, bdr, 90f);
            }

            // Decision tree on right
            var tree = new List<TreeNodeVis>
            {
                new(696, 155, "root", null, NodeVisState.Visited),
                new(606, 238, "x1=T", s.X1 == 1 ? "cur" : "x", s.X1 == 1 ? (s.Conflict ? NodeVisState.Rejected : NodeVisState.Active) : (s.X1 == 0 ? NodeVisState.Rejected : NodeVisState.Default), 0, "T"),
                new(786, 238, "x1=F", s.X1 == 0 ? "unit" : null, s.X1 == 0 ? NodeVisState.Path : NodeVisState.Default, 0, "F"),
                new(606, 326, "x3=T", "CONF", s.X1 == 1 && s.X3 == 1 ? NodeVisState.Rejected : NodeVisState.Default, 1, "unit"),
                new(786, 326, "x2=T", "x3=T", s.Sat ? NodeVisState.Path : (s.X1 == 0 && s.X2 == 1 ? NodeVisState.Active : NodeVisState.Default), 2, "unit")
            };
            VisualizerPrimitives.DrawTree(canvas, pRight, tree, 22f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Amber, "Unit Clause"),
                (RenderHelpers.Rose, "Conflict / Backtrack"),
                (RenderHelpers.Emerald, "Satisfied / Model")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 13. conflict-driven-clause-learning: Implication graph, 1-UIP cut & backjump
    // -------------------------------------------------------------------------
    private sealed record CdclSnapshot(
        string StepTitle,
        string Detail,
        NodeVisState[] NodeStates,
        EdgeVisState[] EdgeStates,
        string[] LearnedClauses,
        int Level);

    private static void GenerateCdclAlgorithm(string outputPath)
    {
        // Nodes: 0:x1@1, 1:x7@2, 2:x2@3, 3:x3@3, 4:x4@3, 5:CONF
        var snaps = new List<CdclSnapshot>();
        NodeVisState[] S(params NodeVisState[] a) => a;
        EdgeVisState[] E(params EdgeVisState[] a) => a;

        snaps.Add(new("Level 1 & 2 Decisions", "Decide x1=T @ lvl 1, then unrelated x7=F @ lvl 2",
            S(NodeVisState.Active, NodeVisState.Active, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default),
            E(EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Default),
            ["C1:(~x1 v ~x2 v x3)", "C2:(~x3 v x4)", "C3:(~x3 v ~x4)"], 2));

        snaps.Add(new("Level 3 Decision & Unit Prop", "Decide x2=T @ lvl 3 -> C1 forces x3=T @ lvl 3",
            S(NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Active, NodeVisState.Active, NodeVisState.Default, NodeVisState.Default),
            E(EdgeVisState.Active, EdgeVisState.Active, EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Default),
            ["C1:(~x1 v ~x2 v x3)", "C2:(~x3 v x4)", "C3:(~x3 v ~x4)"], 3));

        snaps.Add(new("Implication Conflict!", "C2 forces x4=T @ lvl 3, but C3 (~x3 v ~x4) is falsified -> CONFLICT",
            S(NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Highlight, NodeVisState.Rejected, NodeVisState.Rejected),
            E(EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Rejected, EdgeVisState.Rejected, EdgeVisState.Rejected),
            ["C1:(~x1 v ~x2 v x3)", "C2:(~x3 v x4)", "C3:(~x3 v ~x4)"], 3));

        snaps.Add(new("1-UIP Cut & Clause Learning", "Resolve C2 & C3 -> (~x3); resolve with C1 -> Learn C4: (~x1 v ~x2)",
            S(NodeVisState.Path, NodeVisState.Default, NodeVisState.Path, NodeVisState.Highlight, NodeVisState.Rejected, NodeVisState.Rejected),
            E(EdgeVisState.Path, EdgeVisState.Path, EdgeVisState.Relaxed, EdgeVisState.Relaxed, EdgeVisState.Relaxed),
            ["C1:(~x1 v ~x2 v x3)", "C2:(~x3 v x4)", "C3:(~x3 v ~x4)", "LEARNED C4:(~x1 v ~x2)"], 3));

        snaps.Add(new("Non-Chronological Backjump", "C4 (~x1 v ~x2) has asserting level 1! Backjump 3 -> 1 (skipping lvl 2!)",
            S(NodeVisState.Path, NodeVisState.Default, NodeVisState.Active, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default),
            E(EdgeVisState.Path, EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Default),
            ["C1:(~x1 v ~x2 v x3)", "C2:(~x3 v x4)", "C3:(~x3 v ~x4)", "LEARNED C4:(~x1 v ~x2)"], 1));

        snaps.Add(new("Assert x2 = False @ Level 1", "C4 forces x2 = F at level 1! Conflict avoided, solver continues",
            S(NodeVisState.Path, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default),
            E(EdgeVisState.Path, EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Default, EdgeVisState.Default),
            ["C1:(~x1 v ~x2 v x3)", "C2:(~x3 v x4)", "C3:(~x3 v ~x4)", "C4:(~x1 v ~x2) [UNIT]"], 1));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1250), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Conflict-Driven Clause Learning (CDCL)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pGraph = new SKRect(24, 90, 580, 444);
            var pClauses = new SKRect(596, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pGraph, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pClauses, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pGraph, "Implication Graph", $"Decision Lvl = {s.Level}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pClauses, "Clause DB & Learned Cut", $"{s.LearnedClauses.Length} clauses", RenderHelpers.Amber);

            var nodes = new GraphNode[]
            {
                new("x1", 95, 175, "x1=T", "dec@1", s.NodeStates[0]),
                new("x7", 95, 365, "x7=F", "dec@2", s.NodeStates[1]),
                new("x2", 220, 270, idx >= 5 ? "x2=F" : "x2=T", idx >= 5 ? "C4@1" : "dec@3", s.NodeStates[2]),
                new("x3", 345, 225, "x3=T", "1-UIP", s.NodeStates[3]),
                new("x4", 455, 165, "x4=T", "C2@3", s.NodeStates[4]),
                new("cf", 510, 295, "CONF", "C3!", s.NodeStates[5])
            };
            var edges = new GraphEdge[]
            {
                new(0, 3, "C1", s.EdgeStates[0]),
                new(2, 3, "C1", s.EdgeStates[1]),
                new(3, 4, "C2", s.EdgeStates[2]),
                new(4, 5, "C3", s.EdgeStates[3]),
                new(3, 5, "C3", s.EdgeStates[4], true, 26f)
            };
            VisualizerPrimitives.DrawGraph(canvas, pGraph, nodes, edges, 21f);

            var kv = s.LearnedClauses.Select((c, i) =>
                (i == 3 ? "New" : $"C{i + 1}", c, i == 3 ? (SKColor?)RenderHelpers.Emerald : null)).ToList();
            kv.Add(("Jump", idx >= 4 ? "Lvl 3 -> Lvl 1 (skip 2)" : "Sequential", idx >= 4 ? RenderHelpers.Cyan : RenderHelpers.TextMuted));
            VisualizerPrimitives.DrawKeyValueLines(canvas, pClauses, 145f, kv, 34f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (VisualizerPrimitives.Violet, "1-UIP Cut Node"),
                (RenderHelpers.Rose, "Conflict / Falsified"),
                (RenderHelpers.Emerald, "Learned Clause Reason")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 14. markov-algorithm: Ordered string-rewriting rules (Binary "101" -> Unary "|||||")
    // -------------------------------------------------------------------------
    private sealed record MarkovSnapshot(string StepTitle, string Detail, string Current, int MatchedRule, int MatchPos, int MatchLen, bool Halted);

    private static void GenerateMarkovAlgorithm(string outputPath)
    {
        // Rules: 0: "|0" -> "0||", 1: "1" -> "0|", 2: "0" -> ""
        (string Pat, string Rep)[] rules = [("|0", "0||"), ("1", "0|"), ("0", "")];
        string cur = "101";
        var snaps = new List<MarkovSnapshot>
        {
            new("Initial Input String", "Binary '101' (decimal 5); apply highest-priority matching rule first", cur, -1, -1, 0, false)
        };

        for (int iter = 0; iter < 15; iter++)
        {
            int matched = -1, pos = -1;
            for (int r = 0; r < rules.Length; r++)
            {
                int idx = cur.IndexOf(rules[r].Pat, StringComparison.Ordinal);
                if (idx >= 0)
                {
                    matched = r;
                    pos = idx;
                    break;
                }
            }
            if (matched < 0)
            {
                snaps.Add(new("Normal Form Reached!", $"No rules match '{cur}' -> Halt! Output = 5 tally bars (decimal 5)", cur, -1, -1, 0, true));
                break;
            }
            string pat = rules[matched].Pat;
            string rep = rules[matched].Rep;
            string next = string.Concat(cur.AsSpan(0, pos), rep, cur.AsSpan(pos + pat.Length));
            snaps.Add(new($"Apply R{matched + 1}: '{pat}' -> '{(rep.Length == 0 ? "eps" : rep)}'", $"Match at index {pos} in '{cur}' -> rewrite to '{next}'", cur, matched, pos, pat.Length, false));
            cur = next;
        }

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 950), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Markov Algorithm (String Rewriting)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pRules = new SKRect(24, 90, 340, 444);
            var pTape = new SKRect(356, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pRules, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pTape, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pRules, "Ordered Rewrite Rules", "Top-down", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pTape, "Working String Tape", s.Halted ? "NORMAL FORM" : $"Len = {s.Current.Length}", s.Halted ? RenderHelpers.Emerald : RenderHelpers.Amber);

            using var rFont = new SKFont(bold, 14f);
            for (int r = 0; r < rules.Length; r++)
            {
                float ry = 148f + r * 68f;
                var box = new SKRect(pRules.Left + 16f, ry, pRules.Right - 16f, ry + 50f);
                bool active = r == s.MatchedRule;
                DrawBox(canvas, box, active ? SKColor.Parse("#164E63") : DarkSurface, active ? RenderHelpers.Cyan : RenderHelpers.PanelBorder, 7f, active ? 2.2f : 1.4f);
                string repStr = rules[r].Rep.Length == 0 ? "<empty>" : $"\"{rules[r].Rep}\"";
                DrawLeftText(canvas, $"R{r + 1}: \"{rules[r].Pat}\" -> {repStr}", box.Left + 14f, box.MidY + 5f, rFont, active ? RenderHelpers.Cyan : RenderHelpers.TextPrimary, box.Width - 28f);
            }

            var chars = s.Current.Select(c => c.ToString()).ToArray();
            var fills = new SKColor[chars.Length];
            var tags = new string?[chars.Length];
            for (int i = 0; i < chars.Length; i++)
            {
                bool inMatch = s.MatchPos >= 0 && i >= s.MatchPos && i < s.MatchPos + s.MatchLen;
                fills[i] = s.Halted ? RenderHelpers.Emerald : (inMatch ? RenderHelpers.Amber : RenderHelpers.NodeDefault);
                if (inMatch) tags[i] = "hit";
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pTape.Left + 18, 175, pTape.Right - 18, 265), chars, fills, tags);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pTape, 315f,
            [
                ("Input", "\"101\" (binary 5)", RenderHelpers.TextMuted),
                ("Current", $"\"{s.Current}\"", s.Halted ? RenderHelpers.Emerald : RenderHelpers.Cyan),
                ("Priority", "First matching rule wins; restart scan at R1", RenderHelpers.Amber)
            ], 28f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Matched Priority Rule"),
                (RenderHelpers.Amber, "Matched Substring"),
                (RenderHelpers.Emerald, "Halted Normal Form")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 15. quantum-algorithm: Grover's amplitude amplification on N=8, target |101>
    // -------------------------------------------------------------------------
    private sealed record GroverSnapshot(string StepTitle, string Detail, double[] Amps, double Mean, bool Measured);

    private static void GenerateQuantumAlgorithm(string outputPath)
    {
        const int n = 8;
        const int target = 5; // |101>
        double[] amp = new double[n];
        amp[0] = 1.0;

        var snaps = new List<GroverSnapshot>();
        snaps.Add(new("Initial Register |000>", "8 basis states; all amplitude concentrated on |000> = 1.0", (double[])amp.Clone(), 0.125, false));

        // Hadamard superposition
        double u = 1.0 / Math.Sqrt(n);
        for (int i = 0; i < n; i++) amp[i] = u;
        snaps.Add(new("Hadamard Superposition", $"H^3 |000> sets equal amplitude {u:0.000} (prob 12.5% each)", (double[])amp.Clone(), amp.Average(), false));

        for (int iter = 1; iter <= 2; iter++)
        {
            amp[target] = -amp[target];
            double mean = amp.Average();
            snaps.Add(new($"Iter {iter}: Oracle Phase Flip", $"Oracle flips phase of target |101>: amp[5] = {amp[target]:0.000} (mean = {mean:0.000})", (double[])amp.Clone(), mean, false));

            for (int i = 0; i < n; i++) amp[i] = 2.0 * mean - amp[i];
            double prob = amp[target] * amp[target] * 100.0;
            snaps.Add(new($"Iter {iter}: Diffusion (Inversion)", $"Reflect about mean -> target |101> boosted to amp={amp[target]:0.000} ({prob:0.#}% prob)", (double[])amp.Clone(), amp.Average(), false));
        }

        snaps.Add(new("Quantum Measurement", $"Measure register -> |101> observed with {amp[target] * amp[target] * 100.0:0.#}% probability in O(sqrt N) queries!", (double[])amp.Clone(), amp.Average(), true));

        string[] basis = ["000", "001", "010", "011", "100", "101", "110", "111"];
        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Quantum Algorithm (Grover's Search)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pLeft = new SKRect(24, 90, 585, 444);
            var pRight = new SKRect(601, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Signed Statevector Amplitudes", $"Mean = {s.Mean:0.00}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Target |101> Probability", $"{s.Amps[target] * s.Amps[target] * 100.0:0.#}%", RenderHelpers.Emerald);

            // Signed bar chart inside pLeft
            float zeroY = 305f;
            float maxAmpH = 155f;
            float barW = 46f;
            float gap = 16f;
            float startX = pLeft.Left + 36f;

            using var axisP = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 1.6f, IsAntialias = true };
            canvas.DrawLine(startX - 10, zeroY, pLeft.Right - 24, zeroY, axisP);

            float meanY = zeroY - (float)(s.Mean * maxAmpH);
            using var dashEff = SKPathEffect.CreateDash([5f, 4f], 0);
            using var meanP = new SKPaint { Color = RenderHelpers.Amber, StrokeWidth = 1.8f, IsAntialias = true, PathEffect = dashEff };
            canvas.DrawLine(startX - 10, meanY, pLeft.Right - 24, meanY, meanP);

            using var lblFont = new SKFont(bold, 11f);
            for (int i = 0; i < n; i++)
            {
                float bx = startX + i * (barW + gap);
                float h = (float)(s.Amps[i] * maxAmpH);
                var rect = h >= 0 ? new SKRect(bx, zeroY - h, bx + barW, zeroY) : new SKRect(bx, zeroY, bx + barW, zeroY - h);
                SKColor col = i == target
                    ? (s.Amps[i] < 0 ? RenderHelpers.Rose : RenderHelpers.Emerald)
                    : RenderHelpers.Cyan;
                DrawBox(canvas, rect, col, col, 4f, 1.2f);
                DrawCenteredText(canvas, $"|{basis[i]}>", bx + barW / 2f, 428f, lblFont, i == target ? RenderHelpers.Emerald : RenderHelpers.TextMuted, 54f);
                DrawCenteredText(canvas, $"{s.Amps[i]:0.00}", bx + barW / 2f, h >= 0 ? rect.Top - 6f : rect.Bottom + 13f, lblFont, RenderHelpers.TextPrimary, 54f);
            }

            double tProb = s.Amps[target] * s.Amps[target] * 100.0;
            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 145f,
            [
                ("Search Space", "N = 8 (3 qubits)", null),
                ("Target State", "|101>", RenderHelpers.Emerald),
                ("Amp[101]", $"{s.Amps[target]:0.000}", s.Amps[target] < 0 ? RenderHelpers.Rose : RenderHelpers.Emerald),
                ("Prob[101]", $"{tProb:0.#}%", RenderHelpers.Cyan),
                ("Classical Avg", "N/2 = 4.0 queries", RenderHelpers.TextMuted),
                ("Grover Query", "2 oracle calls (~sqrt N)", RenderHelpers.Emerald)
            ], 30f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Rose, "Negative Phase (Oracle)"),
                (RenderHelpers.Amber, "Mean Amplitude Line"),
                (RenderHelpers.Emerald, "Amplified Target |101>")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 16. identification-key: Dichotomous biological specimen classification tree
    // -------------------------------------------------------------------------
    private sealed record IdKeySnapshot(string StepTitle, string Detail, int CurrentNode, int[] VisitedNodes, string[] Candidates);

    private static void GenerateIdentificationKey(string outputPath)
    {
        // Tree nodes:
        // 0: Backbone?
        // 1: Invertebrate (N), 2: Warm-blooded? (Y)
        // 3: Reptile/Fish (N), 4: Feathers? (Y)
        // 5: Bird (Y), 6: Retractable claws? (N -> Mammal)
        // 7: Canidae (N), 8: Felidae (Y)
        var coords = new (float X, float Y, string Label, string? Sub, int? Parent, string? Edge)[]
        {
            (280, 128, "Backbone?", null, null, null),
            (115, 198, "Inverts", null, 0, "No"),
            (360, 198, "Warm?", null, 0, "Yes"),
            (225, 270, "Reptile", null, 2, "No"),
            (445, 270, "Feathers?", null, 2, "Yes"),
            (335, 342, "Bird", null, 4, "Yes"),
            (515, 342, "Claws?", null, 4, "No"),
            (445, 412, "Canidae", null, 6, "No"),
            (575, 412, "Felidae", "CAT", 6, "Yes")
        };

        var snaps = new List<IdKeySnapshot>
        {
            new("Specimen Input", "Observe traits: Backbone=Yes, Warm=Yes, Feathers=No, Retractable Claws=Yes", 0, [0], ["Inverts", "Reptile", "Bird", "Canidae", "Felidae"]),
            new("Couple 1: Backbone?", "Specimen has spine (Yes) -> follow right branch, eliminate Invertebrates", 2, [0, 2], ["Reptile", "Bird", "Canidae", "Felidae"]),
            new("Couple 2: Warm-blooded?", "Specimen is warm-blooded (Yes) -> eliminate Reptiles/Fish", 4, [0, 2, 4], ["Bird", "Canidae", "Felidae"]),
            new("Couple 3: Feathers?", "Specimen has fur, no feathers (No) -> eliminate Birds", 6, [0, 2, 4, 6], ["Canidae", "Felidae"]),
            new("Couple 4: Retractable Claws?", "Specimen has retractable claws (Yes) -> follow Yes to leaf", 8, [0, 2, 4, 6, 8], ["Felidae"]),
            new("Taxon Identified: Felidae", "Dichotomous key classifies specimen as Felidae in 4 binary questions", 8, [0, 2, 4, 6, 8], ["Felidae"])
        };

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Identification Key (Dichotomous Tree)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pTree = new SKRect(24, 90, 640, 444);
            var pInfo = new SKRect(656, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pTree, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pTree, "Binary Decision Key", $"Remaining: {s.Candidates.Length}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Specimen Profile", s.Candidates.Length == 1 ? "CLASSIFIED" : "QUERYING", s.Candidates.Length == 1 ? RenderHelpers.Emerald : RenderHelpers.Amber);

            var tNodes = new List<TreeNodeVis>(coords.Length);
            for (int i = 0; i < coords.Length; i++)
            {
                var c = coords[i];
                NodeVisState st = NodeVisState.Default;
                if (i == s.CurrentNode) st = s.Candidates.Length == 1 ? NodeVisState.Path : NodeVisState.Active;
                else if (Array.IndexOf(s.VisitedNodes, i) >= 0) st = NodeVisState.Visited;
                else if (c.Parent.HasValue && Array.IndexOf(s.VisitedNodes, c.Parent.Value) >= 0) st = NodeVisState.Rejected;

                tNodes.Add(new TreeNodeVis(c.X, c.Y, c.Label, st == NodeVisState.Path ? "MATCH" : null, st, c.Parent, c.Edge));
            }
            VisualizerPrimitives.DrawTree(canvas, pTree, tNodes, 19f);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 145f,
            [
                ("Spine", "Yes", RenderHelpers.Emerald),
                ("Warm-Blood", "Yes", RenderHelpers.Emerald),
                ("Feathers", "No", RenderHelpers.Amber),
                ("Claws", "Retractable", RenderHelpers.Emerald),
                ("Candidates", string.Join(", ", s.Candidates), s.Candidates.Length == 1 ? RenderHelpers.Emerald : RenderHelpers.Cyan)
            ], 30f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Active Question"),
                (RenderHelpers.Rose, "Eliminated Taxon"),
                (RenderHelpers.Emerald, "Matched Taxon")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 17. perpetual-calendar: Sakamoto congruence & 400-yr Gregorian calendar grid
    // -------------------------------------------------------------------------
    private sealed record CalSnapshot(
        string StepTitle,
        string Detail,
        int HighlightPhase,
        int? TargetDay,
        int? ComputedDow,
        string FormulaStep);

    private static void GeneratePerpetualCalendar(string outputPath)
    {
        // Target date: 2026-12-19 (Saturday = 6)
        const int year = 2026, month = 12, day = 19;
        int[] t = [0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4];
        int y = year - (month < 3 ? 1 : 0);
        int leaps = y / 4 - y / 100 + y / 400;
        int termMonth = t[month - 1];
        int total = y + leaps + termMonth + day;
        int dow = total % 7; // 0=Sun..6=Sat
        string[] dowNames = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];

        var snaps = new List<CalSnapshot>
        {
            new("Target Date: 2026-12-19", "Compute weekday via Sakamoto congruence + 400-year Gregorian cycle", 0, null, null, "dow = (y + y/4 - y/100 + y/400 + t[m-1] + d) mod 7"),
            new("Year & Leap Offset", $"y = {y}; leap days = {y}/4 - {y}/100 + {y}/400 = {y / 4} - {y / 100} + {y / 400} = {leaps}", 1, null, null, $"y + leaps = {y} + {leaps} = {y + leaps}"),
            new("Month Table Lookup", $"Dec (m=12): t[11] = {termMonth}; add day = {day}", 2, day, null, $"sum = {y + leaps} + {termMonth} + {day} = {total}"),
            new($"Modulo 7 -> {dowNames[dow]}", $"{total} mod 7 = {dow} => {dowNames[dow]}! (Dec 1, 2026 is Tuesday)", 3, day, dow, $"{total} mod 7 = {dow} ({dowNames[dow]})"),
            new("Annual Shift Rule", "Normal year shifts weekday +1 mod 7; Leap year shifts +2 mod 7", 4, day, dow, "2027-12-19 -> Sun (+1); 2028-12-19 -> Tue (+2)"),
            new("400-Year Perpetual Cycle", "400 Gregorian years = 146,097 days = 20,871 weeks (exact 0 mod 7!)", 5, day, dow, "Calendar repeats identically every 400 years")
        };

        // Dec 2026 starts on Tuesday (col 2), 31 days
        string[] colHdrs = ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"];
        string[,] calCells = new string[5, 7];
        for (int r = 0; r < 5; r++)
            for (int c = 0; c < 7; c++)
                calCells[r, c] = string.Empty;
        for (int d = 1; d <= 31; d++)
        {
            int idx = (2 + d - 1);
            int r = idx / 7;
            int c = idx % 7;
            if (r < 5) calCells[r, c] = d.ToString();
        }

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Perpetual Calendar (Sakamoto & 400-Yr Cycle)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pCal = new SKRect(24, 90, 520, 444);
            var pMath = new SKRect(536, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pCal, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pMath, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pCal, "December 2026 Grid", s.ComputedDow.HasValue ? $"19th = {dowNames[s.ComputedDow.Value]}" : "Computing...", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pMath, "Congruence Pipeline", "O(1) Time", RenderHelpers.Emerald);

            var fills = new SKColor[5, 7];
            (int R, int C)? activeCell = null;
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 7; c++)
                {
                    if (calCells[r, c] == "19" && s.TargetDay == 19)
                    {
                        fills[r, c] = s.ComputedDow.HasValue ? RenderHelpers.Emerald : RenderHelpers.Cyan;
                        activeCell = (r, c);
                    }
                    else if (c == 6 && s.ComputedDow == 6)
                        fills[r, c] = SKColor.Parse("#164E63");
                    else if (!string.IsNullOrEmpty(calCells[r, c]))
                        fills[r, c] = RenderHelpers.NodeDefault;
                    else
                        fills[r, c] = DarkSurface;
                }
            }
            VisualizerPrimitives.DrawMatrixGrid(canvas, pCal, null, colHdrs, calCells, fills, activeCell);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pMath, 145f,
            [
                ("Date", "2026-12-19", RenderHelpers.Cyan),
                ("y = 2026", $"leaps = {leaps}", s.HighlightPhase >= 1 ? RenderHelpers.Amber : RenderHelpers.TextMuted),
                ("t[Dec]", $"t[11] = {termMonth}", s.HighlightPhase >= 2 ? RenderHelpers.Amber : RenderHelpers.TextMuted),
                ("Total Mod 7", $"{total} mod 7 = {dow}", s.HighlightPhase >= 3 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                ("Step Detail", s.FormulaStep, RenderHelpers.TextPrimary),
                ("400-Yr Span", "97 leap yrs = 0 mod 7", s.HighlightPhase >= 5 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
            ], 34f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Target Date Probe"),
                (SKColor.Parse("#164E63"), "Saturday Column (6)"),
                (RenderHelpers.Emerald, "Resolved Weekday")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 18. medical-algorithm: Clinical qSOFA Sepsis Triage Flowchart & Scoring
    // -------------------------------------------------------------------------
    private sealed record MedSnapshot(
        string StepTitle,
        string Detail,
        int Score,
        int ActiveNode,
        int[] PathNodes,
        string[] CheckedVitals);

    private static void GenerateMedicalAlgorithm(string outputPath)
    {
        // Patient: RR=24 (>=22 -> +1), SBP=92 (<=100 -> +1), GCS=14 (<15 -> +1) => qSOFA = 3 >= 2
        var snaps = new List<MedSnapshot>
        {
            new("Patient Intake", "Evaluate vitals: Resp Rate=24/min, SBP=92 mmHg, GCS=14/15", 0, 0, [0], []),
            new("Check RR >= 22", "RR = 24 >= 22 -> Positive (+1); qSOFA score = 1", 1, 1, [0, 1], ["RR=24 (+1)"]),
            new("Check SBP <= 100", "SBP = 92 <= 100 -> Positive (+1); qSOFA score = 2 (Threshold reached!)", 2, 2, [0, 1, 2], ["RR=24 (+1)", "SBP=92 (+1)"]),
            new("Check GCS < 15", "GCS = 14 < 15 -> Positive (+1); Final qSOFA = 3 / 3", 3, 2, [0, 1, 2], ["RR=24 (+1)", "SBP=92 (+1)", "GCS=14 (+1)"]),
            new("Branch: qSOFA >= 2?", "Score 3 >= 2 -> Take HIGH RISK branch (bypass routine watch)", 3, 3, [0, 1, 2, 3], ["RR=24 (+1)", "SBP=92 (+1)", "GCS=14 (+1)"]),
            new("Execute Sepsis Bundle", "Order Serum Lactate, Blood Cultures, Broad-Spectrum Abx & IV Fluids", 3, 5, [0, 1, 2, 3, 5], ["RR=24 (+1)", "SBP=92 (+1)", "GCS=14 (+1)"])
        };

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Medical Algorithm (qSOFA Clinical Triage)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pFlow = new SKRect(24, 90, 585, 444);
            var pVitals = new SKRect(601, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pFlow, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pVitals, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pFlow, "Decision Flowchart", $"qSOFA = {s.Score}/3", s.Score >= 2 ? RenderHelpers.Rose : RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pVitals, "Patient Vitals & Rules", s.Score >= 2 ? "HIGH RISK" : "SCREENING", s.Score >= 2 ? RenderHelpers.Rose : RenderHelpers.Amber);

            NodeVisState St(int id)
            {
                if (id == s.ActiveNode) return id == 5 ? NodeVisState.Path : NodeVisState.Active;
                if (Array.IndexOf(s.PathNodes, id) >= 0) return NodeVisState.Visited;
                if (id == 4 && s.ActiveNode >= 3) return NodeVisState.Rejected;
                return NodeVisState.Default;
            }

            var nodes = new GraphNode[]
            {
                new("v", 110, 185, "Vitals", "Intake", St(0)),
                new("q1", 235, 185, "RR/SBP", "Criteria", St(1)),
                new("sc", 365, 185, "qSOFA", $"={s.Score}/3", St(2)),
                new("br", 365, 305, ">= 2?", "Triage", St(3)),
                new("lo", 190, 385, "Monitor", "Low Risk", St(4)),
                new("hi", 500, 385, "Bundle", "ICU/Abx", St(5))
            };
            var edges = new GraphEdge[]
            {
                new(0, 1, null, s.ActiveNode >= 1 ? EdgeVisState.Active : EdgeVisState.Default),
                new(1, 2, null, s.ActiveNode >= 2 ? EdgeVisState.Active : EdgeVisState.Default),
                new(2, 3, "eval", s.ActiveNode >= 3 ? EdgeVisState.Active : EdgeVisState.Default),
                new(3, 4, "No (<2)", s.ActiveNode >= 3 ? EdgeVisState.Rejected : EdgeVisState.Default),
                new(3, 5, "Yes (>=2)", s.ActiveNode == 5 ? EdgeVisState.Path : EdgeVisState.Default)
            };
            VisualizerPrimitives.DrawGraph(canvas, pFlow, nodes, edges, 22f);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pVitals, 145f,
            [
                ("Resp Rate", "24 /min (>=22: +1)", s.CheckedVitals.Length >= 1 ? RenderHelpers.Rose : RenderHelpers.TextMuted),
                ("Systolic BP", "92 mmHg (<=100: +1)", s.CheckedVitals.Length >= 2 ? RenderHelpers.Rose : RenderHelpers.TextMuted),
                ("GCS Mental", "14 / 15 (<15: +1)", s.CheckedVitals.Length >= 3 ? RenderHelpers.Rose : RenderHelpers.TextMuted),
                ("Total qSOFA", $"{s.Score} / 3", s.Score >= 2 ? RenderHelpers.Rose : RenderHelpers.Cyan),
                ("Pathway", s.ActiveNode == 5 ? "Lactate + Cultures + Abx" : "Evaluating criteria...", s.ActiveNode == 5 ? RenderHelpers.Emerald : RenderHelpers.Amber)
            ], 32f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Active Clinical Step"),
                (RenderHelpers.Rose, "Positive Risk / Rejected Path"),
                (RenderHelpers.Emerald, "Executed Care Bundle")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 19. jeep-problem: Desert fuel-depot staging d_k = 1/(2k-1) for n=3 loads
    // -------------------------------------------------------------------------
    private sealed record JeepSnapshot(
        string StepTitle,
        string Detail,
        double JeepX,
        double JeepFuel,
        double Depot1Fuel,
        double Depot2Fuel,
        int TripNum);

    private static void GenerateJeepProblem(string outputPath)
    {
        // n=3 loads at x=0 (total 3.0 tanks).
        // Depot 1 at x1 = 1/5 = 0.200: 5 traversals (3 fwd, 2 back) consume 1.0 tank, leaving 2.0 at x1.
        // Depot 2 at x2 = 0.200 + 1/3 = 0.533: 3 traversals (2 fwd, 1 back) consume 1.0 tank, leaving 1.0 at x2.
        // Final leg: x2 to x3 = 0.533 + 1.0 = 1.533.
        double d1 = 0.200;
        double d2 = 0.200 + 1.0 / 3.0;
        double dMax = d2 + 1.0;

        var snaps = new List<JeepSnapshot>
        {
            new("Base Camp (3 Fuel Loads)", "Tank cap = 1.0; 3 loads at x=0 -> max reach = 1 + 1/3 + 1/5 = 1.533", 0.0, 1.0, 0.0, 0.0, 0),
            new("Trip 1: Stage Depot 1 (x=0.20)", "Drive to x=0.20 (burn 0.20), drop 0.60, keep 0.20 to return", d1, 0.20, 0.60, 0.0, 1),
            new("Trip 2-3: Depot 1 = 2.0 Tanks", "Repeat shuttle: after 5 crossings of [0..0.20], 2.0 full tanks sit at x=0.20!", d1, 1.0, 1.0, 0.0, 3),
            new("Trip 4: Stage Depot 2 (x=0.533)", "Drive d1 -> d2 (dx=1/3=0.333), drop 1/3, return with 1/3; pick last tank", d2, 0.333, 0.0, 0.333, 4),
            new("Trip 5: Depot 2 = 1.0 Full Tank", "3 crossings of [0.20..0.533] burn 1.0 tank; Jeep starts final leg full at x=0.533", d2, 1.0, 0.0, 0.0, 5),
            new("Final Crossing to x = 1.533", "Drive full 1.0 tank from x=0.533 -> reach x = 23/15 = 1.533 on empty!", dMax, 0.0, 0.0, 0.0, 6)
        };

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Jeep Problem (Desert Fuel Staging, n=3)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pRoute = new SKRect(24, 90, 876, 285);
            var pInfo = new SKRect(24, 300, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pRoute, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pRoute, "Desert Route & Fuel Depots (x in Tank-Ranges)", $"Jeep x = {s.JeepX:0.000} / {dMax:0.000}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Harmonic Staging Formula", $"Trip #{s.TripNum}", RenderHelpers.Emerald);

            float trackLeft = pRoute.Left + 46f;
            float trackRight = pRoute.Right - 46f;
            float trackY = 225f;
            float MapPos(double x) => trackLeft + (float)(x / dMax) * (trackRight - trackLeft);

            using var roadP = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 4f, IsAntialias = true };
            canvas.DrawLine(trackLeft, trackY, trackRight, trackY, roadP);

            using var fBold = new SKFont(bold, 12f);
            using var fReg = new SKFont(reg, 11f);
            void DrawMarker(double x, string title, double fuel, SKColor col)
            {
                float mx = MapPos(x);
                using var dotP = new SKPaint { Color = col, IsAntialias = true };
                canvas.DrawCircle(mx, trackY, 7f, dotP);
                DrawCenteredText(canvas, title, mx, trackY + 22f, fBold, col, 110f);
                DrawCenteredText(canvas, $"x={x:0.00}", mx, trackY + 37f, fReg, RenderHelpers.TextMuted, 90f);
                if (fuel > 0.001)
                {
                    var bar = new SKRect(mx - 14f, trackY - 14f - (float)(fuel * 48f), mx + 14f, trackY - 14f);
                    DrawBox(canvas, bar, RenderHelpers.Amber, RenderHelpers.Amber, 4f, 1f);
                    DrawCenteredText(canvas, $"{fuel:0.00}", mx, bar.Top - 5f, fReg, RenderHelpers.Amber, 60f);
                }
            }

            DrawMarker(0.0, "Base", 0.0, RenderHelpers.TextMuted);
            DrawMarker(d1, "Depot 1", s.Depot1Fuel, RenderHelpers.Amber);
            DrawMarker(d2, "Depot 2", s.Depot2Fuel, RenderHelpers.Amber);
            DrawMarker(dMax, "Goal", 0.0, RenderHelpers.Emerald);

            // Jeep icon
            float jx = MapPos(s.JeepX);
            var jeepBox = new SKRect(jx - 26f, trackY - 46f, jx + 26f, trackY - 18f);
            DrawBox(canvas, jeepBox, SKColor.Parse("#164E63"), RenderHelpers.Cyan, 5f, 2f);
            DrawCenteredText(canvas, $"J:{s.JeepFuel:0.00}", jeepBox.MidX, jeepBox.MidY + 4f, fBold, RenderHelpers.Cyan, 48f);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 344f,
            [
                ("Optimum", "Stage k has (2k-1) crossings -> d_k = 1 / (2k-1)", RenderHelpers.Cyan),
                ("Reach(n=3)", "1/1 + 1/3 + 1/5 = 23/15 = 1.533 tank-ranges", RenderHelpers.Emerald),
                ("Jeep Tank", $"{s.JeepFuel:0.000} | Depot1: {s.Depot1Fuel:0.000} | Depot2: {s.Depot2Fuel:0.000}", RenderHelpers.Amber)
            ], 26f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Jeep Position & Fuel"),
                (RenderHelpers.Amber, "Stockpiled Depot Fuel"),
                (RenderHelpers.Emerald, "Maximum Reach (1.533)")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 20. the-art-of-computer-programming: Knuth TAOCP Vol. 1 MIX Algorithm M
    // -------------------------------------------------------------------------
    private sealed record TaocpSnapshot(
        string StepTitle,
        string Detail,
        int RegA,
        int RegI1,
        int RegI2,
        int Comps,
        int Updates,
        string MixOp);

    private static void GenerateTaocp(string outputPath)
    {
        // Knuth TAOCP Vol 1 Sec 1.2.10 Algorithm M (Find Maximum) on X[0..5] (1-indexed 1..6)
        int[] x = [31, 41, 59, 26, 53, 58];
        int n = x.Length; // 6
        var snaps = new List<TaocpSnapshot>();

        // M1: j <- n, k <- n-1, m <- X[n]
        int j = n;
        int k = n - 1;
        int m = x[n - 1];
        int comps = 0, updates = 0;

        snaps.Add(new("M1: Initialize MIX Registers", $"rI2(j)<={j}, rI1(k)<={k}, rA(m)<=X[{j}]={m}", m, k, j, comps, updates, "ENT2 6; LDA X+6; ENT1 5"));

        while (k > 0)
        {
            comps++;
            if (x[k - 1] > m)
            {
                int oldM = m;
                m = x[k - 1];
                j = k;
                updates++;
                snaps.Add(new($"M3->M4: X[{k}]={m} > {oldM}", $"New max! rA<={m}, rI2(j)<={j} (Update #{updates})", m, k, j, comps, updates, $"CMPA X+{k}; JGE +2; LDA X+{k}; ENT2 {k}"));
            }
            else
            {
                snaps.Add(new($"M3: X[{k}]={x[k - 1]} <= {m}", $"No update; rA stays {m}, rI2 stays {j}", m, k, j, comps, updates, $"CMPA X+{k}; DEC1 1; J1P M2"));
            }
            k--;
        }

        snaps.Add(new("M5: Algorithm M Halts (k=0)", $"Max = {m} at index j={j}; Comps={comps}, Updates={updates} (avg H_n - 1)", m, 0, j, comps, updates, "HLT (rA=59, rI2=3)"));

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1050), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "TAOCP Vol. 1: Knuth Algorithm M (MIX)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pArr = new SKRect(24, 90, 560, 444);
            var pMix = new SKRect(576, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pArr, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pMix, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pArr, "Memory Array X[1..6]", $"Max X[{s.RegI2}] = {s.RegA}", RenderHelpers.Emerald);
            VisualizerPrimitives.DrawPanelTitle(canvas, pMix, "MIX Computer Registers", $"C={s.Comps}, A={s.Updates}", RenderHelpers.Cyan);

            var states = new BarCellState[n];
            var tags = new string?[n];
            for (int i = 0; i < n; i++)
            {
                int idx1 = i + 1;
                if (idx1 == s.RegI1) states[i] = BarCellState.Compare;
                else if (idx1 == s.RegI2) states[i] = BarCellState.Sorted;
                else if (idx1 > s.RegI1) states[i] = BarCellState.Aux;
                else states[i] = BarCellState.Default;

                if (idx1 == s.RegI1 && idx1 == s.RegI2) tags[i] = "k,j";
                else if (idx1 == s.RegI1) tags[i] = "k";
                else if (idx1 == s.RegI2) tags[i] = "j";
            }
            VisualizerPrimitives.DrawBarArray(canvas, pArr, x, 65, states, tags);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pMix, 145f,
            [
                ("rA (m)", s.RegA.ToString(), RenderHelpers.Emerald),
                ("rI1 (k)", s.RegI1.ToString(), RenderHelpers.Cyan),
                ("rI2 (j)", s.RegI2.ToString(), RenderHelpers.Amber),
                ("Instruction", s.MixOp, RenderHelpers.TextPrimary),
                ("Comps (C)", $"{s.Comps} (exact n-1)", RenderHelpers.TextMuted),
                ("Updates (A)", $"{s.Updates} (E[A] = H_n - 1)", RenderHelpers.Emerald)
            ], 32f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (VisualizerPrimitives.Violet, "Index rI1 (k)"),
                (RenderHelpers.Emerald, "Current Max rI2 (j)"),
                (VisualizerPrimitives.Teal, "Already Scanned")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 21. dictionary-of-algorithms-and-data-structures: Taxonomy resolver DAG
    // -------------------------------------------------------------------------
    private sealed record DadsQuery(string Problem, string Paradigm, string Structure, string Complexity, int FocusNode);

    private static void GenerateDads(string outputPath)
    {
        DadsQuery[] queries =
        [
            new("Shortest Path", "Greedy / DP", "Priority Queue", "O(E log V)", 0),
            new("Shortest Path", "Greedy / DP", "Priority Queue", "O(E log V)", 3),
            new("Prefix Lookup", "Trie Indexing", "Radix / Trie", "O(L)", 1),
            new("Prefix Lookup", "Trie Indexing", "Radix / Trie", "O(L)", 4),
            new("Range Sum", "Divide & Conquer", "Fenwick Tree", "O(log N)", 2),
            new("Range Sum", "Divide & Conquer", "Fenwick Tree", "O(log N)", 5)
        ];

        string[] titles =
        [
            "Query 1: Shortest Path Problem",
            "Resolve -> Dijkstra + Binary Heap",
            "Query 2: Prefix String Search",
            "Resolve -> Trie / Radix Tree",
            "Query 3: Dynamic Range Sum",
            "Resolve -> Fenwick / Segment Tree"
        ];

        var steps = queries.Select((q, idx) => ((idx == queries.Length - 1 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            string detail = $"{q.Problem} -> {q.Paradigm} -> {q.Structure} ({q.Complexity})";
            VisualizerPrimitives.DrawTitleHeader(canvas, "Dictionary of Algorithms & Data Structures", idx, queries.Length, titles[idx], detail);

            var pTop = new SKRect(24, 90, 876, 225);
            var pDag = new SKRect(24, 240, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pTop, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pDag, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pTop, "Active DADS Cross-Reference Resolution", q.Complexity, RenderHelpers.Emerald);
            VisualizerPrimitives.DrawPanelTitle(canvas, pDag, "Problem -> Paradigm -> Structure Taxonomy", "NIST DADS Model", RenderHelpers.Cyan);

            int stage = idx % 2 == 0 ? 1 : 3;
            VisualizerPrimitives.DrawPipelineFlow(canvas, pTop,
            [
                ("Problem", q.Problem, stage == 0, true),
                ("Paradigm", q.Paradigm, stage == 1, stage >= 2),
                ("Data Structure", q.Structure, stage >= 2, stage == 3),
                ("Complexity", q.Complexity, stage == 3, stage == 3)
            ]);

            int qGroup = idx / 2;
            NodeVisState PState(int g) => g == qGroup ? NodeVisState.Active : (g < qGroup ? NodeVisState.Visited : NodeVisState.Default);
            NodeVisState SState(int g) => g == qGroup && idx % 2 == 1 ? NodeVisState.Path : (g < qGroup ? NodeVisState.Visited : NodeVisState.Default);
            EdgeVisState EState(int g) => g == qGroup ? (idx % 2 == 1 ? EdgeVisState.Path : EdgeVisState.Active) : EdgeVisState.Default;

            var nodes = new GraphNode[]
            {
                new("p0", 160, 295, "Path", "Graph", PState(0)),
                new("p1", 160, 355, "Prefix", "String", PState(1)),
                new("p2", 160, 415, "Range", "Array", PState(2)),
                new("m0", 435, 295, "Greedy", "Relax", PState(0)),
                new("m1", 435, 355, "Trie", "Branch", PState(1)),
                new("m2", 435, 415, "D&C", "Partial", PState(2)),
                new("s0", 720, 295, "MinHeap", "O(E logV)", SState(0)),
                new("s1", 720, 355, "Trie", "O(L)", SState(1)),
                new("s2", 720, 415, "BIT", "O(log N)", SState(2))
            };
            var edges = new GraphEdge[]
            {
                new(0, 3, null, EState(0)),
                new(3, 6, null, EState(0)),
                new(1, 4, null, EState(1)),
                new(4, 7, null, EState(1)),
                new(2, 5, null, EState(2)),
                new(5, 8, null, EState(2))
            };
            VisualizerPrimitives.DrawGraph(canvas, pDag, nodes, edges, 18f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Queried Problem & Paradigm"),
                (RenderHelpers.Emerald, "Resolved Data Structure & Bound")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 22. paradigms-and-foundations (Category Guide): 4-panel synchronized trace
    // -------------------------------------------------------------------------
    private static void GenerateParadigmsAndFoundations(string outputPath)
    {
        // 7 synchronized frames across D&C, DP (Kadane), Greedy, and SAT
        int[] arr = [4, -1, 2, 1, -5, 4];
        string[] frameTitles =
        [
            "Initialize 4 Paradigms",
            "Step 1: Split / Start Subproblems",
            "Step 2: Local Decisions & Memo",
            "Step 3: Combine & Propagate",
            "Step 4: Mid-Execution Checkpoint",
            "Step 5: Converge Solutions",
            "All 4 Paradigms Completed"
        ];

        var steps = Enumerable.Range(0, 7).Select(f => ((f == 6 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Algorithm Design Paradigms & Foundations", f, 7, frameTitles[f], "Synchronized trace: Divide & Conquer | Dynamic Programming | Greedy | SAT/DPLL");

            var pTL = new SKRect(24, 88, 442, 260);
            var pTR = new SKRect(458, 88, 876, 260);
            var pBL = new SKRect(24, 272, 442, 444);
            var pBR = new SKRect(458, 272, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pTL, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pTR, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pBL, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pBR, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pTL, "1. Divide & Conquer (Merge Sort)", f >= 5 ? "Sorted" : "Split/Merge", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pTR, "2. Dynamic Prog. (Kadane MaxSub)", $"Best = {(f >= 3 ? 6 : (f >= 1 ? 4 : 0))}", RenderHelpers.Emerald);
            VisualizerPrimitives.DrawPanelTitle(canvas, pBL, "3. Greedy (Coin Selection)", f >= 5 ? "Target = 27" : "Picking Max", RenderHelpers.Amber);
            VisualizerPrimitives.DrawPanelTitle(canvas, pBR, "4. SAT / Backtracking (DPLL)", f >= 5 ? "SAT" : "Propagating", VisualizerPrimitives.Violet);

            // TL: D&C bars
            int[][] dcStates =
            [
                [5, 2, 8, 1, 6, 3],
                [5, 2, 8, 1, 6, 3],
                [2, 5, 8, 1, 3, 6],
                [2, 5, 8, 1, 3, 6],
                [1, 2, 5, 3, 6, 8],
                [1, 2, 3, 5, 6, 8],
                [1, 2, 3, 5, 6, 8]
            ];
            var bSt = Enumerable.Repeat(f >= 5 ? BarCellState.Sorted : (f % 2 == 1 ? BarCellState.Active : BarCellState.Compare), 6).ToArray();
            VisualizerPrimitives.DrawBarArray(canvas, new SKRect(pTL.Left + 8, 118, pTL.Right - 8, 252), dcStates[f], 9, bSt, null, null, f <= 3 ? (int?)2 : null);

            // TR: DP Kadane strip
            int[] dpVals = new int[6];
            int run = 0;
            for (int i = 0; i < 6; i++)
            {
                run = Math.Max(arr[i], run + arr[i]);
                dpVals[i] = run;
            }
            var dpLbls = new string[6];
            var dpFills = new SKColor[6];
            for (int i = 0; i < 6; i++)
            {
                dpLbls[i] = i <= f ? dpVals[i].ToString() : "?";
                dpFills[i] = i == f ? RenderHelpers.Cyan : (i < f ? (dpVals[i] == 6 ? RenderHelpers.Emerald : SKColor.Parse("#065F46")) : DarkSurface);
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pTR.Left + 14, 145, pTR.Right - 14, 222), dpLbls, dpFills, arr.Select(x => x.ToString()).ToArray());

            // BL: Greedy picks for 27 using {25,10,5,1}
            int[] gCoins = [25, 1, 1];
            int gShow = Math.Min(3, (f + 1) / 2);
            var gLbls = new string[3];
            var gFills = new SKColor[3];
            for (int i = 0; i < 3; i++)
            {
                gLbls[i] = i < gShow ? gCoins[i].ToString() : "-";
                gFills[i] = i < gShow ? RenderHelpers.Amber : DarkSurface;
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pBL.Left + 24, 325, pBL.Right - 24, 398), gLbls, gFills, ["c1", "c2", "c3"]);

            // BR: SAT DPLL mini tree
            var satNodes = new List<TreeNodeVis>
            {
                new(667, 325, "x1", null, f >= 1 ? NodeVisState.Visited : NodeVisState.Active),
                new(580, 395, "x1=T", f >= 3 ? "CONF" : null, f >= 2 ? NodeVisState.Rejected : NodeVisState.Default, 0, "T"),
                new(754, 395, "x1=F", f >= 5 ? "SAT" : "unit", f >= 5 ? NodeVisState.Path : (f >= 4 ? NodeVisState.Active : NodeVisState.Default), 0, "F")
            };
            VisualizerPrimitives.DrawTree(canvas, pBR, satNodes, 18f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Divide & Conquer"),
                (RenderHelpers.Emerald, "Memoized DP / SAT"),
                (RenderHelpers.Amber, "Greedy Commit"),
                (RenderHelpers.Rose, "Pruned Conflict")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 23. round-robin-scheduling: Ready queue + quantum q=2 + Gantt chart
    // -------------------------------------------------------------------------
    private sealed record RrSnapshot(
        string StepTitle,
        string Detail,
        int Tick,
        int[] Remaining,
        int[] Queue,
        int? RunningProc,
        List<(int Row, int Start, int End, string Label, SKColor Color)> Blocks);

    private static void GenerateRoundRobinScheduling(string outputPath)
    {
        // Processes: P1(arr=0, burst=5), P2(arr=1, burst=3), P3(arr=2, burst=4), P4(arr=4, burst=2), quantum=2
        int[] arrivals = [0, 1, 2, 4];
        int[] bursts = [5, 3, 4, 2];
        int[] rem = (int[])bursts.Clone();
        SKColor[] pColors = [RenderHelpers.Cyan, RenderHelpers.Amber, VisualizerPrimitives.Violet, RenderHelpers.Emerald];

        var q = new Queue<int>();
        var blocks = new List<(int Row, int Start, int End, string Label, SKColor Color)>();
        var snaps = new List<RrSnapshot>();

        q.Enqueue(0);
        snaps.Add(new("t=0: P1 Arrives", "Quantum q = 2; Ready Queue = [P1]", 0, (int[])rem.Clone(), q.ToArray(), null, [.. blocks]));

        int t = 0;
        int nextArr = 1;
        while (q.Count > 0)
        {
            int p = q.Dequeue();
            int run = Math.Min(2, rem[p]);
            int start = t;
            t += run;
            rem[p] -= run;
            blocks.Add((p, start, t, $"P{p + 1}", pColors[p]));

            while (nextArr < 4 && arrivals[nextArr] <= t)
            {
                q.Enqueue(nextArr);
                nextArr++;
            }
            string note;
            if (rem[p] > 0)
            {
                q.Enqueue(p);
                note = $"P{p + 1} ran [{start}..{t}] (rem={rem[p]}) -> preempted to back of queue";
            }
            else
            {
                note = $"P{p + 1} ran [{start}..{t}] -> COMPLETED! (Turnaround = {t - arrivals[p]})";
            }
            snaps.Add(new($"t={t}: Slice P{p + 1} [{start}..{t}]", note, t, (int[])rem.Clone(), q.ToArray(), p, [.. blocks]));
        }

        string[] rowLabels = ["P1 (5)", "P2 (3)", "P3 (4)", "P4 (2)"];
        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1050), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Round-Robin Scheduling (q = 2)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pGantt = new SKRect(24, 90, 620, 325);
            var pRight = new SKRect(636, 90, 876, 325);
            var pQueue = new SKRect(24, 338, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pGantt, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pQueue, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pGantt, "CPU Gantt Timeline (t = 0..14)", $"Clock t = {s.Tick}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Remaining Burst", s.RunningProc.HasValue ? $"CPU: P{s.RunningProc + 1}" : "Idle", RenderHelpers.Amber);
            VisualizerPrimitives.DrawPanelTitle(canvas, pQueue, "FIFO Ready Queue (Head -> Tail)", $"{s.Queue.Length} waiting", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawGanttRows(canvas, pGantt, rowLabels, 14, s.Tick, s.Blocks);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 138f,
            [
                ("P1 (arr 0)", $"rem = {s.Remaining[0]} / 5", pColors[0]),
                ("P2 (arr 1)", $"rem = {s.Remaining[1]} / 3", pColors[1]),
                ("P3 (arr 2)", $"rem = {s.Remaining[2]} / 4", pColors[2]),
                ("P4 (arr 4)", $"rem = {s.Remaining[3]} / 2", pColors[3]),
                ("Quantum", "q = 2 ticks", RenderHelpers.TextMuted)
            ], 32f);

            string[] qLbls = s.Queue.Length > 0 ? s.Queue.Select(x => $"P{x + 1} ({s.Remaining[x]})").ToArray() : ["[empty]"];
            SKColor[] qCols = s.Queue.Length > 0 ? s.Queue.Select(x => pColors[x]).ToArray() : [DarkSurface];
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pQueue.Left + 20, 380, pQueue.Right - 20, 434), qLbls, qCols);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "P1"),
                (RenderHelpers.Amber, "P2"),
                (VisualizerPrimitives.Violet, "P3"),
                (RenderHelpers.Emerald, "P4"),
                (RenderHelpers.Rose, "Current Tick")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 24. shortest-job-next: Non-preemptive SJN minimizing avg wait time
    // -------------------------------------------------------------------------
    private sealed record SjnSnapshot(
        string StepTitle,
        string Detail,
        int Tick,
        int[] WaitTimes,
        bool[] Done,
        List<(int Row, int Start, int End, string Label, SKColor Color)> Blocks);

    private static void GenerateShortestJobNext(string outputPath)
    {
        // P1(arr=0, burst=6), P2(arr=1, burst=2), P3(arr=2, burst=5), P4(arr=3, burst=1)
        int[] arrivals = [0, 1, 2, 3];
        int[] bursts = [6, 2, 5, 1];
        SKColor[] pColors = [RenderHelpers.Cyan, RenderHelpers.Amber, VisualizerPrimitives.Violet, RenderHelpers.Emerald];

        bool[] done = new bool[4];
        int[] waits = new int[4];
        var blocks = new List<(int Row, int Start, int End, string Label, SKColor Color)>();
        var snaps = new List<SjnSnapshot>();

        snaps.Add(new("t=0: Start Only Available Job P1", "At t=0 only P1(burst=6) has arrived; run non-preemptively", 0, (int[])waits.Clone(), (bool[])done.Clone(), [.. blocks]));

        int t = 0;
        for (int count = 0; count < 4; count++)
        {
            int best = -1;
            for (int i = 0; i < 4; i++)
            {
                if (!done[i] && arrivals[i] <= t)
                {
                    if (best < 0 || bursts[i] < bursts[best]) best = i;
                }
            }
            int start = t;
            waits[best] = start - arrivals[best];
            t += bursts[best];
            done[best] = true;
            blocks.Add((best, start, t, $"P{best + 1} (b={bursts[best]})", pColors[best]));
            snaps.Add(new($"t={t}: Pick Shortest P{best + 1} (burst={bursts[best]})", $"P{best + 1} ran [{start}..{t}]; wait = {start} - {arrivals[best]} = {waits[best]}", t, (int[])waits.Clone(), (bool[])done.Clone(), [.. blocks]));
        }

        double avgWait = waits.Average();
        snaps.Add(new($"SJN Optimal Avg Wait = {avgWait:0.0}", $"SJN order P1->P4->P2->P3 gives avg wait {avgWait:0.0} (vs FCFS 4.5!)", t, (int[])waits.Clone(), (bool[])done.Clone(), [.. blocks]));

        string[] rowLabels = ["P1 (b=6)", "P2 (b=2)", "P3 (b=5)", "P4 (b=1)"];
        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Shortest Job Next (SJN / Non-Preemptive)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pGantt = new SKRect(24, 90, 610, 444);
            var pRight = new SKRect(626, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pGantt, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pGantt, "CPU Gantt Schedule", $"t = {s.Tick} / 14", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Wait Time Comparison", "Provably Optimal", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawGanttRows(canvas, pGantt, rowLabels, 14, s.Tick, s.Blocks);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 145f,
            [
                ("P1 (arr 0)", s.Done[0] ? $"wait = {s.WaitTimes[0]}" : "pending", pColors[0]),
                ("P2 (arr 1)", s.Done[1] ? $"wait = {s.WaitTimes[1]}" : "queued (b=2)", pColors[1]),
                ("P3 (arr 2)", s.Done[2] ? $"wait = {s.WaitTimes[2]}" : "queued (b=5)", pColors[2]),
                ("P4 (arr 3)", s.Done[3] ? $"wait = {s.WaitTimes[3]}" : "queued (b=1)", pColors[3]),
                ("SJN Avg Wait", s.Done.All(d => d) ? $"{s.WaitTimes.Average():0.0} ticks" : "computing...", RenderHelpers.Emerald),
                ("FCFS Avg Wait", "4.5 ticks (convoy!)", RenderHelpers.Rose)
            ], 32f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "P1"),
                (RenderHelpers.Emerald, "P4 (Shortest)"),
                (RenderHelpers.Amber, "P2"),
                (VisualizerPrimitives.Violet, "P3")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 25. flow-shop-scheduling: Johnson's 2-machine M1->M2 rule & makespan C_max
    // -------------------------------------------------------------------------
    private sealed record FlowShopSnapshot(
        string StepTitle,
        string Detail,
        string[] Slots,
        List<(int Row, int Start, int End, string Label, SKColor Color)> Blocks,
        int Makespan);

    private static void GenerateFlowShopScheduling(string outputPath)
    {
        // Jobs: J1(M1=5,M2=2), J2(M1=1,M2=6), J3(M1=9,M2=7), J4(M1=3,M2=4)
        int[] m1 = [5, 1, 9, 3];
        int[] m2 = [2, 6, 7, 4];
        SKColor[] jCols = [RenderHelpers.Cyan, RenderHelpers.Emerald, VisualizerPrimitives.Violet, RenderHelpers.Amber];

        var snaps = new List<FlowShopSnapshot>
        {
            new("Johnson's Rule: Initial Jobs", "4 jobs through M1 -> M2; pick min processing time each step", ["_", "_", "_", "_"], [], 0),
            new("Min = J2.M1 (1) -> Place Front", "Smallest time is J2 on M1 (1) -> assign J2 to front slot [0]", ["J2", "_", "_", "_"], [], 0),
            new("Min = J1.M2 (2) -> Place Back", "Next smallest is J1 on M2 (2) -> assign J1 to back slot [3]", ["J2", "_", "_", "J1"], [], 0),
            new("Min = J4.M1 (3) -> Front, J3 -> Slot 2", "J4 on M1 (3) takes slot [1]; J3 fills [2] -> Order: [J2, J4, J3, J1]", ["J2", "J4", "J3", "J1"], [], 0)
        };

        // Execute schedule for [J2(1), J4(3), J3(2), J1(0)]
        int[] order = [1, 3, 2, 0];
        var blocks = new List<(int Row, int Start, int End, string Label, SKColor Color)>();
        int t1 = 0, t2 = 0;
        foreach (int j in order)
        {
            int s1 = t1;
            t1 += m1[j];
            blocks.Add((0, s1, t1, $"J{j + 1}", jCols[j]));

            int s2 = Math.Max(t1, t2);
            t2 = s2 + m2[j];
            blocks.Add((1, s2, t2, $"J{j + 1}", jCols[j]));

            snaps.Add(new($"Schedule J{j + 1} on M1 & M2", $"J{j + 1}: M1[{s1}..{t1}] -> M2[{s2}..{t2}]; current C_max = {t2}", ["J2", "J4", "J3", "J1"], [.. blocks], t2));
        }

        string[] rowLabels = ["Machine M1", "Machine M2"];
        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Flow Shop Scheduling (Johnson's Rule)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pTop = new SKRect(24, 90, 876, 200);
            var pGantt = new SKRect(24, 214, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pTop, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pGantt, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pTop, "Johnson Sequence Slots (M1 min -> Front, M2 min -> Back)", "Optimal Perm", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pGantt, "Two-Machine Gantt Chart (M1 -> M2)", $"Makespan C_max = {s.Makespan}", RenderHelpers.Emerald);

            var slotFills = s.Slots.Select(sl => sl switch
            {
                "J1" => jCols[0],
                "J2" => jCols[1],
                "J3" => jCols[2],
                "J4" => jCols[3],
                _ => DarkSurface
            }).ToArray();
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pTop.Left + 140, 128, pTop.Right - 140, 190), s.Slots, slotFills, ["Slot 0", "Slot 1", "Slot 2", "Slot 3"]);

            VisualizerPrimitives.DrawGanttRows(canvas, pGantt, rowLabels, 22, s.Makespan, s.Blocks);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (jCols[1], "J2 (1,6)"),
                (jCols[3], "J4 (3,4)"),
                (jCols[2], "J3 (9,7)"),
                (jCols[0], "J1 (5,2)")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 26. token-bucket: Capacity B=5, refill r=1/tick, burst arrivals pass/drop
    // -------------------------------------------------------------------------
    private sealed record TbSnapshot(
        string StepTitle,
        string Detail,
        int Tick,
        int Tokens,
        int Incoming,
        int Accepted,
        int Dropped,
        int TotalAcc,
        int TotalDrop);

    private static void GenerateTokenBucket(string outputPath)
    {
        const int cap = 5;
        const int refill = 1;
        int[] arrivals = [0, 2, 0, 0, 4, 3, 1, 2]; // bursts at t=4 (4 pkts) & t=5 (3 pkts)
        int tokens = 3;
        int totAcc = 0, totDrop = 0;

        var snaps = new List<TbSnapshot>
        {
            new("Initial Token Bucket (B=5, r=1/t)", "Bucket starts with 3/5 tokens; each packet requires 1 token", 0, tokens, 0, 0, 0, 0, 0)
        };

        for (int t = 1; t < arrivals.Length; t++)
        {
            tokens = Math.Min(cap, tokens + refill);
            int inc = arrivals[t];
            int acc = Math.Min(tokens, inc);
            int drop = inc - acc;
            tokens -= acc;
            totAcc += acc;
            totDrop += drop;

            string msg = inc == 0
                ? $"No arrivals; +1 refill -> bucket at {tokens}/{cap} tokens"
                : (drop == 0
                    ? $"Refill +1; {inc} pkts arrive -> ALL {acc} accepted! ({tokens} tokens left)"
                    : $"Refill +1; {inc} pkts arrive -> {acc} accepted, {drop} DROPPED (bucket empty!)");
            snaps.Add(new($"Tick t={t}: {inc} Pkts Arrive", msg, t, tokens, inc, acc, drop, totAcc, totDrop));
        }

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Token Bucket Traffic Shaper", idx, snaps.Count, s.StepTitle, s.Detail);

            var pBucket = new SKRect(24, 90, 360, 444);
            var pStats = new SKRect(376, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pBucket, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pStats, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pBucket, "Token Bucket (Cap B=5)", $"{s.Tokens} / 5", RenderHelpers.Amber);
            VisualizerPrimitives.DrawPanelTitle(canvas, pStats, $"Tick t={s.Tick} Packet Decision", $"Drop = {s.Dropped}", s.Dropped > 0 ? RenderHelpers.Rose : RenderHelpers.Emerald);

            // Draw vertical bucket with 5 token slots
            var bucketWall = new SKRect(120, 150, 264, 410);
            DrawBox(canvas, bucketWall, DarkSurface, RenderHelpers.Cyan, 8f, 2.2f);
            using var tFont = new SKFont(bold, 13f);
            for (int slot = 0; slot < cap; slot++)
            {
                float sy = bucketWall.Bottom - 12f - (slot + 1) * 44f - slot * 4f;
                var tokRect = new SKRect(bucketWall.Left + 14f, sy, bucketWall.Right - 14f, sy + 42f);
                bool filled = slot < s.Tokens;
                DrawBox(canvas, tokRect, filled ? RenderHelpers.Amber : RenderHelpers.PanelBg, filled ? SKColor.Parse("#FDE68A") : RenderHelpers.PanelBorder, 6f, 1.5f);
                DrawCenteredText(canvas, filled ? "TOKEN" : "empty", tokRect.MidX, tokRect.MidY + 5f, tFont, filled ? DarkSurface : RenderHelpers.TextMuted, 100f);
            }

            // Arrival vs Accepted/Dropped strip
            int showLen = Math.Max(1, s.Incoming);
            var pLbls = new string[showLen];
            var pCols = new SKColor[showLen];
            for (int i = 0; i < showLen; i++)
            {
                if (s.Incoming == 0)
                {
                    pLbls[i] = "idle (+1 tok)";
                    pCols[i] = DarkSurface;
                }
                else if (i < s.Accepted)
                {
                    pLbls[i] = $"P{i + 1} PASS";
                    pCols[i] = RenderHelpers.Emerald;
                }
                else
                {
                    pLbls[i] = $"P{i + 1} DROP";
                    pCols[i] = RenderHelpers.Rose;
                }
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pStats.Left + 20, 145, pStats.Right - 20, 225), pLbls, pCols);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pStats, 255f,
            [
                ("Refill Rate", "r = +1 token/tick (capped at B=5)", RenderHelpers.Amber),
                ("Incoming Burst", $"{s.Incoming} packets at tick {s.Tick}", RenderHelpers.Cyan),
                ("This Tick", $"{s.Accepted} forwarded, {s.Dropped} dropped", s.Dropped > 0 ? RenderHelpers.Rose : RenderHelpers.Emerald),
                ("Cumulative", $"{s.TotalAcc} passed | {s.TotalDrop} dropped", RenderHelpers.TextPrimary)
            ], 32f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Amber, "Available Token"),
                (RenderHelpers.Emerald, "Forwarded Packet"),
                (RenderHelpers.Rose, "Dropped (No Token)")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 27. nagles-algorithm: Coalescing small TCP writes while unACKed in flight
    // -------------------------------------------------------------------------
    private sealed record NagleSnapshot(
        string StepTitle,
        string Detail,
        string AppInput,
        string SendBuffer,
        string InFlightPkt,
        string AckStatus,
        string Received,
        int PacketsSent);

    private static void GenerateNaglesAlgorithm(string outputPath)
    {
        var snaps = new List<NagleSnapshot>
        {
            new("App Writes 'H'", "No unACKed data in flight -> send Packet 1 ['H'] immediately!", "'H'", "", "PKT 1: \"H\"", "Waiting ACK1", "", 1),
            new("App Writes 'e' (In-Flight Busy)", "PKT 1 unACKed -> Nagle buffers 'e' instead of 1-byte packet!", "'H','e'", "e", "PKT 1: \"H\"", "In Transit", "H", 1),
            new("App Writes 'l', 'l' (Coalesced)", "Still waiting ACK1 -> buffer grows to \"ell\" (saved 2 headers!)", "'H','e','l','l'", "ell", "PKT 1: \"H\"", "ACK 1 returning", "H", 1),
            new("ACK 1 Arrives -> Flush \"ell\"!", "ACK 1 clears in-flight -> flush coalesced PKT 2 [\"ell\"]!", "'H','e','l','l'", "", "PKT 2: \"ell\"", "ACK 1 Received!", "H", 2),
            new("App Writes 'o', '!' (Buffered)", "PKT 2 in flight -> coalesce 'o','!' into buffer \"o!\"", "'H','e','l','l','o','!'", "o!", "PKT 2: \"ell\"", "ACK 2 returning", "Hell", 2),
            new("ACK 2 Arrives -> Flush \"o!\"", "Send PKT 3 [\"o!\"] -> 6 bytes sent in 3 packets (vs 6 without Nagle!)", "\"Hello!\"", "", "PKT 3: \"o!\"", "ACK 2 Received!", "Hello!", 3)
        };

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1250), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Nagle's Algorithm (TCP Small-Packet Coalescing)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pPipe = new SKRect(24, 90, 876, 265);
            var pInfo = new SKRect(24, 280, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pPipe, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pPipe, "TCP Sender -> Network -> Receiver", $"Packets Sent = {s.PacketsSent} / 6 writes", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Efficiency & Rule", "MSS = 4, RTT active", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawPipelineFlow(canvas, pPipe,
            [
                ("App Stream", s.AppInput, false, true),
                ("Send Buffer", s.SendBuffer.Length == 0 ? "[empty]" : $"\"{s.SendBuffer}\"", s.SendBuffer.Length > 0, false),
                ("Wire (In-Flight)", s.InFlightPkt, true, false),
                ("Receiver", s.Received.Length == 0 ? "..." : $"\"{s.Received}\"", false, s.Received == "Hello!")
            ]);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 326f,
            [
                ("Nagle Rule", "If (unACKed > 0 and buf < MSS): hold data in Send Buffer", RenderHelpers.Amber),
                ("ACK Channel", s.AckStatus, RenderHelpers.Cyan),
                ("Header Overhead", $"3 TCP/IP headers (120B) vs 6 headers (240B) = 50% saved", RenderHelpers.Emerald)
            ], 28f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Amber, "Coalescing Buffer"),
                (RenderHelpers.Cyan, "Single In-Flight Packet"),
                (RenderHelpers.Emerald, "Delivered Stream")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 28. petersons-algorithm: flag[0], flag[1], turn mutual exclusion interleaving
    // -------------------------------------------------------------------------
    private sealed record PetersonSnapshot(
        string StepTitle,
        string Detail,
        bool Flag0,
        bool Flag1,
        int Turn,
        string P0State,
        string P1State,
        bool P0InCs,
        bool P1InCs);

    private static void GeneratePetersonsAlgorithm(string outputPath)
    {
        var snaps = new List<PetersonSnapshot>
        {
            new("Initial Shared State", "Both P0 and P1 outside Critical Section; flag={F,F}, turn=0", false, false, 0, "Idle", "Idle", false, false),
            new("Both Assert Intent (flag=True)", "P0 sets flag[0]=T; P1 sets flag[1]=T concurrently", true, true, 0, "flag[0]=T", "flag[1]=T", false, false),
            new("P0 Yields Turn: turn = 1", "P0 executes turn = 1 (politely gives priority to P1)", true, true, 1, "turn = 1", "flag[1]=T", false, false),
            new("P1 Overwrites Turn: turn = 0!", "P1 executes turn = 0 -> last write wins! P0's wait (turn==1) is FALSE!", true, true, 0, "Check while", "turn = 0", false, false),
            new("P0 Enters Critical Section!", "P0 enters CS; P1 spins on while(flag[0] && turn==0)", true, true, 0, "IN CS!", "Spinning...", true, false),
            new("P0 Exits -> P1 Enters CS!", "P0 sets flag[0]=F; P1 sees flag[0]==F -> P1 enters CS!", false, true, 0, "Done", "IN CS!", false, true),
            new("P1 Exits Critical Section", "P1 sets flag[1]=F; mutual exclusion |CS| <= 1 preserved throughout!", false, false, 0, "Done", "Done", false, false)
        };

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Peterson's Mutual Exclusion Algorithm", idx, snaps.Count, s.StepTitle, s.Detail);

            var pP0 = new SKRect(24, 90, 294, 444);
            var pMem = new SKRect(310, 90, 590, 444);
            var pP1 = new SKRect(606, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pP0, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pMem, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pP1, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pP0, "Process P0", s.P0InCs ? "IN CS" : s.P0State, s.P0InCs ? RenderHelpers.Emerald : RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pMem, "Shared Memory & CS", $"|CS| = {(s.P0InCs ? 1 : 0) + (s.P1InCs ? 1 : 0)} <= 1", RenderHelpers.Amber);
            VisualizerPrimitives.DrawPanelTitle(canvas, pP1, "Process P1", s.P1InCs ? "IN CS" : s.P1State, s.P1InCs ? RenderHelpers.Emerald : VisualizerPrimitives.Violet);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pP0, 150f,
            [
                ("1", "flag[0] = true", s.Flag0 ? RenderHelpers.Cyan : RenderHelpers.TextMuted),
                ("2", "turn = 1", null),
                ("3", "while (flag[1] && turn==1)", s.P0State == "Check while" ? (SKColor?)RenderHelpers.Amber : null),
                ("4", "// CRITICAL SECTION", s.P0InCs ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                ("5", "flag[0] = false", !s.Flag0 && idx >= 5 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
            ], 34f);

            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pMem.Left + 18, 150, pMem.Right - 18, 225),
                [$"f[0]={(s.Flag0 ? "T" : "F")}", $"f[1]={(s.Flag1 ? "T" : "F")}", $"turn={s.Turn}"],
                [s.Flag0 ? RenderHelpers.Cyan : DarkSurface, s.Flag1 ? VisualizerPrimitives.Violet : DarkSurface, RenderHelpers.Amber]);

            var csBox = new SKRect(pMem.Left + 26, 265, pMem.Right - 26, 390);
            SKColor csCol = s.P0InCs || s.P1InCs ? RenderHelpers.Emerald : RenderHelpers.PanelBorder;
            DrawBox(canvas, csBox, s.P0InCs || s.P1InCs ? SKColor.Parse("#064E3B") : DarkSurface, csCol, 8f, 2f);
            using var csFont = new SKFont(bold, 16f);
            string csOccupant = s.P0InCs ? "CRITICAL SECTION: P0" : (s.P1InCs ? "CRITICAL SECTION: P1" : "CRITICAL SECTION: EMPTY");
            DrawCenteredText(canvas, csOccupant, csBox.MidX, csBox.MidY + 6f, csFont, csCol, csBox.Width - 16f);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pP1, 150f,
            [
                ("1", "flag[1] = true", s.Flag1 ? VisualizerPrimitives.Violet : RenderHelpers.TextMuted),
                ("2", "turn = 0", null),
                ("3", "while (flag[0] && turn==0)", s.P1State == "Spinning..." ? (SKColor?)RenderHelpers.Rose : null),
                ("4", "// CRITICAL SECTION", s.P1InCs ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                ("5", "flag[1] = false", !s.Flag1 && idx >= 6 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
            ], 34f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "P0 Active"),
                (VisualizerPrimitives.Violet, "P1 Active"),
                (RenderHelpers.Rose, "Busy Spin Wait"),
                (RenderHelpers.Emerald, "Exclusive Critical Section")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 29. dekkers-algorithm: Tie-breaking turn backoff avoiding livelock
    // -------------------------------------------------------------------------
    private sealed record DekkerSnapshot(
        string StepTitle,
        string Detail,
        bool Flag0,
        bool Flag1,
        int Turn,
        string P0State,
        string P1State,
        int CsOwner); // -1=none, 0=P0, 1=P1

    private static void GenerateDekkersAlgorithm(string outputPath)
    {
        var snaps = new List<DekkerSnapshot>
        {
            new("Initial State (turn = 1)", "P0 and P1 both want CS; turn = 1 favors P1 on tie", false, false, 1, "Idle", "Idle", -1),
            new("Both Set flag = True (Contention)", "P0 sets flag[0]=T, P1 sets flag[1]=T -> both enter while(flag[other])!", true, true, 1, "Contention!", "Contention!", -1),
            new("P0 Backs Off (turn != 0)", "P0 sees turn==1 != 0 -> P0 clears flag[0]=F and waits politely!", false, true, 1, "Backed off", "Checking", -1),
            new("P1 Enters Critical Section!", "P1 sees flag[0]==F -> exits loop and enters CS (no livelock!)", false, true, 1, "Wait turn==0", "IN CS!", 1),
            new("P1 Exits: Sets turn = 0, flag[1]=F", "P1 finishes CS, passes turn = 0 to P0, clears flag[1]=F", false, false, 0, "Wake up!", "Done", -1),
            new("P0 Re-Asserts & Enters CS!", "P0 sees turn==0, sets flag[0]=T, verifies flag[1]==F -> enters CS!", true, false, 0, "IN CS!", "Done", 0),
            new("P0 Exits Critical Section", "P0 sets turn=1, flag[0]=F -> bounded waiting & mutual exclusion!", false, false, 1, "Done", "Done", -1)
        };

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Dekker's Algorithm (Turn-Based Backoff)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pLeft = new SKRect(24, 90, 560, 444);
            var pRight = new SKRect(576, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRight, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Thread Interleaving & Shared Variables", $"turn = {s.Turn}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Dekker Protocol Logic", s.CsOwner >= 0 ? $"CS: P{s.CsOwner}" : "CS: Free", s.CsOwner >= 0 ? RenderHelpers.Emerald : RenderHelpers.Cyan);

            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pLeft.Left + 24, 145, pLeft.Right - 24, 220),
                [$"flag[0]={(s.Flag0 ? "T" : "F")}", $"flag[1]={(s.Flag1 ? "T" : "F")}", $"turn = {s.Turn}"],
                [s.Flag0 ? RenderHelpers.Cyan : DarkSurface, s.Flag1 ? VisualizerPrimitives.Violet : DarkSurface, RenderHelpers.Amber]);

            // Two thread status cards + CS card
            var box0 = new SKRect(pLeft.Left + 24, 250, pLeft.MidX - 10, 340);
            var box1 = new SKRect(pLeft.MidX + 10, 250, pLeft.Right - 24, 340);
            var boxCs = new SKRect(pLeft.Left + 24, 358, pLeft.Right - 24, 424);

            DrawBox(canvas, box0, s.CsOwner == 0 ? SKColor.Parse("#064E3B") : DarkSurface, s.P0State == "Backed off" ? RenderHelpers.Amber : RenderHelpers.Cyan, 8f, 2f);
            DrawBox(canvas, box1, s.CsOwner == 1 ? SKColor.Parse("#064E3B") : DarkSurface, RenderHelpers.Emerald, 8f, 2f);
            DrawBox(canvas, boxCs, s.CsOwner >= 0 ? SKColor.Parse("#064E3B") : DarkSurface, s.CsOwner >= 0 ? RenderHelpers.Emerald : RenderHelpers.PanelBorder, 8f, 2f);

            using var bFont = new SKFont(bold, 14f);
            DrawCenteredText(canvas, $"P0: {s.P0State}", box0.MidX, box0.MidY + 5f, bFont, RenderHelpers.TextPrimary, box0.Width - 16f);
            DrawCenteredText(canvas, $"P1: {s.P1State}", box1.MidX, box1.MidY + 5f, bFont, RenderHelpers.TextPrimary, box1.Width - 16f);
            DrawCenteredText(canvas, s.CsOwner >= 0 ? $"CRITICAL SECTION: P{s.CsOwner}" : "CRITICAL SECTION: EMPTY", boxCs.MidX, boxCs.MidY + 5f, bFont, s.CsOwner >= 0 ? RenderHelpers.Emerald : RenderHelpers.TextMuted, boxCs.Width - 20f);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 145f,
            [
                ("Entry", "flag[i] = true;", RenderHelpers.Cyan),
                ("Conflict", "while (flag[j]) {", RenderHelpers.Amber),
                ("Tie-Break", "  if (turn != i) {", RenderHelpers.Amber),
                ("Backoff", "    flag[i] = false;", RenderHelpers.Rose),
                ("Wait", "    while (turn != i);", RenderHelpers.TextMuted),
                ("Retry", "    flag[i] = true; } }", RenderHelpers.Cyan),
                ("Exit", "turn = j; flag[i] = false;", RenderHelpers.Emerald)
            ], 34f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "P0 Flag / Retry"),
                (RenderHelpers.Amber, "Backoff on turn != i"),
                (RenderHelpers.Emerald, "Critical Section Owner")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 30. lamport-timestamps: Space-time diagram C = max(C, msg_t) + 1
    // -------------------------------------------------------------------------
    private sealed record LamportEvent(int Proc, int SlotX, int Time, string Label, int? FromEventIdx);

    private static void GenerateLamportTimestamps(string outputPath)
    {
        // 3 processes: P1 (row 0), P2 (row 1), P3 (row 2)
        LamportEvent[] evs =
        [
            new(0, 1, 1, "e11: C=1", null),
            new(1, 1, 1, "e21: C=1", null),
            new(0, 2, 2, "send m1(2)", null),
            new(1, 3, 3, "recv m1 -> C=3", 2),
            new(2, 2, 1, "e31: C=1", null),
            new(1, 4, 4, "send m2(4)", null),
            new(2, 5, 5, "recv m2 -> C=5", 5),
            new(2, 6, 6, "send m3(6)", null),
            new(0, 7, 7, "recv m3 -> C=7", 7)
        ];

        string[] titles =
        [
            "Local Events: P1=1, P2=1",
            "P1 Sends m1 (t=2)",
            "P2 Receives m1 -> max(1,2)+1 = 3",
            "P3 Local e31=1, P2 Sends m2(4)",
            "P3 Receives m2 -> max(1,4)+1 = 5",
            "P3 Sends m3 (t=6) to P1",
            "P1 Receives m3 -> max(2,6)+1 = 7"
        ];
        int[] revealCounts = [2, 3, 4, 6, 7, 8, 9];
        string[] details =
        [
            "Each process starts with logical clock C=0; local events increment C += 1",
            "P1 increments C1=2 and sends message m1 tagged with timestamp t=2",
            "P2 receives m1(2): C2 = max(C2=1, 2) + 1 = 3 (causal ordering preserved!)",
            "P3 executes local e31 (C3=1); P2 increments C2=4 and sends m2(4)",
            "P3 receives m2(4): C3 = max(C3=1, 4) + 1 = 5",
            "P3 increments C3=6 and sends reply m3(6) back to P1",
            "P1 receives m3(6): C1 = max(C1=2, 6) + 1 = 7; all a -> b satisfy C(a) < C(b)!"
        ];

        var steps = revealCounts.Select((cnt, idx) => ((idx == revealCounts.Length - 1 ? 2500 : 1200), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Lamport Logical Timestamps", idx, revealCounts.Length, titles[idx], details[idx]);

            var pDiag = new SKRect(24, 90, 876, 360);
            var pRule = new SKRect(24, 372, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pDiag, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pRule, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pDiag, "Distributed Space-Time Diagram (P1, P2, P3)", $"{cnt}/{evs.Length} events", RenderHelpers.Cyan);

            float[] rowY = [175f, 245f, 315f];
            float leftX = 110f, rightX = 835f;
            float MapSlot(int sx) => leftX + (sx / 7.5f) * (rightX - leftX);

            using var pFont = new SKFont(bold, 13.5f);
            using var lineP = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 2f, IsAntialias = true };
            for (int r = 0; r < 3; r++)
            {
                DrawLeftText(canvas, $"P{r + 1}", 48f, rowY[r] + 5f, pFont, RenderHelpers.TextPrimary, 45f);
                canvas.DrawLine(leftX - 15f, rowY[r], rightX, rowY[r], lineP);
            }

            // Build graph nodes & edges for revealed events
            var gNodes = new List<GraphNode>();
            var gEdges = new List<GraphEdge>();
            for (int i = 0; i < cnt; i++)
            {
                var e = evs[i];
                bool isNew = i >= (idx > 0 ? revealCounts[idx - 1] : 0);
                var st = isNew ? NodeVisState.Active : (e.FromEventIdx.HasValue ? NodeVisState.Path : NodeVisState.Visited);
                gNodes.Add(new($"e{i}", MapSlot(e.SlotX), rowY[e.Proc], e.Time.ToString(), e.Label, st));
                if (e.FromEventIdx.HasValue && e.FromEventIdx.Value < cnt)
                    gEdges.Add(new(e.FromEventIdx.Value, i, "msg", isNew ? EdgeVisState.Active : EdgeVisState.Path, true));
            }
            VisualizerPrimitives.DrawGraph(canvas, pDiag, gNodes, gEdges, 17f);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pRule, 400f,
            [
                ("Clock Rule", "Local/Send: C_i += 1  |  Recv(m, t): C_i = max(C_i, t) + 1", RenderHelpers.Cyan),
                ("Invariant", "Happened-Before (a -> b) => C(a) < C(b) (strictly monotonic)", RenderHelpers.Emerald)
            ], 24f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "New Event / Message"),
                (RenderHelpers.Emerald, "Causal Receive Update"),
                (RenderHelpers.TextMuted, "Local Clock Tick")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 31. shadow-paging: Copy-on-write page tables + atomic root pointer flip
    // -------------------------------------------------------------------------
    private sealed record ShadowSnapshot(
        string StepTitle,
        string Detail,
        int[] ShadowPt,
        int[] CurrentPt,
        string[] Blocks,
        bool RootAtCurrent,
        int? DirtyPage);

    private static void GenerateShadowPaging(string outputPath)
    {
        var snaps = new List<ShadowSnapshot>
        {
            new("Initial Consistent State", "Master Root -> Shadow PT; pages P0..P3 map to blocks B0..B3", [0, 1, 2, 3], [0, 1, 2, 3], ["P0", "P1", "P2", "P3", "free", "free"], false, null),
            new("Write P1 (Copy-on-Write -> B4)", "Allocate B4 for P1'; Current PT[1]=B4 while Shadow PT[1] stays B1!", [0, 1, 2, 3], [0, 4, 2, 3], ["P0", "P1", "P2", "P3", "P1'", "free"], false, 1),
            new("Write P3 (Copy-on-Write -> B5)", "Allocate B5 for P3'; Current PT[3]=B5 (zero in-place overwrites!)", [0, 1, 2, 3], [0, 4, 2, 5], ["P0", "P1", "P2", "P3", "P1'", "P3'"], false, 3),
            new("Crash-Safety Check (Pre-Commit)", "If power fails now: Root still points to Shadow PT -> clean P0..P3!", [0, 1, 2, 3], [0, 4, 2, 5], ["P0", "P1", "P2", "P3", "P1'", "P3'"], false, null),
            new("Flush Dirty Blocks & Sync PT", "Flush B4(P1'), B5(P3') and Current PT to durable disk before commit", [0, 1, 2, 3], [0, 4, 2, 5], ["P0", "P1", "P2", "P3", "P1'", "P3'"], false, null),
            new("Atomic Root Pointer Flip (Commit!)", "Single atomic write flips Master Root -> Current PT! Old B1,B3 freed", [0, 1, 2, 3], [0, 4, 2, 5], ["P0", "old", "P2", "old", "P1'", "P3'"], true, null)
        };

        var steps = snaps.Select((s, idx) => ((idx == snaps.Count - 1 ? 2500 : 1250), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Shadow Paging (Copy-on-Write Recovery)", idx, snaps.Count, s.StepTitle, s.Detail);

            var pMain = new SKRect(24, 90, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pMain, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, pMain, "Page Tables & Physical Disk Blocks", s.RootAtCurrent ? "COMMITTED (Root -> Current)" : "Root -> Shadow PT", s.RootAtCurrent ? RenderHelpers.Emerald : RenderHelpers.Amber);

            using var fBold = new SKFont(bold, 12.5f);
            using var fReg = new SKFont(reg, 11.5f);

            // Master Root box
            var rootRect = new SKRect(50, 235, 185, 295);
            DrawBox(canvas, rootRect, s.RootAtCurrent ? SKColor.Parse("#064E3B") : SKColor.Parse("#78350F"), s.RootAtCurrent ? RenderHelpers.Emerald : RenderHelpers.Amber, 8f, 2.2f);
            DrawCenteredText(canvas, "MASTER ROOT", rootRect.MidX, rootRect.MidY - 2f, fBold, RenderHelpers.TextPrimary, 120f);
            DrawCenteredText(canvas, s.RootAtCurrent ? "-> Current PT" : "-> Shadow PT", rootRect.MidX, rootRect.MidY + 16f, fReg, s.RootAtCurrent ? RenderHelpers.Emerald : RenderHelpers.Amber, 120f);

            // Shadow PT (top) & Current PT (bottom)
            var shRect = new SKRect(250, 138, 465, 252);
            var curRect = new SKRect(250, 290, 465, 404);
            DrawBox(canvas, shRect, DarkSurface, !s.RootAtCurrent ? RenderHelpers.Amber : RenderHelpers.PanelBorder, 8f, !s.RootAtCurrent ? 2.2f : 1.3f);
            DrawBox(canvas, curRect, DarkSurface, s.RootAtCurrent ? RenderHelpers.Emerald : RenderHelpers.Cyan, 8f, s.RootAtCurrent ? 2.2f : 1.6f);
            DrawLeftText(canvas, "Shadow PT (Read-Only)", shRect.Left + 12f, shRect.Top + 20f, fBold, RenderHelpers.Amber, 190f);
            DrawLeftText(canvas, "Current PT (Active)", curRect.Left + 12f, curRect.Top + 20f, fBold, s.RootAtCurrent ? RenderHelpers.Emerald : RenderHelpers.Cyan, 190f);

            for (int p = 0; p < 4; p++)
            {
                DrawLeftText(canvas, $"P{p} -> B{s.ShadowPt[p]}", shRect.Left + 16f + (p % 2) * 100f, shRect.Top + 52f + (p / 2) * 34f, fReg, RenderHelpers.TextPrimary, 95f);
                bool cow = s.CurrentPt[p] != s.ShadowPt[p];
                DrawLeftText(canvas, $"P{p} -> B{s.CurrentPt[p]}", curRect.Left + 16f + (p % 2) * 100f, curRect.Top + 52f + (p / 2) * 34f, fReg, cow ? RenderHelpers.Cyan : RenderHelpers.TextPrimary, 95f);
            }

            // Root pointer arrow
            using var ptrP = new SKPaint { Color = s.RootAtCurrent ? RenderHelpers.Emerald : RenderHelpers.Amber, StrokeWidth = 2.6f, IsAntialias = true };
            float targetY = s.RootAtCurrent ? curRect.MidY : shRect.MidY;
            canvas.DrawLine(rootRect.Right, rootRect.MidY, shRect.Left, targetY, ptrP);

            // Physical disk blocks B0..B5
            for (int b = 0; b < 6; b++)
            {
                float bx = 560f + (b % 2) * 145f;
                float by = 140f + (b / 2) * 95f;
                var bRect = new SKRect(bx, by, bx + 125f, by + 74f);
                string content = s.Blocks[b];
                bool isNew = b >= 4 && content != "free";
                bool isOld = content == "old";
                SKColor bdr = isNew ? (s.RootAtCurrent ? RenderHelpers.Emerald : RenderHelpers.Cyan) : (isOld ? RenderHelpers.Rose : RenderHelpers.PanelBorder);
                SKColor bg = isOld ? SKColor.Parse("#4C0519") : (isNew ? SKColor.Parse("#164E63") : DarkSurface);
                DrawBox(canvas, bRect, bg, bdr, 7f, 1.8f);
                DrawCenteredText(canvas, $"Block B{b}", bRect.MidX, bRect.Top + 26f, fBold, RenderHelpers.TextMuted, 110f);
                DrawCenteredText(canvas, content, bRect.MidX, bRect.Top + 52f, fBold, isNew ? RenderHelpers.Cyan : RenderHelpers.TextPrimary, 110f);
            }

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Amber, "Shadow PT (Crash-Safe)"),
                (RenderHelpers.Cyan, "Copy-on-Write Block"),
                (RenderHelpers.Emerald, "Atomic Root Commit"),
                (RenderHelpers.Rose, "Reclaimed Old Block")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // -------------------------------------------------------------------------
    // 32. scheduling-and-concurrency (Category Guide): 4-panel systems overview
    // -------------------------------------------------------------------------
    private static void GenerateSchedulingAndConcurrency(string outputPath)
    {
        int[] bucketTokens = [4, 3, 4, 2, 1, 2, 3];
        string[] petersonPhase = ["Idle", "flag=T", "turn=1", "P0 in CS", "P1 spins", "P1 in CS", "Both Free"];
        int[][] lamportClocks =
        [
            [1, 1, 0],
            [2, 1, 1],
            [2, 3, 1],
            [2, 4, 2],
            [2, 4, 5],
            [3, 4, 6],
            [7, 4, 6]
        ];
        string[] titles =
        [
            "Tick 0: Initialize 4 Subsystems",
            "Tick 1: CPU Dispatch & Mutex Intent",
            "Tick 2: Burst Arrival & Causal Send",
            "Tick 3: Quantum Preemption & CS Entry",
            "Tick 4: Token Drain & Clock Update",
            "Tick 5: Mutex Handoff & Refill",
            "Tick 6: Synchronized Systems Summary"
        ];

        var steps = Enumerable.Range(0, 7).Select(f => ((f == 6 ? 2500 : 1150), (Action<SKCanvas, SKTypeface, SKTypeface>)((canvas, reg, bold) =>
        {
            VisualizerPrimitives.DrawTitleHeader(canvas, "Scheduling, Networking & Concurrency Guide", f, 7, titles[f], "Multi-domain tick trace: CPU Round-Robin | Token Bucket | Peterson Mutex | Lamport Clocks");

            var pTL = new SKRect(24, 88, 442, 260);
            var pTR = new SKRect(458, 88, 876, 260);
            var pBL = new SKRect(24, 272, 442, 444);
            var pBR = new SKRect(458, 272, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pTL, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pTR, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pBL, 10);
            RenderHelpers.DrawRoundedPanel(canvas, pBR, 10);

            VisualizerPrimitives.DrawPanelTitle(canvas, pTL, "1. CPU Scheduling (RR q=2)", $"t = {f}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pTR, "2. Token Bucket (Cap=5)", $"{bucketTokens[f]}/5 tok", RenderHelpers.Amber);
            VisualizerPrimitives.DrawPanelTitle(canvas, pBL, "3. Mutual Exclusion (Peterson)", petersonPhase[f], RenderHelpers.Emerald);
            VisualizerPrimitives.DrawPanelTitle(canvas, pBR, "4. Lamport Logical Clocks", $"C=[{string.Join(",", lamportClocks[f])}]", VisualizerPrimitives.Violet);

            // TL: Gantt up to tick f
            var gBlocks = new List<(int Row, int Start, int End, string Label, SKColor Color)>
            {
                (0, 0, Math.Min(2, f), "P1", RenderHelpers.Cyan)
            };
            if (f > 2) gBlocks.Add((1, 2, Math.Min(4, f), "P2", RenderHelpers.Amber));
            if (f > 4) gBlocks.Add((0, 4, Math.Min(6, f), "P1", RenderHelpers.Cyan));
            VisualizerPrimitives.DrawGanttRows(canvas, pTL, ["P1", "P2"], 6, f, gBlocks);

            // TR: Token Bucket cells
            var tLbls = Enumerable.Range(0, 5).Select(i => i < bucketTokens[f] ? "TOK" : "-").ToArray();
            var tCols = Enumerable.Range(0, 5).Select(i => i < bucketTokens[f] ? RenderHelpers.Amber : DarkSurface).ToArray();
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pTR.Left + 24, 150, pTR.Right - 24, 218), tLbls, tCols);

            // BL: Peterson CS state
            bool p0Cs = f == 3 || f == 4;
            bool p1Cs = f == 5;
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pBL.Left + 24, 330, pBL.Right - 24, 405),
                [p0Cs ? "P0: IN CS" : "P0: wait/idle", p1Cs ? "P1: IN CS" : (f == 4 ? "P1: spin" : "P1: idle")],
                [p0Cs ? RenderHelpers.Emerald : DarkSurface, p1Cs ? RenderHelpers.Emerald : (f == 4 ? RenderHelpers.Rose : DarkSurface)]);

            // BR: Lamport clocks
            var lc = lamportClocks[f];
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(pBR.Left + 24, 330, pBR.Right - 24, 405),
                [$"P1: C={lc[0]}", $"P2: C={lc[1]}", $"P3: C={lc[2]}"],
                [RenderHelpers.Cyan, VisualizerPrimitives.Violet, RenderHelpers.Emerald]);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "CPU Slice / P1"),
                (RenderHelpers.Amber, "Token Refill/Burst"),
                (RenderHelpers.Emerald, "Critical Section"),
                (VisualizerPrimitives.Violet, "Logical Clocks")
            ]);
        }))).ToList();

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }
}

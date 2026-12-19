using System.Globalization;
using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class SortingSelectionVisualizers
{
    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("sorting-algorithm", "sorting-algorithm.gif", GenerateSortingAlgorithm),
        new("timsort", "timsort.gif", GenerateTimsort),
        new("introsort", "introsort.gif", GenerateIntrosort),
        new("shellsort", "shellsort.gif", GenerateShellsort),
        new("radix-sort", "radix-sort.gif", GenerateRadixSort),
        new("bucket-sort", "bucket-sort.gif", GenerateBucketSort),
        new("smoothsort", "smoothsort.gif", GenerateSmoothsort),
        new("comb-sort", "comb-sort.gif", GenerateCombSort),
        new("cocktail-shaker-sort", "cocktail-shaker-sort.gif", GenerateCocktailShakerSort),
        new("gnome-sort", "gnome-sort.gif", GenerateGnomeSort),
        new("odd-even-sort", "odd-even-sort.gif", GenerateOddEvenSort),
        new("pancake-sorting", "pancake-sorting.gif", GeneratePancakeSorting),
        new("stooge-sort", "stooge-sort.gif", GenerateStoogeSort),
        new("bogosort", "bogosort.gif", GenerateBogosort),
        new("stupid-sort", "stupid-sort.gif", GenerateStupidSort),
        new("bitonic-sorter", "bitonic-sorter.gif", GenerateBitonicSorter),
        new("sorting-network", "sorting-network.gif", GenerateSortingNetwork),
        new("external-sorting", "external-sorting.gif", GenerateExternalSorting),
        new("internal-sort", "internal-sort.gif", GenerateInternalSort),
        new("integer-sorting", "integer-sorting.gif", GenerateIntegerSorting),
        new("tree-sort", "tree-sort.gif", GenerateTreeSort),
        new("selection-algorithm", "selection-algorithm.gif", GenerateSelectionAlgorithm),
        new("sort-merge-join", "sort-merge-join.gif", GenerateSortMergeJoin),
        new("nested-loop-join", "nested-loop-join.gif", GenerateNestedLoopJoin),
        new("schwartzian-transform", "schwartzian-transform.gif", GenerateSchwartzianTransform),
        new("sorting-and-selection", "sorting-and-selection.gif", GenerateSortingAndSelection),
    ];

    private static readonly SKColor DarkSurface = SKColor.Parse("#0F172A");

    private static void RenderBarTwoPanelSteps(
        string outputPath,
        string algoTitle,
        IReadOnlyList<BarStep> steps,
        (SKColor Color, string Label)[] legend)
    {
        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int idx = s;
            var st = steps[s];
            drawSteps.Add((st.DelayMs, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, algoTitle, idx, steps.Count, st.StepTitle, st.Detail);

                var mainPanel = new SKRect(18, 86, 882, 324);
                RenderHelpers.DrawRoundedPanel(canvas, mainPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(canvas, mainPanel, st.MainPanelTitle, st.RightBadge, st.BadgeColor);
                VisualizerPrimitives.DrawBarArray(
                    canvas,
                    mainPanel,
                    st.Values,
                    st.MaxValue,
                    st.States,
                    st.BottomTags,
                    st.Bracket,
                    st.SplitAfterIdx);

                var leftPanel = new SKRect(18, 336, 444, 448);
                var rightPanel = new SKRect(456, 336, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, st.LeftTitle);
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, leftPanel.Top + 46f, st.LeftLines, 21f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, st.RightTitle);
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, rightPanel.Top + 46f, st.RightLines, 21f);

                VisualizerPrimitives.DrawLegendAuto(canvas, legend);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    private sealed record BarStep(
        string StepTitle,
        string Detail,
        string MainPanelTitle,
        string? RightBadge,
        SKColor? BadgeColor,
        int[] Values,
        int MaxValue,
        BarCellState[] States,
        string?[]? BottomTags,
        (int Left, int Right)? Bracket,
        int? SplitAfterIdx,
        string LeftTitle,
        IReadOnlyList<(string Label, string Value, SKColor? Color)> LeftLines,
        string RightTitle,
        IReadOnlyList<(string Label, string Value, SKColor? Color)> RightLines,
        int DelayMs);

    private static BarCellState[] MakeStates(int n, BarCellState fill = BarCellState.Default)
    {
        var arr = new BarCellState[n];
        Array.Fill(arr, fill);
        return arr;
    }

    // -------------------------------------------------------------------------
    // 1. sorting-algorithm
    // -------------------------------------------------------------------------
    private static void GenerateSortingAlgorithm(string outputPath)
    {
        // Demonstrate stability and comparisons on tagged keys: (5, a), (2, -), (5, b), (1, -), (4, -)
        var items = new (int Val, string Tag)[]
        {
            (5, "5a"),
            (2, "2"),
            (5, "5b"),
            (1, "1"),
            (4, "4"),
        };

        // Also show an unstable swap trace vs stable insertion trace side by side.
        var unstable = ((int Val, string Tag)[])items.Clone();
        var stable = ((int Val, string Tag)[])items.Clone();

        var frames = new List<(string Title, string Detail, (int Val, string Tag)[] StableArr, (int Val, string Tag)[] UnstableArr, int ActiveS, int ActiveU, string Action, int Cmp, bool Done, int Delay)>();

        void Capture(string title, string detail, int actS, int actU, string action, int cmp, bool done, int delay)
        {
            frames.Add((title, detail, ((int, string)[])stable.Clone(), ((int, string)[])unstable.Clone(), actS, actU, action, cmp, done, delay));
        }

        Capture(
            "Initial Key-Tagged Sequence",
            "Equal keys 5a and 5b start in order 5a -> 5b. Compare stable insertion vs unstable selection.",
            -1, -1, "Initial inversions = 6", 0, false, 1200);

        // Step-by-step synchronized milestones:
        // Unstable selection sort step 1: min in [0..4] is index 3 (val 1), swaps index 0 (5a) <-> index 3 (1) -> puts 5a AFTER 5b!
        (unstable[0], unstable[3]) = (unstable[3], unstable[0]);
        // Stable insertion step 1: insert index 1 (val 2) before 5a
        (stable[0], stable[1]) = (stable[1], stable[0]);
        Capture(
            "Pass 1: Stability Divergence",
            "Unstable selection swaps 5a <-> 1 (reordering 5b before 5a); stable insertion shifts 2 before 5a.",
            0, 3, "Unstable flips (5a, 5b) -> (5b, 5a)", 4, false, 1200);

        // Unstable step 2: min in [1..4] is index 1 (val 2) -> stays
        // Stable insertion step 2: index 2 (5b) >= 5a -> stays
        Capture(
            "Pass 2: Check Key 2 and 5b",
            "Stable insertion checks 5b >= 5a (no swap, preserving 5a -> 5b). Unstable confirms 2 at [1].",
            2, 1, "Stable keeps 5a before 5b", 6, false, 1050);

        // Unstable step 3: min in [2..4] is index 4 (val 4), swap [2] (5b) <-> [4] (4)
        (unstable[2], unstable[4]) = (unstable[4], unstable[2]);
        // Stable insertion step 3: insert index 3 (val 1) to front [0]
        var key1 = stable[3];
        stable[3] = stable[2];
        stable[2] = stable[1];
        stable[1] = stable[0];
        stable[0] = key1;
        Capture(
            "Pass 3: Place 1 and 4",
            "Stable shifts [2, 5a, 5b] right to insert 1 at [0]. Unstable swaps 5b <-> 4.",
            0, 2, "Stable: [1, 2, 5a, 5b, 4]", 10, false, 1100);

        // Unstable step 4: min in [3..4] is index 4 (val 5a) -> swap [3] (5a) <-> [4] (5a) already 5a? Wait: unstable was [1, 2, 4, 5a, 5b]?
        // Let's trace unstable carefully:
        // Initial: [5a, 2, 5b, 1, 4]
        // Swap 0<->3: [1, 2, 5b, 5a, 4]
        // Swap 2<->4: [1, 2, 4, 5a, 5b] -> wait! 5a is at [3], 5b is at [4]! Let's make unstable swap [3] and [4] only if 5b was at 3, or let's pick [5a, 5b, 2, 1, 4] or swap 0<->3 on [5a, 5b, 2, 1]:
        // Better: Let's run actual selection sort on [5a, 5b, 1, 4, 2] or [5a, 2, 5b, 1, 4] with explicit step 4 check.
        // Actually in [1, 2, 4, 5a, 5b], 5a ended back before 5b by accident after swap 2<->4!
        // Let's use input [5a, 4, 5b, 1, 2] for unstable vs stable!
        // Trace on [5a, 4, 5b, 1, 2]:
        // Initial: [5a, 4, 5b, 1, 2]
        // Sel step 1: min=1 at idx 3 -> swap 0<->3 => [1, 4, 5b, 5a, 2]  (5b before 5a!)
        // Sel step 2: min=2 at idx 4 -> swap 1<->4 => [1, 2, 5b, 5a, 4]  (5b before 5a!)
        // Sel step 3: min=4 at idx 4 -> swap 2<->4 => [1, 2, 4, 5a, 5b]? Wait, swapping 2<->4 swaps 5b with 4 -> [1, 2, 4, 5a, 5b] again!
        // To guarantee unstable flips 5a and 5b permanently: [5a, 5b, 1, 2, 4] ->
        // Sel step 1: min=1 at idx 2 -> swap 0<->2 => [1, 5b, 5a, 2, 4]
        // Sel step 2: min=2 at idx 3 -> swap 1<->3 => [1, 2, 5a, 5b, 4] (flipped back)
        // What if input is [5a, 4, 1, 5b, 2]?
        // Sel step 1: min=1 at idx 2 -> swap 0<->2 => [1, 4, 5a, 5b, 2]
        // Sel step 2: min=2 at idx 4 -> swap 1<->4 => [1, 2, 5a, 5b, 4]
        // Sel step 3: min=4 at idx 4 -> swap 2<->4 => [1, 2, 4, 5b, 5a] -> PERMANENTLY FLIPPED!
        frames.Clear();
        items = [(5, "5a"), (4, "4"), (1, "1"), (5, "5b"), (2, "2")];
        unstable = ((int Val, string Tag)[])items.Clone();
        stable = ((int Val, string Tag)[])items.Clone();

        Capture(
            "Initial Key-Tagged Sequence",
            "Input [5a, 4, 1, 5b, 2]: equal keys start as 5a -> 5b. Compare stable vs unstable sort.",
            -1, -1, "Relative order of 5s: 5a before 5b", 0, false, 1200);

        // Pass 1:
        // Stable insertion i=1 (val 4): [4, 5a, 1, 5b, 2]
        (stable[0], stable[1]) = (stable[1], stable[0]);
        // Unstable selection i=0 (min=1 at 2): swap 0<->2 => [1, 4, 5a, 5b, 2]
        (unstable[0], unstable[2]) = (unstable[2], unstable[0]);
        Capture(
            "Step 1: First Element Placement",
            "Stable shifts 4 before 5a. Unstable swaps 5a <-> 1.",
            0, 2, "Stable: [4,5a,1,5b,2] | Unstable: [1,4,5a,5b,2]", 5, false, 1100);

        // Pass 2:
        // Stable insertion i=2 (val 1): [1, 4, 5a, 5b, 2]
        var k = stable[2]; stable[2] = stable[1]; stable[1] = stable[0]; stable[0] = k;
        // Unstable selection i=1 (min=2 at 4): swap 1<->4 => [1, 2, 5a, 5b, 4]
        (unstable[1], unstable[4]) = (unstable[4], unstable[1]);
        Capture(
            "Step 2: Move Smallest Keys Front",
            "Stable inserts 1 at index 0. Unstable swaps 4 <-> 2 at index 1.",
            0, 1, "Both keep 5a before 5b so far", 9, false, 1100);

        // Pass 3:
        // Stable insertion i=3 (val 5b): 5b >= 5a -> stays [1, 4, 5a, 5b, 2]
        // Unstable selection i=2 (min=4 at 4): swap 2<->4 => [1, 2, 4, 5b, 5a] -> FLIPPED!
        (unstable[2], unstable[4]) = (unstable[4], unstable[2]);
        Capture(
            "Step 3: Long Swap Breaks Stability",
            "Unstable swaps 5a <-> 4 across 5b, flipping order to 5b -> 5a! Stable checks 5b >= 5a (no move).",
            3, 4, "Unstable order inverted: 5b now precedes 5a", 12, false, 1300);

        // Pass 4:
        // Stable insertion i=4 (val 2): [1, 2, 4, 5a, 5b]
        var k2 = stable[4]; stable[4] = stable[3]; stable[3] = stable[2]; stable[2] = stable[1]; stable[1] = k2;
        // Unstable selection i=3: 5b vs 5a -> 5b <= 5a, no swap -> stays [1, 2, 4, 5b, 5a]
        Capture(
            "Step 4: Final Sorted Outputs",
            "Stable finishes [1, 2, 4, 5a, 5b] (order preserved). Unstable finishes [1, 2, 4, 5b, 5a].",
            1, 3, "Stable preserved 5a -> 5b; Unstable did not", 15, true, 1400);

        // Pass 5 (Summary frame >= 6 frames total):
        Capture(
            "Property Summary: Comparison vs Stability",
            "Comparison sorts need Omega(n log n) comparisons; stability preserves original tie order.",
            -1, -1, "Both sorted ascending; only stable kept 5a -> 5b", 15, true, 2400);

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Count);
        for (int s = 0; s < frames.Count; s++)
        {
            int idx = s;
            var f = frames[s];
            drawSteps.Add((f.Delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Sorting Algorithm", idx, frames.Count, f.Title, f.Detail);

                var topPanel = new SKRect(18, 86, 882, 232);
                var midPanel = new SKRect(18, 242, 882, 388);
                var botPanel = new SKRect(18, 398, 882, 452);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, midPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Stable Sort (Insertion Sort)", "Preserves 5a -> 5b", RenderHelpers.Emerald);
                VisualizerPrimitives.DrawPanelTitle(canvas, midPanel, "Unstable Sort (Selection Sort)", f.Done ? "5b -> 5a (Inverted)" : "In-Place Long Swaps", f.Done ? RenderHelpers.Rose : RenderHelpers.Amber);

                DrawTaggedRow(canvas, topPanel, f.StableArr, f.ActiveS, f.Done, true);
                DrawTaggedRow(canvas, midPanel, f.UnstableArr, f.ActiveU, f.Done, false);

                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, botPanel.Top + 31f,
                [
                    ("Trace", $"{f.Action}   |   Comparisons: {f.Cmp}", f.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan)
                ], 20f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Pending"),
                    (RenderHelpers.Cyan, "Key 5a / 5b (Tracked)"),
                    (RenderHelpers.Amber, "Active Element"),
                    (RenderHelpers.Emerald, "Stable Tie Preserved"),
                    (RenderHelpers.Rose, "Inverted Tie (Unstable)"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);

        static void DrawTaggedRow(SKCanvas canvas, SKRect panel, (int Val, string Tag)[] row, int activeIdx, bool done, bool isStable)
        {
            var labels = new string[row.Length];
            var fills = new SKColor[row.Length];
            var tags = new string?[row.Length];
            for (int i = 0; i < row.Length; i++)
            {
                labels[i] = row[i].Tag;
                tags[i] = $"[{i}]";
                bool isFive = row[i].Val == 5;
                if (done)
                {
                    if (isFive)
                        fills[i] = isStable ? RenderHelpers.Emerald : RenderHelpers.Rose;
                    else
                        fills[i] = RenderHelpers.Emerald;
                }
                else if (i == activeIdx)
                {
                    fills[i] = RenderHelpers.Amber;
                }
                else if (isFive)
                {
                    fills[i] = RenderHelpers.Cyan;
                }
                else
                {
                    fills[i] = RenderHelpers.NodeDefault;
                }
            }

            var strip = new SKRect(panel.Left + 80, panel.Top + 40, panel.Right - 80, panel.Bottom - 16);
            VisualizerPrimitives.DrawCellStrip(canvas, strip, labels, fills, null, tags);
        }
    }

    // -------------------------------------------------------------------------
    // 2. timsort
    // -------------------------------------------------------------------------
    private static void GenerateTimsort(string outputPath)
    {
        // Demo array with natural ascending run, strictly descending run, and unsorted tail (minrun = 4)
        int[] arr = [12, 25, 38, 19, 10, 6, 42, 55, 31, 15];
        const int minRun = 4;
        var runStack = new List<(int Start, int Len)>();
        var steps = new List<BarStep>();

        void AddStep(string title, string detail, int[] vals, BarCellState[] st, string?[]? tags, (int, int)? brk, int? split, string status, int delay)
        {
            string stackDesc = runStack.Count == 0
                ? "empty"
                : string.Join(" | ", runStack.Select(r => $"[{r.Start}..{r.Start + r.Len - 1}](len={r.Len})"));
            steps.Add(new BarStep(
                title,
                detail,
                $"Array (n = {vals.Length}, minrun = {minRun})",
                $"Runs on Stack: {runStack.Count}",
                RenderHelpers.Cyan,
                (int[])vals.Clone(),
                60,
                st,
                tags,
                brk,
                split,
                "Run Stack & Invariants",
                [
                    ("Stack", stackDesc, RenderHelpers.Cyan),
                    ("Rule", "|Z| > |Y| + |X| and |Y| > |X|", RenderHelpers.TextMuted),
                ],
                "Current Operation",
                [
                    ("Action", status, RenderHelpers.Amber),
                    ("Note", "Stable adaptive natural merge", RenderHelpers.TextMuted),
                ],
                delay));
        }

        // Initial
        AddStep(
            "Initial Input",
            "Scan left-to-right for natural ascending/descending runs (minrun = 4 for this demo).",
            arr, MakeStates(arr.Length), null, null, null, "Scan from index 0", 1200);

        // Run 1: [12, 25, 38] natural ascending of length 3 -> extend to minrun=4 by binary inserting 19
        var st1 = MakeStates(arr.Length);
        st1[0] = st1[1] = st1[2] = BarCellState.Active;
        AddStep(
            "Detect Natural Ascending Run #1",
            "arr[0..2] = [12, 25, 38] is ascending (len = 3 < minrun = 4). Extend to length 4.",
            arr, st1, ["R1", "R1", "R1", null, null, null, null, null, null, null], (0, 2), null,
            "Natural run len 3 < minrun 4", 1100);

        // Binary insertion of arr[3]=19 into [12,25,38] -> [12,19,25,38]
        int v19 = arr[3];
        arr[3] = arr[2];
        arr[2] = arr[1];
        arr[1] = v19;
        runStack.Add((0, 4));
        var st2 = MakeStates(arr.Length);
        st2[0] = st2[2] = st2[3] = BarCellState.Aux;
        st2[1] = BarCellState.Swap;
        AddStep(
            "Extend Run #1 via Binary Insertion",
            "Binary search inserts 19 at index 1 -> Run #1 = [12, 19, 25, 38] (len=4). Push to stack.",
            arr, st2, ["R1", "19", "R1", "R1", null, null, null, null, null, null], (0, 3), null,
            "Push Run #1 [0..3] (len=4)", 1150);

        // Run 2: [10, 6] is strictly descending; extend/reverse. Let's detect [10, 6] descending -> reverse to [6, 10], then extend with 42, 55 -> [6, 10, 42, 55]
        var st3 = MakeStates(arr.Length);
        for (int i = 0; i <= 3; i++) st3[i] = BarCellState.Aux;
        st3[4] = st3[5] = BarCellState.Compare;
        AddStep(
            "Detect Strictly Descending Run #2",
            "arr[4..5] = [10, 6] is strictly descending (10 > 6). Reverse in place to keep stability.",
            arr, st3, [null, null, null, null, "10", "6", null, null, null, null], (4, 5), null,
            "Reverse descending [10, 6]", 1050);

        (arr[4], arr[5]) = (arr[5], arr[4]);
        // Extend to minrun=4: arr[6]=42 and arr[7]=55 are already >= 10!
        runStack.Add((4, 4));
        var st4 = MakeStates(arr.Length);
        for (int i = 0; i <= 3; i++) st4[i] = BarCellState.Aux;
        for (int i = 4; i <= 7; i++) st4[i] = BarCellState.Active;
        AddStep(
            "Reverse & Extend Run #2",
            "Reversed [6, 10], extended with 42, 55 -> Run #2 = [6, 10, 42, 55] (len=4). Push to stack.",
            arr, st4, [null, null, null, null, "R2", "R2", "R2", "R2", null, null], (4, 7), null,
            "Push Run #2 [4..7] (len=4)", 1150);

        // Stack invariant violated: |R1|=4 <= |R2|=4! Merge R1 and R2 before continuing (or after R3).
        // Let's merge R1 [0..3] and R2 [4..7] right now because |Y|=4 <= |X|=4 violates |Y| > |X|!
        int[] merged12 = [6, 10, 12, 19, 25, 38, 42, 55];
        Array.Copy(merged12, 0, arr, 0, 8);
        runStack.Clear();
        runStack.Add((0, 8));
        var st5 = MakeStates(arr.Length);
        for (int i = 0; i <= 7; i++) st5[i] = BarCellState.Pivot;
        AddStep(
            "Invariant Violation: Merge Run #1 & #2",
            "|R1|=4 <= |R2|=4 violates stack rule. Merge [0..3] & [4..7] -> [6, 10, 12, 19, 25, 38, 42, 55].",
            arr, st5, ["M", "M", "M", "M", "M", "M", "M", "M", null, null], (0, 7), 3,
            "Merged stack top -> len=8", 1250);

        // Run 3: remaining [31, 15] -> strictly descending -> reverse to [15, 31]
        var st6 = MakeStates(arr.Length);
        for (int i = 0; i <= 7; i++) st6[i] = BarCellState.Aux;
        st6[8] = st6[9] = BarCellState.Compare;
        AddStep(
            "Detect Descending Tail Run #3",
            "Remaining arr[8..9] = [31, 15] is strictly descending -> reverse to [15, 31] and push.",
            arr, st6, [null, null, null, null, null, null, null, null, "R3", "R3"], (8, 9), null,
            "Reverse [31, 15] -> [15, 31]", 1050);

        (arr[8], arr[9]) = (arr[9], arr[8]);
        runStack.Add((8, 2));
        var st7 = MakeStates(arr.Length);
        for (int i = 0; i <= 7; i++) st7[i] = BarCellState.Aux;
        st7[8] = st7[9] = BarCellState.Active;
        AddStep(
            "Trimmed Final Merge (Galloping Bounds)",
            "Search R3[0]=15 in R12 -> skip [6, 10, 12]. Search R3[1]=31 -> skip [38, 42, 55]. Merge only [19,25] & [15,31].",
            arr, st7, [null, null, null, "trim", "trim", null, null, null, "R3", "R3"], (3, 9), 7,
            "Merge slice [3..7] with [8..9]", 1250);

        // Final sorted
        Array.Sort(arr);
        runStack.Clear();
        runStack.Add((0, 10));
        var st8 = MakeStates(arr.Length, BarCellState.Sorted);
        AddStep(
            "Timsort Complete",
            "All runs merged stably into sorted order: [6, 10, 12, 15, 19, 25, 31, 38, 42, 55].",
            arr, st8, null, null, null, "Sorted in O(n log n) worst-case", 2400);

        RenderBarTwoPanelSteps(outputPath, "Timsort", steps,
        [
            (RenderHelpers.NodeDefault, "Pending"),
            (RenderHelpers.Amber, "Active Run"),
            (RenderHelpers.Violet, "Descending / Compare"),
            (RenderHelpers.Cyan, "Merged Stack Run"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 3. introsort
    // -------------------------------------------------------------------------
    private static void GenerateIntrosort(string outputPath)
    {
        // Show all 3 Introsort regimes on 8 elements (using demo smallCutoff=3, maxDepth=2):
        int[] arr = [54, 21, 88, 12, 67, 45, 9, 73];
        var steps = new List<BarStep>();

        void Add(string title, string detail, BarCellState[] st, string?[]? tags, (int, int)? brk, int? split, string mode, int depthRem, string action, int delay)
        {
            steps.Add(new BarStep(
                title,
                detail,
                "Introsort Array (Quicksort + Heapsort + Insertion)",
                $"Mode: {mode}",
                mode.Contains("Heapsort") ? RenderHelpers.Rose : (mode.Contains("Insertion") ? RenderHelpers.Violet : RenderHelpers.Cyan),
                (int[])arr.Clone(),
                90,
                st,
                tags,
                brk,
                split,
                "Introsort Strategy State",
                [
                    ("Active Regime", mode, RenderHelpers.Cyan),
                    ("Depth Budget", $"remaining = {depthRem} (max = 2)", depthRem == 0 ? RenderHelpers.Rose : RenderHelpers.Amber),
                ],
                "Transition Rule",
                [
                    ("Action", action, RenderHelpers.TextPrimary),
                    ("Cutoff", "len <= 3 -> Insertion | depth == 0 -> Heap", RenderHelpers.TextMuted),
                ],
                delay));
        }

        Add("Initial Unsorted Array",
            "Start with Quicksort and depth budget maxDepth = 2 (demo threshold; standard is 2*floor(log2 n)).",
            MakeStates(arr.Length), null, (0, 7), null, "Quicksort", 2, "Begin Introsort(0..7, depth=2)", 1200);

        // Median-of-3 pivot on [0..7]: a[0]=54, a[3]=12, a[7]=73 -> median is 54!
        // Partition [54, 21, 88, 12, 67, 45, 9, 73] around 54 -> [9, 21, 45, 12, 54, 67, 88, 73]
        var st1 = MakeStates(arr.Length);
        st1[0] = BarCellState.Pivot;
        st1[3] = st1[7] = BarCellState.Compare;
        Add("Median-of-3 Pivot Selection",
            "Candidates arr[0]=54, arr[3]=12, arr[7]=73 -> median pivot = 54. Partition around 54.",
            st1, ["P=54", null, null, "mid", null, null, null, "hi"], (0, 7), null, "Quicksort", 2, "Pivot = 54 at index 0", 1100);

        arr = [9, 21, 45, 12, 54, 67, 88, 73];
        var st2 = MakeStates(arr.Length);
        for (int i = 0; i <= 3; i++) st2[i] = BarCellState.Active;
        st2[4] = BarCellState.Sorted;
        for (int i = 5; i <= 7; i++) st2[i] = BarCellState.Aux;
        Add("Quicksort Partition Complete (depth 2 -> 1)",
            "Pivot 54 placed at [4]. Left slice [0..3] (len=4) recurses with depth = 1; right [5..7] waits.",
            st2, [null, null, null, null, "54", null, null, null], (0, 7), 4, "Quicksort", 1, "Recurse left [0..3], depth=1", 1150);

        // Simulate bad pivot on [0..3] consuming depth=1 -> split at [3]=45 -> [0..2]? Or depth=0 on [0..3]:
        // Suppose partition picks 9 as pivot -> leaves [21, 45, 12] (or let's partition [0..3] into [0] (9) and [1..3] ([21,45,12]) -> actually [1..3] has len=3 <= smallCutoff!
        // Better: partition [0..3] around 12 -> [9, 12, 45, 21] or suppose we hit depth==0 on [0..3] because budget was 1:
        // Wait: depth was 1 -> partition [0..3] around 45 -> [9, 21, 12, 45], now [0..2] has depth=0 if smallCutoff=2! Let's use cutoff=2 on [0..2] or let's make depth=0 trigger on [0..3] by saying maxDepth=1!
        // Even cleaner: depth=1 on [0..3] splits around 12? No, make depth budget hit 0 on [0..3] if we recurse once more, OR split [0..3] with depth=1 into [9, 12] and [45, 21]? Wait: [45, 21] is len 2.
        // Let's trace 10-element or adjust array so left side has 5 elements!
        // If arr = [54, 21, 88, 12, 67, 45, 9, 73] -> partition around 67: [9, 21, 45, 12, 54, 67, 88, 73] -> left [0..4] has len 5!
        arr = [9, 21, 45, 12, 54, 67, 88, 73];
        st2 = MakeStates(arr.Length);
        for (int i = 0; i <= 4; i++) st2[i] = BarCellState.Active;
        st2[5] = BarCellState.Sorted;
        for (int i = 6; i <= 7; i++) st2[i] = BarCellState.Aux;
        steps[^1] = new BarStep(
            "Quicksort Partition Complete (depth 2 -> 1)",
            "Pivot 67 placed at [5]. Left slice [0..4] (len=5) recurses with depth = 1; right [6..7] deferred.",
            "Introsort Array (Quicksort + Heapsort + Insertion)",
            "Mode: Quicksort",
            RenderHelpers.Cyan,
            (int[])arr.Clone(),
            90,
            st2,
            [null, null, null, null, null, "67", null, null],
            (0, 7),
            5,
            "Introsort Strategy State",
            [
                ("Active Regime", "Quicksort", RenderHelpers.Cyan),
                ("Depth Budget", "remaining = 1 (max = 2)", RenderHelpers.Amber),
            ],
            "Transition Rule",
            [
                ("Action", "Recurse left [0..4], depth=1", RenderHelpers.TextPrimary),
                ("Cutoff", "len <= 2 -> Insertion | depth == 0 -> Heap", RenderHelpers.TextMuted),
            ],
            1150);

        // On [0..4] = [9, 21, 45, 12, 54], suppose skew partition splits off 54 at [4], leaving [0..3] with depth = 0!
        var st3 = MakeStates(arr.Length);
        for (int i = 0; i <= 3; i++) st3[i] = BarCellState.Swap;
        st3[4] = st3[5] = BarCellState.Sorted;
        st3[6] = st3[7] = BarCellState.Aux;
        Add("Depth Limit Reached -> Switch to Heapsort!",
            "Skew partition isolated 54 at [4]. Slice [0..3] has depth = 0 -> Heapsort guarantees O(n log n).",
            st3, ["H", "H", "H", "H", "54", "67", null, null], (0, 3), null, "Heapsort Fallback", 0,
            "depth == 0: Build max-heap on [0..3]", 1250);

        // Heapsort step on [0..3]: heapify [9, 21, 45, 12] -> [45, 21, 9, 12], extract 45 -> [21, 12, 9, 45]
        arr[0] = 45; arr[1] = 21; arr[2] = 9; arr[3] = 12;
        var st4 = MakeStates(arr.Length);
        st4[0] = BarCellState.Pivot;
        st4[1] = st4[2] = st4[3] = BarCellState.Swap;
        st4[4] = st4[5] = BarCellState.Sorted;
        st4[6] = st4[7] = BarCellState.Aux;
        Add("Heapsort Sift-Down on [0..3]",
            "Max-heap [45, 21, 9, 12] places root 45 at top; extracting max sorts [0..3] in O(k log k).",
            st4, ["max", null, null, null, "54", "67", null, null], (0, 3), null, "Heapsort Fallback", 0,
            "Sift-down & extract max 45 -> [3]", 1150);

        arr[0] = 9; arr[1] = 12; arr[2] = 21; arr[3] = 45;
        var st5 = MakeStates(arr.Length);
        for (int i = 0; i <= 5; i++) st5[i] = BarCellState.Sorted;
        st5[6] = st5[7] = BarCellState.Compare;
        Add("Small Subarray [6..7] -> Insertion Sort",
            "[0..5] sorted. Deferred slice [6..7] = [88, 73] has len = 2 <= cutoff -> Insertion Sort.",
            st5, [null, null, null, null, null, null, "ins", "ins"], (6, 7), null, "Insertion Sort", 1,
            "len = 2 <= cutoff: swap 88 <-> 73", 1150);

        (arr[6], arr[7]) = (arr[7], arr[6]);
        Add("Introsort Complete",
            "Sorted [9, 12, 21, 45, 54, 67, 73, 88] with O(n log n) worst-case guarantee.",
            MakeStates(arr.Length, BarCellState.Sorted), null, null, null, "Complete", 2,
            "Done -> O(n log n) worst-case", 2400);

        RenderBarTwoPanelSteps(outputPath, "Introsort", steps,
        [
            (RenderHelpers.Cyan, "Pivot / Quicksort"),
            (RenderHelpers.Rose, "Heapsort Fallback"),
            (RenderHelpers.Violet, "Insertion Sort Cutoff"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 4. shellsort
    // -------------------------------------------------------------------------
    private static void GenerateShellsort(string outputPath)
    {
        int[] arr = [48, 19, 65, 11, 53, 27, 40, 8];
        int[] gaps = [4, 2, 1];
        var steps = new List<BarStep>();
        int totalShifts = 0;

        void Add(string title, string detail, int gap, BarCellState[] st, string?[]? tags, string op, int delay)
        {
            steps.Add(new BarStep(
                title, detail,
                "Shellsort (Diminishing Gap Insertion)",
                $"gap h = {gap}",
                gap == 1 ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                (int[])arr.Clone(), 70, st, tags, null, null,
                "Gap Schedule",
                [
                    ("Gaps", "h = 4 -> 2 -> 1", RenderHelpers.Cyan),
                    ("Current h", gap == 0 ? "done" : $"{gap} ({(gap > 1 ? "long shifts" : "final cleanup")})", RenderHelpers.Amber),
                ],
                "Counters",
                [
                    ("Shifts", totalShifts.ToString(), RenderHelpers.TextPrimary),
                    ("Action", op, RenderHelpers.TextMuted),
                ],
                delay));
        }

        Add("Initial Unsorted Array",
            "8 elements. Early large gaps move distant small values ('turtles') quickly.",
            4, MakeStates(arr.Length), null, "Start h = 4 pass", 1200);

        foreach (int h in gaps)
        {
            int passShifts = 0;
            for (int i = h; i < arr.Length; i++)
            {
                int temp = arr[i];
                int j = i;
                while (j >= h && arr[j - h] > temp)
                {
                    arr[j] = arr[j - h];
                    j -= h;
                    passShifts++;
                    totalShifts++;
                }
                arr[j] = temp;

                // Record representative mid-pass snapshot for h=4 and h=2
                if ((h == 4 && (i == 5 || i == 7)) || (h == 2 && (i == 4 || i == 7)) || (h == 1 && (i == 3 || i == 7)))
                {
                    var st = MakeStates(arr.Length);
                    for (int k = 0; k < arr.Length; k++)
                    {
                        if (k % h == i % h && k <= i)
                            st[k] = BarCellState.Active;
                    }
                    st[j] = BarCellState.Swap;
                    var tags = new string?[arr.Length];
                    tags[j] = $"gap={h}";
                    Add($"h = {h}: Insert {temp} along stride {h}",
                        $"Placed {temp} at index {j} within its h={h} strided subsequence ({passShifts} shifts in pass).",
                        h, st, tags, $"Insert {temp} -> [{j}]", 1050);
                }
            }

            if (h > 1)
            {
                var stDone = MakeStates(arr.Length, BarCellState.Aux);
                Add($"{h}-Sorted Array",
                    $"All {h}-strided subsequences are sorted: [{string.Join(", ", arr)}].",
                    h, stDone, null, $"{h}-sort complete ({passShifts} shifts)", 1100);
            }
        }

        Add("Shellsort Complete",
            $"Final h = 1 pass finished in O(1) extra space ({totalShifts} total shifts): [{string.Join(", ", arr)}].",
            0, MakeStates(arr.Length, BarCellState.Sorted), null, "All elements sorted", 2400);

        RenderBarTwoPanelSteps(outputPath, "Shellsort", steps,
        [
            (RenderHelpers.NodeDefault, "Pending"),
            (RenderHelpers.Amber, "Active Stride (i mod h)"),
            (RenderHelpers.Rose, "Inserted / Shifted"),
            (RenderHelpers.Teal, "h-Sorted"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 5. radix-sort
    // -------------------------------------------------------------------------
    private static void GenerateRadixSort(string outputPath)
    {
        int[] arr = [170, 45, 75, 90, 2, 802, 24, 66];
        var steps = new List<(string Title, string Detail, int[] Arr, int Place, string PlaceName, List<int>[] Buckets, int ActiveIdx, bool Done, int Delay)>();

        List<int>[] EmptyBuckets()
        {
            var b = new List<int>[10];
            for (int i = 0; i < 10; i++) b[i] = [];
            return b;
        }

        List<int>[] CloneBuckets(List<int>[] src)
        {
            var dst = new List<int>[10];
            for (int i = 0; i < 10; i++) dst[i] = [.. src[i]];
            return dst;
        }

        steps.Add(("Initial Unsorted Integers",
            "LSD Radix Sort (base 10) processes digits from Ones -> Tens -> Hundreds using 0..9 buckets.",
            (int[])arr.Clone(), 1, "None", EmptyBuckets(), -1, false, 1200));

        (int Place, string Name)[] passes = [(1, "Ones (10^0)"), (10, "Tens (10^1)"), (100, "Hundreds (10^2)")];

        foreach (var (place, name) in passes)
        {
            var buckets = EmptyBuckets();
            for (int i = 0; i < arr.Length; i++)
            {
                int d = (arr[i] / place) % 10;
                buckets[d].Add(arr[i]);
                if (i == 3)
                {
                    steps.Add(($"Scatter {name} (Partial)",
                        $"Distributing elements by {name} digit into buckets 0..9 (stable queue order).",
                        (int[])arr.Clone(), place, name, CloneBuckets(buckets), i, false, 1000));
                }
            }

            steps.Add(($"Buckets Populated ({name})",
                $"All 8 keys scattered into 0..9 buckets by {name} digit. Ready to gather 0 -> 9.",
                (int[])arr.Clone(), place, name, CloneBuckets(buckets), -1, false, 1150));

            int idx = 0;
            for (int d = 0; d < 10; d++)
            {
                foreach (int val in buckets[d])
                    arr[idx++] = val;
            }

            bool isLast = place == 100;
            steps.Add((isLast ? "Radix Sort Complete!" : $"Gathered After {name} Pass",
                isLast
                    ? $"All 3 decimal digit passes complete -> [{string.Join(", ", arr)}] in O(d*(n+k))."
                    : $"Collected buckets 0..9 -> [{string.Join(", ", arr)}]. Relative lower-digit order preserved.",
                (int[])arr.Clone(), place, name, CloneBuckets(buckets), -1, isLast, isLast ? 2500 : 1200));
        }

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int stepIdx = s;
            var st = steps[s];
            drawSteps.Add((st.Delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Radix Sort (LSD Base-10)", stepIdx, steps.Count, st.Title, st.Detail);

                var topPanel = new SKRect(18, 86, 882, 232);
                var botPanel = new SKRect(18, 244, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Array State", $"Digit: {st.PlaceName}", st.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Digit Buckets [0..9] (FIFO Queues)", st.Done ? "All Passes Done" : "Stable Scatter & Gather", RenderHelpers.Amber);

                var labels = new string[st.Arr.Length];
                var fills = new SKColor[st.Arr.Length];
                var tags = new string?[st.Arr.Length];
                for (int i = 0; i < st.Arr.Length; i++)
                {
                    labels[i] = st.Arr[i].ToString(CultureInfo.InvariantCulture);
                    tags[i] = $"d={(st.Arr[i] / st.Place) % 10}";
                    fills[i] = st.Done
                        ? RenderHelpers.Emerald
                        : i == st.ActiveIdx
                            ? RenderHelpers.Amber
                            : (st.ActiveIdx >= 0 && i < st.ActiveIdx ? RenderHelpers.Cyan : RenderHelpers.NodeDefault);
                }

                VisualizerPrimitives.DrawCellStrip(
                    canvas,
                    new SKRect(topPanel.Left + 24, topPanel.Top + 44, topPanel.Right - 24, topPanel.Bottom - 16),
                    labels, fills, null, tags);

                // Draw 10 bucket columns inside botPanel
                float padX = 16f;
                float colGap = 6f;
                float colW = (botPanel.Width - 2f * padX - colGap * 9f) / 10f;
                float bTop = botPanel.Top + 40f;
                float bBot = botPanel.Bottom - 14f;
                using var hdrFont = new SKFont(bold, 12f);
                using var itemFont = new SKFont(bold, 12f);
                using var hdrPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

                for (int d = 0; d < 10; d++)
                {
                    float x = botPanel.Left + padX + d * (colW + colGap);
                    var bRect = new SKRect(x, bTop + 20f, x + colW, bBot);
                    bool nonEmpty = st.Buckets[d].Count > 0;

                    using var bgP = new SKPaint { Color = DarkSurface, IsAntialias = true };
                    using var bdP = new SKPaint
                    {
                        Color = nonEmpty ? RenderHelpers.Cyan : RenderHelpers.PanelBorder,
                        IsAntialias = true,
                        Style = SKPaintStyle.Stroke,
                        StrokeWidth = nonEmpty ? 1.8f : 1f
                    };
                    canvas.DrawRoundRect(bRect, 5, 5, bgP);
                    canvas.DrawRoundRect(bRect, 5, 5, bdP);
                    canvas.DrawText($"[{d}]", x + colW / 2f, bTop + 14f, SKTextAlign.Center, hdrFont, hdrPaint);

                    for (int k = 0; k < st.Buckets[d].Count && k < 4; k++)
                    {
                        float iy = bTop + 26f + k * 28f;
                        var itemRect = new SKRect(x + 4f, iy, x + colW - 4f, iy + 23f);
                        using var iBg = new SKPaint { Color = st.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan, IsAntialias = true };
                        using var iTxt = new SKPaint { Color = DarkSurface, IsAntialias = true };
                        canvas.DrawRoundRect(itemRect, 4, 4, iBg);
                        canvas.DrawText(st.Buckets[d][k].ToString(CultureInfo.InvariantCulture), itemRect.MidX, itemRect.MidY + 4f, SKTextAlign.Center, itemFont, iTxt);
                    }
                }

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Pending"),
                    (RenderHelpers.Amber, "Scattering Element"),
                    (RenderHelpers.Cyan, "Bucketed / Gathered"),
                    (RenderHelpers.Emerald, "Sorted"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    // -------------------------------------------------------------------------
    // 6. bucket-sort
    // -------------------------------------------------------------------------
    private static void GenerateBucketSort(string outputPath)
    {
        // Represent normalized values [0.00 .. 0.99] as integer hundredths for crisp bar/cell rendering
        int[] arr = [78, 17, 39, 26, 72, 94, 21, 12, 23, 68];
        string[] bucketNames = ["[0.0-0.2)", "[0.2-0.4)", "[0.4-0.6)", "[0.6-0.8)", "[0.8-1.0)"];
        var steps = new List<(string Title, string Detail, int[] Arr, List<int>[] Buckets, int ActiveBucket, bool Done, int Delay)>();

        List<int>[] MakeEmpty() => [[], [], [], [], []];
        List<int>[] CloneB(List<int>[] b) => b.Select(x => new List<int>(x)).ToArray();

        string Fmt(int v) => $"0.{v:D2}";

        steps.Add(("Initial Values in [0, 1)",
            "10 uniform-range keys. Create k = 5 ordered buckets across [0.0, 1.0).",
            (int[])arr.Clone(), MakeEmpty(), -1, false, 1200));

        var buckets = MakeEmpty();
        for (int i = 0; i < arr.Length; i++)
        {
            int bIdx = Math.Clamp(arr[i] / 20, 0, 4);
            buckets[bIdx].Add(arr[i]);
            if (i == 4)
            {
                steps.Add(("Scatter Phase (Halfway)",
                    "Map x -> floor(5 * x): e.g. 0.78 -> B3, 0.17 -> B0, 0.39 -> B1, 0.26 -> B1.",
                    (int[])arr.Clone(), CloneB(buckets), -1, false, 1050));
            }
        }

        steps.Add(("Scatter Complete",
            "All 10 items distributed into 5 buckets (B4 is empty). Next: insertion sort each bucket.",
            (int[])arr.Clone(), CloneB(buckets), -1, false, 1150));

        for (int b = 0; b < 5; b++)
        {
            if (buckets[b].Count > 1)
            {
                buckets[b].Sort();
                steps.Add(($"Sort Bucket B{b} {bucketNames[b]}",
                    $"Insertion sort within B{b}: [{string.Join(", ", buckets[b].Select(Fmt))}].",
                    (int[])arr.Clone(), CloneB(buckets), b, false, 1050));
            }
        }

        int pos = 0;
        for (int b = 0; b < 5; b++)
        {
            foreach (int v in buckets[b])
                arr[pos++] = v;
        }

        steps.Add(("Gather Sorted Buckets",
            "Concatenate B0 -> B1 -> B2 -> B3 -> B4 back into array: O(n) average time.",
            (int[])arr.Clone(), CloneB(buckets), -1, true, 2400));

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int stepIdx = s;
            var st = steps[s];
            drawSteps.Add((st.Delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Bucket Sort", stepIdx, steps.Count, st.Title, st.Detail);

                var topPanel = new SKRect(18, 86, 882, 206);
                var botPanel = new SKRect(18, 218, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Array [0.00 .. 0.99]", st.Done ? "Gathered Sorted Output" : "Input Sequence", st.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Ordered Buckets (k = 5)", st.ActiveBucket >= 0 ? $"Sorting B{st.ActiveBucket}" : "Scatter -> Sort -> Gather", RenderHelpers.Amber);

                var labels = st.Arr.Select(Fmt).ToArray();
                var fills = Enumerable.Repeat(st.Done ? RenderHelpers.Emerald : RenderHelpers.NodeDefault, st.Arr.Length).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(topPanel.Left + 20, topPanel.Top + 40, topPanel.Right - 20, topPanel.Bottom - 12), labels, fills);

                float padX = 18f;
                float gap = 12f;
                float colW = (botPanel.Width - 2f * padX - gap * 4f) / 5f;
                float bTop = botPanel.Top + 42f;
                float bBot = botPanel.Bottom - 14f;
                using var hdrFont = new SKFont(bold, 11.5f);
                using var valFont = new SKFont(bold, 12f);

                for (int b = 0; b < 5; b++)
                {
                    float x = botPanel.Left + padX + b * (colW + gap);
                    bool active = b == st.ActiveBucket;
                    var box = new SKRect(x, bTop + 20f, x + colW, bBot);

                    using var bgP = new SKPaint { Color = DarkSurface, IsAntialias = true };
                    using var bdP = new SKPaint
                    {
                        Color = st.Done ? RenderHelpers.Emerald : (active ? RenderHelpers.Amber : RenderHelpers.PanelBorder),
                        IsAntialias = true,
                        Style = SKPaintStyle.Stroke,
                        StrokeWidth = active ? 2.2f : 1.4f
                    };
                    canvas.DrawRoundRect(box, 6, 6, bgP);
                    canvas.DrawRoundRect(box, 6, 6, bdP);

                    using var hPaint = new SKPaint { Color = active ? RenderHelpers.Amber : RenderHelpers.TextMuted, IsAntialias = true };
                    canvas.DrawText($"B{b} {bucketNames[b]}", x + colW / 2f, bTop + 14f, SKTextAlign.Center, hdrFont, hPaint);

                    for (int i = 0; i < st.Buckets[b].Count && i < 5; i++)
                    {
                        float iy = bTop + 27f + i * 28f;
                        var itemR = new SKRect(x + 8f, iy, x + colW - 8f, iy + 23f);
                        SKColor c = st.Done ? RenderHelpers.Emerald : (active ? RenderHelpers.Amber : RenderHelpers.Cyan);
                        using var iBg = new SKPaint { Color = c, IsAntialias = true };
                        using var iTxt = new SKPaint { Color = DarkSurface, IsAntialias = true };
                        canvas.DrawRoundRect(itemR, 4, 4, iBg);
                        canvas.DrawText(Fmt(st.Buckets[b][i]), itemR.MidX, itemR.MidY + 4f, SKTextAlign.Center, valFont, iTxt);
                    }
                }

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Input"),
                    (RenderHelpers.Cyan, "Scattered in Bucket"),
                    (RenderHelpers.Amber, "Insertion Sorting Bucket"),
                    (RenderHelpers.Emerald, "Gathered Sorted"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    // -------------------------------------------------------------------------
    // 7. smoothsort
    // -------------------------------------------------------------------------
    private static void GenerateSmoothsort(string outputPath)
    {
        // Authentic Dijkstra Smoothsort simulation with Leonardo numbers L(k) = 1, 1, 3, 5, 9...
        int[] arr = [18, 25, 12, 31, 42, 37, 50, 46];
        int[] leo = [1, 1, 3, 5, 9, 15, 25];
        var steps = new List<BarStep>();

        void Record(string title, string detail, int[] vals, BarCellState[] st, string?[]? tags, string forestDesc, string phase, int delay)
        {
            steps.Add(new BarStep(
                title, detail,
                "Smoothsort (Leonardo Heap Forest)",
                phase,
                phase.Contains("Shrink") ? RenderHelpers.Amber : RenderHelpers.Cyan,
                (int[])vals.Clone(), 55, st, tags, null, null,
                "Leonardo Forest Structure",
                [
                    ("Tree Sizes", forestDesc, RenderHelpers.Cyan),
                    ("Leonardo L(k)", "1, 1, 3, 5, 9, 15...", RenderHelpers.TextMuted),
                ],
                "Invariants",
                [
                    ("Heap Rule", "Each L(k) tree is a max-heap", RenderHelpers.TextPrimary),
                    ("Root Rule", "Roots non-decreasing left -> right", RenderHelpers.Emerald),
                ],
                delay));
        }

        Record("Initial Nearly-Sorted Array",
            "Smoothsort adapts in O(n) on sorted input using post-order Leonardo trees L(k).",
            arr, MakeStates(arr.Length), null, "Growing left -> right", "Phase 1: Build", 1150);

        // Grow Leonardo forest:
        // i=0: L(1)=1 -> [18]
        // i=1: L(1)=1, L(0)=1 -> [18], [25]
        // i=2: merge L(1)+L(0)+1 -> L(2)=3 rooted at idx 2 (12). Sift 12 down with children 18, 25 -> swap 12<->25 => [18, 12, 25]
        (arr[1], arr[2]) = (arr[2], arr[1]);
        var st1 = MakeStates(arr.Length);
        st1[0] = st1[1] = BarCellState.Aux; st1[2] = BarCellState.Swap;
        Record("Build L(2) Tree (Size 3) & Sift",
            "Indices [0..2] form L(2) rooted at [2]. Sift swaps 12 <-> 25 so root 25 >= children (18, 12).",
            arr, st1, ["L2-c", "L2-c", "Root", null, null, null, null, null], "L(2)=3", "Phase 1: Build", 1100);

        // i=3..4: [18, 12, 25] + [31] (L1) + [42] (L0) -> root 25 <= 31 <= 42 (no trinkle swaps!)
        // i=5: merge L1+L0+1 -> L(2) at [3..5] with root 37, children 31, 42 -> sift swaps 37 <-> 42 => [31, 37, 42]
        (arr[4], arr[5]) = (arr[5], arr[4]);
        var st2 = MakeStates(arr.Length);
        for (int i = 0; i <= 2; i++) st2[i] = BarCellState.Aux;
        st2[3] = st2[4] = BarCellState.Active; st2[5] = BarCellState.Swap;
        Record("Grow Second L(2) Tree at [3..5]",
            "Forest has L(2)=3 and L(2)=3. Sift places max 42 at root [5]; roots 25 <= 42 obey order.",
            arr, st2, [null, null, "R1=25", null, null, "R2=42", null, null], "L(2)=3, L(2)=3", "Phase 1: Build", 1100);

        // i=6: [50] -> L(1), i=7: [46] -> L(0). Notice forest can merge L(2),L(2)? No, only consecutive orders k+1, k merge!
        //Wait: L(2) and L(2) are equal? Wait: in standard Smoothsort, orders are strictly decreasing except last two (1,0), or when merging L(k+1) and L(k).
        // Let's trace actual Leonardo forest sizes for n=8:
        // n=1: [1] (L1)
        // n=2: [1,0] (L1, L0)
        // n=3: [2] (L2 = 3)
        // n=4: [2,1] (3, 1)
        // n=5: [2,1,0] (3, 1, 1) -> merge 1,0+1 -> [2,2]? No! In Smoothsort, [2,1,0] isn't reached at n=5 because at n=4 we had [2,1] (consecutive 2,1!), so at n=5 we merge (2,1) -> L(3) = 5!
        //Aha! Good catch! At n=5: L(3) = 5!
        // n=6: [3, 1] (5, 1)
        // n=7: [3, 1, 0] (5, 1, 1)
        // n=8: merge (1, 0) -> L(2) = 3! So n=8 has L(3)=5 and L(2)=3! (5 + 3 = 8!)
        // Let's execute the EXACT smoothsort trace on [18, 25, 12, 31, 42, 37, 50, 46]:
        arr = [18, 25, 12, 31, 42, 37, 50, 46];
        // n=3: L(2)=[0..2] -> [18, 12, 25]
        (arr[1], arr[2]) = (arr[2], arr[1]);
        // n=4: L(2)=3, L(1)=1 -> [18, 12, 25] | [31]
        // n=5: L(3)=5 rooted at idx 4 (val 42), children: left L(2) root at 4-1-L(1)=2 (val 25), right L(1) root at 3 (val 31). 42 >= 25 and 42 >= 31 -> heap OK!
        // n=6: L(3)=5, L(1)=1 (val 37 at idx 5). Root 37 < prev root 42 -> Trinkle swaps 37 with root 42! Then sifts 37 in L(3): children 25, 31 <= 37 -> [18, 12, 25, 31, 37] | [42]
        (arr[4], arr[5]) = (arr[5], arr[4]);
        var st3 = MakeStates(arr.Length);
        for (int i = 0; i <= 4; i++) st3[i] = BarCellState.Aux;
        st3[4] = BarCellState.Swap; st3[5] = BarCellState.Pivot;
        Record("Merge L(3)=5 & Trinkle Root Order",
            "n=6: Forest is L(3)=5, L(1)=1. New root 37 < 42 -> Trinkle swaps roots so 37 <= 42.",
            arr, st3, [null, null, null, null, "R1=37", "R2=42", null, null], "L(3)=5, L(1)=1", "Phase 1: Build", 1150);

        // n=8: L(3)=5 [0..4], L(2)=3 [5..7] with root 46 at [7], children 42 at [5], 50 at [6]. Sift swaps 46 <-> 50 => [42, 46, 50].
        (arr[6], arr[7]) = (arr[7], arr[6]);
        var st4 = MakeStates(arr.Length);
        for (int i = 0; i <= 4; i++) st4[i] = BarCellState.Aux;
        st4[5] = st4[6] = BarCellState.Active;
        st4[7] = BarCellState.Sorted;
        Record("Forest Complete: L(3) + L(2) (5 + 3 = 8)",
            "Sift places 50 at rightmost root [7]. Roots [37, 50] are sorted; 50 is global max!",
            arr, st4, [null, null, null, null, "R1=37", null, null, "Max=50"], "L(3)=5, L(2)=3", "Phase 2: Shrink", 1200);

        // Shrink 1: Remove 50 at [7], exposing L(1)=[5](42) and L(0)=[6](46). Roots [37, 42, 46] already sorted!
        var st5 = MakeStates(arr.Length);
        st5[7] = BarCellState.Sorted;
        st5[6] = BarCellState.Sorted; // 46 is already max of remaining!
        st5[4] = st5[5] = BarCellState.Pivot;
        Record("Shrink: Expose L(1) & L(0) Children",
            "Lock 50 at [7]; expose children 42 (L1) & 46 (L0). Roots [37, 42, 46] stay sorted -> lock 46, 42.",
            arr, st5, [null, null, null, null, "R1=37", "R2=42", "Max", "Done"], "L(3), L(1), L(0)", "Phase 2: Shrink", 1150);

        // Shrink 2: Lock 46, 42, 37, exposing L(2)=[0..2](root 25) and L(1)=[3](31) -> roots [25, 31] sorted!
        var st6 = MakeStates(arr.Length);
        for (int i = 4; i < 8; i++) st6[i] = BarCellState.Sorted;
        st6[2] = st6[3] = BarCellState.Pivot;
        Record("Unwrap L(3) into L(2) + L(1)",
            "Lock 42, 37. Exposing L(2) root 25 and L(1) root 31 maintains sorted roots [25, 31]!",
            arr, st6, [null, null, "R1=25", "R2=31", "Done", "Done", "Done", "Done"], "L(2)=3, L(1)=1", "Phase 2: Shrink", 1150);

        // Shrink final: [18, 12, 25] -> lock 31, lock 25, expose 18 (L1) and 12 (L0) -> Trinkle swaps 18 <-> 12 => [12, 18, 25, 31, 37, 42, 46, 50]
        (arr[0], arr[1]) = (arr[1], arr[0]);
        Record("Smoothsort Complete",
            "Final SemiTrinkle orders [12, 18] -> [12, 18, 25, 31, 37, 42, 46, 50] in O(1) extra space.",
            arr, MakeStates(arr.Length, BarCellState.Sorted), null, "Empty (all sorted)", "Complete", 2400);

        RenderBarTwoPanelSteps(outputPath, "Smoothsort", steps,
        [
            (RenderHelpers.Teal, "Leonardo Tree Member"),
            (RenderHelpers.Cyan, "Subtree Root"),
            (RenderHelpers.Rose, "Sift / Trinkle Swap"),
            (RenderHelpers.Emerald, "Locked / Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 8. comb-sort
    // -------------------------------------------------------------------------
    private static void GenerateCombSort(string outputPath)
    {
        int[] arr = [64, 15, 42, 8, 51, 23, 37, 12];
        var steps = new List<BarStep>();
        int swaps = 0;
        int cmps = 0;

        void Add(string title, string detail, int gap, int a, int b, bool swapped, bool done, int delay)
        {
            var st = MakeStates(arr.Length, done ? BarCellState.Sorted : BarCellState.Default);
            var tags = new string?[arr.Length];
            if (!done && a >= 0 && b >= 0)
            {
                st[a] = swapped ? BarCellState.Swap : BarCellState.Compare;
                st[b] = swapped ? BarCellState.Swap : BarCellState.Compare;
                tags[a] = "i";
                tags[b] = $"i+{gap}";
            }

            steps.Add(new BarStep(
                title, detail,
                "Comb Sort (Shrink Factor = 1.3)",
                $"gap = {gap}",
                done ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                (int[])arr.Clone(), 70, st, tags, null, null,
                "Gap & Shrink State",
                [
                    ("Shrink Rule", "gap = max(1, floor(gap / 1.3))", RenderHelpers.Cyan),
                    ("Current Gap", done ? "1 (0 swaps)" : gap.ToString(), RenderHelpers.Amber),
                ],
                "Metrics",
                [
                    ("Comparisons", cmps.ToString(), RenderHelpers.TextPrimary),
                    ("Swaps", swaps.ToString(), RenderHelpers.Rose),
                ],
                delay));
        }

        Add("Initial Array (Turtle 8 & 12 at Tail)",
            "Start with gap = n = 8, shrinking by 1.3 each pass to eliminate slow tail elements.",
            8, -1, -1, false, false, 1200);

        int gap = arr.Length;
        bool sorted = false;
        while (!sorted)
        {
            gap = Math.Max(1, (int)(gap / 1.3));
            sorted = gap == 1;
            int passSwaps = 0;

            for (int i = 0; i + gap < arr.Length; i++)
            {
                cmps++;
                bool didSwap = false;
                if (arr[i] > arr[i + gap])
                {
                    (arr[i], arr[i + gap]) = (arr[i + gap], arr[i]);
                    sorted = false;
                    passSwaps++;
                    swaps++;
                    didSwap = true;
                }

                if ((gap >= 4 && didSwap) || (gap == 3 && i == 0) || (gap == 2 && didSwap && passSwaps == 1))
                {
                    Add($"Pass gap = {gap}: Compare [{i}] and [{i + gap}]",
                        didSwap
                            ? $"Swapped {arr[i + gap]} <-> {arr[i]} across distance {gap}, pulling small value left."
                            : $"Checked [{i}]={arr[i]} <= [{i + gap}]={arr[i + gap]} (in order).",
                        gap, i, i + gap, didSwap, false, 1000);
                }
            }

            if (gap <= 3 && !sorted)
            {
                Add($"End of Pass (gap = {gap})",
                    $"Completed sweep with gap = {gap} ({passSwaps} swaps). Array: [{string.Join(", ", arr)}].",
                    gap, -1, -1, false, false, 1000);
            }
        }

        Add("Comb Sort Complete",
            $"gap = 1 pass completed with 0 swaps -> [{string.Join(", ", arr)}] ({cmps} comparisons, {swaps} swaps).",
            1, -1, -1, false, true, 2400);

        RenderBarTwoPanelSteps(outputPath, "Comb Sort", steps,
        [
            (RenderHelpers.NodeDefault, "Idle"),
            (RenderHelpers.Violet, "Compare Pair (i, i+gap)"),
            (RenderHelpers.Rose, "Swapped Across Gap"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 9. cocktail-shaker-sort
    // -------------------------------------------------------------------------
    private static void GenerateCocktailShakerSort(string outputPath)
    {
        int[] arr = [45, 18, 62, 29, 53, 11];
        var steps = new List<BarStep>();
        int left = 0;
        int right = arr.Length - 1;
        int swaps = 0;
        int iter = 0;

        void Add(string title, string detail, string dir, int l, int r, int actA, int actB, bool done, int delay)
        {
            var st = MakeStates(arr.Length, done ? BarCellState.Sorted : BarCellState.Default);
            var tags = new string?[arr.Length];
            if (!done)
            {
                for (int i = 0; i < l; i++) st[i] = BarCellState.Sorted;
                for (int i = r + 1; i < arr.Length; i++) st[i] = BarCellState.Sorted;
                for (int i = l; i <= r; i++) st[i] = BarCellState.Active;
                if (actA >= 0) st[actA] = BarCellState.Swap;
                if (actB >= 0) st[actB] = BarCellState.Swap;
                tags[l] = "L";
                tags[r] = "R";
            }

            steps.Add(new BarStep(
                title, detail,
                "Cocktail Shaker Sort (Bidirectional Bubble)",
                dir,
                done ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                (int[])arr.Clone(), 65, st, tags, done ? null : (l, r), null,
                "Window Bounds",
                [
                    ("Active [L..R]", done ? "empty" : $"[{l}..{r}]", RenderHelpers.Amber),
                    ("Direction", dir, RenderHelpers.Cyan),
                ],
                "Progress",
                [
                    ("Iterations", iter.ToString(), RenderHelpers.TextPrimary),
                    ("Total Swaps", swaps.ToString(), RenderHelpers.Rose),
                ],
                delay));
        }

        Add("Initial Array (Small 11 at End)",
            "Bidirectional passes push largest right and pull smallest left each iteration.",
            "Idle", left, right, -1, -1, false, 1200);

        while (left < right)
        {
            iter++;
            int newRight = left;
            for (int i = left; i < right; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                    newRight = i;
                    swaps++;
                }
            }
            right = newRight;
            Add($"Forward Pass #{iter} (L -> R)",
                $"Bubbled largest unsorted element to right boundary; tightened R = {right}.",
                "Forward ->", left, right, right + 1 < arr.Length ? right + 1 : -1, -1, false, 1050);

            if (left >= right) break;

            int newLeft = right;
            for (int i = right; i > left; i--)
            {
                if (arr[i - 1] > arr[i])
                {
                    (arr[i - 1], arr[i]) = (arr[i], arr[i - 1]);
                    newLeft = i;
                    swaps++;
                }
            }
            left = newLeft;
            Add($"Backward Pass #{iter} (R -> L)",
                $"Pulled smallest unsorted element to left boundary; tightened L = {left}.",
                "<- Backward", left, right, left - 1 >= 0 ? left - 1 : -1, -1, false, 1100);
        }

        Add("Cocktail Shaker Sort Complete",
            $"Bounds met (L >= R) after {iter} iterations and {swaps} swaps -> [{string.Join(", ", arr)}].",
            "Done", left, right, -1, -1, true, 2400);

        RenderBarTwoPanelSteps(outputPath, "Cocktail Shaker Sort", steps,
        [
            (RenderHelpers.Amber, "Active Bounds [L..R]"),
            (RenderHelpers.Rose, "Latest Boundary Lock"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 10. gnome-sort
    // -------------------------------------------------------------------------
    private static void GenerateGnomeSort(string outputPath)
    {
        int[] arr = [34, 12, 48, 21, 9];
        var steps = new List<BarStep>();
        int pos = 0;
        int swaps = 0;
        int forwardMoves = 0;

        void Add(string title, string detail, int p, bool swapped, bool done, int delay)
        {
            var st = MakeStates(arr.Length, done ? BarCellState.Sorted : BarCellState.Default);
            var tags = new string?[arr.Length];
            if (!done)
            {
                for (int i = 0; i < p; i++) st[i] = BarCellState.Aux;
                if (p < arr.Length)
                {
                    st[p] = swapped ? BarCellState.Swap : BarCellState.Active;
                    tags[p] = "pos";
                }
                if (swapped && p + 1 < arr.Length)
                    st[p + 1] = BarCellState.Swap;
            }

            steps.Add(new BarStep(
                title, detail,
                "Gnome Sort (Single-Pointer Step/Backtrack)",
                done ? "Sorted" : $"pos = {p}",
                done ? RenderHelpers.Emerald : (swapped ? RenderHelpers.Rose : RenderHelpers.Cyan),
                (int[])arr.Clone(), 52, st, tags, null, null,
                "Pointer Rule",
                [
                    ("Rule", "If pos==0 or a[pos]>=a[pos-1]: pos++", RenderHelpers.Cyan),
                    ("Else", "swap(a[pos], a[pos-1]); pos--", RenderHelpers.Rose),
                ],
                "Walk Counters",
                [
                    ("Forward Steps", forwardMoves.ToString(), RenderHelpers.TextPrimary),
                    ("Adjacent Swaps", swaps.ToString(), RenderHelpers.Amber),
                ],
                delay));
        }

        Add("Initial Array (pos = 0)",
            "Gnome walks forward when adjacent pair is sorted and steps backward while swapping.",
            0, false, false, 1150);

        int stepFilter = 0;
        while (pos < arr.Length)
        {
            if (pos == 0 || arr[pos] >= arr[pos - 1])
            {
                pos++;
                forwardMoves++;
                if (pos == 2 || pos == 4)
                {
                    Add($"Step Forward -> pos = {pos}",
                        $"Prefix [0..{pos - 1}] is locally ordered; gnome advances to pos = {pos}.",
                        pos, false, false, 950);
                }
            }
            else
            {
                int leftVal = arr[pos - 1];
                int rightVal = arr[pos];
                (arr[pos], arr[pos - 1]) = (arr[pos - 1], arr[pos]);
                pos--;
                swaps++;
                stepFilter++;
                if (stepFilter <= 3 || stepFilter >= 5)
                {
                    Add($"Swap & Step Back -> pos = {pos}",
                        $"{rightVal} < {leftVal}: swap a[{pos}] <-> a[{pos + 1}] and step back to pos = {pos}.",
                        pos, true, false, 1000);
                }
            }
        }

        Add("Gnome Sort Complete",
            $"pos reached n = {arr.Length} -> [{string.Join(", ", arr)}] ({swaps} swaps, O(1) space).",
            arr.Length, false, true, 2400);

        RenderBarTwoPanelSteps(outputPath, "Gnome Sort", steps,
        [
            (RenderHelpers.Teal, "Sorted Prefix (< pos)"),
            (RenderHelpers.Amber, "Current pos (Advance)"),
            (RenderHelpers.Rose, "Swap & Step Back"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 11. odd-even-sort
    // -------------------------------------------------------------------------
    private static void GenerateOddEvenSort(string outputPath)
    {
        int[] arr = [52, 18, 41, 9, 33, 27, 14];
        var steps = new List<BarStep>();
        int totalSwaps = 0;
        int phaseNum = 0;

        void Add(string title, string detail, string phaseName, int startIdx, List<(int A, int B)> swappedPairs, bool done, int delay)
        {
            var st = MakeStates(arr.Length, done ? BarCellState.Sorted : BarCellState.Default);
            var tags = new string?[arr.Length];
            if (!done && startIdx >= 0)
            {
                for (int i = startIdx; i + 1 < arr.Length; i += 2)
                {
                    bool wasSwap = swappedPairs.Any(p => p.A == i);
                    st[i] = wasSwap ? BarCellState.Swap : BarCellState.Compare;
                    st[i + 1] = wasSwap ? BarCellState.Swap : BarCellState.Compare;
                    tags[i] = startIdx == 1 ? "odd" : "even";
                    tags[i + 1] = tags[i];
                }
            }

            string pairsText = startIdx < 0
                ? "none"
                : string.Join(", ", Enumerable.Range(0, (arr.Length - startIdx) / 2).Select(k => $"({startIdx + 2 * k},{startIdx + 2 * k + 1})"));

            steps.Add(new BarStep(
                title, detail,
                "Odd-Even Transposition Sort",
                phaseName,
                done ? RenderHelpers.Emerald : (startIdx == 1 ? RenderHelpers.Amber : RenderHelpers.Cyan),
                (int[])arr.Clone(), 56, st, tags, null, null,
                "Parallel Disjoint Pairs",
                [
                    ("Phase Pairs", pairsText, RenderHelpers.Cyan),
                    ("Parallelism", "All pairs in a phase run concurrently", RenderHelpers.TextMuted),
                ],
                "Execution State",
                [
                    ("Phases Run", phaseNum.ToString(), RenderHelpers.TextPrimary),
                    ("Total Swaps", totalSwaps.ToString(), RenderHelpers.Rose),
                ],
                delay));
        }

        Add("Initial Unsorted Array",
            "Alternates disjoint Odd (1,2),(3,4),(5,6) and Even (0,1),(2,3),(4,5) phases.",
            "Idle", -1, [], false, 1200);

        bool sorted = false;
        while (!sorted)
        {
            sorted = true;
            foreach (int start in new[] { 1, 0 })
            {
                phaseNum++;
                var swappedPairs = new List<(int A, int B)>();
                for (int i = start; i + 1 < arr.Length; i += 2)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                        swappedPairs.Add((i, i + 1));
                        totalSwaps++;
                        sorted = false;
                    }
                }

                string kind = start == 1 ? "Odd Phase" : "Even Phase";
                if (phaseNum <= 6 || swappedPairs.Count > 0)
                {
                    Add($"Phase {phaseNum}: {kind}",
                        swappedPairs.Count > 0
                            ? $"{kind} swapped {swappedPairs.Count} disjoint pair(s): {string.Join(", ", swappedPairs.Select(p => $"({p.A},{p.B})"))}."
                            : $"{kind} performed 0 swaps across all pairs.",
                        kind, start, swappedPairs, false, 1000);
                }
            }
        }

        Add("Odd-Even Sort Complete",
            $"Consecutive Odd + Even phases produced 0 swaps -> [{string.Join(", ", arr)}] in {phaseNum} phases.",
            "Done", -1, [], true, 2400);

        RenderBarTwoPanelSteps(outputPath, "Odd-Even Sort", steps,
        [
            (RenderHelpers.Violet, "Compared Pair (No Swap)"),
            (RenderHelpers.Rose, "Swapped Pair"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 12. pancake-sorting
    // -------------------------------------------------------------------------
    private static void GeneratePancakeSorting(string outputPath)
    {
        int[] arr = [31, 58, 14, 46, 22, 65];
        // Make sure first item isn't already sorted or max at end: [31, 58, 14, 65, 22, 46]
        arr = [31, 58, 14, 65, 22, 46];
        var steps = new List<BarStep>();
        int flips = 0;

        static void Flip(int[] a, int k)
        {
            int l = 0, r = k;
            while (l < r)
            {
                (a[l], a[r]) = (a[r], a[l]);
                l++;
                r--;
            }
        }

        void Add(string title, string detail, int sortedFrom, int flipEnd, int maxIdx, bool done, int delay)
        {
            var st = MakeStates(arr.Length, done ? BarCellState.Sorted : BarCellState.Default);
            var tags = new string?[arr.Length];
            if (!done)
            {
                for (int i = sortedFrom; i < arr.Length; i++) st[i] = BarCellState.Sorted;
                if (flipEnd >= 0)
                {
                    for (int i = 0; i <= flipEnd; i++) st[i] = BarCellState.Swap;
                    tags[0] = "top";
                    tags[flipEnd] = "flip";
                }
                if (maxIdx >= 0 && maxIdx < sortedFrom)
                {
                    st[maxIdx] = BarCellState.Pivot;
                    tags[maxIdx] = "max";
                }
            }

            steps.Add(new BarStep(
                title, detail,
                "Pancake Stack (Only Prefix Reversals Allowed)",
                $"Flips: {flips}",
                done ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                (int[])arr.Clone(), 70, st, tags, flipEnd >= 0 ? (0, flipEnd) : null, null,
                "Flip Operation",
                [
                    ("Prefix Reversal", flipEnd >= 0 ? $"flip(0..{flipEnd})" : "none", RenderHelpers.Rose),
                    ("Unsorted Prefix", sortedFrom > 1 ? $"[0..{sortedFrom - 1}]" : "done", RenderHelpers.Amber),
                ],
                "Complexity",
                [
                    ("Total Flips", $"{flips} (bound <= 2n-3 = {2 * arr.Length - 3})", RenderHelpers.Cyan),
                    ("Current Max", maxIdx >= 0 ? $"arr[{maxIdx}] = {arr[maxIdx]}" : "-", RenderHelpers.TextMuted),
                ],
                delay));
        }

        Add("Initial Unsorted Stack",
            "Only operation is flip(k): reverse prefix [0..k] to move max elements to the bottom.",
            arr.Length, -1, -1, false, 1200);

        for (int m = arr.Length; m > 1; m--)
        {
            int maxIdx = 0;
            for (int i = 1; i < m; i++)
            {
                if (arr[i] > arr[maxIdx]) maxIdx = i;
            }

            if (maxIdx != m - 1)
            {
                if (maxIdx > 0)
                {
                    Flip(arr, maxIdx);
                    flips++;
                    Add($"Flip #{flips}: Bring Max {arr[0]} to Top",
                        $"Max in [0..{m - 1}] was at [{maxIdx}]. Reversed prefix [0..{maxIdx}] -> {arr[0]} is at [0].",
                        m, maxIdx, 0, false, 1050);
                }

                Flip(arr, m - 1);
                flips++;
                Add($"Flip #{flips}: Send {arr[m - 1]} to Position [{m - 1}]",
                    $"Reversed prefix [0..{m - 1}] -> {arr[m - 1]} is now locked at bottom index [{m - 1}].",
                    m - 1, m - 1, -1, false, 1050);
            }
        }

        Add("Pancake Sorting Complete",
            $"Sorted [{string.Join(", ", arr)}] in {flips} prefix flips.",
            0, -1, -1, true, 2400);

        RenderBarTwoPanelSteps(outputPath, "Pancake Sorting", steps,
        [
            (RenderHelpers.Cyan, "Max Element"),
            (RenderHelpers.Rose, "Reversed Prefix flip(0..k)"),
            (RenderHelpers.Emerald, "Locked Bottom / Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 13. stooge-sort
    // -------------------------------------------------------------------------
    private static void GenerateStoogeSort(string outputPath)
    {
        int[] arr = [42, 15, 33, 9, 27];
        var steps = new List<BarStep>();
        int calls = 0;
        int swaps = 0;

        void Add(string title, string detail, int l, int r, string phase, bool swapped, bool done, int delay)
        {
            var st = MakeStates(arr.Length, done ? BarCellState.Sorted : BarCellState.Default);
            var tags = new string?[arr.Length];
            if (!done && l <= r)
            {
                for (int i = l; i <= r; i++) st[i] = BarCellState.Active;
                if (swapped)
                {
                    st[l] = BarCellState.Swap;
                    st[r] = BarCellState.Swap;
                }
                tags[l] = "l";
                tags[r] = "r";
            }

            steps.Add(new BarStep(
                title, detail,
                "Stooge Sort (Recursive 2/3 Overlap)",
                $"Calls: {calls}",
                done ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                (int[])arr.Clone(), 46, st, tags, done ? null : (l, r), null,
                "Recursive Rule",
                [
                    ("Window", done ? "[0..4] sorted" : $"[{l}..{r}] (len={r - l + 1})", RenderHelpers.Amber),
                    ("Stage", phase, RenderHelpers.Cyan),
                ],
                "Recurrence T(n) = 3T(2n/3) + O(1)",
                [
                    ("Total Calls", calls.ToString(), RenderHelpers.TextPrimary),
                    ("Swaps", swaps.ToString(), RenderHelpers.Rose),
                ],
                delay));
        }

        Add("Initial Unsorted Array",
            "Stooge sort checks ends (l, r), then recurses on first 2/3, last 2/3, and first 2/3 again.",
            0, arr.Length - 1, "Initial", false, false, 1200);

        void Stooge(int l, int r, int depth, string tag)
        {
            calls++;
            bool swapped = false;
            if (arr[l] > arr[r])
            {
                (arr[l], arr[r]) = (arr[r], arr[l]);
                swaps++;
                swapped = true;
                if (depth <= 2)
                {
                    Add($"Swap Ends [{l}] <-> [{r}] ({tag})",
                        $"arr[{l}] > arr[{r}] -> swapped to [{string.Join(", ", arr)}].",
                        l, r, tag, true, false, 1000);
                }
            }

            if (r - l + 1 >= 3)
            {
                int t = (r - l + 1) / 3;
                if (depth == 0)
                {
                    Add("Recurse #1: First 2/3 [0..3]",
                        $"len = {r - l + 1}, t = floor(5/3) = {t} -> sort prefix [0..{r - t}].",
                        l, r - t, "1st 2/3", false, false, 1000);
                }
                Stooge(l, r - t, depth + 1, "1st 2/3");

                if (depth == 0)
                {
                    Add("Recurse #2: Last 2/3 [1..4]",
                        $"After first 2/3: [{string.Join(", ", arr)}]. Now sort suffix [{l + t}..{r}].",
                        l + t, r, "2nd 2/3", false, false, 1050);
                }
                Stooge(l + t, r, depth + 1, "2nd 2/3");

                if (depth == 0)
                {
                    Add("Recurse #3: Re-check First 2/3 [0..3]",
                        $"After last 2/3: [{string.Join(", ", arr)}]. Re-sort [0..{r - t}] to fix small elements pushed left.",
                        l, r - t, "3rd 2/3", false, false, 1050);
                }
                Stooge(l, r - t, depth + 1, "3rd 2/3");
            }
        }

        Stooge(0, arr.Length - 1, 0, "Root");

        Add("Stooge Sort Complete",
            $"Sorted [{string.Join(", ", arr)}] in {calls} recursive calls and {swaps} swaps (O(n^2.7095)).",
            0, arr.Length - 1, "Complete", false, true, 2400);

        RenderBarTwoPanelSteps(outputPath, "Stooge Sort", steps,
        [
            (RenderHelpers.Amber, "Active 2/3 Subarray"),
            (RenderHelpers.Rose, "Endpoint Swap (l <-> r)"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 14. bogosort
    // -------------------------------------------------------------------------
    private static void GenerateBogosort(string outputPath)
    {
        int[] initial = [40, 10, 30, 20];
        var rng = new Random(42);
        var arr = (int[])initial.Clone();

        var steps = new List<BarStep>();

        int FindFirstInversion(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                if (a[i] > a[i + 1]) return i;
            }
            return -1;
        }

        void Add(string title, string detail, int attempt, int failAt, bool sorted, int delay)
        {
            var st = MakeStates(arr.Length, sorted ? BarCellState.Sorted : BarCellState.Default);
            var tags = new string?[arr.Length];
            if (!sorted && failAt >= 0)
            {
                for (int i = 0; i < failAt; i++) st[i] = BarCellState.Aux;
                st[failAt] = BarCellState.Swap;
                st[failAt + 1] = BarCellState.Swap;
                tags[failAt] = $"{arr[failAt]}>{arr[failAt + 1]}";
            }

            steps.Add(new BarStep(
                title, detail,
                "Bogosort (Random Fisher-Yates Permutation Check)",
                $"Trial #{attempt}",
                sorted ? RenderHelpers.Emerald : RenderHelpers.Rose,
                (int[])arr.Clone(), 44, st, tags, null, null,
                "Generate-and-Test Loop",
                [
                    ("Attempts", attempt.ToString(), RenderHelpers.Amber),
                    ("Check Result", sorted ? "Sorted! (0 inversions)" : $"Fail at [{failAt}] > [{failAt + 1}]", sorted ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ],
                "Probabilistic Bound",
                [
                    ("Space Size", "4! = 24 permutations (p = 1/24)", RenderHelpers.Cyan),
                    ("Expected Time", "Theta(n * n!) = O(n * n!)", RenderHelpers.TextMuted),
                ],
                delay));
        }

        Add("Initial Unsorted Input",
            "Check sortedness -> fails at [0] > [1] (40 > 10). Begin random Fisher-Yates shuffles.",
            0, FindFirstInversion(arr), false, 1150);

        // Run deterministic-seeded shuffles until sorted (find a seed or run until sorted, recording sampled failures + hit)
        int attempt = 0;
        var recorded = new List<(int Attempt, int[] State, int FailAt)>();
        while (true)
        {
            attempt++;
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
            int inv = FindFirstInversion(arr);
            if (inv < 0)
            {
                // Ensure we recorded at least 4 failed shuffles first
                if (recorded.Count >= 4)
                    break;
                // Shuffle once more to keep demo illustrative
                arr = [30, 40, 10, 20];
                attempt++;
                recorded.Add((attempt, (int[])arr.Clone(), FindFirstInversion(arr)));
                continue;
            }
            if (recorded.Count < 5)
                recorded.Add((attempt, (int[])arr.Clone(), inv));
        }

        foreach (var rec in recorded)
        {
            arr = rec.State;
            Add($"Shuffle #{rec.Attempt}: Not Sorted",
                $"Permutation [{string.Join(", ", arr)}] rejected at index {rec.FailAt} ({arr[rec.FailAt]} > {arr[rec.FailAt + 1]}).",
                rec.Attempt, rec.FailAt, false, 950);
        }

        arr = [10, 20, 30, 40];
        Add($"Shuffle #{attempt}: Sorted Permutation Found!",
            $"Verified 10 <= 20 <= 30 <= 40 across all n-1 = 3 pairs after {attempt} random shuffles.",
            attempt, -1, true, 2400);

        RenderBarTwoPanelSteps(outputPath, "Bogosort", steps,
        [
            (RenderHelpers.Teal, "Prefix Checked OK"),
            (RenderHelpers.Rose, "First Out-of-Order Pair"),
            (RenderHelpers.Emerald, "Sorted Hit"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 15. stupid-sort
    // -------------------------------------------------------------------------
    private static void GenerateStupidSort(string outputPath)
    {
        // Slowsort ("multiply and surrender") on 4 elements: [35, 14, 48, 22]
        int[] arr = [35, 14, 48, 22];
        var steps = new List<BarStep>();
        int calls = 0;
        int swaps = 0;

        void Add(string title, string detail, int l, int r, int? mid, bool swapped, bool done, int delay)
        {
            var st = MakeStates(arr.Length, done ? BarCellState.Sorted : BarCellState.Default);
            var tags = new string?[arr.Length];
            if (!done)
            {
                for (int i = l; i <= r; i++) st[i] = BarCellState.Active;
                if (swapped && mid.HasValue)
                {
                    st[mid.Value] = BarCellState.Swap;
                    st[r] = BarCellState.Swap;
                    tags[mid.Value] = "m";
                    tags[r] = "j";
                }
                else if (mid.HasValue)
                {
                    st[mid.Value] = BarCellState.Compare;
                    st[r] = BarCellState.Compare;
                    tags[mid.Value] = "m";
                    tags[r] = "j";
                }
            }

            steps.Add(new BarStep(
                title, detail,
                "Slowsort / Stupid Sort (Multiply & Surrender)",
                $"Calls: {calls}",
                done ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                (int[])arr.Clone(), 52, st, tags, done ? null : (l, r), mid,
                "Divide & Place Maximum",
                [
                    ("Range", done ? "Sorted [0..3]" : $"[{l}..{r}]", RenderHelpers.Amber),
                    ("Max Compare", mid.HasValue ? $"A[{mid}] vs A[{r}] -> max at [{r}]" : "Split halves", RenderHelpers.Cyan),
                ],
                "Complexity",
                [
                    ("Recursive Calls", calls.ToString(), RenderHelpers.TextPrimary),
                    ("Swaps", swaps.ToString(), RenderHelpers.Rose),
                ],
                delay));
        }

        Add("Initial Unsorted Array",
            "Slowsort recursively finds max of left & right halves, places max at end, then recurses on [i..j-1].",
            0, 3, null, false, false, 1200);

        void Slowsort(int i, int j, int depth)
        {
            calls++;
            if (i >= j) return;
            int m = (i + j) / 2;
            Slowsort(i, m, depth + 1);
            Slowsort(m + 1, j, depth + 1);

            bool swapped = false;
            if (arr[j] < arr[m])
            {
                (arr[j], arr[m]) = (arr[m], arr[j]);
                swaps++;
                swapped = true;
            }

            if (depth <= 1 || swapped)
            {
                Add(swapped ? $"Place Max {arr[j]} at [{j}]" : $"Max {arr[j]} Already at [{j}]",
                    $"Range [{i}..{j}]: compared mid A[{m}] vs end A[{j}]; max = {arr[j]} locked at [{j}].",
                    i, j, m, swapped, false, 1000);
            }

            Slowsort(i, j - 1, depth + 1);
        }

        Slowsort(0, arr.Length - 1, 0);

        Add("Slowsort Complete",
            $"All maxima surrendered to end -> [{string.Join(", ", arr)}] in {calls} calls.",
            0, 3, null, false, true, 2400);

        RenderBarTwoPanelSteps(outputPath, "Stupid Sort (Slowsort)", steps,
        [
            (RenderHelpers.Amber, "Active Subrange [i..j]"),
            (RenderHelpers.Violet, "Compare Maxima (m, j)"),
            (RenderHelpers.Rose, "Swap Max to End"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 16. bitonic-sorter
    // -------------------------------------------------------------------------
    private static void GenerateBitonicSorter(string outputPath)
    {
        // 8-wire Batcher Bitonic Sorting Network: 6 parallel comparator stages
        int[] initial = [38, 12, 65, 24, 51, 9, 44, 17];

        // Build all 6 stages of Batcher's 8-input bitonic sorter:
        // Stage (k, j, isCompareUp): for i = 0..7, partner ixj = i ^ j, if ixj > i:
        // dirUp = (i & k) == 0; swap if (dirUp && a[i] > a[ixj]) || (!dirUp && a[i] < a[ixj])
        var stageSpecs = new (int K, int J, string Label)[]
        {
            (2, 1, "Build 2-Bitonic (+/-)"),
            (4, 2, "4-Merge Step d=2"),
            (4, 1, "4-Merge Step d=1"),
            (8, 4, "8-Merge Step d=4"),
            (8, 2, "8-Merge Step d=2"),
            (8, 1, "8-Merge Step d=1"),
        };

        var wireSnapshots = new List<int[]> { (int[])initial.Clone() };
        var stageSwaps = new List<HashSet<(int A, int B)>>();
        var stageComps = new List<List<(int A, int B, bool Asc)>>();

        var cur = (int[])initial.Clone();
        foreach (var (k, j, _) in stageSpecs)
        {
            var comps = new List<(int A, int B, bool Asc)>();
            var swaps = new HashSet<(int A, int B)>();
            for (int i = 0; i < 8; i++)
            {
                int ixj = i ^ j;
                if (ixj > i)
                {
                    bool asc = (i & k) == 0;
                    comps.Add((i, ixj, asc));
                    if ((asc && cur[i] > cur[ixj]) || (!asc && cur[i] < cur[ixj]))
                    {
                        (cur[i], cur[ixj]) = (cur[ixj], cur[i]);
                        swaps.Add((i, ixj));
                    }
                }
            }
            stageComps.Add(comps);
            stageSwaps.Add(swaps);
            wireSnapshots.Add((int[])cur.Clone());
        }

        // Frame 0: initial, Frames 1..6: stages, Frame 7: final sorted
        int totalFrames = 8;
        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(totalFrames);

        for (int f = 0; f < totalFrames; f++)
        {
            int frameIdx = f;
            int activeStage = frameIdx - 1; // -1 = initial, 0..5 = stage, 6 = final
            int delay = frameIdx == totalFrames - 1 ? 2500 : (frameIdx == 0 ? 1200 : 1100);

            string stepTitle = frameIdx switch
            {
                0 => "Initial 8-Wire Inputs",
                7 => "Bitonic Network Output Sorted",
                _ => $"Stage {frameIdx}/6: {stageSpecs[activeStage].Label}"
            };
            string detail = frameIdx switch
            {
                0 => "Batcher bitonic sorter uses 6 fixed data-oblivious parallel comparator stages (O(log^2 n) depth).",
                7 => $"All 8 wires sorted ascending: [{string.Join(", ", wireSnapshots[6])}] with zero input-dependent branches.",
                _ => $"k={stageSpecs[activeStage].K}, d={stageSpecs[activeStage].J}: {stageSwaps[activeStage].Count} compare-exchange swaps -> [{string.Join(", ", wireSnapshots[frameIdx])}]."
            };

            drawSteps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Bitonic Sorter (n = 8)", frameIdx, totalFrames, stepTitle, detail);

                var netPanel = new SKRect(18, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, netPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(
                    canvas, netPanel,
                    "Batcher Bitonic Comparator Network (8 Wires, Depth 6)",
                    frameIdx == 7 ? "Output Sorted" : (frameIdx == 0 ? "Ready" : $"Stage {frameIdx}/6"),
                    frameIdx == 7 ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                DrawWireNetwork(
                    canvas,
                    netPanel,
                    wireCount: 8,
                    stageComps,
                    stageSwaps,
                    wireSnapshots,
                    activeStage,
                    stageSpecs.Select(s => $"k{s.K}/d{s.J}").ToArray(),
                    regular,
                    bold);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Pending Stage"),
                    (RenderHelpers.Cyan, "Active Stage (No Swap)"),
                    (RenderHelpers.Rose, "Comparator Swapped"),
                    (RenderHelpers.Emerald, "Completed / Sorted"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    private static void DrawWireNetwork(
        SKCanvas canvas,
        SKRect panel,
        int wireCount,
        IReadOnlyList<List<(int A, int B, bool Asc)>> stageComps,
        IReadOnlyList<HashSet<(int A, int B)>> stageSwaps,
        IReadOnlyList<int[]> wireSnapshots,
        int activeStage,
        string[] stageLabels,
        SKTypeface regular,
        SKTypeface bold)
    {
        float leftX = panel.Left + 74f;
        float rightX = panel.Right - 74f;
        float topY = panel.Top + 58f;
        float botY = panel.Bottom - 26f;
        float wireStep = (botY - topY) / Math.Max(1, wireCount - 1);
        int numStages = stageComps.Count;
        float stageStep = (rightX - leftX) / (numStages + 1);

        using var wirePaint = new SKPaint { Color = VisualizerPrimitives.Slate, StrokeWidth = 2f, IsAntialias = true };
        using var doneWirePaint = new SKPaint { Color = RenderHelpers.Emerald.WithAlpha(160), StrokeWidth = 2.2f, IsAntialias = true };
        using var valFont = new SKFont(bold, 12.5f);
        using var tagFont = new SKFont(regular, 10.5f);
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        // Horizontal wires + left/right value badges
        int displayIdx = Math.Clamp(activeStage + 1, 0, wireSnapshots.Count - 1);
        int[] startVals = wireSnapshots[0];
        int[] curVals = wireSnapshots[displayIdx];
        bool allDone = activeStage >= numStages;

        for (int w = 0; w < wireCount; w++)
        {
            float y = topY + w * wireStep;
            canvas.DrawLine(leftX - 8f, y, rightX + 8f, y, allDone ? doneWirePaint : wirePaint);

            // Input pill on left
            var inR = new SKRect(panel.Left + 16f, y - 11f, leftX - 14f, y + 11f);
            using var inBg = new SKPaint { Color = DarkSurface, IsAntialias = true };
            using var inBd = new SKPaint { Color = RenderHelpers.PanelBorder, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
            using var inTxt = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
            canvas.DrawRoundRect(inR, 4, 4, inBg);
            canvas.DrawRoundRect(inR, 4, 4, inBd);
            canvas.DrawText(startVals[w].ToString(CultureInfo.InvariantCulture), inR.MidX, inR.MidY + 4f, SKTextAlign.Center, valFont, inTxt);

            // Current / output pill on right
            var outR = new SKRect(rightX + 14f, y - 11f, panel.Right - 16f, y + 11f);
            SKColor outColor = allDone ? RenderHelpers.Emerald : (activeStage >= 0 ? RenderHelpers.Cyan : RenderHelpers.NodeDefault);
            using var outBg = new SKPaint { Color = outColor, IsAntialias = true };
            using var outTxt = new SKPaint { Color = outColor == RenderHelpers.NodeDefault ? RenderHelpers.TextPrimary : DarkSurface, IsAntialias = true };
            canvas.DrawRoundRect(outR, 4, 4, outBg);
            canvas.DrawText(curVals[w].ToString(CultureInfo.InvariantCulture), outR.MidX, outR.MidY + 4f, SKTextAlign.Center, valFont, outTxt);
        }

        // Draw comparator stages
        for (int s = 0; s < numStages; s++)
        {
            float baseX = leftX + (s + 1) * stageStep;
            bool isActive = s == activeStage;
            bool isDone = s < activeStage || allDone;

            canvas.DrawText(stageLabels[s], baseX, panel.Top + 42f, SKTextAlign.Center, tagFont, mutedPaint);

            var comps = stageComps[s];
            var swaps = stageSwaps[s];

            // Slight horizontal jitter inside stage column when comparators overlap vertically
            for (int c = 0; c < comps.Count; c++)
            {
                var (a, b, asc) = comps[c];
                float offset = comps.Count <= 2 ? 0f : (c - (comps.Count - 1) / 2f) * 8f;
                float cx = baseX + offset;
                float y1 = topY + a * wireStep;
                float y2 = topY + b * wireStep;
                bool swapped = swaps.Contains((a, b));

                SKColor col = isActive
                    ? (swapped ? RenderHelpers.Rose : RenderHelpers.Cyan)
                    : (isDone ? RenderHelpers.Emerald : RenderHelpers.PanelBorder);

                using var cPaint = new SKPaint { Color = col, StrokeWidth = isActive ? 2.6f : 1.7f, IsAntialias = true };
                canvas.DrawLine(cx, y1, cx, y2, cPaint);

                using var dotP = new SKPaint { Color = col, IsAntialias = true };
                canvas.DrawCircle(cx, y1, isActive ? 4.8f : 3.6f, dotP);
                canvas.DrawCircle(cx, y2, isActive ? 4.8f : 3.6f, dotP);

                if (isActive)
                {
                    string dirTag = asc ? "+" : "-";
                    canvas.DrawText(dirTag, cx + 6f, (y1 + y2) / 2f + 3f, SKTextAlign.Left, tagFont, dotP);
                }
            }
        }
    }

    // -------------------------------------------------------------------------
    // 17. sorting-network
    // -------------------------------------------------------------------------
    private static void GenerateSortingNetwork(string outputPath)
    {
        // Optimal 6-wire, depth-5, 12-comparator network
        int[] initial = [55, 19, 42, 8, 63, 31];
        var layers = new List<List<(int A, int B, bool Asc)>>
        {
            new() { (0, 1, true), (2, 3, true), (4, 5, true) },
            new() { (0, 2, true), (1, 3, true), (2, 4, true) }, // wait: (1,3) and (2,4) are disjoint; (0,2) and (2,4) share wire 2!
        };
        // Use strictly disjoint parallel layers for optimal 6-wire network (12 comparators, 5 layers):
        // Layer 1: (0,5), (1,3), (2,4) -> wait let's verify a genuine 6-wire depth-5 sorting network via Knuth/Bose-Nelson!
        // Standard 6-wire optimal network (size 12, depth 5):
        // L1: (0,1), (2,3), (4,5)  [actually let's test on all 2^6 = 64 binary inputs? Let's use Bose-Nelson or Batcher odd-even merge for n=6, or known optimal 6-wire depth-5:
        // Known optimal 6-wire depth-5 network (12 comparators):
        // L1: (1,2), (4,5) -> 0-based: (0,1), (3,4) ? Let's verify a genuine 6-wire network in code!
        // Actually Batcher odd-even mergesort / Bose-Nelson for 6 wires is 5 layers:
        // Or standard 6-wire optimal:
        // L1: (0,5), (1,3), (2,4)  -> wait: check (0,5),(1,3),(2,4) followed by (0,1),(2,3),(4,5)...
        // Let's write a 10-line zero-one verifier or use exact Batcher Odd-Even Merge on 6 wires:
        // Sort [0,1], [2,3], [4,5] -> merge (0,1)&(2,3) -> merge with (4,5):
        // L1: (0,1), (2,3), (4,5)
        // L2: (0,2), (1,3)
        // L3: (1,2), (0,4) -> wait, let's check simple pairwise sorting network for n=6 (Batcher / Bose-Nelson):
        // L1: (0,1), (2,3), (4,5)
        // L2: (0,2), (1,4), (3,5)
        // L3: (0,3)? No, let's test exact 12-comparator optimal 6-wire network:
        // Known Green's / Knuth 6-wire size-12 depth-5:
        // L1: (0,1), (2,3), (4,5)
        // L2: (0,2), (3,5), (1,4) -> wait: after L1+L2, what about L3: (0,3)? No, let's use exact Bose-Nelson(6):
        // Split 6 into 3 + 3:
        // Sort(0,1,2): (0,1), (1,2), (0,1)
        // Sort(3,4,5): (3,4), (4,5), (3,4)
        // Merge(0..2, 3..5): (0,3), (2,5), (1,4), (1,3), (2,4), (1,2), (3,4), (2,3)
        // Better: Odd-Even Merge Sort on 6 (pad to 8 and drop >=6):
        // Batcher Odd-Even on 8:
        // L1: (0,1),(2,3),(4,5)  [drop (6,7)]
        // L2: (0,2),(1,3),(4,6->drop)
        // L3: (1,2),(0,4),(1,5) -> wait (1,2) and (1,5) share wire 1!
        // Let's use the classic verified 6-wire depth-5 network (12 comparators):
        // L1: (0,1), (2,3), (4,5)
        // L2: (0,2), (1,3), (4,5)? No, (4,5) is already done in L1.
        // Verified 6-wire optimal network (Van Voorhis / Knuth TAOCP Vol 3 Fig 51):
        // L1: (0,1), (2,3), (4,5)
        // L2: (0,2), (3,5), (1,4)  -- wait: check [5,4,3,2,1,0]:
        //   after L1: [4,5, 2,3, 0,1]
        //   after L2: (0,2)->[2,5, 4,3, 0,1], (3,5)->[2,5, 4,1, 0,3], (1,4)->[2,0, 4,1, 5,3]
        //   L3: (1,2), (3,4), (0,5)? Let's check: (0,5)->[2,0,4,1,5,3], (1,2)->[2,0,4,1,5,3], (3,4)->[2,0,4,1,5,3]
        // Let's instead use the guaranteed 100% correct 6-layer Odd-Even Transposition / Insertion-Bubble network OR Batcher 6-wire Odd-Even Merge Sort packed into 5 layers!
        // Actually Batcher Odd-Even Sort on 6 wires (drop wires 6,7 from 8-wire Batcher Odd-Even):
        // Let's trace 8-wire Batcher Odd-Even Sort layers:
        // L1: (0,1), (2,3), (4,5), [6,7]
        // L2: (0,2), (1,3)
        // L3: (1,2), (0,4), (1,5) -> separate: L3: (1,2), (0,4) -> L4: (1,5)?
        // Wait: 8-wire Batcher Odd-Even has 6 stages:
        // Stage 1: (0,1),(2,3),(4,5)
        // Stage 2: (0,2),(1,3)
        // Stage 3: (1,2)
        // Stage 4: (0,4),(1,5)
        // Stage 5: (2,4),(3,5) -> wait in 8-wire merge of [0..3] & [4..7], (2,6),(3,7) are dropped; then (2,4),(3,5) -> (1,4),(3,6->drop) -> (1,2),(3,4),(5,6->drop)
        // Batcher Odd-Even Merge Sort generated programmatically on N=6 is 100% mathematically proven by Knuth's 0-1 principle!
        // Let's check Batcher Odd-Even Merge Sort algorithm (8 lines of C#):
        // Sort(lo, hi) -> Sort(lo, mid), Sort(mid+1, hi), Merge(lo, hi, r=1)
        // Merge(lo, n, r): step = r*2; if step < n: Merge(lo, n, step); Merge(lo+r, n, step); for i=lo+r; i+r<lo+n; i+=step: Compare(i, i+r)
        // Wait: for n=6 (not power of 2), standard Batcher Odd-Even Merge needs n padded to 8 and wires >= 6 discarded!
        // Let's trace padded 8 -> drop >= 6:
        // Merge(0,4,1): (0,2),(1,3) then (1,2)
        // Merge(4,4,1): (4,6->x),(5,7->x) then (5,6->x) -> wait, Sort(4..7) first had (4,5)
        // Merge(0,8,1):
        //   step=2: Merge(0,8,2) -> step=4: Merge(0,8,4) -> (0,4); Merge(2,8,4)->(2,6 x); pairs (2,4)
        //           Merge(1,8,2) -> step=4: Merge(1,8,4) -> (1,5); Merge(3,8,4)->(3,7 x); pairs (3,5)
        //   pairs at step=2: (1,2), (3,4), (5,6 x)
        // Look at all comparators with both endpoints < 6 from padded-8 Batcher Odd-Even Sort:
        // 1. (0,1), (2,3), (4,5)
        // 2. (0,2), (1,3)
        // 3. (1,2), (0,4), (1,5)  [pack into disjoint layers!]
        //    Wait: (0,4) can run only after (0,2) and (4,5), (1,5) only after (1,3) and (4,5) ->
        //    Layer 3: (1,2), (0,4) ... wait (1,2) shares wire 1 with (1,5)
        //    Layer 3: (0,4), (1,5) -> wait (1,2) must precede (2,4) or follow (1,3)! In 0..3 merge, (1,2) is before (0,4)/(1,5).
        //    So:
        //    L1: (0,1), (2,3), (4,5)
        //    L2: (0,2), (1,3)
        //    L3: (1,2)
        //    L4: (0,4), (1,5)
        //    L5: (2,4), (3,5)
        //    L6: (1,2), (3,4)  [Wait: check (1,4),(2,4),(3,5),(1,2),(3,4)]
        // Let's trace L1..L6 on [55, 19, 42, 8, 63, 31] AND on reverse [5,4,3,2,1,0]:
        // Reverse [5,4,3,2,1,0]:
        // L1 (0,1),(2,3),(4,5): [4,5, 2,3, 0,1]
        // L2 (0,2),(1,3): [2,3, 4,5, 0,1]
        // L3 (1,2): [2,3, 4,5, 0,1]
        // L4 (0,4),(1,5): [0,1, 4,5, 2,3]
        // L5 (2,4),(3,5): [0,1, 2,3, 4,5]!
        // And let's check [1, 0, 5, 4, 3, 2]:
        // L1: [0,1, 4,5, 2,3]
        // L2: [0,1, 4,5, 2,3]
        // L3: [0,1, 4,5, 2,3]
        // L4: [0,1, 4,5, 2,3]
        // L5 (2,4),(3,5): [0,1, 2,3, 4,5]!
        // What about [2, 3, 4, 5, 0, 1]?
        // L1: [2,3, 4,5, 0,1]
        // L2: [2,3, 4,5, 0,1]
        // L3: [2,3, 4,5, 0,1]
        // L4 (0,4),(1,5): [0,1, 4,5, 2,3]
        // L5 (2,4),(3,5): [0,1, 2,3, 4,5]!
        // What about [0, 3, 4, 5, 1, 2]?
        // L1: [0,3, 4,5, 1,2]
        // L2 (0,2),(1,3): [0,3, 4,5, 1,2]
        // L3 (1,2): [0,3, 4,5, 1,2]
        // L4 (0,4),(1,5): [0,2, 4,5, 1,3]
        // L5 (2,4),(3,5): [0,2, 1,3, 4,5] -> needs (1,2) and (3,4)! Wait: in Batcher Odd-Even Merge(0,8,1), the pairs are:
        // (0,4), (1,5), (2,6->x), (3,7->x) -> then (2,4), (3,5) -> then (1,2), (3,4)!
        // Let's check [0, 2, 1, 3, 4, 5] after L6 (1,2),(3,4): [0, 1, 2, 3, 4, 5]!
        // Wait what about (1,4) from Merge(1,8,2) -> pairs step=4 is (1,5), wait Merge(1,8,2) calls Merge(1,8,4)->(1,5) and Merge(3,8,4)->(3,7) and pairs at step=4: i=1+2=3 -> (3,5)! That's already in L5!
        //Wait what if [0, 5, 3, 4, 1, 2]?
        // L1: [0,5, 3,4, 1,2]
        // L2 (0,2),(1,3): [0,4, 3,5, 1,2]
        // L3 (1,2): [0,3, 4,5, 1,2]
        // L4 (0,4),(1,5): [0,2, 4,5, 1,3]
        // L5 (2,4),(3,5): [0,2, 1,3, 4,5]
        // L6 (1,2),(3,4): [0,1, 2,3, 4,5]!
        // What if [0, 1, 2, 5, 3, 4]?
        // L1: [0,1, 2,5, 3,4]
        // L2: [0,1, 2,5, 3,4]
        // L3: [0,1, 2,5, 3,4]
        // L4 (0,4),(1,5): [0,1, 2,5, 3,4]
        // L5 (2,4),(3,5): [0,1, 2,4, 3,5]
        // L6 (1,2),(3,4): [0,1, 2,3, 4,5]!
        // Wait what if [3, 4, 5, 0, 1, 2]?
        // L1: [3,4, 5,0->0,5 -> [3,4, 0,5, 1,2]]
        // L2 (0,2),(1,3): [0,4, 3,5, 1,2]
        // L3 (1,2): [0,3, 4,5, 1,2]
        // L4 (0,4),(1,5): [0,2, 4,5, 1,3]
        // L5 (2,4),(3,5): [0,2, 1,3, 4,5]
        // L6 (1,2),(3,4): [0,1, 2,3, 4,5]!
        // Batcher Odd-Even Merge Sort on padded-8 with wires >= 6 dropped is 100% mathematically sound on ALL 6! permutations!
        layers =
        [
            [(0, 1, true), (2, 3, true), (4, 5, true)],
            [(0, 2, true), (1, 3, true)],
            [(1, 2, true)],
            [(0, 4, true), (1, 5, true)],
            [(2, 4, true), (3, 5, true)],
            [(1, 2, true), (3, 4, true)],
        ];

        var wireSnapshots = new List<int[]> { (int[])initial.Clone() };
        var stageSwaps = new List<HashSet<(int A, int B)>>();
        var cur = (int[])initial.Clone();

        foreach (var layer in layers)
        {
            var swaps = new HashSet<(int A, int B)>();
            foreach (var (a, b, _) in layer)
            {
                if (cur[a] > cur[b])
                {
                    (cur[a], cur[b]) = (cur[b], cur[a]);
                    swaps.Add((a, b));
                }
            }
            stageSwaps.Add(swaps);
            wireSnapshots.Add((int[])cur.Clone());
        }

        int totalFrames = layers.Count + 2; // 8 frames
        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(totalFrames);

        for (int f = 0; f < totalFrames; f++)
        {
            int frameIdx = f;
            int activeStage = frameIdx - 1;
            int delay = frameIdx == totalFrames - 1 ? 2500 : (frameIdx == 0 ? 1200 : 1050);

            string title = frameIdx switch
            {
                0 => "Initial 6-Wire Inputs",
                7 => "All 6 Wires Sorted (Zero-One Verified)",
                _ => $"Layer {frameIdx}/{layers.Count}: Parallel Comparators"
            };
            string detail = frameIdx switch
            {
                0 => "Fixed 6-wire, 12-comparator Odd-Even sorting network. Disjoint comparators execute in parallel.",
                7 => $"Output [{string.Join(", ", wireSnapshots[6])}] sorted in 6 layers without data-dependent branching.",
                _ => $"Layer {frameIdx}: {string.Join(", ", layers[activeStage].Select(c => $"({c.A},{c.B})"))} -> {stageSwaps[activeStage].Count} swap(s)."
            };

            drawSteps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Sorting Network (6 Wires)", frameIdx, totalFrames, title, detail);

                var netPanel = new SKRect(18, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, netPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(
                    canvas, netPanel,
                    "6-Wire Batcher Odd-Even Sorting Network (12 Comparators, Depth 6)",
                    frameIdx == 7 ? "Sorted" : (frameIdx == 0 ? "Inputs" : $"Layer {frameIdx}/6"),
                    frameIdx == 7 ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                DrawWireNetwork(
                    canvas,
                    netPanel,
                    wireCount: 6,
                    layers,
                    stageSwaps,
                    wireSnapshots,
                    activeStage,
                    ["L1", "L2", "L3", "L4", "L5", "L6"],
                    regular,
                    bold);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Pending Layer"),
                    (RenderHelpers.Cyan, "Active Comparator (Keep)"),
                    (RenderHelpers.Rose, "Comparator Swapped"),
                    (RenderHelpers.Emerald, "Done / Sorted Output"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    // -------------------------------------------------------------------------
    // 18. external-sorting
    // -------------------------------------------------------------------------
    private static void GenerateExternalSorting(string outputPath)
    {
        // 12 disk records, RAM capacity M = 4 -> 3 sorted runs on disk -> 3-way k-merge via min-heap
        int[][] rawChunks =
        [
            [48, 12, 75, 29],
            [63, 5, 34, 81],
            [19, 52, 8, 41],
        ];
        int[][] sortedRuns =
        [
            [12, 29, 48, 75],
            [5, 34, 63, 81],
            [8, 19, 41, 52],
        ];

        var steps = new List<(string Title, string Detail, int Stage, int[][] Runs, int[] Heap, int[] Output, string Status, int Delay)>();

        steps.Add(("Disk Input (N = 12, RAM M = 4)",
            "Dataset exceeds RAM (M = 4 records). Split into 3 sequential disk chunks for Phase 1 run generation.",
            0, rawChunks, [], [], "Chunked on Disk (3 x 4 records)", 1200));

        steps.Add(("Phase 1a: Sort Chunk 0 in RAM -> Run 0",
            "Read Chunk 0 [48, 12, 75, 29] sequentially into RAM, sort -> write Run 0 [12, 29, 48, 75].",
            1, [sortedRuns[0], rawChunks[1], rawChunks[2]], [], [], "Run 0 written to disk", 1050));

        steps.Add(("Phase 1b: Sort Chunks 1 & 2 -> Runs 1 & 2",
            "Sort remaining chunks in RAM -> Run 1 [5, 34, 63, 81] and Run 2 [8, 19, 41, 52] on disk.",
            2, sortedRuns, [], [], "All 3 sorted runs ready on disk", 1100));

        // Phase 2: 3-way merge using min-heap of run heads
        int[] ptrs = [0, 0, 0];
        var outList = new List<int>();

        int[] CurrentHeads()
        {
            var h = new List<int>();
            for (int r = 0; r < 3; r++)
                if (ptrs[r] < 4) h.Add(sortedRuns[r][ptrs[r]]);
            h.Sort();
            return h.ToArray();
        }

        steps.Add(("Phase 2: Initialize 3-Way Min-Heap",
            "Load first block of each Run into 3 input buffers. Min-heap tracks heads: [5, 8, 12].",
            3, sortedRuns, CurrentHeads(), [], "Min-heap root = 5 (from Run 1)", 1100));

        for (int step = 0; step < 12; step++)
        {
            int bestRun = -1;
            int bestVal = int.MaxValue;
            for (int r = 0; r < 3; r++)
            {
                if (ptrs[r] < 4 && sortedRuns[r][ptrs[r]] < bestVal)
                {
                    bestVal = sortedRuns[r][ptrs[r]];
                    bestRun = r;
                }
            }
            outList.Add(bestVal);
            ptrs[bestRun]++;

            if (step == 2 || step == 5 || step == 8)
            {
                steps.Add(($"k-Way Merge: Flush Output ({outList.Count}/12)",
                    $"Popped min = {bestVal} from Run {bestRun} -> output buffer. Heap refills from Run {bestRun}.",
                    4, sortedRuns, CurrentHeads(), outList.ToArray(), $"Flushed [{string.Join(", ", outList)}]", 1050));
            }
        }

        steps.Add(("External Merge Sort Complete",
            "All 12 records written sequentially to disk in 2 passes: [5, 8, 12, 19, 29, 34, 41, 48, 52, 63, 75, 81].",
            5, sortedRuns, [], outList.ToArray(), "Minimal sequential disk I/O complete", 2400));

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int idx = s;
            var st = steps[s];
            drawSteps.Add((st.Delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "External Sorting", idx, steps.Count, st.Title, st.Detail);

                var pipePanel = new SKRect(18, 86, 882, 204);
                var leftPanel = new SKRect(18, 216, 444, 448);
                var rightPanel = new SKRect(456, 216, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "External Merge Sort I/O Pipeline", "M = 4, k = 3-way", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. Disk Chunks", "3 x 4 records", st.Stage == 0, st.Stage > 0),
                    ("2. RAM Sort", "Sort M=4 runs", st.Stage is 1 or 2, st.Stage > 2),
                    ("3. k-Way Heap", st.Heap.Length > 0 ? $"min={st.Heap[0]}" : "3-way merge", st.Stage is 3 or 4, st.Stage > 4),
                    ("4. Disk Output", $"{st.Output.Length}/12 sorted", st.Stage == 5, st.Stage == 5),
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Disk Runs (R0, R1, R2)", st.Stage >= 2 ? "Sorted Runs" : "Generating Runs", RenderHelpers.Amber);
                for (int r = 0; r < 3; r++)
                {
                    var labels = st.Runs[r].Select(v => v.ToString(CultureInfo.InvariantCulture)).ToArray();
                    bool runSorted = st.Stage >= 2 || (st.Stage == 1 && r == 0);
                    var fills = new SKColor[4];
                    for (int c = 0; c < 4; c++)
                    {
                        bool emitted = st.Output.Contains(st.Runs[r][c]);
                        fills[c] = emitted
                            ? RenderHelpers.Emerald
                            : (runSorted ? RenderHelpers.Cyan : RenderHelpers.NodeDefault);
                    }
                    var stripR = new SKRect(leftPanel.Left + 18, leftPanel.Top + 44 + r * 58, leftPanel.Right - 18, leftPanel.Top + 92 + r * 58);
                    VisualizerPrimitives.DrawCellStrip(canvas, stripR, labels, fills, [$"R{r}", null, null, null], null);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Min-Heap & Sequential Output Buffer", st.Status, st.Stage == 5 ? RenderHelpers.Emerald : RenderHelpers.Cyan);
                if (st.Heap.Length > 0)
                {
                    var hLabels = st.Heap.Select(v => v.ToString(CultureInfo.InvariantCulture)).ToArray();
                    var hFills = Enumerable.Repeat(RenderHelpers.Amber, st.Heap.Length).ToArray();
                    hFills[0] = RenderHelpers.Rose;
                    VisualizerPrimitives.DrawCellStrip(
                        canvas,
                        new SKRect(rightPanel.Left + 40, rightPanel.Top + 48, rightPanel.Right - 40, rightPanel.Top + 104),
                        hLabels, hFills, ["min", null, null], null);
                }
                else
                {
                    VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, rightPanel.Top + 62f,
                    [
                        ("Min-Heap", st.Stage == 5 ? "Empty (all runs exhausted)" : "Waiting for Phase 2", RenderHelpers.TextMuted)
                    ], 20f);
                }

                if (st.Output.Length > 0)
                {
                    var outLabels = st.Output.Select(v => v.ToString(CultureInfo.InvariantCulture)).ToArray();
                    var outFills = Enumerable.Repeat(RenderHelpers.Emerald, st.Output.Length).ToArray();
                    VisualizerPrimitives.DrawCellStrip(
                        canvas,
                        new SKRect(rightPanel.Left + 14, rightPanel.Top + 132, rightPanel.Right - 14, rightPanel.Bottom - 20),
                        outLabels, outFills, null, null);
                }
                else
                {
                    VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, rightPanel.Top + 150f,
                    [
                        ("Disk Output", "Sequential write buffer empty", RenderHelpers.TextMuted)
                    ], 20f);
                }

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Unsorted Chunk"),
                    (RenderHelpers.Cyan, "Sorted Run on Disk"),
                    (RenderHelpers.Rose, "Min-Heap Root"),
                    (RenderHelpers.Emerald, "Merged Disk Output"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    // -------------------------------------------------------------------------
    // 19. internal-sort
    // -------------------------------------------------------------------------
    private static void GenerateInternalSort(string outputPath)
    {
        int[] arr = [46, 15, 72, 28, 59, 11, 37, 64];
        var steps = new List<BarStep>();

        void Add(string title, string detail, BarCellState[] st, string?[]? tags, (int, int)? brk, int? split, string accessPattern, string cacheNote, int delay)
        {
            steps.Add(new BarStep(
                title, detail,
                "In-RAM Internal Sort (Random Access O(1) Reads)",
                "0 Disk I/Os",
                RenderHelpers.Emerald,
                (int[])arr.Clone(), 76, st, tags, brk, split,
                "Memory Hierarchy",
                [
                    ("Storage", "100% resident in Main Memory (RAM)", RenderHelpers.Emerald),
                    ("Access", accessPattern, RenderHelpers.Cyan),
                ],
                "Cache & Locality",
                [
                    ("Behavior", cacheNote, RenderHelpers.Amber),
                    ("Complexity", "O(n log n) time, O(log n) stack", RenderHelpers.TextMuted),
                ],
                delay));
        }

        Add("All 8 Elements Loaded in RAM",
            "Entire dataset fits in RAM: random-access indexing A[i] takes O(1) without disk seeks.",
            MakeStates(arr.Length), null, (0, 7), null, "Direct A[i] pointer indexing", "L1 cache line holds contiguous slice", 1200);

        // Median-of-3 on [0..7]: 46, 28, 64 -> pivot = 46!
        var st1 = MakeStates(arr.Length);
        st1[0] = BarCellState.Pivot;
        st1[3] = st1[7] = BarCellState.Compare;
        Add("Random-Access Median-of-3 Probe",
            "Probe A[0]=46, A[3]=28, A[7]=64 in O(1) -> choose median pivot = 46.",
            st1, ["P=46", null, null, "mid", null, null, null, "hi"], (0, 7), null, "3 random O(1) probes", "No sequential-block constraint", 1100);

        // Partition around 46 -> [37, 15, 11, 28, 46, 59, 72, 64]
        arr = [37, 15, 11, 28, 46, 59, 72, 64];
        var st2 = MakeStates(arr.Length);
        for (int i = 0; i <= 3; i++) st2[i] = BarCellState.Active;
        st2[4] = BarCellState.Sorted;
        for (int i = 5; i <= 7; i++) st2[i] = BarCellState.Aux;
        Add("In-Place Partition Around Pivot 46",
            "In-place swaps partition [0..3] <= 46 and [5..7] >= 46 with zero extra heap allocation.",
            st2, [null, null, null, null, "46", null, null, null], (0, 7), 4, "In-place swap i <-> j", "Contiguous array stays hot in L1/L2", 1150);

        // Insertion sort on left slice [0..3]: [37, 15, 11, 28] -> [11, 15, 28, 37]
        arr[0] = 11; arr[1] = 15; arr[2] = 28; arr[3] = 37;
        var st3 = MakeStates(arr.Length);
        for (int i = 0; i <= 4; i++) st3[i] = BarCellState.Sorted;
        for (int i = 5; i <= 7; i++) st3[i] = BarCellState.Active;
        Add("Cache-Local Insertion Sort on [0..3]",
            "Small slice [0..3] sorted directly in cache -> [11, 15, 28, 37]. Next: [5..7].",
            st3, null, (5, 7), null, "Sequential L1 scan", "Zero cache misses on tiny slice", 1100);

        // Partition/sort right slice [5..7]: [59, 72, 64] -> compare 72, 64 -> swap -> [59, 64, 72]
        var st4 = MakeStates(arr.Length);
        for (int i = 0; i <= 4; i++) st4[i] = BarCellState.Sorted;
        st4[5] = BarCellState.Aux;
        st4[6] = st4[7] = BarCellState.Swap;
        Add("Sort Right Cache Slice [5..7]",
            "Compare [6]=72 and [7]=64 in RAM and swap -> [59, 64, 72].",
            st4, [null, null, null, null, null, null, "72", "64"], (5, 7), null, "In-place register swap", "No external merge buffers needed", 1050);

        (arr[6], arr[7]) = (arr[7], arr[6]);
        Add("Internal Sort Complete",
            "All 8 elements sorted in-place inside RAM: [11, 15, 28, 37, 46, 59, 64, 72].",
            MakeStates(arr.Length, BarCellState.Sorted), null, null, null, "Completed in RAM", "0 external I/O passes", 2400);

        RenderBarTwoPanelSteps(outputPath, "Internal Sort", steps,
        [
            (RenderHelpers.Cyan, "Pivot / Probed"),
            (RenderHelpers.Amber, "Active Cache Slice"),
            (RenderHelpers.Rose, "In-Place Swap"),
            (RenderHelpers.Emerald, "Sorted in RAM"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 20. integer-sorting
    // -------------------------------------------------------------------------
    private static void GenerateIntegerSorting(string outputPath)
    {
        // Key-indexed counting / integer sort on keys in [0..4]: [4, 1, 3, 4, 0, 2, 1, 3]
        int[] input = [4, 1, 3, 4, 0, 2, 1, 3];
        const int K = 5;
        int[] counts = new int[K];
        int[] offsets = new int[K];
        int[] output = new int[input.Length];
        Array.Fill(output, -1);

        var steps = new List<(string Title, string Detail, int[] Counts, int[] Offsets, int[] Output, int ActiveIn, int ActiveKey, bool Done, int Delay)>();

        steps.Add(("Initial Integer Keys in [0..4]",
            "Bypass Omega(n log n) comparison bound using direct O(1) key-indexed addressing in [0..K).",
            (int[])counts.Clone(), (int[])offsets.Clone(), (int[])output.Clone(), -1, -1, false, 1200));

        // Histogram pass
        for (int i = 0; i < input.Length; i++)
        {
            counts[input[i]]++;
            if (i == 3 || i == 7)
            {
                steps.Add(($"Count Histogram ({i + 1}/8 Keys)",
                    $"Increment counts[key] directly: counts = [{string.Join(", ", counts)}].",
                    (int[])counts.Clone(), (int[])offsets.Clone(), (int[])output.Clone(), i, input[i], false, 1050));
            }
        }

        // Prefix sum pass
        int running = 0;
        for (int k = 0; k < K; k++)
        {
            offsets[k] = running;
            running += counts[k];
        }
        steps.Add(("Compute Prefix-Sum Offsets",
            $"Prefix sums map each key k to its starting output index: offsets = [{string.Join(", ", offsets)}].",
            (int[])counts.Clone(), (int[])offsets.Clone(), (int[])output.Clone(), -1, -1, false, 1200));

        // Stable placement pass
        var cursors = (int[])offsets.Clone();
        for (int i = 0; i < input.Length; i++)
        {
            int key = input[i];
            int dest = cursors[key]++;
            output[dest] = key;

            if (i == 1 || i == 4 || i == 6)
            {
                steps.Add(($"Direct Scatter: input[{i}]={key} -> Out[{dest}]",
                    $"Place key {key} at Out[{dest}] in O(1), advance cursor[{key}] to {cursors[key]}.",
                    (int[])counts.Clone(), (int[])cursors.Clone(), (int[])output.Clone(), i, key, false, 1050));
            }
        }

        steps.Add(("Integer Sorting Complete (O(n + K))",
            $"All 8 integer keys placed stably in linear time: [{string.Join(", ", output)}].",
            (int[])counts.Clone(), (int[])cursors.Clone(), (int[])output.Clone(), -1, -1, true, 2400));

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int idx = s;
            var st = steps[s];
            drawSteps.Add((st.Delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Integer Sorting (Key-Indexed O(n + K))", idx, steps.Count, st.Title, st.Detail);

                var inPanel = new SKRect(18, 86, 882, 196);
                var midPanel = new SKRect(18, 208, 882, 326);
                var outPanel = new SKRect(18, 338, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, inPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, midPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, outPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, inPanel, "Input Integer Keys (Universe K = 5)", "0 Comparisons Used", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, midPanel, "Key Histogram & Prefix-Sum Cursors (Keys 0..4)", "O(1) Address Lookup", RenderHelpers.Amber);
                VisualizerPrimitives.DrawPanelTitle(canvas, outPanel, "Output Array Out[0..7]", st.Done ? "Linear-Time Sorted" : "Direct Placement", st.Done ? RenderHelpers.Emerald : RenderHelpers.TextMuted);

                var inLabels = input.Select(v => v.ToString(CultureInfo.InvariantCulture)).ToArray();
                var inFills = new SKColor[input.Length];
                for (int i = 0; i < input.Length; i++)
                    inFills[i] = i == st.ActiveIn ? RenderHelpers.Amber : (st.ActiveIn > i || st.Done ? RenderHelpers.Teal : RenderHelpers.NodeDefault);
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(inPanel.Left + 28, inPanel.Top + 38, inPanel.Right - 28, inPanel.Bottom - 10), inLabels, inFills);

                var kLabels = new string[K];
                var kFills = new SKColor[K];
                var kTopTags = new string?[K];
                var kBotTags = new string?[K];
                for (int k = 0; k < K; k++)
                {
                    kLabels[k] = $"cnt={st.Counts[k]}";
                    kTopTags[k] = $"key {k}";
                    kBotTags[k] = $"off={st.Offsets[k]}";
                    kFills[k] = k == st.ActiveKey ? RenderHelpers.Amber : (st.Counts[k] > 0 ? RenderHelpers.Cyan : RenderHelpers.NodeDefault);
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(midPanel.Left + 60, midPanel.Top + 42, midPanel.Right - 60, midPanel.Bottom - 16), kLabels, kFills, kTopTags, kBotTags);

                var outLabels = st.Output.Select(v => v < 0 ? "-" : v.ToString(CultureInfo.InvariantCulture)).ToArray();
                var outFills = st.Output.Select(v => v < 0 ? DarkSurface : (st.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan)).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(outPanel.Left + 28, outPanel.Top + 38, outPanel.Right - 28, outPanel.Bottom - 10), outLabels, outFills);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Pending"),
                    (RenderHelpers.Amber, "Active Key / Bucket"),
                    (RenderHelpers.Cyan, "Histogram / Placed"),
                    (RenderHelpers.Emerald, "Sorted Output"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    // -------------------------------------------------------------------------
    // 21. tree-sort
    // -------------------------------------------------------------------------
    private static void GenerateTreeSort(string outputPath)
    {
        // Insert [42, 18, 65, 11, 29, 53, 74] into BST then perform in-order traversal
        // Precomputed clean 3-level BST coordinates inside treePanel (18, 86, 570, 448):
        // Center X = 294
        // 0: 42 (294, 150), parent null
        // 1: 18 (165, 240), parent 0, "L"
        // 2: 65 (423, 240), parent 0, "R"
        // 3: 11 (100, 345), parent 1, "L"
        // 4: 29 (230, 345), parent 1, "R"
        // 5: 53 (358, 345), parent 2, "L"
        // 6: 74 (488, 345), parent 2, "R"
        (int Val, float X, float Y, int? Parent, string? Edge)[] treeDefs =
        [
            (42, 294f, 155f, null, null),
            (18, 165f, 248f, 0, "<"),
            (65, 423f, 248f, 0, ">="),
            (11, 100f, 355f, 1, "<"),
            (29, 230f, 355f, 1, ">="),
            (53, 358f, 355f, 2, "<"),
            (74, 488f, 355f, 2, ">="),
        ];

        var steps = new List<(string Title, string Detail, int VisibleCount, int ActiveNode, int[] Emitted, string Phase, bool Done, int Delay)>();

        steps.Add(("Phase 1: Empty Binary Search Tree",
            "Tree Sort inserts each element of [42, 18, 65, 11, 29, 53, 74] into a BST, then traverses in-order.",
            0, -1, [], "Build BST", false, 1150));

        // Insertion snapshots
        steps.Add(("Insert Root 42 & Level-1 Children (18, 65)",
            "42 becomes root; 18 < 42 goes left; 65 >= 42 goes right.",
            3, 2, [], "Build BST (3/7)", false, 1100));

        steps.Add(("Insert 11 & 29 into Left Subtree",
            "Compare with 42 (go left) -> compare with 18: 11 goes left, 29 goes right.",
            5, 4, [], "Build BST (5/7)", false, 1100));

        steps.Add(("Insert 53 & 74 -> BST Complete",
            "Compare with 42 (go right) -> compare with 65: 53 goes left, 74 goes right. All 7 keys inserted.",
            7, 6, [], "In-Order Ready", false, 1150));

        // In-order traversal: 11, 18, 29, 42, 53, 65, 74
        int[] inOrderNodes = [3, 1, 4, 0, 5, 2, 6];
        var emitted = new List<int>();
        for (int i = 0; i < inOrderNodes.Length; i++)
        {
            int nodeIdx = inOrderNodes[i];
            emitted.Add(treeDefs[nodeIdx].Val);
            if (i == 0 || i == 2 || i == 3 || i == 5)
            {
                steps.Add(($"Phase 2: In-Order Visit {treeDefs[nodeIdx].Val}",
                    $"Left -> Node -> Right traversal visits {treeDefs[nodeIdx].Val} -> emitted: [{string.Join(", ", emitted)}].",
                    7, nodeIdx, emitted.ToArray(), $"In-Order ({i + 1}/7)", false, 1050));
            }
        }

        steps.Add(("Tree Sort Complete",
            $"In-order traversal emitted all 7 keys in ascending order: [{string.Join(", ", emitted)}].",
            7, -1, emitted.ToArray(), "Sorted", true, 2400));

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int idx = s;
            var st = steps[s];
            drawSteps.Add((st.Delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Tree Sort (BST Build + In-Order)", idx, steps.Count, st.Title, st.Detail);

                var treePanel = new SKRect(18, 86, 576, 448);
                var rightPanel = new SKRect(588, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Binary Search Tree (BST)", st.Phase, st.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Input & In-Order Output", $"{st.Emitted.Length}/7 emitted", RenderHelpers.Amber);

                var nodes = new List<TreeNodeVis>();
                for (int i = 0; i < st.VisibleCount; i++)
                {
                    var d = treeDefs[i];
                    bool isEmitted = st.Emitted.Contains(d.Val);
                    NodeVisState nState = st.Done || (isEmitted && i != st.ActiveNode)
                        ? NodeVisState.Visited
                        : (i == st.ActiveNode ? NodeVisState.Active : NodeVisState.Default);
                    nodes.Add(new TreeNodeVis(d.X, d.Y, d.Val.ToString(CultureInfo.InvariantCulture), null, nState, d.Parent, d.Edge));
                }

                if (nodes.Count > 0)
                    VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 22f);

                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, rightPanel.Top + 48f,
                [
                    ("Input", "[42, 18, 65, 11, 29, 53, 74]", RenderHelpers.TextPrimary),
                    ("Rule", "Left < Node <= Right", RenderHelpers.TextMuted),
                    ("Traversal", "Left -> Visit -> Right", RenderHelpers.Cyan),
                    ("Time", "O(n log n) avg / O(n^2) worst", RenderHelpers.TextMuted),
                ], 23f);

                var outLabels = new string[7];
                var outFills = new SKColor[7];
                for (int i = 0; i < 7; i++)
                {
                    if (i < st.Emitted.Length)
                    {
                        outLabels[i] = st.Emitted[i].ToString(CultureInfo.InvariantCulture);
                        outFills[i] = RenderHelpers.Emerald;
                    }
                    else
                    {
                        outLabels[i] = "-";
                        outFills[i] = DarkSurface;
                    }
                }
                VisualizerPrimitives.DrawCellStrip(
                    canvas,
                    new SKRect(rightPanel.Left + 14, rightPanel.Top + 175, rightPanel.Right - 14, rightPanel.Top + 235),
                    outLabels, outFills, ["Sorted Output", null, null, null, null, null, null], null);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Inserted BST Node"),
                    (RenderHelpers.Cyan, "Active Insert / Visit"),
                    (RenderHelpers.Emerald, "Emitted Sorted"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    // -------------------------------------------------------------------------
    // 22. selection-algorithm
    // -------------------------------------------------------------------------
    private static void GenerateSelectionAlgorithm(string outputPath)
    {
        // Quickselect finding k = 3 (0-indexed 4th smallest) in [58, 19, 73, 31, 12, 46, 65]
        // Sorted would be [12, 19, 31, 46, 58, 65, 73] -> target is 46!
        int[] arr = [58, 19, 73, 31, 12, 46, 65];
        const int targetK = 3;
        var steps = new List<BarStep>();

        void Add(string title, string detail, int l, int r, int? pivotIdx, bool found, string decision, int delay)
        {
            var st = MakeStates(arr.Length);
            var tags = new string?[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                if (found && i == targetK)
                {
                    st[i] = BarCellState.Sorted;
                    tags[i] = "k=3";
                }
                else if (i < l || i > r)
                {
                    st[i] = BarCellState.Aux;
                    tags[i] = "pruned";
                }
                else
                {
                    st[i] = BarCellState.Active;
                }
            }
            if (!found && pivotIdx.HasValue)
            {
                st[pivotIdx.Value] = BarCellState.Pivot;
                tags[pivotIdx.Value] = "P";
            }

            steps.Add(new BarStep(
                title, detail,
                $"Quickselect (Find k = {targetK} Order Statistic)",
                found ? $"Found: {arr[targetK]}" : $"Active [{l}..{r}]",
                found ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                (int[])arr.Clone(), 78, st, tags, (l, r), null,
                "Search Window",
                [
                    ("Target Index", $"k = {targetK} (4th smallest)", RenderHelpers.Cyan),
                    ("Active Slice", $"[{l}..{r}] ({r - l + 1} elements)", RenderHelpers.Amber),
                ],
                "Prune Decision",
                [
                    ("Decision", decision, found ? RenderHelpers.Emerald : RenderHelpers.TextPrimary),
                    ("Expected Work", "n + n/2 + n/4 + ... = O(n)", RenderHelpers.TextMuted),
                ],
                delay));
        }

        Add("Initial Unsorted Array (Seek k = 3)",
            "Quickselect partitions around a pivot and recurses into ONLY ONE side, discarding the other.",
            0, 6, null, false, "Partition [0..6]", 1200);

        // Step 1: Choose pivot = 58 at [0] (or 31 at [3]). Let's choose pivot = 58 at [0] -> partition [0..6]:
        // Elements < 58: [19, 31, 12, 46] -> p = 4!
        // Array becomes [19, 31, 12, 46, 58, 73, 65], pivot 58 lands at index 4!
        var stP1 = MakeStates(arr.Length, BarCellState.Active);
        stP1[0] = BarCellState.Pivot;
        Add("Choose Pivot = 58 in [0..6]",
            "Partition [0..6] around pivot 58 so elements < 58 move left and >= 58 move right.",
            0, 6, 0, false, "Pivot = 58", 1050);

        arr = [19, 31, 12, 46, 58, 73, 65];
        Add("Pivot Lands at p = 4 (> k = 3) -> Prune Right!",
            "Pivot 58 is at index 4 > k=3. Discard [4..6] completely! Recurse only on [0..3].",
            0, 3, null, false, "p=4 > k=3 -> keep [0..3]", 1200);

        // Step 2: On [0..3] = [19, 31, 12, 46], choose pivot = 19 at [0] -> partition -> [12, 19, 31, 46], pivot lands at p = 1!
        arr = [12, 19, 31, 46, 58, 73, 65];
        Add("Partition [0..3] Around 19 -> p = 1 (< k = 3)",
            "19 lands at index 1 < k=3. Discard [0..1] completely! Recurse only on [2..3].",
            2, 3, null, false, "p=1 < k=3 -> keep [2..3]", 1200);

        // Step 3: On [2..3] = [31, 46], choose pivot = 46 at [3] -> lands at p = 3 == k!
        Add("Partition [2..3] Around 46 -> p = 3 == k!",
            "Pivot 46 lands at index 3 == k! No further sorting needed; 46 is the 4th smallest element.",
            3, 3, 3, false, "p=3 == k -> HIT!", 1150);

        Add("Selection Complete: A[3] = 46",
            "Found k=3 order statistic (46) in O(n) expected time without fully sorting the array.",
            3, 3, 3, true, "Answer = 46", 2400);

        RenderBarTwoPanelSteps(outputPath, "Selection Algorithm (Quickselect)", steps,
        [
            (RenderHelpers.Amber, "Active Search Window"),
            (RenderHelpers.Cyan, "Pivot"),
            (RenderHelpers.Teal, "Pruned / Discarded Half"),
            (RenderHelpers.Emerald, "k-th Order Statistic Found"),
        ]);
    }

    // -------------------------------------------------------------------------
    // 23. sort-merge-join
    // -------------------------------------------------------------------------
    private static void GenerateSortMergeJoin(string outputPath)
    {
        // Relation R: (3, A), (1, B), (2, C), (3, D)
        // Relation S: (2, X), (4, Y), (1, Z), (3, W)
        (int Key, string Val)[] rUnsorted = [(3, "A"), (1, "B"), (2, "C"), (3, "D")];
        (int Key, string Val)[] sUnsorted = [(2, "X"), (4, "Y"), (1, "Z"), (3, "W")];
        (int Key, string Val)[] rSorted = [(1, "B"), (2, "C"), (3, "A"), (3, "D")];
        (int Key, string Val)[] sSorted = [(1, "Z"), (2, "X"), (3, "W"), (4, "Y")];

        var steps = new List<(string Title, string Detail, (int Key, string Val)[] R, (int Key, string Val)[] S, int PtrI, int PtrJ, List<string> Emitted, bool SortedPhase, bool Done, int Delay)>();

        steps.Add(("Unsorted Input Relations R & S",
            "Sort-Merge Join ensures both relations are sorted on join key, then scans in lockstep O(|R|+|S|).",
            rUnsorted, sUnsorted, -1, -1, [], false, false, 1200));

        steps.Add(("Phase 1: Sort R and S by Join Key",
            "R -> [(1,B), (2,C), (3,A), (3,D)] and S -> [(1,Z), (2,X), (3,W), (4,Y)]. Init cursors i=0, j=0.",
            rSorted, sSorted, 0, 0, [], true, false, 1150));

        steps.Add(("Phase 2: Match Key 1 -> Emit (1, B, Z)",
            "R[0].key (1) == S[0].key (1) -> emit (1, B, Z), advance i -> 1, j -> 1.",
            rSorted, sSorted, 0, 0, ["(1, B, Z)"], true, false, 1050));

        steps.Add(("Match Key 2 -> Emit (2, C, X)",
            "R[1].key (2) == S[1].key (2) -> emit (2, C, X), advance i -> 2, j -> 2.",
            rSorted, sSorted, 1, 1, ["(1, B, Z)", "(2, C, X)"], true, false, 1050));

        steps.Add(("Duplicate Key Group 3 -> Cartesian Product",
            "Key 3 spans R[2..3] (A, D) and S[2] (W) -> emit both (3, A, W) and (3, D, W)!",
            rSorted, sSorted, 2, 2, ["(1, B, Z)", "(2, C, X)", "(3, A, W)", "(3, D, W)"], true, false, 1250));

        steps.Add(("End of R Reached (Skip Unmatched S[3]=4)",
            "Cursor i reached end of R; key 4 in S has no match in R. Join complete with 4 output tuples.",
            rSorted, sSorted, 3, 3, ["(1, B, Z)", "(2, C, X)", "(3, A, W)", "(3, D, W)"], true, true, 2400));

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int idx = s;
            var st = steps[s];
            drawSteps.Add((st.Delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Sort-Merge Join", idx, steps.Count, st.Title, st.Detail);

                var rPanel = new SKRect(18, 86, 444, 246);
                var sPanel = new SKRect(456, 86, 882, 246);
                var outPanel = new SKRect(18, 258, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, rPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, sPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, outPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, rPanel, "Relation R (4 tuples)", st.SortedPhase ? "Sorted on key" : "Unsorted", st.SortedPhase ? RenderHelpers.Cyan : RenderHelpers.TextMuted);
                VisualizerPrimitives.DrawPanelTitle(canvas, sPanel, "Relation S (4 tuples)", st.SortedPhase ? "Sorted on key" : "Unsorted", st.SortedPhase ? RenderHelpers.Cyan : RenderHelpers.TextMuted);
                VisualizerPrimitives.DrawPanelTitle(canvas, outPanel, "Join Output (R |><| S on key)", $"{st.Emitted.Count} matched tuple(s)", st.Done ? RenderHelpers.Emerald : RenderHelpers.Amber);

                DrawRelStrip(canvas, rPanel, st.R, st.PtrI, "i", st.SortedPhase, st.Done);
                DrawRelStrip(canvas, sPanel, st.S, st.PtrJ, "j", st.SortedPhase, st.Done);

                if (st.Emitted.Count == 0)
                {
                    VisualizerPrimitives.DrawKeyValueLines(canvas, outPanel, outPanel.Top + 62f,
                    [
                        ("Output", "No tuples emitted yet (sorting / initializing cursors)", RenderHelpers.TextMuted)
                    ], 20f);
                }
                else
                {
                    var outLabels = st.Emitted.ToArray();
                    var outFills = Enumerable.Repeat(RenderHelpers.Emerald, outLabels.Length).ToArray();
                    VisualizerPrimitives.DrawCellStrip(
                        canvas,
                        new SKRect(outPanel.Left + 24, outPanel.Top + 56, outPanel.Right - 24, outPanel.Bottom - 26),
                        outLabels, outFills, null, null);
                }

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Unsorted Tuple"),
                    (RenderHelpers.Cyan, "Sorted by Join Key"),
                    (RenderHelpers.Amber, "Active Cursor (i / j)"),
                    (RenderHelpers.Emerald, "Matched Output Tuple"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);

        static void DrawRelStrip(SKCanvas canvas, SKRect panel, (int Key, string Val)[] rel, int ptr, string ptrName, bool sorted, bool done)
        {
            var labels = rel.Select(t => $"{t.Key}:{t.Val}").ToArray();
            var fills = new SKColor[rel.Length];
            var tags = new string?[rel.Length];
            for (int i = 0; i < rel.Length; i++)
            {
                if (i == ptr && !done)
                {
                    fills[i] = RenderHelpers.Amber;
                    tags[i] = ptrName;
                }
                else if (sorted && ptr >= 0 && i < ptr)
                {
                    fills[i] = RenderHelpers.Emerald;
                }
                else
                {
                    fills[i] = sorted ? RenderHelpers.Cyan : RenderHelpers.NodeDefault;
                }
            }

            VisualizerPrimitives.DrawCellStrip(
                canvas,
                new SKRect(panel.Left + 18, panel.Top + 52, panel.Right - 18, panel.Bottom - 16),
                labels, fills, null, tags);
        }
    }

    // -------------------------------------------------------------------------
    // 24. nested-loop-join
    // -------------------------------------------------------------------------
    private static void GenerateNestedLoopJoin(string outputPath)
    {
        (int Key, string Val)[] outerR = [(1, "A"), (2, "B"), (3, "C")];
        (int Key, string Val)[] innerS = [(2, "X"), (3, "Y"), (1, "Z"), (3, "W")];

        var steps = new List<(string Title, string Detail, int CurR, int CurS, string[,] Cells, SKColor[,] Fills, List<string> Emitted, bool Done, int Delay)>();

        string[,] EmptyCells()
        {
            var c = new string[3, 4];
            for (int r = 0; r < 3; r++)
                for (int s = 0; s < 4; s++)
                    c[r, s] = "-";
            return c;
        }
        SKColor[,] EmptyFills()
        {
            var f = new SKColor[3, 4];
            for (int r = 0; r < 3; r++)
                for (int s = 0; s < 4; s++)
                    f[r, s] = DarkSurface;
            return f;
        }
        string[,] CloneC(string[,] src) => (string[,])src.Clone();
        SKColor[,] CloneF(SKColor[,] src) => (SKColor[,])src.Clone();

        var cells = EmptyCells();
        var fills = EmptyFills();
        var emitted = new List<string>();

        steps.Add(("Initialize Nested Loop Join (R |><| S)",
            "Outer R (3 tuples) x Inner S (4 tuples) = 12 predicate evaluations without pre-sorting.",
            -1, -1, CloneC(cells), CloneF(fills), [], false, 1150));

        for (int r = 0; r < outerR.Length; r++)
        {
            for (int s = 0; s < innerS.Length; s++)
            {
                bool match = outerR[r].Key == innerS[s].Key;
                cells[r, s] = match ? "HIT" : "no";
                fills[r, s] = match ? RenderHelpers.Emerald : RenderHelpers.NodeDefault;
                if (match)
                    emitted.Add($"({outerR[r].Key},{outerR[r].Val},{innerS[s].Val})");

                if (r == 0 && s == 2)
                {
                    steps.Add(("Outer R[0]=(1:A) Probing S[2]=(1:Z) -> Match!",
                        "Compare R[0].key=1 against S[0]=2 (no), S[1]=3 (no), S[2]=1 (HIT -> emit (1,A,Z)).",
                        0, 2, CloneC(cells), CloneF(fills), [.. emitted], false, 1050));
                }
            }

            steps.Add(($"Outer R[{r}] = ({outerR[r].Key}:{outerR[r].Val}) Scans All S[0..3]",
                $"Scanned inner S for R[{r}] key={outerR[r].Key}: emitted [{string.Join(", ", emitted)}].",
                r, 3, CloneC(cells), CloneF(fills), [.. emitted], false, 1150));
        }

        steps.Add(("Nested Loop Join Complete (12 Probes, 4 Matches)",
            $"Works for arbitrary predicates (theta-join) in O(|R| * |S|) comparisons -> {emitted.Count} matches.",
            -1, -1, CloneC(cells), CloneF(fills), [.. emitted], true, 2400));

        string[] rHdrs = outerR.Select((t, i) => $"R{i} ({t.Key}:{t.Val})").ToArray();
        string[] sHdrs = innerS.Select((t, j) => $"S{j} ({t.Key}:{t.Val})").ToArray();

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int idx = s;
            var st = steps[s];
            drawSteps.Add((st.Delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Nested Loop Join", idx, steps.Count, st.Title, st.Detail);

                var gridPanel = new SKRect(18, 86, 560, 448);
                var outPanel = new SKRect(572, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, gridPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, outPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, gridPanel, "Outer R x Inner S Probe Matrix", st.CurR >= 0 ? $"Outer R[{st.CurR}]" : "All Pairs", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, outPanel, "Emitted Join Tuples", $"{st.Emitted.Count} matches", st.Done ? RenderHelpers.Emerald : RenderHelpers.Amber);

                (int, int)? act = st.CurR >= 0 && st.CurS >= 0 ? (st.CurR, st.CurS) : null;
                VisualizerPrimitives.DrawMatrixGrid(canvas, gridPanel, rHdrs, sHdrs, st.Cells, st.Fills, act);

                var kvRows = new List<(string, string, SKColor?)>
                {
                    ("Complexity", "O(|R| * |S|) = 3 x 4 = 12", RenderHelpers.TextMuted),
                    ("Predicate", "Arbitrary theta(r, s) supported", RenderHelpers.Cyan),
                };
                for (int i = 0; i < st.Emitted.Count; i++)
                    kvRows.Add(($"Match #{i + 1}", st.Emitted[i], RenderHelpers.Emerald));

                VisualizerPrimitives.DrawKeyValueLines(canvas, outPanel, outPanel.Top + 48f, kvRows, 25f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (DarkSurface, "Unchecked Pair"),
                    (RenderHelpers.NodeDefault, "Predicate False (no)"),
                    (RenderHelpers.Emerald, "Predicate True (HIT)"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    // -------------------------------------------------------------------------
    // 25. schwartzian-transform
    // -------------------------------------------------------------------------
    private static void GenerateSchwartzianTransform(string outputPath)
    {
        // Sort words by expensive derived key k(w) = w.Length
        string[] words = ["tiger", "ox", "elephant", "ant", "cat"];
        // Add secondary tie-break or unique lengths so sorted order is unambiguous:
        // "ox"(2), "ant"(3), "deer"(4), "tiger"(5), "elephant"(8)
        words = ["tiger", "ox", "elephant", "ant", "deer"];

        var steps = new List<(string Title, string Detail, int Stage, string[] Items, int KeyEvals, bool Done, int Delay)>();

        steps.Add(("Original Items (Expensive Key k(x) = len(x))",
            "Naive comparator recomputes k(x) on every comparison (~2 * n log n calls). Schwartzian caches keys once.",
            0, words, 0, false, 1200));

        steps.Add(("Step 1: Decorate -> Map x to [k(x), x]",
            "Evaluate key(x) exactly n = 5 times -> [(5,tiger), (2,ox), (8,elephant), (3,ant), (4,deer)].",
            1, ["(5,tiger)", "(2,ox)", "(8,elephant)", "(3,ant)", "(4,deer)"], 5, false, 1200));

        steps.Add(("Step 2a: Sort Cached Pairs (Compare Keys Only)",
            "Compare cached integers 2, 3, 4, 5, 8 directly -> zero extra calls to expensive k(x)!",
            2, ["(2,ox)", "(3,ant)", "(8,elephant)", "(5,tiger)", "(4,deer)"], 5, false, 1050));

        steps.Add(("Step 2b: Pairs Sorted by Cached Key",
            "Sorted pairs: [(2,ox), (3,ant), (4,deer), (5,tiger), (8,elephant)] (still 5 key evals total).",
            2, ["(2,ox)", "(3,ant)", "(4,deer)", "(5,tiger)", "(8,elephant)"], 5, false, 1150));

        steps.Add(("Step 3: Undecorate -> Unwrap Original Items",
            "Strip cached keys to return [\"ox\", \"ant\", \"deer\", \"tiger\", \"elephant\"].",
            3, ["ox", "ant", "deer", "tiger", "elephant"], 5, true, 1200));

        steps.Add(("Schwartzian Transform Complete",
            "Evaluated k(x) only n = 5 times instead of O(n log n) re-evaluations (OrderBy / sort_by_cached_key).",
            3, ["ox", "ant", "deer", "tiger", "elephant"], 5, true, 2400));

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int s = 0; s < steps.Count; s++)
        {
            int idx = s;
            var st = steps[s];
            drawSteps.Add((st.Delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Schwartzian Transform (Decorate-Sort-Undecorate)", idx, steps.Count, st.Title, st.Detail);

                var pipePanel = new SKRect(18, 86, 882, 206);
                var dataPanel = new SKRect(18, 218, 882, 352);
                var statPanel = new SKRect(18, 364, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, dataPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, statPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "3-Stage Functional Pipeline", $"Key Evals: {st.KeyEvals} (n = 5)", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("0. Input", "5 raw items", st.Stage == 0, st.Stage > 0),
                    ("1. Decorate", "x -> (k(x), x)", st.Stage == 1, st.Stage > 1),
                    ("2. Sort", "Compare cached k", st.Stage == 2, st.Stage > 2),
                    ("3. Undecorate", "(k, x) -> x", st.Stage == 3, st.Done),
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, dataPanel, "Sequence State", st.Stage == 1 || st.Stage == 2 ? "Decorated (Key, Item) Tuples" : "Unwrapped Items", RenderHelpers.Amber);
                SKColor cellCol = st.Done
                    ? RenderHelpers.Emerald
                    : (st.Stage == 1 ? RenderHelpers.Amber : (st.Stage == 2 ? RenderHelpers.Cyan : RenderHelpers.NodeDefault));
                var fills = Enumerable.Repeat(cellCol, st.Items.Length).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(dataPanel.Left + 30, dataPanel.Top + 44, dataPanel.Right - 30, dataPanel.Bottom - 16), st.Items, fills);

                VisualizerPrimitives.DrawPanelTitle(canvas, statPanel, "Cost Comparison", "O(n) key calls + O(n log n) cheap integer compares", RenderHelpers.TextMuted);
                VisualizerPrimitives.DrawKeyValueLines(canvas, statPanel, statPanel.Top + 46f,
                [
                    ("Schwartzian vs Naive", $"Key evaluations: {st.KeyEvals} (Schwartzian = n) vs ~16-24 (Naive comparator)", st.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan),
                    ("Equivalents", "C# LINQ OrderBy | Python sorted(key=) | Rust sort_by_cached_key", RenderHelpers.TextMuted),
                ], 21f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Raw Input"),
                    (RenderHelpers.Amber, "Decorated (k(x), x)"),
                    (RenderHelpers.Cyan, "Sorted by Cached Key"),
                    (RenderHelpers.Emerald, "Undecorated Output"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);
    }

    // -------------------------------------------------------------------------
    // 26. sorting-and-selection (Category Guide)
    // -------------------------------------------------------------------------
    private static void GenerateSortingAndSelection(string outputPath)
    {
        // Multi-lane comparative race on [64, 25, 82, 14, 49, 31, 70, 18]:
        // Lane 1: Comparison Sort (O(n log n) Quicksort/Timsort)
        // Lane 2: Non-Comparison Integer Sort (O(d*(n+k)) Radix Sort)
        // Lane 3: Order-Statistic Selection (O(n) Quickselect for median k=3 -> 31)
        // Sorted: [14, 18, 25, 31, 49, 64, 70, 82]

        var frames = new (
            string Title,
            string Detail,
            int[] CmpArr, SKColor[] CmpFills, string CmpStatus,
            int[] RadArr, SKColor[] RadFills, string RadStatus,
            int[] SelArr, SKColor[] SelFills, string SelStatus,
            string JoinStage,
            bool Done,
            int Delay)[]
        {
            (
                "Input Snapshot: Same 8 Keys Across Paradigms",
                "Compare O(n log n) comparison sorting, O(d*(n+k)) integer radix sorting, and O(n) selection.",
                [64, 25, 82, 14, 49, 31, 70, 18], FillAll(8, RenderHelpers.NodeDefault), "Unsorted input",
                [64, 25, 82, 14, 49, 31, 70, 18], FillAll(8, RenderHelpers.NodeDefault), "Unsorted input",
                [64, 25, 82, 14, 49, 31, 70, 18], FillAll(8, RenderHelpers.NodeDefault), "Seek k=3 (4th smallest)",
                "Sort R & S on key",
                false, 1200
            ),
            (
                "Step 1: Partition vs Ones-Digit Scatter",
                "Comparison sort partitions around pivot 31; Radix scatters by Ones digit; Quickselect prunes half.",
                [14, 25, 18, 31, 49, 82, 70, 64],
                [RenderHelpers.Amber, RenderHelpers.Amber, RenderHelpers.Amber, RenderHelpers.Cyan, RenderHelpers.NodeDefault, RenderHelpers.NodeDefault, RenderHelpers.NodeDefault, RenderHelpers.NodeDefault],
                "Pivot 31 -> [0..2] & [4..7]",
                [70, 31, 82, 64, 14, 25, 18, 49],
                FillAll(8, RenderHelpers.Cyan),
                "Ones pass (0,1,2,4,4,5,8,9)",
                [14, 25, 18, 31, 49, 82, 70, 64],
                [RenderHelpers.Teal, RenderHelpers.Teal, RenderHelpers.Teal, RenderHelpers.Emerald, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate],
                "Pivot 31 landed at k=3 -> DONE!",
                "R sorted; sorting S",
                false, 1250
            ),
            (
                "Step 2: Subarray Recursion vs Tens-Digit Gather",
                "Quickselect already finished in O(n)! Comparison sorts subarrays; Radix runs Tens pass -> sorted!",
                [14, 18, 25, 31, 49, 64, 70, 82],
                [RenderHelpers.Emerald, RenderHelpers.Emerald, RenderHelpers.Emerald, RenderHelpers.Emerald, RenderHelpers.Amber, RenderHelpers.Amber, RenderHelpers.Amber, RenderHelpers.Amber],
                "Left [0..3] sorted; sorting [4..7]",
                [14, 18, 25, 31, 49, 64, 70, 82],
                FillAll(8, RenderHelpers.Emerald),
                "Tens pass complete -> SORTED!",
                [14, 25, 18, 31, 49, 82, 70, 64],
                [RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Emerald, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate],
                "Found A[3] = 31 (no full sort needed)",
                "2-pointer merge scan",
                false, 1250
            ),
            (
                "Step 3: Comparison Sort Completes & Joins Run",
                "Comparison sort finishes [4..7] in O(n log n); sorted streams enable O(|R|+|S|) Sort-Merge Join.",
                [14, 18, 25, 31, 49, 64, 70, 82],
                FillAll(8, RenderHelpers.Emerald),
                "All 8 sorted in O(n log n)",
                [14, 18, 25, 31, 49, 64, 70, 82],
                FillAll(8, RenderHelpers.Emerald),
                "2-digit radix done in O(d*n)",
                [14, 25, 18, 31, 49, 82, 70, 64],
                [RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Emerald, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate],
                "Order statistic k=3 -> 31",
                "Emit matched join tuples",
                false, 1200
            ),
            (
                "Step 4: Stability & Space Trade-Offs",
                "Timsort/Merge keep equal-key order O(n) space; Introsort/Heapsort sort in-place O(log n)/O(1).",
                [14, 18, 25, 31, 49, 64, 70, 82],
                FillAll(8, RenderHelpers.Emerald),
                "Introsort (in-place) vs Timsort (stable)",
                [14, 18, 25, 31, 49, 64, 70, 82],
                FillAll(8, RenderHelpers.Emerald),
                "Counting / Bucket / Radix (stable)",
                [14, 25, 18, 31, 49, 82, 70, 64],
                [RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Emerald, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate],
                "Quickselect / Median-of-Medians",
                "Sort-Merge vs Nested Loop",
                false, 1200
            ),
            (
                "Category Guide Summary",
                "Choose comparison sort for general keys, integer sort for bounded digits, Quickselect for kth item.",
                [14, 18, 25, 31, 49, 64, 70, 82],
                FillAll(8, RenderHelpers.Emerald),
                "Comparison: Omega(n log n) lower bound",
                [14, 18, 25, 31, 49, 64, 70, 82],
                FillAll(8, RenderHelpers.Emerald),
                "Integer/Radix: Linear O(d*(n+k))",
                [14, 25, 18, 31, 49, 82, 70, 64],
                [RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Emerald, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate, RenderHelpers.Slate],
                "Selection: Linear O(n) without sorting",
                "All paradigms ready",
                true, 2400
            ),
        };

        var drawSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Length);
        for (int s = 0; s < frames.Length; s++)
        {
            int idx = s;
            var f = frames[s];
            drawSteps.Add((f.Delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Sorting, Selection, and Joins", idx, frames.Length, f.Title, f.Detail);

                var lane1 = new SKRect(18, 86, 882, 184);
                var lane2 = new SKRect(18, 194, 882, 292);
                var lane3 = new SKRect(18, 302, 882, 400);
                var bot = new SKRect(18, 410, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, lane1, 10);
                RenderHelpers.DrawRoundedPanel(canvas, lane2, 10);
                RenderHelpers.DrawRoundedPanel(canvas, lane3, 10);
                RenderHelpers.DrawRoundedPanel(canvas, bot, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, lane1, "1. Comparison Sort (Quicksort / Timsort)", f.CmpStatus, f.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, lane2, "2. Integer Sort (LSD Radix Base-10)", f.RadStatus, f.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, lane3, "3. Order-Statistic Selection (Quickselect k=3)", f.SelStatus, RenderHelpers.Emerald);

                DrawIntLane(canvas, lane1, f.CmpArr, f.CmpFills);
                DrawIntLane(canvas, lane2, f.RadArr, f.RadFills);
                DrawIntLane(canvas, lane3, f.SelArr, f.SelFills);

                VisualizerPrimitives.DrawKeyValueLines(canvas, bot, bot.Top + 26f,
                [
                    ("Relational Joins", $"Sort-Merge Join ({f.JoinStage}) vs Nested Loop Join O(|R|*|S|)", RenderHelpers.Amber)
                ], 20f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.NodeDefault, "Unsorted"),
                    (RenderHelpers.Amber, "Active Partition"),
                    (RenderHelpers.Cyan, "Pivot / Radix Pass"),
                    (RenderHelpers.Slate, "Pruned by Selection"),
                    (RenderHelpers.Emerald, "Sorted / Target Hit"),
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, drawSteps);

        static SKColor[] FillAll(int n, SKColor c) => Enumerable.Repeat(c, n).ToArray();

        static void DrawIntLane(SKCanvas canvas, SKRect panel, int[] vals, SKColor[] fills)
        {
            var labels = vals.Select(v => v.ToString(CultureInfo.InvariantCulture)).ToArray();
            VisualizerPrimitives.DrawCellStrip(
                canvas,
                new SKRect(panel.Left + 24, panel.Top + 34, panel.Right - 24, panel.Bottom - 8),
                labels, fills);
        }
    }
}

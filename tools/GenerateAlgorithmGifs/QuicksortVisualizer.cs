using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class QuicksortVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private enum StepKind
    {
        Init,
        ChoosePivot,
        Swap,
        Split,
        Done
    }

    private sealed record StepSnapshot(
        int StepNumber,
        StepKind Kind,
        string Title,
        string Detail,
        int[] Values,
        int ActiveLeft,
        int ActiveRight,
        int? PivotIndex,
        int? PivotValue,
        int? PtrI,
        int? PtrJ,
        (int A, int B)? SwappedPair,
        int? SplitIndex,
        IReadOnlySet<int> SortedIndices,
        IReadOnlyList<(int L, int R)> PendingRanges,
        int SwapCount,
        int PartitionCount,
        string ActionText,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        int[] initial = [62, 29, 85, 41, 18, 74, 11];
        var steps = RunAndRecord(initial);
        var frames = new List<GifEncoder.GifFrame>(steps.Count);

        try
        {
            foreach (var step in steps)
            {
                var bmp = RenderFrame(step);
                frames.Add(new GifEncoder.GifFrame(bmp, step.DelayMs));
            }

            GifEncoder.Save(outputPath, frames);
        }
        finally
        {
            foreach (var frame in frames)
                frame.Bitmap.Dispose();
        }
    }

    private static List<StepSnapshot> RunAndRecord(int[] initial)
    {
        var arr = (int[])initial.Clone();
        var steps = new List<StepSnapshot>();
        var sorted = new HashSet<int>();
        var pendingStack = new Stack<(int L, int R)>();
        int stepNum = 0;
        int swapCount = 0;
        int partitionCount = 0;

        void Record(
            StepKind kind,
            string title,
            string detail,
            int activeLeft,
            int activeRight,
            int? pivotIdx,
            int? pivotVal,
            int? ptrI,
            int? ptrJ,
            (int A, int B)? swappedPair,
            int? splitIdx,
            string actionText,
            int delayMs)
        {
            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Kind: kind,
                Title: title,
                Detail: detail,
                Values: (int[])arr.Clone(),
                ActiveLeft: activeLeft,
                ActiveRight: activeRight,
                PivotIndex: pivotIdx,
                PivotValue: pivotVal,
                PtrI: ptrI,
                PtrJ: ptrJ,
                SwappedPair: swappedPair,
                SplitIndex: splitIdx,
                SortedIndices: new HashSet<int>(sorted),
                PendingRanges: pendingStack.Reverse().ToArray(),
                SwapCount: swapCount,
                PartitionCount: partitionCount,
                ActionText: actionText,
                DelayMs: delayMs));
        }

        Record(
            StepKind.Init,
            "Initial Unsorted Array",
            $"Input: [{string.Join(", ", arr)}] ({arr.Length} elements). Partition in-place with Hoare scheme.",
            activeLeft: 0,
            activeRight: arr.Length - 1,
            pivotIdx: null,
            pivotVal: null,
            ptrI: null,
            ptrJ: null,
            swappedPair: null,
            splitIdx: null,
            actionText: $"Start Sort(0, {arr.Length - 1})",
            delayMs: 1300);

        void Sort(int left, int right)
        {
            while (left < right)
            {
                partitionCount++;
                int split = HoarePartition(left, right);

                if (split == left) sorted.Add(left);
                if (split + 1 == right) sorted.Add(right);

                string note = (split == left && split + 1 == right)
                    ? $"Both [{left}..{split}] and [{split + 1}..{right}] have 1 element -> sorted!"
                    : split == left
                        ? $"[{left}..{left}] (val {arr[left]}) sorted; recurse on [{split + 1}..{right}]."
                        : split + 1 == right
                            ? $"[{right}..{right}] (val {arr[right]}) sorted; recurse on [{left}..{split}]."
                            : $"Subarrays: [{left}..{split}] <= pivot and [{split + 1}..{right}] >= pivot.";

                Record(
                    StepKind.Split,
                    $"Split at j = {split}",
                    note,
                    activeLeft: left,
                    activeRight: right,
                    pivotIdx: null,
                    pivotVal: null,
                    ptrI: null,
                    ptrJ: split,
                    swappedPair: null,
                    splitIdx: split,
                    actionText: $"i >= j -> return split = {split}",
                    delayMs: 1150);

                // Recurse on smaller half first to keep stack depth O(log n)
                if (split - left < right - split)
                {
                    if (split + 1 < right)
                        pendingStack.Push((split + 1, right));
                    Sort(left, split);
                    if (split + 1 < right && pendingStack.Count > 0)
                        pendingStack.Pop();
                    left = split + 1;
                }
                else
                {
                    if (left < split)
                        pendingStack.Push((left, split));
                    Sort(split + 1, right);
                    if (left < split && pendingStack.Count > 0)
                        pendingStack.Pop();
                    right = split;
                }
            }

            if (left == right)
                sorted.Add(left);
        }

        int HoarePartition(int left, int right)
        {
            int pivotIdx = left + (right - left) / 2;
            int pivot = arr[pivotIdx];
            int i = left - 1;
            int j = right + 1;

            Record(
                StepKind.ChoosePivot,
                $"Choose Pivot in [{left}..{right}]",
                $"Mid index = {pivotIdx} -> pivot = A[{pivotIdx}] = {pivot}. Scan i from {left}, j from {right}.",
                activeLeft: left,
                activeRight: right,
                pivotIdx: pivotIdx,
                pivotVal: pivot,
                ptrI: null,
                ptrJ: null,
                swappedPair: null,
                splitIdx: null,
                actionText: $"pivot = A[{pivotIdx}] = {pivot}",
                delayMs: 1100);

            while (true)
            {
                do { i++; } while (arr[i] < pivot);
                do { j--; } while (arr[j] > pivot);

                if (i >= j)
                    return j;

                int valI = arr[i];
                int valJ = arr[j];
                (arr[i], arr[j]) = (arr[j], arr[i]);
                swapCount++;

                if (pivotIdx == i) pivotIdx = j;
                else if (pivotIdx == j) pivotIdx = i;

                Record(
                    StepKind.Swap,
                    $"Swap A[{i}] <-> A[{j}]",
                    $"Stopped at i={i} ({valI} >= {pivot}), j={j} ({valJ} <= {pivot}). Swap {valI} <-> {valJ}.",
                    activeLeft: left,
                    activeRight: right,
                    pivotIdx: pivotIdx,
                    pivotVal: pivot,
                    ptrI: i,
                    ptrJ: j,
                    swappedPair: (i, j),
                    splitIdx: null,
                    actionText: $"Swap A[{i}]={valI} <-> A[{j}]={valJ}",
                    delayMs: 1150);
            }
        }

        Sort(0, arr.Length - 1);

        for (int k = 0; k < arr.Length; k++)
            sorted.Add(k);

        Record(
            StepKind.Done,
            "Array Fully Sorted!",
            $"Sorted: [{string.Join(", ", arr)}] in {partitionCount} partitions and {swapCount} swaps.",
            activeLeft: 0,
            activeRight: arr.Length - 1,
            pivotIdx: null,
            pivotVal: null,
            ptrI: null,
            ptrJ: null,
            swappedPair: null,
            splitIdx: null,
            actionText: $"Done -> [{string.Join(", ", arr)}]",
            delayMs: 3000);

        return steps;
    }

    private static SKBitmap RenderFrame(StepSnapshot step)
    {
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bmp = new SKBitmap(info);
        using var canvas = new SKCanvas(bmp);

        var (regular, bold) = RenderHelpers.LoadFonts();
        canvas.Clear(RenderHelpers.Bg);

        string headerTitle = step.Kind == StepKind.Init
            ? $"Quicksort (Hoare Partition) - Step {step.StepNumber}: {step.Title}"
            : $"Quicksort - Step {step.StepNumber}: {step.Title}";

        RenderHelpers.DrawHeader(
            canvas,
            Width,
            headerTitle,
            step.Detail,
            bold,
            regular);

        var barsPanel = new SKRect(18, 88, Width - 18, 330);
        RenderHelpers.DrawRoundedPanel(canvas, barsPanel, 12);

        var leftPanel = new SKRect(18, 342, 444, 448);
        RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);

        var rightPanel = new SKRect(458, 342, Width - 18, 448);
        RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

        DrawArrayBars(canvas, barsPanel, step, bold, regular);
        DrawPointersPanel(canvas, leftPanel, step, bold, regular);
        DrawStackProgressPanel(canvas, rightPanel, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Pending"),
            (RenderHelpers.Amber, "Active Subarray"),
            (RenderHelpers.Cyan, "Pivot"),
            (RenderHelpers.Rose, "Swapped (i <-> j)"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);

        return bmp;
    }

    private static void DrawArrayBars(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var titleFont = new SKFont(bold, 13.5f);
        using var subFont = new SKFont(regular, 12.5f);
        using var valFont = new SKFont(bold, 15f);
        using var idxFont = new SKFont(regular, 12f);
        using var ptrFont = new SKFont(bold, 11.5f);

        using var titlePaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var cyanPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };

        canvas.DrawText("Array Elements (in-place Hoare partition)", panel.Left + 18, panel.Top + 25, SKTextAlign.Left, titleFont, titlePaint);

        string rangeInfo = step.Kind == StepKind.Done
            ? "All indices [0..6] sorted"
            : step.PivotValue.HasValue
                ? $"Active: [{step.ActiveLeft}..{step.ActiveRight}]  |  pivot = {step.PivotValue}"
                : $"Active: [{step.ActiveLeft}..{step.ActiveRight}]";
        canvas.DrawText(rangeInfo, panel.Right - 18, panel.Top + 25, SKTextAlign.Right, subFont,
            step.PivotValue.HasValue ? cyanPaint : mutedPaint);

        int n = step.Values.Length;
        const float barW = 76f;
        const float gap = 22f;
        float totalW = n * barW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float baseY = panel.Top + 190f; // y = 278

        // Active subarray bracket near top of bar zone
        if (step.Kind != StepKind.Done && step.ActiveLeft <= step.ActiveRight)
        {
            float bx1 = startX + step.ActiveLeft * (barW + gap);
            float bx2 = startX + step.ActiveRight * (barW + gap) + barW;
            float by = panel.Top + 44f;
            using var bracketPaint = new SKPaint
            {
                Color = step.Kind == StepKind.Split ? RenderHelpers.Cyan : RenderHelpers.Amber,
                StrokeWidth = 2f,
                IsAntialias = true
            };
            canvas.DrawLine(bx1, by, bx2, by, bracketPaint);
            canvas.DrawLine(bx1, by, bx1, by + 6f, bracketPaint);
            canvas.DrawLine(bx2, by, bx2, by + 6f, bracketPaint);

            // Split divider line on Split steps
            if (step.SplitIndex.HasValue && step.SplitIndex.Value < step.ActiveRight)
            {
                float sx = startX + step.SplitIndex.Value * (barW + gap) + barW + gap / 2f;
                using var splitPaint = new SKPaint
                {
                    Color = RenderHelpers.Cyan,
                    StrokeWidth = 2f,
                    IsAntialias = true,
                    PathEffect = SKPathEffect.CreateDash([5f, 4f], 0)
                };
                canvas.DrawLine(sx, by + 2f, sx, baseY + 6f, splitPaint);
            }
        }

        // Baseline
        using var baseLinePaint = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 1.5f, IsAntialias = true };
        canvas.DrawLine(startX - 16f, baseY, startX + totalW + 16f, baseY, baseLinePaint);

        int maxVal = 85;
        const float minH = 26f;
        const float maxH = 114f;

        for (int idx = 0; idx < n; idx++)
        {
            int val = step.Values[idx];
            float x = startX + idx * (barW + gap);
            float h = minH + ((float)val / maxVal) * (maxH - minH);
            float topY = baseY - h;

            bool isSorted = step.SortedIndices.Contains(idx);
            bool isSwapped = step.SwappedPair.HasValue && (step.SwappedPair.Value.A == idx || step.SwappedPair.Value.B == idx);
            bool isPivot = step.PivotIndex == idx;
            bool inActive = idx >= step.ActiveLeft && idx <= step.ActiveRight;

            SKColor fill = isSorted
                ? RenderHelpers.Emerald
                : isSwapped
                    ? RenderHelpers.Rose
                    : isPivot
                        ? RenderHelpers.Cyan
                        : inActive && step.Kind != StepKind.Init
                            ? RenderHelpers.Amber
                            : RenderHelpers.NodeDefault;

            SKColor border = isSorted
                ? SKColor.Parse("#6EE7B7")
                : isSwapped
                    ? SKColor.Parse("#FDA4AF")
                    : isPivot
                        ? SKColor.Parse("#E0F2FE")
                        : inActive && step.Kind != StepKind.Init
                            ? SKColor.Parse("#FCD34D")
                            : SKColor.Parse("#475569");

            var barRect = new SKRect(x, topY, x + barW, baseY);
            using var barFill = new SKPaint { Color = fill, IsAntialias = true };
            using var barStroke = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = (isSwapped || isPivot) ? 2.4f : 1.5f
            };
            canvas.DrawRoundRect(barRect, 6, 6, barFill);
            canvas.DrawRoundRect(barRect, 6, 6, barStroke);

            // Value above bar
            SKColor valColor = isSorted
                ? RenderHelpers.Emerald
                : isSwapped
                    ? SKColor.Parse("#FDA4AF")
                    : isPivot
                        ? RenderHelpers.Cyan
                        : RenderHelpers.TextPrimary;
            using var valPaint = new SKPaint { Color = valColor, IsAntialias = true };
            canvas.DrawText(val.ToString(), x + barW / 2f, topY - 7f, SKTextAlign.Center, valFont, valPaint);

            // Index below baseline
            canvas.DrawText($"[{idx}]", x + barW / 2f, baseY + 17f, SKTextAlign.Center, idxFont, mutedPaint);

            // Pointer pills below index
            var tags = new List<(string Tag, SKColor Color)>();
            if (step.PtrI == idx) tags.Add(("i", RenderHelpers.Rose));
            if (step.PtrJ == idx) tags.Add(("j", step.Kind == StepKind.Split ? RenderHelpers.Cyan : RenderHelpers.Rose));
            if (step.PivotIndex == idx) tags.Add(("P", RenderHelpers.Cyan));

            if (tags.Count > 0)
            {
                float pillW = tags.Count == 1 ? 26f : 22f;
                float pillGap = 4f;
                float pillsTotalW = tags.Count * pillW + (tags.Count - 1) * pillGap;
                float px = x + (barW - pillsTotalW) / 2f;
                float py = baseY + 24f;

                foreach (var (tag, col) in tags)
                {
                    var pill = new SKRect(px, py, px + pillW, py + 18f);
                    using var pBg = new SKPaint { Color = col, IsAntialias = true };
                    canvas.DrawRoundRect(pill, 4, 4, pBg);
                    using var pTxt = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
                    canvas.DrawText(tag, px + pillW / 2f, py + 13f, SKTextAlign.Center, ptrFont, pTxt);
                    px += pillW + pillGap;
                }
            }
        }
    }

    private static void DrawPointersPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var bodyFont = new SKFont(regular, 13f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var accentPaint = new SKPaint
        {
            Color = step.Kind switch
            {
                StepKind.Done => RenderHelpers.Emerald,
                StepKind.Swap => RenderHelpers.Rose,
                StepKind.ChoosePivot or StepKind.Split => RenderHelpers.Cyan,
                _ => RenderHelpers.Amber
            },
            IsAntialias = true
        };

        canvas.DrawText("Partition State & Pointers", panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);

        string pivotStr = step.PivotValue.HasValue ? step.PivotValue.Value.ToString() : "-";
        string iStr = step.PtrI.HasValue ? step.PtrI.Value.ToString() : "-";
        string jStr = step.PtrJ.HasValue ? step.PtrJ.Value.ToString() : "-";

        canvas.DrawText(
            $"Range: [{step.ActiveLeft}..{step.ActiveRight}]    Pivot: {pivotStr}",
            panel.Left + 16,
            panel.Top + 49,
            SKTextAlign.Left,
            bodyFont,
            headPaint);

        canvas.DrawText(
            $"i = {iStr}    j = {jStr}    Swaps: {step.SwapCount}    Partitions: {step.PartitionCount}",
            panel.Left + 16,
            panel.Top + 72,
            SKTextAlign.Left,
            bodyFont,
            mutedPaint);

        canvas.DrawText(
            step.ActionText,
            panel.Left + 16,
            panel.Top + 95,
            SKTextAlign.Left,
            bodyFont,
            accentPaint);
    }

    private static void DrawStackProgressPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var bodyFont = new SKFont(regular, 13f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("Recursion Stack & Progress", panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);

        string pendingStr = step.PendingRanges.Count == 0
            ? "empty"
            : string.Join(", ", step.PendingRanges.Select(r => $"[{r.L}..{r.R}]"));

        canvas.DrawText($"Deferred stack (O(log n)): {pendingStr}", panel.Left + 16, panel.Top + 49, SKTextAlign.Left, bodyFont, mutedPaint);
        canvas.DrawText($"Sorted elements: {step.SortedIndices.Count} / {step.Values.Length}", panel.Left + 16, panel.Top + 71, SKTextAlign.Left, bodyFont, headPaint);

        float barX = panel.Left + 16;
        float barY = panel.Top + 81;
        float barW = panel.Width - 32;
        float barH = 14f;

        var trackRect = new SKRect(barX, barY, barX + barW, barY + barH);
        using var trackPaint = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        canvas.DrawRoundRect(trackRect, 5, 5, trackPaint);

        if (step.SortedIndices.Count > 0)
        {
            float frac = (float)step.SortedIndices.Count / step.Values.Length;
            var fillRect = new SKRect(barX, barY, barX + Math.Max(14f, barW * frac), barY + barH);
            using var fillPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };
            canvas.DrawRoundRect(fillRect, 5, 5, fillPaint);
        }
    }
}

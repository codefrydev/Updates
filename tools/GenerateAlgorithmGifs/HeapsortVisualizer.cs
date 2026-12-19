using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class HeapsortVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        int[] Values,
        int HeapSize,
        string Phase,
        string FormulaLine,
        string StatusNote,
        int SwapCount,
        int? RootIdx,
        int? CompareA,
        int? CompareB,
        int? SwapA,
        int? SwapB,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        int[] initial = [4, 10, 3, 5, 1, 8, 7];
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
        int n = arr.Length;
        var steps = new List<StepSnapshot>();
        int stepNum = 0;
        int swapCount = 0;

        void AddStep(
            string title,
            string detail,
            int heapSize,
            string phase,
            string formulaLine,
            string statusNote,
            int? rootIdx = null,
            int? compareA = null,
            int? compareB = null,
            int? swapA = null,
            int? swapB = null,
            bool isComplete = false,
            int delayMs = 1100)
        {
            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: title,
                Detail: detail,
                Values: (int[])arr.Clone(),
                HeapSize: heapSize,
                Phase: phase,
                FormulaLine: formulaLine,
                StatusNote: statusNote,
                SwapCount: swapCount,
                RootIdx: rootIdx,
                CompareA: compareA,
                CompareB: compareB,
                SwapA: swapA,
                SwapB: swapB,
                IsComplete: isComplete,
                DelayMs: delayMs));
        }

        void SiftDown(int root, int heapSize, string phase, bool recordInitialHold)
        {
            bool isFirstIteration = true;
            while (true)
            {
                int left = 2 * root + 1;
                if (left >= heapSize)
                    break;

                int right = left + 1;
                bool hasRight = right < heapSize;
                int largest = root;

                if (arr[left] > arr[largest])
                    largest = left;
                if (hasRight && arr[right] > arr[largest])
                    largest = right;

                string childrenDesc = hasRight
                    ? $"L[{left}]={arr[left]}, R[{right}]={arr[right]}"
                    : $"L[{left}]={arr[left]}";

                if (largest == root)
                {
                    if (isFirstIteration && recordInitialHold)
                    {
                        AddStep(
                            title: $"SiftDown({root}): Heap Holds",
                            detail: $"A[{root}]={arr[root]} >= children ({childrenDesc}). Max-heap property holds.",
                            heapSize: heapSize,
                            phase: phase,
                            formulaLine: $"A[{root}]={arr[root]} >= {childrenDesc} -> ok",
                            statusNote: $"Subtree at index {root} already valid",
                            rootIdx: root,
                            compareA: left,
                            compareB: hasRight ? right : null,
                            delayMs: 950);
                    }
                    break;
                }

                int oldRootVal = arr[root];
                int oldLargestVal = arr[largest];
                (arr[root], arr[largest]) = (arr[largest], arr[root]);
                swapCount++;

                int? otherChild = hasRight ? (largest == left ? right : left) : null;
                AddStep(
                    title: $"SiftDown({root}): Swap A[{root}] <-> A[{largest}]",
                    detail: $"A[{largest}]={oldLargestVal} > A[{root}]={oldRootVal} ({childrenDesc}). Swap -> A[{root}]={arr[root]}.",
                    heapSize: heapSize,
                    phase: phase,
                    formulaLine: $"Swap A[{root}]({oldRootVal}) <-> A[{largest}]({oldLargestVal})",
                    statusNote: $"Sifting {oldRootVal} down from {root} -> {largest}",
                    compareA: otherChild,
                    swapA: root,
                    swapB: largest,
                    delayMs: 1100);

                root = largest;
                isFirstIteration = false;
            }
        }

        AddStep(
            title: "Initial Unsorted Array",
            detail: $"Start with {n} elements. Phase 1 builds a binary max-heap bottom-up in O(n).",
            heapSize: n,
            phase: "Phase 1: Build Max-Heap",
            formulaLine: $"Last parent index = n / 2 - 1 = {n / 2 - 1}",
            statusNote: "All 7 elements start inside unsorted heap",
            delayMs: 1300);

        // Phase 1: Build max-heap bottom-up in O(n)
        for (int i = n / 2 - 1; i >= 0; i--)
        {
            SiftDown(i, n, "Phase 1: Build Max-Heap", recordInitialHold: true);
        }

        AddStep(
            title: "Max-Heap Ready",
            detail: $"Max-heap built with root A[0]={arr[0]}. Phase 2 extracts max to the end.",
            heapSize: n,
            phase: "Phase 1 Complete -> Extract Max",
            formulaLine: $"Global max A[0] = {arr[0]} at root",
            statusNote: "Begin extracting root A[0] to A[end]",
            rootIdx: 0,
            delayMs: 1200);

        // Phase 2: Extract max elements from heap one by one
        for (int end = n - 1; end > 0; end--)
        {
            int maxVal = arr[0];
            int endVal = arr[end];
            (arr[0], arr[end]) = (arr[end], arr[0]);
            swapCount++;

            AddStep(
                title: $"Extract Max -> A[{end}] = {maxVal}",
                detail: $"Swap root A[0]={maxVal} with A[{end}]={endVal}. Lock {maxVal} in sorted suffix.",
                heapSize: end,
                phase: "Phase 2: Extract Max & Shrink Heap",
                formulaLine: $"Swap A[0]({maxVal}) <-> A[{end}]({endVal}), heapSize={end}",
                statusNote: $"Locked {maxVal} at sorted index {end}",
                swapA: 0,
                swapB: end,
                delayMs: 1100);

            SiftDown(0, end, "Phase 2: Restore Max-Heap", recordInitialHold: end == 2);
        }

        AddStep(
            title: "Sorted!",
            detail: $"All {n} elements sorted in-place: [{string.Join(", ", arr)}] ({swapCount} swaps, O(1) space).",
            heapSize: 0,
            phase: "Complete: Array Sorted",
            formulaLine: $"Sorted: [{string.Join(", ", arr)}]",
            statusNote: $"Finished in {swapCount} total swaps (O(1) space)",
            isComplete: true,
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

        RenderHelpers.DrawHeader(
            canvas,
            Width,
            $"Heapsort | Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var treePanel = new SKRect(18, 86, 468, 446);
        var arrayPanel = new SKRect(482, 86, 882, 446);
        RenderHelpers.DrawRoundedPanel(canvas, treePanel, 12);
        RenderHelpers.DrawRoundedPanel(canvas, arrayPanel, 12);

        DrawHeapTreePanel(canvas, treePanel, step, bold, regular);
        DrawArrayPanel(canvas, arrayPanel, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "In Heap"),
            (RenderHelpers.Cyan, "Sift Root"),
            (RenderHelpers.Amber, "Child / Compare"),
            (RenderHelpers.Rose, "Swap"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);

        return bmp;
    }

    private static (SKColor Fill, SKColor Border, SKColor Text) GetNodeColors(int index, StepSnapshot step)
    {
        if (step.IsComplete || index >= step.HeapSize)
        {
            if (step.SwapA == index || step.SwapB == index)
                return (RenderHelpers.Rose, SKColor.Parse("#FDA4AF"), SKColor.Parse("#0F172A"));
            return (RenderHelpers.Emerald, SKColor.Parse("#6EE7B7"), SKColor.Parse("#0F172A"));
        }

        if (step.SwapA == index || step.SwapB == index)
            return (RenderHelpers.Rose, SKColor.Parse("#FDA4AF"), SKColor.Parse("#0F172A"));

        if (step.RootIdx == index)
            return (RenderHelpers.Cyan, SKColor.Parse("#BAE6FD"), SKColor.Parse("#0F172A"));

        if (step.CompareA == index || step.CompareB == index)
            return (RenderHelpers.Amber, SKColor.Parse("#FDE68A"), SKColor.Parse("#0F172A"));

        return (RenderHelpers.NodeDefault, SKColor.Parse("#64748B"), RenderHelpers.TextPrimary);
    }

    private static void DrawHeapTreePanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var subFont = new SKFont(regular, 11.5f);
        using var valFont = new SKFont(bold, 16f);
        using var idxFont = new SKFont(regular, 11f);
        using var boxHeadFont = new SKFont(bold, 12.5f);
        using var boxBodyFont = new SKFont(regular, 12f);

        using var textPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        string heapLabel = step.HeapSize > 0
            ? $"Binary Max-Heap Tree (heapSize = {step.HeapSize})"
            : "Binary Tree (All Elements Sorted)";
        canvas.DrawText(heapLabel, panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, textPaint);
        canvas.DrawText("Parent i -> Left 2i+1, Right 2i+2", panel.Left + 16, panel.Top + 42, SKTextAlign.Left, subFont, mutedPaint);

        SKPoint[] positions =
        [
            new(243, 174),
            new(143, 248),
            new(343, 248),
            new(88, 326),
            new(198, 326),
            new(288, 326),
            new(398, 326),
        ];

        // Draw heap edges first
        using var dashEffect = SKPathEffect.CreateDash([4, 4], 0);
        for (int i = 1; i < step.Values.Length; i++)
        {
            int p = (i - 1) / 2;
            bool inHeap = i < step.HeapSize && p < step.HeapSize && !step.IsComplete;
            bool isSwapEdge = (step.SwapA == p && step.SwapB == i) || (step.SwapA == i && step.SwapB == p);
            bool isCompareEdge = step.RootIdx == p && (step.CompareA == i || step.CompareB == i);

            SKColor edgeColor = !inHeap
                ? SKColor.Parse("#334155").WithAlpha(90)
                : isSwapEdge
                    ? RenderHelpers.Rose
                    : isCompareEdge
                        ? RenderHelpers.Amber
                        : SKColor.Parse("#64748B");

            float strokeWidth = isSwapEdge ? 3.5f : isCompareEdge ? 2.8f : 2.0f;

            using var edgePaint = new SKPaint
            {
                Color = edgeColor,
                StrokeWidth = strokeWidth,
                IsAntialias = true,
                PathEffect = inHeap ? null : dashEffect
            };
            canvas.DrawLine(positions[p], positions[i], edgePaint);
        }

        // Draw tree nodes
        const float radius = 22f;
        for (int i = 0; i < step.Values.Length; i++)
        {
            var pt = positions[i];
            var (fill, border, textColor) = GetNodeColors(i, step);

            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 2.0f
            };
            canvas.DrawCircle(pt.X, pt.Y, radius, fillPaint);
            canvas.DrawCircle(pt.X, pt.Y, radius, borderPaint);

            using var valPaint = new SKPaint { Color = textColor, IsAntialias = true };
            canvas.DrawText(step.Values[i].ToString(), pt.X, pt.Y + 5.5f, SKTextAlign.Center, valFont, valPaint);

            canvas.DrawText($"[{i}]", pt.X, pt.Y + radius + 14f, SKTextAlign.Center, idxFont, mutedPaint);
        }

        // Bottom operation summary inside tree panel
        var infoBox = new SKRect(panel.Left + 14, panel.Bottom - 66, panel.Right - 14, panel.Bottom - 12);
        using var boxFill = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        using var boxBorder = new SKPaint { Color = RenderHelpers.PanelBorder, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
        canvas.DrawRoundRect(infoBox, 8, 8, boxFill);
        canvas.DrawRoundRect(infoBox, 8, 8, boxBorder);

        using var phasePaint = new SKPaint
        {
            Color = step.IsComplete ? RenderHelpers.Emerald : RenderHelpers.Cyan,
            IsAntialias = true
        };
        canvas.DrawText(step.Phase, infoBox.Left + 12, infoBox.Top + 20, SKTextAlign.Left, boxHeadFont, phasePaint);
        canvas.DrawText(step.FormulaLine, infoBox.Left + 12, infoBox.Top + 41, SKTextAlign.Left, boxBodyFont, textPaint);
    }

    private static void DrawArrayPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var subFont = new SKFont(regular, 11.5f);
        using var valFont = new SKFont(bold, 13f);
        using var idxFont = new SKFont(regular, 11.5f);
        using var tagFont = new SKFont(bold, 11f);
        using var boxHeadFont = new SKFont(bold, 12.5f);
        using var boxBodyFont = new SKFont(regular, 12f);

        using var textPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("In-Place Array Representation", panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, textPaint);

        int n = step.Values.Length;
        string partitionDesc = step.HeapSize == n
            ? $"Heap: [0..{n - 1}]  |  Sorted: none"
            : step.HeapSize > 0
                ? $"Heap: [0..{step.HeapSize - 1}]  |  Sorted: [{step.HeapSize}..{n - 1}]"
                : $"Heap: empty  |  Sorted: [0..{n - 1}]";
        canvas.DrawText(partitionDesc, panel.Left + 16, panel.Top + 42, SKTextAlign.Left, subFont, mutedPaint);

        const float barW = 36f;
        const float gap = 13f;
        float totalW = n * barW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float baselineY = 294f;
        const float maxBarH = 114f;
        const int maxVal = 10;

        // Baseline
        using var basePaint = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 1.5f };
        canvas.DrawLine(startX - 8, baselineY, startX + totalW + 8, baselineY, basePaint);

        // Partition line between Heap [0..heapSize-1] and Sorted [heapSize..n-1]
        if (step.HeapSize > 0 && step.HeapSize < n && !step.IsComplete)
        {
            float splitX = startX + step.HeapSize * (barW + gap) - gap / 2f;
            using var splitDash = SKPathEffect.CreateDash([4, 4], 0);
            using var splitPaint = new SKPaint
            {
                Color = RenderHelpers.Emerald,
                StrokeWidth = 1.8f,
                IsAntialias = true,
                PathEffect = splitDash
            };
            canvas.DrawLine(splitX, 152f, splitX, baselineY + 42f, splitPaint);

            using var heapTagPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
            using var sortedTagPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };
            canvas.DrawText("<- Heap", splitX - 6f, 336f, SKTextAlign.Right, tagFont, heapTagPaint);
            canvas.DrawText("Sorted ->", splitX + 6f, 336f, SKTextAlign.Left, tagFont, sortedTagPaint);
        }
        else if (step.IsComplete)
        {
            using var sortedTagPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };
            canvas.DrawText("Sorted Suffix: [0..6]", panel.Left + panel.Width / 2f, 336f, SKTextAlign.Center, tagFont, sortedTagPaint);
        }
        else
        {
            canvas.DrawText("Active Heap: [0..6]", panel.Left + panel.Width / 2f, 336f, SKTextAlign.Center, tagFont, mutedPaint);
        }

        for (int i = 0; i < n; i++)
        {
            float x = startX + i * (barW + gap);
            int val = step.Values[i];
            float barH = 18f + (val / (float)maxVal) * (maxBarH - 18f);
            float topY = baselineY - barH;

            var (fill, border, _) = GetNodeColors(i, step);
            var barRect = new SKRect(x, topY, x + barW, baselineY);
            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint { Color = border, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f };

            canvas.DrawRoundRect(barRect, 5, 5, fillPaint);
            canvas.DrawRoundRect(barRect, 5, 5, borderPaint);

            canvas.DrawText(val.ToString(), x + barW / 2f, topY - 6f, SKTextAlign.Center, valFont, textPaint);
            canvas.DrawText($"[{i}]", x + barW / 2f, baselineY + 18f, SKTextAlign.Center, idxFont, mutedPaint);
        }

        // Bottom status box inside array panel
        var statusBox = new SKRect(panel.Left + 14, panel.Bottom - 92, panel.Right - 14, panel.Bottom - 12);
        using var boxFill = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        using var boxBorder = new SKPaint { Color = RenderHelpers.PanelBorder, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
        canvas.DrawRoundRect(statusBox, 8, 8, boxFill);
        canvas.DrawRoundRect(statusBox, 8, 8, boxBorder);

        int sortedCount = step.IsComplete ? n : n - step.HeapSize;
        canvas.DrawText("In-Place State & Complexity", statusBox.Left + 12, statusBox.Top + 21, SKTextAlign.Left, boxHeadFont, textPaint);
        canvas.DrawText($"Sorted: {sortedCount}/{n}   Swaps: {step.SwapCount}   Space: O(1)", statusBox.Left + 12, statusBox.Top + 43, SKTextAlign.Left, boxBodyFont, mutedPaint);

        using var notePaint = new SKPaint
        {
            Color = step.IsComplete ? RenderHelpers.Emerald : RenderHelpers.Amber,
            IsAntialias = true
        };
        canvas.DrawText(step.StatusNote, statusBox.Left + 12, statusBox.Top + 65, SKTextAlign.Left, boxBodyFont, notePaint);
    }
}

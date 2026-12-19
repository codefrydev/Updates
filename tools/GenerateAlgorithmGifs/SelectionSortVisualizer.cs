using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class SelectionSortVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        int[] ArrayState,
        int SortedCount,
        int? PassIndex,
        int? ScanIndex,
        int? MinIndex,
        int? SwapA,
        int? SwapB,
        int Comparisons,
        int Swaps,
        string ActionText,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        int[] initial = [29, 10, 14, 37, 13, 25, 8];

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
        int[] arr = (int[])initial.Clone();
        int n = arr.Length;
        var steps = new List<StepSnapshot>();
        int stepNum = 0;
        int comparisons = 0;
        int swaps = 0;

        steps.Add(new StepSnapshot(
            StepNumber: stepNum++,
            Title: "Initial Unsorted Array",
            Detail: $"Start with {n} elements. Sorted prefix is empty; unsorted suffix is [0..{n - 1}].",
            ArrayState: (int[])arr.Clone(),
            SortedCount: 0,
            PassIndex: null,
            ScanIndex: null,
            MinIndex: null,
            SwapA: null,
            SwapB: null,
            Comparisons: comparisons,
            Swaps: swaps,
            ActionText: "Ready -> select minimum from unsorted suffix each pass",
            IsComplete: false,
            DelayMs: 1200));

        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: $"Pass i = {i}: Assume minIdx = {i}",
                Detail: $"Assume A[{i}] = {arr[i]} is minimum; scan unsorted suffix [{i + 1}..{n - 1}].",
                ArrayState: (int[])arr.Clone(),
                SortedCount: i,
                PassIndex: i,
                ScanIndex: null,
                MinIndex: minIdx,
                SwapA: null,
                SwapB: null,
                Comparisons: comparisons,
                Swaps: swaps,
                ActionText: $"Init pass i = {i} -> minIdx = {i} (val = {arr[i]})",
                IsComplete: false,
                DelayMs: 1000));

            for (int j = i + 1; j < n; j++)
            {
                comparisons++;
                if (arr[j] < arr[minIdx])
                {
                    int prevMinVal = arr[minIdx];
                    minIdx = j;

                    steps.Add(new StepSnapshot(
                        StepNumber: stepNum++,
                        Title: $"New Minimum at j = {j}",
                        Detail: $"A[{j}] = {arr[j]} < {prevMinVal}; update minIdx = {minIdx}.",
                        ArrayState: (int[])arr.Clone(),
                        SortedCount: i,
                        PassIndex: i,
                        ScanIndex: j,
                        MinIndex: minIdx,
                        SwapA: null,
                        SwapB: null,
                        Comparisons: comparisons,
                        Swaps: swaps,
                        ActionText: $"A[{j}] ({arr[j]}) < {prevMinVal} -> minIdx = {minIdx}",
                        IsComplete: false,
                        DelayMs: 950));
                }
            }

            if (minIdx != i)
            {
                int valI = arr[i];
                int valMin = arr[minIdx];
                (arr[i], arr[minIdx]) = (arr[minIdx], arr[i]);
                swaps++;

                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Title: $"Swap A[{i}] <-> A[{minIdx}]",
                    Detail: $"Place minimum {valMin} at index {i}; {valI} moves to index {minIdx}.",
                    ArrayState: (int[])arr.Clone(),
                    SortedCount: i + 1,
                    PassIndex: i,
                    ScanIndex: null,
                    MinIndex: minIdx,
                    SwapA: i,
                    SwapB: minIdx,
                    Comparisons: comparisons,
                    Swaps: swaps,
                    ActionText: $"Swap A[{i}] <-> A[{minIdx}] ({valI} <-> {valMin}) -> A[{i}] sorted",
                    IsComplete: false,
                    DelayMs: 1150));
            }
            else
            {
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Title: $"No Swap Needed at i = {i}",
                    Detail: $"minIdx == {i} (A[{i}] = {arr[i]} is already smallest in [{i}..{n - 1}]).",
                    ArrayState: (int[])arr.Clone(),
                    SortedCount: i + 1,
                    PassIndex: i,
                    ScanIndex: null,
                    MinIndex: minIdx,
                    SwapA: null,
                    SwapB: null,
                    Comparisons: comparisons,
                    Swaps: swaps,
                    ActionText: $"minIdx == {i} -> 0 swaps needed; A[{i}] = {arr[i]} sorted",
                    IsComplete: false,
                    DelayMs: 1000));
            }
        }

        steps.Add(new StepSnapshot(
            StepNumber: stepNum++,
            Title: "Array Fully Sorted!",
            Detail: $"All {n} elements sorted in {comparisons} comparisons and {swaps} swaps.",
            ArrayState: (int[])arr.Clone(),
            SortedCount: n,
            PassIndex: null,
            ScanIndex: null,
            MinIndex: null,
            SwapA: null,
            SwapB: null,
            Comparisons: comparisons,
            Swaps: swaps,
            ActionText: $"Done -> {swaps} swaps (<= {n - 1} max) and {comparisons} comparisons",
            IsComplete: true,
            DelayMs: 3000));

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
            $"Selection Sort  |  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var arrayPanel = new SKRect(18, 88, Width - 18, 328);
        RenderHelpers.DrawRoundedPanel(canvas, arrayPanel, 12);

        var statePanel = new SKRect(18, 340, 444, 446);
        RenderHelpers.DrawRoundedPanel(canvas, statePanel, 12);

        var invariantPanel = new SKRect(458, 340, Width - 18, 446);
        RenderHelpers.DrawRoundedPanel(canvas, invariantPanel, 12);

        DrawBars(canvas, arrayPanel, step, bold, regular);
        DrawStatePanel(canvas, statePanel, step, bold, regular);
        DrawInvariantPanel(canvas, invariantPanel, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.Emerald, "Sorted Prefix"),
            (RenderHelpers.NodeDefault, "Unsorted Suffix"),
            (RenderHelpers.Amber, "Pass Start (i)"),
            (RenderHelpers.Cyan, "Min (minIdx)"),
            (RenderHelpers.Rose, "Swapped / Scan"),
        ]);

        return bmp;
    }

    private static void DrawBars(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var titleFont = new SKFont(bold, 13.5f);
        using var valFont = new SKFont(bold, 15f);
        using var idxFont = new SKFont(regular, 12f);
        using var badgeFont = new SKFont(bold, 11.5f);
        using var subFont = new SKFont(regular, 11.5f);

        using var primaryPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("Array Bars (Sorted Prefix | Unsorted Suffix)", panel.Left + 18, panel.Top + 24, SKTextAlign.Left, titleFont, primaryPaint);
        canvas.DrawText($"Comparisons: {step.Comparisons}   Swaps: {step.Swaps}", panel.Right - 18, panel.Top + 24, SKTextAlign.Right, titleFont, mutedPaint);

        int[] arr = step.ArrayState;
        int n = arr.Length;
        int maxVal = 37;

        const float barW = 72f;
        const float gap = 24f;
        float totalW = n * barW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float baseY = panel.Top + 184f;
        const float minBarH = 34f;
        const float maxBarH = 112f;

        // Baseline
        using var basePaint = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 1.5f, IsAntialias = true };
        canvas.DrawLine(startX - 10f, baseY, startX + totalW + 10f, baseY, basePaint);

        // Divider between sorted prefix and unsorted suffix
        if (step.SortedCount > 0 && step.SortedCount < n)
        {
            float divX = startX + step.SortedCount * (barW + gap) - gap / 2f;
            using var dashEffect = SKPathEffect.CreateDash([5f, 4f], 0f);
            using var divPaint = new SKPaint
            {
                Color = RenderHelpers.Emerald,
                StrokeWidth = 1.8f,
                IsAntialias = true,
                PathEffect = dashEffect
            };
            canvas.DrawLine(divX, panel.Top + 34f, divX, baseY + 12f, divPaint);

            using var emPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };
            canvas.DrawText("Sorted", divX - 8f, panel.Top + 44f, SKTextAlign.Right, subFont, emPaint);
            canvas.DrawText("Unsorted", divX + 8f, panel.Top + 44f, SKTextAlign.Left, subFont, mutedPaint);
        }

        for (int idx = 0; idx < n; idx++)
        {
            float x = startX + idx * (barW + gap);
            float barH = minBarH + (arr[idx] / (float)maxVal) * (maxBarH - minBarH);
            float barTop = baseY - barH;

            bool isSwapped = step.SwapA == idx || step.SwapB == idx;
            bool isScan = step.ScanIndex == idx;
            bool isMin = step.MinIndex == idx;
            bool isPass = step.PassIndex == idx;
            bool isSorted = idx < step.SortedCount;

            SKColor fill;
            SKColor border;
            if (isSwapped)
            {
                fill = RenderHelpers.Rose;
                border = SKColor.Parse("#FDA4AF");
            }
            else if (isSorted)
            {
                fill = RenderHelpers.Emerald;
                border = SKColor.Parse("#6EE7B7");
            }
            else if (isMin)
            {
                fill = RenderHelpers.Cyan;
                border = SKColor.Parse("#E0F2FE");
            }
            else if (isPass)
            {
                fill = RenderHelpers.Amber;
                border = SKColor.Parse("#FDE68A");
            }
            else
            {
                fill = RenderHelpers.NodeDefault;
                border = SKColor.Parse("#475569");
            }

            if (isScan && !isMin && !isSwapped)
                border = RenderHelpers.Rose;

            var barRect = new SKRect(x, barTop, x + barW, baseY);
            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = (isSwapped || isMin || isPass) ? 2.4f : 1.5f
            };
            canvas.DrawRoundRect(barRect, 6, 6, fillPaint);
            canvas.DrawRoundRect(barRect, 6, 6, borderPaint);

            // Value above bar
            canvas.DrawText(arr[idx].ToString(), x + barW / 2f, barTop - 7f, SKTextAlign.Center, valFont, primaryPaint);

            // Index below baseline
            canvas.DrawText($"[{idx}]", x + barW / 2f, baseY + 17f, SKTextAlign.Center, idxFont, mutedPaint);

            // Pointer pills below index
            var pills = new List<(string Label, SKColor Color)>();
            if (isSwapped)
            {
                pills.Add((idx == step.SwapA ? "i" : "min", RenderHelpers.Rose));
            }
            else
            {
                if (isPass) pills.Add(("i", RenderHelpers.Amber));
                if (isMin) pills.Add(("min", RenderHelpers.Cyan));
                if (isScan && !isMin) pills.Add(("j", RenderHelpers.Rose));
            }

            if (pills.Count > 0)
            {
                const float pillW = 32f;
                const float pillGap = 4f;
                float pillsTotalW = pills.Count * pillW + (pills.Count - 1) * pillGap;
                float px = x + (barW - pillsTotalW) / 2f;
                float py = baseY + 25f;

                foreach (var (label, col) in pills)
                {
                    var pillRect = new SKRect(px, py, px + pillW, py + 17f);
                    using var pBg = new SKPaint { Color = col, IsAntialias = true };
                    using var pText = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
                    canvas.DrawRoundRect(pillRect, 4, 4, pBg);
                    canvas.DrawText(label, px + pillW / 2f, py + 12.5f, SKTextAlign.Center, badgeFont, pText);
                    px += pillW + pillGap;
                }
            }
        }

        // Draw swap connector line between SwapA and SwapB
        if (step.SwapA.HasValue && step.SwapB.HasValue)
        {
            float ax = startX + step.SwapA.Value * (barW + gap) + barW / 2f;
            float bx = startX + step.SwapB.Value * (barW + gap) + barW / 2f;
            float lineY = baseY + 49f;
            using var swapPaint = new SKPaint
            {
                Color = RenderHelpers.Rose,
                StrokeWidth = 2f,
                IsAntialias = true
            };
            canvas.DrawLine(ax, lineY - 5f, ax, lineY, swapPaint);
            canvas.DrawLine(ax, lineY, bx, lineY, swapPaint);
            canvas.DrawLine(bx, lineY - 5f, bx, lineY, swapPaint);
        }
    }

    private static void DrawStatePanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var bodyFont = new SKFont(regular, 13f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var cyanPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };
        using var emeraldPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };
        using var rosePaint = new SKPaint { Color = RenderHelpers.Rose, IsAntialias = true };

        canvas.DrawText("Pass State & Action", panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);

        string passStr = step.PassIndex.HasValue ? step.PassIndex.Value.ToString() : "-";
        string minStr = step.MinIndex.HasValue
            ? $"{step.MinIndex.Value} (val={step.ArrayState[step.MinIndex.Value]})"
            : "-";
        string scanStr = step.ScanIndex.HasValue ? step.ScanIndex.Value.ToString() : "-";

        canvas.DrawText($"i = {passStr}    j = {scanStr}    minIdx = {minStr}", panel.Left + 16, panel.Top + 50, SKTextAlign.Left, bodyFont, headPaint);
        canvas.DrawText($"Total comparisons: {step.Comparisons}    Total swaps: {step.Swaps}", panel.Left + 16, panel.Top + 73, SKTextAlign.Left, bodyFont, cyanPaint);

        var actionPaint = step.IsComplete
            ? emeraldPaint
            : (step.SwapA.HasValue ? rosePaint : headPaint);
        canvas.DrawText(step.ActionText, panel.Left + 16, panel.Top + 96, SKTextAlign.Left, bodyFont, actionPaint);
    }

    private static void DrawInvariantPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var bodyFont = new SKFont(regular, 12.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        int total = step.ArrayState.Length;
        int unsortedCount = total - step.SortedCount;

        canvas.DrawText("Sorted Prefix Progress", panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);
        canvas.DrawText($"Sorted prefix: {step.SortedCount}/{total}   |   Unsorted suffix: {unsortedCount}/{total}", panel.Left + 16, panel.Top + 49, SKTextAlign.Left, bodyFont, mutedPaint);

        float barX = panel.Left + 16;
        float barY = panel.Top + 60;
        float barW = panel.Width - 32;
        const float barH = 18f;

        var fullRect = new SKRect(barX, barY, barX + barW, barY + barH);
        using var bgPaint = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        canvas.DrawRoundRect(fullRect, 6, 6, bgPaint);

        if (step.SortedCount > 0)
        {
            float frac = step.SortedCount / (float)total;
            var fillRect = new SKRect(barX, barY, barX + Math.Max(12f, barW * frac), barY + barH);
            using var fillPaint = new SKPaint
            {
                Color = step.IsComplete ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                IsAntialias = true
            };
            canvas.DrawRoundRect(fillRect, 6, 6, fillPaint);
        }

        canvas.DrawText($"O(n^2) comparisons, at most n - 1 = {total - 1} swaps, O(1) space", panel.Left + 16, panel.Top + 96, SKTextAlign.Left, bodyFont, mutedPaint);
    }
}

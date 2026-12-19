using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class BubbleSortVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        int[] Values,
        int Pass,
        int Limit,
        int? CompareIndex,
        bool SwappedThisStep,
        bool SwappedInPass,
        int SortedStart,
        int Comparisons,
        int Swaps,
        string ActionText,
        bool IsDone,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        int[] initial = [38, 15, 52, 24, 10, 44, 60];

        var steps = RunAndRecord(initial);
        var frames = new List<GifEncoder.GifFrame>(steps.Count);
        var (regular, bold) = RenderHelpers.LoadFonts();

        try
        {
            foreach (var step in steps)
            {
                var bmp = RenderFrame(step, regular, bold);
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
            Detail: $"n = {n} elements. Repeatedly bubble the largest unsorted value to the right.",
            Values: (int[])arr.Clone(),
            Pass: 0,
            Limit: n - 1,
            CompareIndex: null,
            SwappedThisStep: false,
            SwappedInPass: false,
            SortedStart: n,
            Comparisons: 0,
            Swaps: 0,
            ActionText: "Ready -> start pass 0 (limit = 6)",
            IsDone: false,
            DelayMs: 1200));

        for (int pass = 0; pass < n - 1; pass++)
        {
            bool swapped = false;
            int limit = n - 1 - pass;
            int sortedStart = n - pass;

            for (int i = 0; i < limit; i++)
            {
                comparisons++;
                int leftVal = arr[i];
                int rightVal = arr[i + 1];

                if (leftVal > rightVal)
                {
                    (arr[i], arr[i + 1]) = (arr[i + 1], arr[i]);
                    swapped = true;
                    swaps++;

                    steps.Add(new StepSnapshot(
                        StepNumber: stepNum++,
                        Title: $"Pass {pass}, i = {i}: Swap {leftVal} & {rightVal}",
                        Detail: $"span[{i}] ({leftVal}) > span[{i + 1}] ({rightVal}) -> swap; swapped = true.",
                        Values: (int[])arr.Clone(),
                        Pass: pass,
                        Limit: limit,
                        CompareIndex: i,
                        SwappedThisStep: true,
                        SwappedInPass: true,
                        SortedStart: sortedStart,
                        Comparisons: comparisons,
                        Swaps: swaps,
                        ActionText: $"{leftVal} > {rightVal} -> swap span[{i}] <-> span[{i + 1}]",
                        IsDone: false,
                        DelayMs: 1150));
                }
                else
                {
                    steps.Add(new StepSnapshot(
                        StepNumber: stepNum++,
                        Title: $"Pass {pass}, i = {i}: Keep {leftVal} <= {rightVal}",
                        Detail: $"span[{i}] ({leftVal}) <= span[{i + 1}] ({rightVal}) -> already in order, no swap.",
                        Values: (int[])arr.Clone(),
                        Pass: pass,
                        Limit: limit,
                        CompareIndex: i,
                        SwappedThisStep: false,
                        SwappedInPass: swapped,
                        SortedStart: sortedStart,
                        Comparisons: comparisons,
                        Swaps: swaps,
                        ActionText: $"{leftVal} <= {rightVal} -> keep order",
                        IsDone: false,
                        DelayMs: 950));
                }
            }

            if (!swapped)
            {
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Title: "Early Exit -> Array Sorted!",
                    Detail: $"Pass {pass} completed with swapped = false. Done in {comparisons} comparisons, {swaps} swaps.",
                    Values: (int[])arr.Clone(),
                    Pass: pass,
                    Limit: limit,
                    CompareIndex: null,
                    SwappedThisStep: false,
                    SwappedInPass: false,
                    SortedStart: 0,
                    Comparisons: comparisons,
                    Swaps: swaps,
                    ActionText: "swapped == false -> break early (sorted!)",
                    IsDone: true,
                    DelayMs: 3000));
                break;
            }
        }

        if (steps[^1].IsDone == false)
        {
            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: "Array Sorted!",
                Detail: $"Completed all passes in {comparisons} comparisons and {swaps} swaps.",
                Values: (int[])arr.Clone(),
                Pass: n - 2,
                Limit: 1,
                CompareIndex: null,
                SwappedThisStep: false,
                SwappedInPass: false,
                SortedStart: 0,
                Comparisons: comparisons,
                Swaps: swaps,
                ActionText: "All elements in sorted order",
                IsDone: true,
                DelayMs: 3000));
        }

        return steps;
    }

    private static SKBitmap RenderFrame(StepSnapshot step, SKTypeface regular, SKTypeface bold)
    {
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bmp = new SKBitmap(info);
        using var canvas = new SKCanvas(bmp);

        canvas.Clear(RenderHelpers.Bg);

        RenderHelpers.DrawHeader(
            canvas,
            Width,
            $"Bubble Sort  -  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var barsPanel = new SKRect(18, 90, Width - 18, 326);
        RenderHelpers.DrawRoundedPanel(canvas, barsPanel, 12);

        var statePanel = new SKRect(18, 340, 444, 446);
        RenderHelpers.DrawRoundedPanel(canvas, statePanel, 12);

        var metricsPanel = new SKRect(458, 340, Width - 18, 446);
        RenderHelpers.DrawRoundedPanel(canvas, metricsPanel, 12);

        DrawBarsPanel(canvas, barsPanel, step, bold, regular);
        DrawStatePanel(canvas, statePanel, step, bold, regular);
        DrawMetricsPanel(canvas, metricsPanel, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Unsorted"),
            (RenderHelpers.Cyan, "Comparing"),
            (RenderHelpers.Rose, "Swapped"),
            (RenderHelpers.Emerald, "Sorted"),
        ]);

        return bmp;
    }

    private static void DrawBarsPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var metaFont = new SKFont(regular, 12.5f);
        using var valFont = new SKFont(bold, 16f);
        using var idxFont = new SKFont(regular, 12f);
        using var tagFont = new SKFont(bold, 11.5f);

        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText($"Array Span (n = {step.Values.Length})", panel.Left + 18, panel.Top + 26, SKTextAlign.Left, headFont, headPaint);

        string passInfo = step.IsDone
            ? "Status: Sorted (Early Exit)"
            : $"pass = {step.Pass}  |  limit = {step.Limit}  |  unsorted: [0..{step.SortedStart - 1}]";
        canvas.DrawText(passInfo, panel.Right - 18, panel.Top + 26, SKTextAlign.Right, metaFont, mutedPaint);

        int n = step.Values.Length;
        const float barW = 72f;
        const float gap = 22f;
        float totalW = n * barW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float baseY = panel.Bottom - 44f;
        const float maxBarH = 120f;
        const float minBarH = 34f;

        int maxVal = 60;

        // Draw sorted suffix divider when at least one element is locked
        if (step.SortedStart > 0 && step.SortedStart < n)
        {
            float divX = startX + step.SortedStart * (barW + gap) - gap / 2f;
            using var divPaint = new SKPaint
            {
                Color = RenderHelpers.Emerald.WithAlpha(160),
                StrokeWidth = 1.8f,
                IsAntialias = true,
                PathEffect = SKPathEffect.CreateDash([5f, 4f], 0)
            };
            canvas.DrawLine(divX, panel.Top + 42f, divX, baseY + 6f, divPaint);
            using var sortedLblPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };
            canvas.DrawText("sorted ->", divX + 8f, panel.Top + 54f, SKTextAlign.Left, tagFont, sortedLblPaint);
        }

        // Baseline
        using var basePaint = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 1.5f };
        canvas.DrawLine(startX - 10f, baseY, startX + totalW + 10f, baseY, basePaint);

        for (int i = 0; i < n; i++)
        {
            int val = step.Values[i];
            float frac = (float)val / maxVal;
            float barH = minBarH + frac * (maxBarH - minBarH);
            float x = startX + i * (barW + gap);
            float y = baseY - barH;

            bool isSorted = i >= step.SortedStart || step.IsDone;
            bool isCompared = step.CompareIndex.HasValue && (i == step.CompareIndex.Value || i == step.CompareIndex.Value + 1);

            SKColor fill;
            SKColor border;
            SKColor textCol;

            if (isSorted)
            {
                fill = RenderHelpers.Emerald;
                border = SKColor.Parse("#6EE7B7");
                textCol = SKColor.Parse("#0F172A");
            }
            else if (isCompared && step.SwappedThisStep)
            {
                fill = RenderHelpers.Rose;
                border = SKColor.Parse("#FDA4AF");
                textCol = SKColor.Parse("#0F172A");
            }
            else if (isCompared)
            {
                fill = RenderHelpers.Cyan;
                border = SKColor.Parse("#BAE6FD");
                textCol = SKColor.Parse("#0F172A");
            }
            else
            {
                fill = RenderHelpers.NodeDefault;
                border = SKColor.Parse("#475569");
                textCol = RenderHelpers.TextPrimary;
            }

            var barRect = new SKRect(x, y, x + barW, baseY);
            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = isCompared ? 2.4f : 1.5f
            };
            canvas.DrawRoundRect(barRect, 6, 6, fillPaint);
            canvas.DrawRoundRect(barRect, 6, 6, borderPaint);

            // Value inside bar (or just above if bar is very short)
            using var valPaint = new SKPaint { Color = textCol, IsAntialias = true };
            float valY = barH >= 36f ? y + 22f : y - 8f;
            canvas.DrawText(val.ToString(), x + barW / 2f, valY, SKTextAlign.Center, valFont, valPaint);

            // Index below baseline
            canvas.DrawText($"[{i}]", x + barW / 2f, baseY + 18f, SKTextAlign.Center, idxFont, mutedPaint);

            // Pointer tag under compared pair
            if (isCompared)
            {
                string ptr = i == step.CompareIndex!.Value ? "i" : "i+1";
                SKColor badgeCol = step.SwappedThisStep ? RenderHelpers.Rose : RenderHelpers.Cyan;
                var pill = new SKRect(x + 18f, baseY + 23f, x + barW - 18f, baseY + 39f);
                using var pBg = new SKPaint { Color = badgeCol, IsAntialias = true };
                using var pTxt = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
                canvas.DrawRoundRect(pill, 4, 4, pBg);
                canvas.DrawText(ptr, x + barW / 2f, baseY + 35f, SKTextAlign.Center, tagFont, pTxt);
            }
        }

        // Draw comparison / swap bracket above the active pair
        if (step.CompareIndex is int ci)
        {
            float leftVal = step.Values[ci];
            float rightVal = step.Values[ci + 1];
            float leftBarH = minBarH + (leftVal / maxVal) * (maxBarH - minBarH);
            float rightBarH = minBarH + (rightVal / maxVal) * (maxBarH - minBarH);
            float topY = baseY - Math.Max(leftBarH, rightBarH) - 16f;

            float cx1 = startX + ci * (barW + gap) + barW / 2f;
            float cx2 = startX + (ci + 1) * (barW + gap) + barW / 2f;
            SKColor arcCol = step.SwappedThisStep ? RenderHelpers.Rose : RenderHelpers.Cyan;

            using var arcPaint = new SKPaint
            {
                Color = arcCol,
                StrokeWidth = 2f,
                Style = SKPaintStyle.Stroke,
                IsAntialias = true
            };

            canvas.DrawLine(cx1, topY, cx2, topY, arcPaint);
            canvas.DrawLine(cx1, topY, cx1, topY + 7f, arcPaint);
            canvas.DrawLine(cx2, topY, cx2, topY + 7f, arcPaint);

            string tag = step.SwappedThisStep ? "SWAP <->" : "IN ORDER";

            using var lblPaint = new SKPaint { Color = arcCol, IsAntialias = true };
            canvas.DrawText(tag, (cx1 + cx2) / 2f, topY - 5f, SKTextAlign.Center, tagFont, lblPaint);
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
        using var bodyFont = new SKFont(regular, 13.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var accentPaint = new SKPaint
        {
            Color = step.IsDone
                ? RenderHelpers.Emerald
                : step.SwappedThisStep
                    ? RenderHelpers.Rose
                    : RenderHelpers.Cyan,
            IsAntialias = true
        };
        using var swapFlagPaint = new SKPaint
        {
            Color = step.SwappedInPass ? RenderHelpers.Amber : RenderHelpers.TextMuted,
            IsAntialias = true
        };

        canvas.DrawText("Pass & Loop State", panel.Left + 16, panel.Top + 26, SKTextAlign.Left, headFont, headPaint);

        string iStr = step.CompareIndex.HasValue ? step.CompareIndex.Value.ToString() : "-";
        canvas.DrawText($"pass = {step.Pass}    limit = {step.Limit}    i = {iStr}", panel.Left + 16, panel.Top + 52, SKTextAlign.Left, bodyFont, headPaint);
        canvas.DrawText($"swapped = {(step.SwappedInPass ? "true" : "false")}", panel.Left + 16, panel.Top + 74, SKTextAlign.Left, bodyFont, swapFlagPaint);
        canvas.DrawText(step.ActionText, panel.Left + 16, panel.Top + 96, SKTextAlign.Left, bodyFont, accentPaint);
    }

    private static void DrawMetricsPanel(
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

        int n = step.Values.Length;
        int sortedCount = step.IsDone ? n : Math.Max(0, n - step.SortedStart);

        canvas.DrawText("Progress & Complexity (O(n^2) / O(n) best)", panel.Left + 16, panel.Top + 26, SKTextAlign.Left, headFont, headPaint);
        canvas.DrawText($"Comparisons: {step.Comparisons}    Swaps: {step.Swaps}    Locked: {sortedCount}/{n}", panel.Left + 16, panel.Top + 52, SKTextAlign.Left, bodyFont, mutedPaint);

        float barX = panel.Left + 16;
        float barY = panel.Top + 68;
        float barW = panel.Width - 32;
        float barH = 22f;

        var fullRect = new SKRect(barX, barY, barX + barW, barY + barH);
        using var bgPaint = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        canvas.DrawRoundRect(fullRect, 6, 6, bgPaint);

        if (sortedCount > 0)
        {
            float frac = (float)sortedCount / n;
            var fillRect = new SKRect(barX, barY, barX + Math.Max(14f, barW * frac), barY + barH);
            using var fillPaint = new SKPaint
            {
                Color = step.IsDone ? RenderHelpers.Emerald : RenderHelpers.Amber,
                IsAntialias = true
            };
            canvas.DrawRoundRect(fillRect, 6, 6, fillPaint);
        }
    }
}

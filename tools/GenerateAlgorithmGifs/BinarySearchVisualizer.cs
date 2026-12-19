using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class BinarySearchVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        int Left,
        int Right,
        int? Mid,
        string ComparisonText,
        bool Found,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        int[] arr = [3, 8, 12, 17, 23, 29, 34, 41, 47, 55, 63];
        const int target = 41;

        var steps = RunAndRecord(arr, target);
        var frames = new List<GifEncoder.GifFrame>(steps.Count);

        try
        {
            foreach (var step in steps)
            {
                var bmp = RenderFrame(arr, target, step);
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

    private static List<StepSnapshot> RunAndRecord(int[] sorted, int target)
    {
        var steps = new List<StepSnapshot>();
        int stepNum = 0;
        int left = 0;
        int right = sorted.Length - 1;

        steps.Add(new StepSnapshot(
            StepNumber: stepNum++,
            Title: "Initialize Search Interval",
            Detail: $"Target = {target}. Set left = 0, right = {right} ({sorted.Length} candidates).",
            Left: left,
            Right: right,
            Mid: null,
            ComparisonText: "Search space: [0 .. 10] (11 elements)",
            Found: false,
            DelayMs: 1450));

        while (left <= right)
        {
            int mid = left + ((right - left) >> 1);
            int val = sorted[mid];

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: $"Compute mid = {mid}",
                Detail: $"mid = {left} + (({right} - {left}) >> 1) = {mid}. Inspect A[{mid}] = {val}.",
                Left: left,
                Right: right,
                Mid: mid,
                ComparisonText: $"Compare A[{mid}] = {val} with target {target}",
                Found: false,
                DelayMs: 1200));

            if (val == target)
            {
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Title: $"Found {target} at index {mid}!",
                    Detail: $"A[{mid}] == {target}. Return index {mid} in {stepNum / 2} probes.",
                    Left: left,
                    Right: right,
                    Mid: mid,
                    ComparisonText: $"A[{mid}] == {target}  ->  MATCH!",
                    Found: true,
                    DelayMs: 3200));
                break;
            }

            if (val < target)
            {
                int newLeft = mid + 1;
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Title: $"A[{mid}] = {val} < {target}",
                    Detail: $"Target must be to the right. Discard [0..{mid}], set left = {newLeft}.",
                    Left: newLeft,
                    Right: right,
                    Mid: mid,
                    ComparisonText: $"{val} < {target}  ->  left = mid + 1 = {newLeft}",
                    Found: false,
                    DelayMs: 1300));
                left = newLeft;
            }
            else
            {
                int newRight = mid - 1;
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Title: $"A[{mid}] = {val} > {target}",
                    Detail: $"Target must be to the left. Discard [{mid}..{sorted.Length - 1}], set right = {newRight}.",
                    Left: left,
                    Right: newRight,
                    Mid: mid,
                    ComparisonText: $"{val} > {target}  ->  right = mid - 1 = {newRight}",
                    Found: false,
                    DelayMs: 1300));
                right = newRight;
            }
        }

        return steps;
    }

    private static SKBitmap RenderFrame(int[] arr, int target, StepSnapshot step)
    {
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bmp = new SKBitmap(info);
        using var canvas = new SKCanvas(bmp);

        var (regular, bold) = RenderHelpers.LoadFonts();
        canvas.Clear(RenderHelpers.Bg);

        RenderHelpers.DrawHeader(
            canvas,
            Width,
            $"Binary Search  •  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        // Main array panel
        var arrayPanel = new SKRect(18, 90, Width - 18, 305);
        RenderHelpers.DrawRoundedPanel(canvas, arrayPanel, 12);

        // Bottom two info panels
        var varPanel = new SKRect(18, 320, 444, 444);
        RenderHelpers.DrawRoundedPanel(canvas, varPanel, 12);

        var shrinkPanel = new SKRect(458, 320, Width - 18, 444);
        RenderHelpers.DrawRoundedPanel(canvas, shrinkPanel, 12);

        DrawArrayCells(canvas, arrayPanel, arr, target, step, bold, regular);
        DrawVariablesPanel(canvas, varPanel, arr, target, step, bold, regular);
        DrawShrinkagePanel(canvas, shrinkPanel, arr.Length, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Discarded"),
            (RenderHelpers.Amber, "Active [left..right]"),
            (RenderHelpers.Cyan, "Midpoint (mid)"),
            (RenderHelpers.Emerald, "Target Found"),
            (RenderHelpers.Rose, "Eliminated Half"),
        ]);

        return bmp;
    }

    private static void DrawArrayCells(
        SKCanvas canvas,
        SKRect panel,
        int[] arr,
        int target,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var labelFont = new SKFont(bold, 13.5f);
        using var idxFont = new SKFont(regular, 12f);
        using var valFont = new SKFont(bold, 19f);
        using var ptrFont = new SKFont(bold, 12f);

        using var titlePaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText($"Sorted Array (target = {target})", panel.Left + 18, panel.Top + 26, SKTextAlign.Left, labelFont, titlePaint);

        const float cellW = 64f;
        const float cellH = 64f;
        const float gap = 10f;
        float totalW = arr.Length * cellW + (arr.Length - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float cellY = panel.Top + 72f;

        // Active range bracket above indices
        if (step.Left <= step.Right)
        {
            float bx1 = startX + step.Left * (cellW + gap);
            float bx2 = startX + step.Right * (cellW + gap) + cellW;
            using var bracketPaint = new SKPaint
            {
                Color = step.Found ? RenderHelpers.Emerald : RenderHelpers.Amber,
                StrokeWidth = 2f,
                IsAntialias = true
            };
            float by = cellY - 26f;
            canvas.DrawLine(bx1, by, bx2, by, bracketPaint);
            canvas.DrawLine(bx1, by, bx1, by + 6, bracketPaint);
            canvas.DrawLine(bx2, by, bx2, by + 6, bracketPaint);
        }

        for (int i = 0; i < arr.Length; i++)
        {
            float x = startX + i * (cellW + gap);
            bool inRange = i >= step.Left && i <= step.Right;
            bool isMid = step.Mid == i;
            bool isFound = step.Found && isMid;

            SKColor fill = isFound
                ? RenderHelpers.Emerald
                : isMid
                    ? RenderHelpers.Cyan
                    : inRange
                        ? SKColor.Parse("#293548")
                        : SKColor.Parse("#131B2E");

            SKColor border = isFound
                ? SKColor.Parse("#6EE7B7")
                : isMid
                    ? SKColor.Parse("#E0F2FE")
                    : inRange
                        ? RenderHelpers.Amber
                        : SKColor.Parse("#334155");

            SKColor textCol = (isFound || isMid)
                ? SKColor.Parse("#0F172A")
                : inRange
                    ? RenderHelpers.TextPrimary
                    : SKColor.Parse("#475569");

            // Index label above
            canvas.DrawText(i.ToString(), x + cellW / 2f, cellY - 8f, SKTextAlign.Center, idxFont, mutedPaint);

            var rect = new SKRect(x, cellY, x + cellW, cellY + cellH);
            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint { Color = border, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = isMid ? 2.6f : 1.6f };
            canvas.DrawRoundRect(rect, 8, 8, fillPaint);
            canvas.DrawRoundRect(rect, 8, 8, borderPaint);

            using var valPaint = new SKPaint { Color = textCol, IsAntialias = true };
            canvas.DrawText(arr[i].ToString(), x + cellW / 2f, cellY + 39f, SKTextAlign.Center, valFont, valPaint);

            // Pointer badges below cell (L, M, R)
            var tags = new List<(string Tag, SKColor Color)>();
            if (i == step.Left) tags.Add(("L", RenderHelpers.Amber));
            if (i == step.Mid) tags.Add(("M", isFound ? RenderHelpers.Emerald : RenderHelpers.Cyan));
            if (i == step.Right) tags.Add(("R", RenderHelpers.Amber));

            float py = cellY + cellH + 18f;
            foreach (var (tag, col) in tags)
            {
                var pill = new SKRect(x + 14, py - 12, x + cellW - 14, py + 5);
                using var pBg = new SKPaint { Color = col, IsAntialias = true };
                canvas.DrawRoundRect(pill, 4, 4, pBg);
                using var pText = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
                canvas.DrawText(tag, x + cellW / 2f, py + 1f, SKTextAlign.Center, ptrFont, pText);
                py += 20f;
            }
        }
    }

    private static void DrawVariablesPanel(
        SKCanvas canvas,
        SKRect panel,
        int[] arr,
        int target,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var bodyFont = new SKFont(regular, 13.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var cyanPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };
        using var emeraldPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };

        canvas.DrawText("Pointers & Comparison", panel.Left + 16, panel.Top + 26, SKTextAlign.Left, headFont, headPaint);

        string midStr = step.Mid.HasValue ? $"{step.Mid.Value} (A[{step.Mid.Value}]={arr[step.Mid.Value]})" : "—";
        canvas.DrawText($"left = {step.Left}    right = {step.Right}    target = {target}", panel.Left + 16, panel.Top + 54, SKTextAlign.Left, bodyFont, headPaint);
        canvas.DrawText($"mid = {midStr}", panel.Left + 16, panel.Top + 78, SKTextAlign.Left, bodyFont, cyanPaint);
        canvas.DrawText(step.ComparisonText, panel.Left + 16, panel.Top + 104, SKTextAlign.Left, bodyFont, step.Found ? emeraldPaint : headPaint);
    }

    private static void DrawShrinkagePanel(
        SKCanvas canvas,
        SKRect panel,
        int totalLen,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var bodyFont = new SKFont(regular, 13f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        int activeCount = step.Found ? 1 : Math.Max(0, step.Right - step.Left + 1);
        canvas.DrawText("Search Space Halving (O(log n))", panel.Left + 16, panel.Top + 26, SKTextAlign.Left, headFont, headPaint);
        canvas.DrawText($"Remaining candidates: {activeCount} of {totalLen}", panel.Left + 16, panel.Top + 54, SKTextAlign.Left, bodyFont, mutedPaint);

        float barX = panel.Left + 16;
        float barY = panel.Top + 72;
        float barW = panel.Width - 32;
        float barH = 22f;

        var fullRect = new SKRect(barX, barY, barX + barW, barY + barH);
        using var bgPaint = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
        canvas.DrawRoundRect(fullRect, 6, 6, bgPaint);

        float frac = (float)activeCount / totalLen;
        var activeRect = new SKRect(barX, barY, barX + Math.Max(14f, barW * frac), barY + barH);
        using var fillPaint = new SKPaint
        {
            Color = step.Found ? RenderHelpers.Emerald : RenderHelpers.Amber,
            IsAntialias = true
        };
        canvas.DrawRoundRect(activeRect, 6, 6, fillPaint);
    }
}

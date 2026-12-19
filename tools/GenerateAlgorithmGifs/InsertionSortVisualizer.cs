using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class InsertionSortVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        int[] Values,
        int SortedEnd,
        int? PassI,
        int? PointerJ,
        int? ActiveKey,
        int? GapIndex,
        int? ShiftedFrom,
        int? ShiftedTo,
        int? InsertedIndex,
        int Comparisons,
        int Shifts,
        string ConditionText,
        string ActionText,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        int[] initial = [24, 11, 18, 35, 14, 27, 21];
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

    private static List<StepSnapshot> RunAndRecord(int[] input)
    {
        int[] arr = (int[])input.Clone();
        int n = arr.Length;
        var steps = new List<StepSnapshot>();
        int stepNum = 0;
        int comparisons = 0;
        int shifts = 0;

        steps.Add(new StepSnapshot(
            StepNumber: stepNum++,
            Title: "Initialize Sorted Prefix",
            Detail: $"Start with span[0] = {arr[0]} as the sorted prefix [0..0]. Begin at i = 1.",
            Values: (int[])arr.Clone(),
            SortedEnd: 0,
            PassI: null,
            PointerJ: null,
            ActiveKey: null,
            GapIndex: null,
            ShiftedFrom: null,
            ShiftedTo: null,
            InsertedIndex: null,
            Comparisons: comparisons,
            Shifts: shifts,
            ConditionText: "Sorted prefix: [0..0] (1 element)",
            ActionText: "Next: pick key = span[1] and insert into [0..0]",
            IsComplete: false,
            DelayMs: 1250));

        for (int i = 1; i < n; i++)
        {
            int key = arr[i];
            int j = i - 1;
            int gap = i;

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: $"Pass i = {i}: Pick key = {key}",
                Detail: $"Lift key = span[{i}] ({key}) into temporary slot and set j = {j}.",
                Values: (int[])arr.Clone(),
                SortedEnd: i - 1,
                PassI: i,
                PointerJ: j,
                ActiveKey: key,
                GapIndex: gap,
                ShiftedFrom: null,
                ShiftedTo: null,
                InsertedIndex: null,
                Comparisons: comparisons,
                Shifts: shifts,
                ConditionText: $"key = span[{i}] ({key}), j = {j}",
                ActionText: $"Compare span[{j}] ({arr[j]}) vs key ({key})",
                IsComplete: false,
                DelayMs: 1000));

            while (j >= 0)
            {
                comparisons++;
                if (arr[j] > key)
                {
                    int shiftedVal = arr[j];
                    int fromIdx = j;
                    int toIdx = j + 1;
                    arr[toIdx] = shiftedVal;
                    shifts++;
                    gap = fromIdx;
                    j--;

                    string nextCond = j >= 0
                        ? $"Next compare: span[{j}] = {arr[j]} vs key = {key}"
                        : "j = -1 < 0  ->  reached start of array";

                    steps.Add(new StepSnapshot(
                        StepNumber: stepNum++,
                        Title: $"Shift {shiftedVal} Right ([{fromIdx}] -> [{toIdx}])",
                        Detail: $"{shiftedVal} > {key}: move span[{fromIdx}] to span[{toIdx}], decrement j to {j}.",
                        Values: (int[])arr.Clone(),
                        SortedEnd: i,
                        PassI: i,
                        PointerJ: j,
                        ActiveKey: key,
                        GapIndex: gap,
                        ShiftedFrom: fromIdx,
                        ShiftedTo: toIdx,
                        InsertedIndex: null,
                        Comparisons: comparisons,
                        Shifts: shifts,
                        ConditionText: $"span[{fromIdx}] ({shiftedVal}) > key ({key})  ->  shifted",
                        ActionText: nextCond,
                        IsComplete: false,
                        DelayMs: 950));
                }
                else
                {
                    break;
                }
            }

            arr[j + 1] = key;
            int insertIdx = j + 1;
            string stopReason = j < 0
                ? $"j = -1 < 0  ->  insert key = {key} at [{insertIdx}]"
                : $"span[{j}] ({arr[j]}) <= {key}  ->  insert key at [{insertIdx}]";

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: $"Insert key = {key} at [{insertIdx}]",
                Detail: $"Place key = {key} into span[{insertIdx}]. Sorted prefix grows to [0..{i}].",
                Values: (int[])arr.Clone(),
                SortedEnd: i,
                PassI: i,
                PointerJ: j,
                ActiveKey: null,
                GapIndex: null,
                ShiftedFrom: null,
                ShiftedTo: null,
                InsertedIndex: insertIdx,
                Comparisons: comparisons,
                Shifts: shifts,
                ConditionText: stopReason,
                ActionText: $"Sorted prefix is now [0..{i}] ({i + 1} elements)",
                IsComplete: false,
                DelayMs: 1150));
        }

        steps.Add(new StepSnapshot(
            StepNumber: stepNum++,
            Title: "Array Fully Sorted!",
            Detail: $"All {n} elements are sorted in-place ({comparisons} comparisons, {shifts} shifts).",
            Values: (int[])arr.Clone(),
            SortedEnd: n - 1,
            PassI: null,
            PointerJ: null,
            ActiveKey: null,
            GapIndex: null,
            ShiftedFrom: null,
            ShiftedTo: null,
            InsertedIndex: null,
            Comparisons: comparisons,
            Shifts: shifts,
            ConditionText: "Loop finished (i == span.Length)",
            ActionText: $"Result: [{string.Join(", ", arr)}]",
            IsComplete: true,
            DelayMs: 3100));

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
            $"Insertion Sort  |  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var chartPanel = new SKRect(18, 88, Width - 18, 340);
        RenderHelpers.DrawRoundedPanel(canvas, chartPanel, 12);

        var statePanel = new SKRect(18, 352, 434, 448);
        RenderHelpers.DrawRoundedPanel(canvas, statePanel, 12);

        var opPanel = new SKRect(448, 352, Width - 18, 448);
        RenderHelpers.DrawRoundedPanel(canvas, opPanel, 12);

        DrawBarsPanel(canvas, chartPanel, step, bold, regular);
        DrawStatePanel(canvas, statePanel, step, bold, regular);
        DrawOperationPanel(canvas, opPanel, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.Emerald, "Sorted Prefix"),
            (RenderHelpers.Cyan, "Key Element"),
            (RenderHelpers.Amber, "Compare span[j]"),
            (RenderHelpers.Rose, "Shifted Right"),
            (RenderHelpers.NodeDefault, "Unsorted"),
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
        using var titleFont = new SKFont(bold, 13.5f);
        using var subFont = new SKFont(regular, 12.5f);
        using var valFont = new SKFont(bold, 14.5f);
        using var idxFont = new SKFont(regular, 12f);
        using var ptrFont = new SKFont(bold, 11.5f);
        using var keyFont = new SKFont(bold, 13f);

        using var primaryPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var emeraldTextPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };

        canvas.DrawText($"Array Span (n = {step.Values.Length})", panel.Left + 18, panel.Top + 24, SKTextAlign.Left, titleFont, primaryPaint);

        string prefixLabel = step.IsComplete
            ? $"Sorted: [0..{step.SortedEnd}] (complete)"
            : $"Sorted prefix: [0..{step.SortedEnd}]";
        canvas.DrawText(prefixLabel, panel.Right - 18, panel.Top + 24, SKTextAlign.Right, subFont, emeraldTextPaint);

        int n = step.Values.Length;
        const float barW = 76f;
        const float gap = 28f;
        float totalW = n * barW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        const float baseY = 286f;
        const float maxVal = 35f;
        const float maxBarH = 104f;

        // Subtle baseline
        using var basePaint = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 1.5f, IsAntialias = true };
        canvas.DrawLine(startX - 10, baseY, startX + totalW + 10, baseY, basePaint);

        for (int i = 0; i < n; i++)
        {
            float x = startX + i * (barW + gap);
            float centerX = x + barW / 2f;
            bool isGap = step.GapIndex == i;

            if (isGap && step.ActiveKey.HasValue)
            {
                // Draw dashed empty slot at the gap index
                float gapH = (step.ActiveKey.Value / maxVal) * (maxBarH - 16f) + 22f;
                var gapRect = new SKRect(x, baseY - gapH, x + barW, baseY);
                using var dashEffect = SKPathEffect.CreateDash([5, 4], 0);
                using var gapStroke = new SKPaint
                {
                    Color = RenderHelpers.Cyan.WithAlpha(180),
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = 1.8f,
                    PathEffect = dashEffect,
                    IsAntialias = true
                };
                canvas.DrawRoundRect(gapRect, 7, 7, gapStroke);
                canvas.DrawText("slot", centerX, baseY - gapH / 2f + 4f, SKTextAlign.Center, idxFont, mutedPaint);

                // Draw lifted key pill above the gap slot
                var keyRect = new SKRect(x - 2, 120, x + barW + 2, 146);
                using var keyFill = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };
                canvas.DrawRoundRect(keyRect, 7, 7, keyFill);

                using var darkText = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
                canvas.DrawText($"key={step.ActiveKey.Value}", centerX, 138, SKTextAlign.Center, keyFont, darkText);

                // Small vertical indicator line from key pill toward the empty slot
                using var dropPaint = new SKPaint { Color = RenderHelpers.Cyan.WithAlpha(170), StrokeWidth = 1.6f, IsAntialias = true };
                float arrowTop = 148f;
                float arrowBot = Math.Min(baseY - gapH - 6f, 168f);
                if (arrowBot > arrowTop + 4f)
                {
                    canvas.DrawLine(centerX, arrowTop, centerX, arrowBot, dropPaint);
                    canvas.DrawLine(centerX - 4f, arrowBot - 4f, centerX, arrowBot, dropPaint);
                    canvas.DrawLine(centerX + 4f, arrowBot - 4f, centerX, arrowBot, dropPaint);
                }
            }
            else
            {
                int val = step.Values[i];
                float barH = (val / maxVal) * (maxBarH - 16f) + 22f;
                var barRect = new SKRect(x, baseY - barH, x + barW, baseY);

                bool isInserted = step.InsertedIndex == i;
                bool isShifted = step.ShiftedTo == i;
                bool isCompareJ = !step.IsComplete && step.PointerJ == i && step.ActiveKey.HasValue;
                bool isSorted = step.IsComplete || i <= step.SortedEnd;

                SKColor fill = isInserted
                    ? RenderHelpers.Cyan
                    : isShifted
                        ? RenderHelpers.Rose
                        : isCompareJ
                            ? RenderHelpers.Amber
                            : isSorted
                                ? RenderHelpers.Emerald
                                : RenderHelpers.NodeDefault;

                SKColor border = isInserted
                    ? SKColor.Parse("#E0F2FE")
                    : isShifted
                        ? SKColor.Parse("#FECDD3")
                        : isCompareJ
                            ? SKColor.Parse("#FDE68A")
                            : isSorted
                                ? SKColor.Parse("#6EE7B7")
                                : SKColor.Parse("#475569");

                using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
                using var borderPaint = new SKPaint
                {
                    Color = border,
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = (isInserted || isShifted || isCompareJ) ? 2.2f : 1.4f,
                    IsAntialias = true
                };
                canvas.DrawRoundRect(barRect, 7, 7, fillPaint);
                canvas.DrawRoundRect(barRect, 7, 7, borderPaint);

                using var valPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
                canvas.DrawText(val.ToString(), centerX, baseY - barH - 7f, SKTextAlign.Center, valFont, valPaint);
            }

            // Index label below baseline
            canvas.DrawText($"[{i}]", centerX, baseY + 17f, SKTextAlign.Center, idxFont, mutedPaint);

            // Pointer pills below index
            var tags = new List<(string Label, SKColor Color)>();
            if (step.PointerJ == i)
                tags.Add(("j", RenderHelpers.Amber));
            if (step.PassI == i)
                tags.Add(("i", RenderHelpers.Cyan));
            if (step.InsertedIndex == i)
                tags.Add(("j+1", RenderHelpers.Cyan));

            if (tags.Count > 0)
            {
                string combined = string.Join(",", tags.Select(t => t.Label));
                SKColor badgeCol = tags[0].Color;
                float pillHalfW = combined.Length > 2 ? 24f : 16f;
                var pillRect = new SKRect(centerX - pillHalfW, baseY + 24f, centerX + pillHalfW, baseY + 42f);
                using var pillBg = new SKPaint { Color = badgeCol, IsAntialias = true };
                canvas.DrawRoundRect(pillRect, 4, 4, pillBg);

                using var pillText = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
                canvas.DrawText(combined, centerX, baseY + 37f, SKTextAlign.Center, ptrFont, pillText);
            }
        }

        // Shift arrow between ShiftedFrom and ShiftedTo
        if (step.ShiftedFrom.HasValue && step.ShiftedTo.HasValue)
        {
            float fromCx = startX + step.ShiftedFrom.Value * (barW + gap) + barW / 2f;
            float toCx = startX + step.ShiftedTo.Value * (barW + gap) + barW / 2f;
            float arrowX1 = fromCx + barW / 2f + 2f;
            float arrowX2 = toCx - barW / 2f - 2f;
            float arrowY = baseY - 26f;

            using var shiftPaint = new SKPaint
            {
                Color = RenderHelpers.Rose,
                StrokeWidth = 2.6f,
                StrokeCap = SKStrokeCap.Round,
                IsAntialias = true
            };
            canvas.DrawLine(arrowX1, arrowY, arrowX2, arrowY, shiftPaint);
            canvas.DrawLine(arrowX2 - 6f, arrowY - 5f, arrowX2, arrowY, shiftPaint);
            canvas.DrawLine(arrowX2 - 6f, arrowY + 5f, arrowX2, arrowY, shiftPaint);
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
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var cyanPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };

        canvas.DrawText("Loop State & Counters", panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);

        string iStr = step.PassI.HasValue ? step.PassI.Value.ToString() : "done";
        string jStr = step.PointerJ.HasValue ? step.PointerJ.Value.ToString() : "--";
        string keyStr = step.ActiveKey.HasValue
            ? step.ActiveKey.Value.ToString()
            : step.InsertedIndex.HasValue
                ? $"{step.Values[step.InsertedIndex.Value]} (placed)"
                : "--";

        canvas.DrawText($"i = {iStr}     j = {jStr}     key = {keyStr}", panel.Left + 16, panel.Top + 52, SKTextAlign.Left, bodyFont, cyanPaint);
        canvas.DrawText($"Comparisons: {step.Comparisons}     Shifts: {step.Shifts}", panel.Left + 16, panel.Top + 78, SKTextAlign.Left, bodyFont, mutedPaint);
    }

    private static void DrawOperationPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var bodyFont = new SKFont(regular, 13f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var emeraldPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };
        using var amberPaint = new SKPaint { Color = RenderHelpers.Amber, IsAntialias = true };

        canvas.DrawText("Comparison & Shift Decision", panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);
        canvas.DrawText(step.ConditionText, panel.Left + 16, panel.Top + 52, SKTextAlign.Left, bodyFont, step.IsComplete ? emeraldPaint : amberPaint);
        canvas.DrawText(step.ActionText, panel.Left + 16, panel.Top + 78, SKTextAlign.Left, bodyFont, step.IsComplete ? emeraldPaint : headPaint);
    }
}

using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class MergeSortVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private enum Phase
    {
        Initial,
        Divide,
        MergeStart,
        MergeStep,
        MergeDone,
        Sorted
    }

    private sealed record StepSnapshot(
        int StepNumber,
        Phase Phase,
        string Title,
        string Detail,
        int[] ArrayState,
        int[]? BufferState,
        int Left,
        int Mid,
        int Right,
        int? PtrI,
        int? PtrJ,
        int? PtrK,
        int? JustWrittenIndex,
        int? CompareLeftIndex,
        int? CompareRightIndex,
        string StateLine1,
        string StateLine2,
        string StateLine3,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        int[] initial = [38, 27, 43, 3, 9, 82, 10, 19];
        var steps = RunAndRecord(initial);
        var frames = new List<GifEncoder.GifFrame>(steps.Count);
        var (regular, bold) = RenderHelpers.LoadFonts();

        try
        {
            foreach (var step in steps)
            {
                var bmp = RenderFrame(step, bold, regular);
                frames.Add(new GifEncoder.GifFrame(bmp, step.DelayMs));
            }

            GifEncoder.Save(outputPath, frames);
        }
        finally
        {
            foreach (var frame in frames)
                frame.Bitmap.Dispose();
            regular.Dispose();
            bold.Dispose();
        }
    }

    private static List<StepSnapshot> RunAndRecord(int[] initial)
    {
        var array = (int[])initial.Clone();
        var buffer = new int[array.Length];
        var steps = new List<StepSnapshot>();
        int stepNum = 0;
        int comparisons = 0;

        steps.Add(new StepSnapshot(
            StepNumber: stepNum++,
            Phase: Phase.Initial,
            Title: "Initial Unsorted Array",
            Detail: "8 elements. Divide halves recursively, then merge sorted halves in O(n log n).",
            ArrayState: (int[])array.Clone(),
            BufferState: null,
            Left: 0,
            Mid: (array.Length - 1) / 2,
            Right: array.Length - 1,
            PtrI: null,
            PtrJ: null,
            PtrK: null,
            JustWrittenIndex: null,
            CompareLeftIndex: null,
            CompareRightIndex: null,
            StateLine1: $"Array length: n = {array.Length}",
            StateLine2: "Comparisons: 0",
            StateLine3: $"Next -> Divide [0..{array.Length - 1}]",
            DelayMs: 1300));

        Sort(0, array.Length - 1);
        return steps;

        void Sort(int left, int right)
        {
            if (left >= right)
                return;

            int mid = left + (right - left) / 2;

            // Record divide steps for ranges of size >= 4 to keep the animation crisp.
            if (right - left + 1 >= 4)
            {
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Phase: Phase.Divide,
                    Title: $"Divide [{left}..{right}] at mid = {mid}",
                    Detail: $"Split into left half [{left}..{mid}] and right half [{mid + 1}..{right}].",
                    ArrayState: (int[])array.Clone(),
                    BufferState: null,
                    Left: left,
                    Mid: mid,
                    Right: right,
                    PtrI: null,
                    PtrJ: null,
                    PtrK: null,
                    JustWrittenIndex: null,
                    CompareLeftIndex: null,
                    CompareRightIndex: null,
                    StateLine1: $"Divide [{left}..{right}] (mid = {mid})",
                    StateLine2: $"Left [{left}..{mid}] | Right [{mid + 1}..{right}]",
                    StateLine3: $"Comparisons so far: {comparisons}",
                    DelayMs: 950));
            }

            Sort(left, mid);
            Sort(mid + 1, right);
            Merge(left, mid, right);
        }

        void Merge(int left, int mid, int right)
        {
            int len = right - left + 1;
            Array.Copy(array, left, buffer, left, len);

            int i = left;
            int j = mid + 1;
            int k = left;

            if (len >= 4)
            {
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Phase: Phase.MergeStart,
                    Title: $"Begin Merge [{left}..{right}]",
                    Detail: $"Copy [{left}..{right}] to buffer. Compare fronts of [{left}..{mid}] and [{mid + 1}..{right}].",
                    ArrayState: (int[])array.Clone(),
                    BufferState: (int[])buffer.Clone(),
                    Left: left,
                    Mid: mid,
                    Right: right,
                    PtrI: i,
                    PtrJ: j,
                    PtrK: k,
                    JustWrittenIndex: null,
                    CompareLeftIndex: i,
                    CompareRightIndex: j,
                    StateLine1: $"Merge [{left}..{mid}] & [{mid + 1}..{right}]",
                    StateLine2: $"i = {i}, j = {j}, k = {k} | Cmp: {comparisons}",
                    StateLine3: $"Compare buffer[{i}]={buffer[i]} vs buffer[{j}]={buffer[j]}",
                    DelayMs: 1050));
            }

            while (i <= mid && j <= right)
            {
                comparisons++;
                int picked;
                string cmpText;

                if (buffer[i] <= buffer[j])
                {
                    picked = buffer[i];
                    cmpText = $"{buffer[i]} <= {buffer[j]}";
                    array[k++] = buffer[i++];
                }
                else
                {
                    picked = buffer[j];
                    cmpText = $"{buffer[j]} < {buffer[i]}";
                    array[k++] = buffer[j++];
                }

                bool recordMidStep =
                    (len == 4 && k == left + 2) ||
                    (len == 8 && (k <= 4 || k == 6));

                if (recordMidStep)
                {
                    int? nextI = i <= mid ? i : null;
                    int? nextJ = j <= right ? j : null;
                    int? cmpL = (nextI.HasValue && nextJ.HasValue) ? nextI : null;
                    int? cmpR = (nextI.HasValue && nextJ.HasValue) ? nextJ : null;

                    steps.Add(new StepSnapshot(
                        StepNumber: stepNum++,
                        Phase: Phase.MergeStep,
                        Title: $"Merge [{left}..{right}]: Place {picked} at [{k - 1}]",
                        Detail: $"{cmpText} -> write {picked} to array[{k - 1}], advance k to {k}.",
                        ArrayState: (int[])array.Clone(),
                        BufferState: (int[])buffer.Clone(),
                        Left: left,
                        Mid: mid,
                        Right: right,
                        PtrI: nextI,
                        PtrJ: nextJ,
                        PtrK: k,
                        JustWrittenIndex: k - 1,
                        CompareLeftIndex: cmpL,
                        CompareRightIndex: cmpR,
                        StateLine1: $"Merge [{left}..{right}] (mid = {mid})",
                        StateLine2: $"i = {(nextI?.ToString() ?? "-")}, j = {(nextJ?.ToString() ?? "-")}, k = {k} | Cmp: {comparisons}",
                        StateLine3: $"{cmpText} -> array[{k - 1}] = {picked}",
                        DelayMs: 1000));
                }
            }

            while (i <= mid)
                array[k++] = buffer[i++];

            bool isFinal = left == 0 && right == array.Length - 1;
            string mergedValues = string.Join(", ", array[left..(right + 1)]);

            if (isFinal)
            {
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Phase: Phase.Sorted,
                    Title: "Array Sorted!",
                    Detail: $"Merge [0..{right}] complete in {comparisons} comparisons. Output is stable and sorted.",
                    ArrayState: (int[])array.Clone(),
                    BufferState: null,
                    Left: 0,
                    Mid: mid,
                    Right: right,
                    PtrI: null,
                    PtrJ: null,
                    PtrK: null,
                    JustWrittenIndex: null,
                    CompareLeftIndex: null,
                    CompareRightIndex: null,
                    StateLine1: $"All {array.Length} elements sorted in O(n log n)",
                    StateLine2: $"Total comparisons: {comparisons}",
                    StateLine3: $"[{mergedValues}]",
                    DelayMs: 3000));
            }
            else
            {
                steps.Add(new StepSnapshot(
                    StepNumber: stepNum++,
                    Phase: Phase.MergeDone,
                    Title: $"Merged [{left}..{right}]",
                    Detail: $"Subarray [{left}..{right}] is now sorted: [{mergedValues}].",
                    ArrayState: (int[])array.Clone(),
                    BufferState: null,
                    Left: left,
                    Mid: mid,
                    Right: right,
                    PtrI: null,
                    PtrJ: null,
                    PtrK: null,
                    JustWrittenIndex: null,
                    CompareLeftIndex: null,
                    CompareRightIndex: null,
                    StateLine1: $"Sorted [{left}..{right}] (len = {len})",
                    StateLine2: $"Comparisons so far: {comparisons}",
                    StateLine3: $"Values: [{mergedValues}]",
                    DelayMs: len == 2 ? 950 : 1100));
            }
        }
    }

    private static SKBitmap RenderFrame(StepSnapshot step, SKTypeface bold, SKTypeface regular)
    {
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bmp = new SKBitmap(info);
        using var canvas = new SKCanvas(bmp);

        canvas.Clear(RenderHelpers.Bg);

        RenderHelpers.DrawHeader(
            canvas,
            Width,
            $"Merge Sort  |  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var arrayPanel = new SKRect(18, 88, Width - 18, 318);
        RenderHelpers.DrawRoundedPanel(canvas, arrayPanel, 12);

        var bufferPanel = new SKRect(18, 330, 530, 446);
        RenderHelpers.DrawRoundedPanel(canvas, bufferPanel, 12);

        var statePanel = new SKRect(544, 330, Width - 18, 446);
        RenderHelpers.DrawRoundedPanel(canvas, statePanel, 12);

        DrawMainArray(canvas, arrayPanel, step, bold, regular);
        DrawBufferPanel(canvas, bufferPanel, step, bold, regular);
        DrawStatePanel(canvas, statePanel, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Inactive / Pending"),
            (RenderHelpers.Cyan, "Left [left..mid]"),
            (RenderHelpers.Amber, "Right [mid+1..right]"),
            (RenderHelpers.Rose, "Compare / Write"),
            (RenderHelpers.Emerald, "Merged / Sorted"),
        ]);

        return bmp;
    }

    private static void DrawMainArray(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var valFont = new SKFont(bold, 14f);
        using var idxFont = new SKFont(regular, 11.5f);
        using var tagFont = new SKFont(bold, 11f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText($"Main Array (array[0..{step.ArrayState.Length - 1}])", panel.Left + 18, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);

        int n = step.ArrayState.Length;
        const float barW = 68f;
        const float gap = 24f;
        float totalW = n * barW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float barBottom = panel.Bottom - 44f;
        const float minBarH = 22f;
        const float maxBarH = 122f;
        int maxVal = 82;

        // Active range bracket and mid split marker
        if (step.Phase != Phase.Initial && step.Phase != Phase.Sorted)
        {
            float bx1 = startX + step.Left * (barW + gap);
            float bx2 = startX + step.Right * (barW + gap) + barW;
            float by = panel.Top + 38f;
            SKColor bracketColor = step.Phase == Phase.MergeDone ? RenderHelpers.Emerald : RenderHelpers.TextMuted;

            using var bracketPaint = new SKPaint { Color = bracketColor, StrokeWidth = 1.8f, IsAntialias = true };
            canvas.DrawLine(bx1, by, bx2, by, bracketPaint);
            canvas.DrawLine(bx1, by, bx1, by + 6f, bracketPaint);
            canvas.DrawLine(bx2, by, bx2, by + 6f, bracketPaint);

            if (step.Phase == Phase.Divide || step.Phase == Phase.MergeStart || step.Phase == Phase.MergeStep)
            {
                float splitX = startX + step.Mid * (barW + gap) + barW + gap / 2f;
                using var dashEffect = SKPathEffect.CreateDash([4f, 4f], 0f);
                using var splitPaint = new SKPaint
                {
                    Color = RenderHelpers.PanelBorder,
                    StrokeWidth = 1.6f,
                    IsAntialias = true,
                    PathEffect = dashEffect
                };
                canvas.DrawLine(splitX, by + 2f, splitX, barBottom, splitPaint);
            }
        }

        for (int idx = 0; idx < n; idx++)
        {
            int val = step.ArrayState[idx];
            float x = startX + idx * (barW + gap);
            float barH = minBarH + (val / (float)maxVal) * (maxBarH - minBarH);
            float barTop = barBottom - barH;
            var barRect = new SKRect(x, barTop, x + barW, barBottom);

            var (fill, border, borderWidth, valColor) = GetMainBarStyle(step, idx);

            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = borderWidth
            };
            canvas.DrawRoundRect(barRect, 6, 6, fillPaint);
            canvas.DrawRoundRect(barRect, 6, 6, borderPaint);

            using var valPaint = new SKPaint { Color = valColor, IsAntialias = true };
            canvas.DrawText(val.ToString(), x + barW / 2f, barTop - 6f, SKTextAlign.Center, valFont, valPaint);
            canvas.DrawText(idx.ToString(), x + barW / 2f, barBottom + 16f, SKTextAlign.Center, idxFont, mutedPaint);

            if (step.PtrK == idx)
                DrawPill(canvas, x + barW / 2f, barBottom + 31f, 26f, "k", RenderHelpers.Rose, tagFont);
        }
    }

    private static (SKColor Fill, SKColor Border, float BorderWidth, SKColor ValColor) GetMainBarStyle(StepSnapshot step, int idx)
    {
        if (step.Phase == Phase.Sorted)
            return (RenderHelpers.Emerald, SKColor.Parse("#6EE7B7"), 1.8f, RenderHelpers.TextPrimary);

        if (step.Phase == Phase.Initial)
            return (RenderHelpers.NodeDefault, SKColor.Parse("#475569"), 1.5f, RenderHelpers.TextPrimary);

        bool inRange = idx >= step.Left && idx <= step.Right;
        if (!inRange)
            return (SKColor.Parse("#182234"), SKColor.Parse("#293548"), 1.2f, RenderHelpers.TextMuted);

        if (step.Phase == Phase.Divide || step.Phase == Phase.MergeStart)
        {
            bool isLeft = idx <= step.Mid;
            SKColor halfColor = isLeft ? RenderHelpers.Cyan : RenderHelpers.Amber;
            SKColor borderColor = step.PtrK == idx ? RenderHelpers.Rose : SKColor.Parse("#E2E8F0");
            float bw = step.PtrK == idx ? 2.4f : 1.5f;
            return (halfColor, borderColor, bw, RenderHelpers.TextPrimary);
        }

        if (step.Phase == Phase.MergeDone)
            return (RenderHelpers.Emerald, SKColor.Parse("#6EE7B7"), 1.8f, RenderHelpers.TextPrimary);

        // Phase.MergeStep
        if (step.JustWrittenIndex == idx)
            return (RenderHelpers.Rose, SKColor.Parse("#FDA4AF"), 2.2f, RenderHelpers.TextPrimary);

        if (step.PtrK.HasValue && idx < step.PtrK.Value)
            return (RenderHelpers.Emerald, SKColor.Parse("#6EE7B7"), 1.6f, RenderHelpers.TextPrimary);

        bool isTargetK = step.PtrK == idx;
        return (
            RenderHelpers.NodeDefault,
            isTargetK ? RenderHelpers.Rose : SKColor.Parse("#475569"),
            isTargetK ? 2.2f : 1.4f,
            RenderHelpers.TextMuted);
    }

    private static void DrawBufferPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13f);
        using var cellFont = new SKFont(bold, 14f);
        using var tagFont = new SKFont(bold, 11f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        string headerText = step.BufferState is null
            ? "Auxiliary Buffer (buffer[0..7]) - Idle"
            : $"Auxiliary Buffer (buffer[{step.Left}..{step.Right}]) - O(n) Space";
        canvas.DrawText(headerText, panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);

        int n = step.ArrayState.Length;
        const float cellW = 48f;
        const float cellH = 38f;
        const float gap = 10f;
        float totalW = n * cellW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float cellY = panel.Top + 42f;

        for (int idx = 0; idx < n; idx++)
        {
            float x = startX + idx * (cellW + gap);
            var cellRect = new SKRect(x, cellY, x + cellW, cellY + cellH);

            bool active = step.BufferState is not null && idx >= step.Left && idx <= step.Right;
            if (!active)
            {
                using var bgPaint = new SKPaint { Color = SKColor.Parse("#131B2E"), IsAntialias = true };
                using var bdPaint = new SKPaint { Color = SKColor.Parse("#293548"), IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
                canvas.DrawRoundRect(cellRect, 6, 6, bgPaint);
                canvas.DrawRoundRect(cellRect, 6, 6, bdPaint);
                canvas.DrawText("-", x + cellW / 2f, cellY + 24f, SKTextAlign.Center, cellFont, mutedPaint);
                continue;
            }

            bool isLeftHalf = idx <= step.Mid;
            bool consumed = isLeftHalf
                ? (!step.PtrI.HasValue || idx < step.PtrI.Value)
                : (!step.PtrJ.HasValue || idx < step.PtrJ.Value);
            bool isPtr = idx == step.PtrI || idx == step.PtrJ;
            bool isCompared = idx == step.CompareLeftIndex || idx == step.CompareRightIndex;

            SKColor fill = consumed
                ? SKColor.Parse("#162032")
                : isPtr
                    ? (isLeftHalf ? RenderHelpers.Cyan : RenderHelpers.Amber)
                    : (isLeftHalf ? SKColor.Parse("#0C4A6E") : SKColor.Parse("#78350F"));

            SKColor border = isCompared
                ? RenderHelpers.Rose
                : consumed
                    ? SKColor.Parse("#293548")
                    : (isLeftHalf ? RenderHelpers.Cyan : RenderHelpers.Amber);

            SKColor txtColor = consumed
                ? SKColor.Parse("#475569")
                : isPtr
                    ? SKColor.Parse("#0F172A")
                    : RenderHelpers.TextPrimary;

            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = isCompared ? 2.4f : 1.5f
            };
            using var txtPaint = new SKPaint { Color = txtColor, IsAntialias = true };

            canvas.DrawRoundRect(cellRect, 6, 6, fillPaint);
            canvas.DrawRoundRect(cellRect, 6, 6, borderPaint);
            canvas.DrawText(step.BufferState![idx].ToString(), x + cellW / 2f, cellY + 24f, SKTextAlign.Center, cellFont, txtPaint);

            if (idx == step.PtrI)
                DrawPill(canvas, x + cellW / 2f, cellY + cellH + 16f, 24f, "i", RenderHelpers.Cyan, tagFont);
            else if (idx == step.PtrJ)
                DrawPill(canvas, x + cellW / 2f, cellY + cellH + 16f, 24f, "j", RenderHelpers.Amber, tagFont);
        }
    }

    private static void DrawStatePanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13f);
        using var bodyFont = new SKFont(regular, 12.5f);
        using var boldBodyFont = new SKFont(bold, 12.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        SKColor accentColor = step.Phase switch
        {
            Phase.Sorted or Phase.MergeDone => RenderHelpers.Emerald,
            Phase.MergeStep or Phase.MergeStart => RenderHelpers.Rose,
            Phase.Divide => RenderHelpers.Cyan,
            _ => RenderHelpers.TextPrimary
        };
        using var accentPaint = new SKPaint { Color = accentColor, IsAntialias = true };

        canvas.DrawText("Divide & Merge State", panel.Left + 16, panel.Top + 24, SKTextAlign.Left, headFont, headPaint);
        canvas.DrawText(step.StateLine1, panel.Left + 16, panel.Top + 50, SKTextAlign.Left, boldBodyFont, headPaint);
        canvas.DrawText(step.StateLine2, panel.Left + 16, panel.Top + 74, SKTextAlign.Left, bodyFont, mutedPaint);
        canvas.DrawText(step.StateLine3, panel.Left + 16, panel.Top + 98, SKTextAlign.Left, boldBodyFont, accentPaint);
    }

    private static void DrawPill(
        SKCanvas canvas,
        float centerX,
        float centerY,
        float width,
        string label,
        SKColor bgColor,
        SKFont font)
    {
        var rect = new SKRect(centerX - width / 2f, centerY - 8f, centerX + width / 2f, centerY + 8f);
        using var bgPaint = new SKPaint { Color = bgColor, IsAntialias = true };
        using var txtPaint = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
        canvas.DrawRoundRect(rect, 4, 4, bgPaint);
        canvas.DrawText(label, centerX, centerY + 4f, SKTextAlign.Center, font, txtPaint);
    }
}

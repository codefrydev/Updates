using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class CountingSortVisualizer
{
    private const int Width = 900;
    private const int Height = 500;
    private const int KeyRange = 6; // Keys in [0..5]

    private enum Phase
    {
        Init,
        Count,
        PrefixSum,
        Place,
        Done
    }

    private sealed record Item(int Key, string Tag);

    private sealed record StepSnapshot(
        int StepNumber,
        Phase Phase,
        string Title,
        string Detail,
        int? ActiveInputIndex,
        bool[] InputPlaced,
        int[] Count,
        int? ActiveCountIndex,
        int? ReadCountIndex,
        string CountOpText,
        Item?[] Output,
        int? ActiveOutputIndex,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        Item[] items =
        [
            new(4, ""),
            new(2, "a"),
            new(0, ""),
            new(2, "b"),
            new(5, ""),
            new(3, ""),
            new(2, "c")
        ];

        var steps = RunAndRecord(items);
        var frames = new List<GifEncoder.GifFrame>(steps.Count);

        try
        {
            foreach (var step in steps)
            {
                var bmp = RenderFrame(items, step);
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

    private static List<StepSnapshot> RunAndRecord(Item[] items)
    {
        var steps = new List<StepSnapshot>();
        int stepNum = 0;
        int n = items.Length;
        var count = new int[KeyRange];
        var output = new Item?[n];
        var placed = new bool[n];

        steps.Add(new StepSnapshot(
            StepNumber: stepNum++,
            Phase: Phase.Init,
            Title: "Initialize Count & Output Arrays",
            Detail: $"Input has n = {n} items with keys in [0..{KeyRange - 1}]. Zero count[0..{KeyRange - 1}].",
            ActiveInputIndex: null,
            InputPlaced: (bool[])placed.Clone(),
            Count: (int[])count.Clone(),
            ActiveCountIndex: null,
            ReadCountIndex: null,
            CountOpText: "count[0..5] = 0",
            Output: (Item?[])output.Clone(),
            ActiveOutputIndex: null,
            DelayMs: 1250));

        // Phase 1: Count frequencies
        for (int i = 0; i < n; i++)
        {
            int key = items[i].Key;
            count[key]++;
            string label = FormatItem(items[i]);

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Phase: Phase.Count,
                Title: $"Count Frequencies (i = {i})",
                Detail: $"Read input[{i}] = {label} (key {key}). Increment count[{key}] -> {count[key]}.",
                ActiveInputIndex: i,
                InputPlaced: (bool[])placed.Clone(),
                Count: (int[])count.Clone(),
                ActiveCountIndex: key,
                ReadCountIndex: null,
                CountOpText: $"count[{key}]++  ->  {count[key]}",
                Output: (Item?[])output.Clone(),
                ActiveOutputIndex: null,
                DelayMs: 950));
        }

        // Phase 2: Prefix sums
        for (int j = 1; j < KeyRange; j++)
        {
            int prev = count[j - 1];
            int curr = count[j];
            count[j] = curr + prev;

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Phase: Phase.PrefixSum,
                Title: $"Prefix Sums (j = {j})",
                Detail: $"count[{j}] = {curr} + count[{j - 1}] ({prev}) = {count[j]} (1-based end index).",
                ActiveInputIndex: null,
                InputPlaced: (bool[])placed.Clone(),
                Count: (int[])count.Clone(),
                ActiveCountIndex: j,
                ReadCountIndex: j - 1,
                CountOpText: $"count[{j}] = {curr} + {prev} = {count[j]}",
                Output: (Item?[])output.Clone(),
                ActiveOutputIndex: null,
                DelayMs: 1050));
        }

        // Phase 3: Stable placement in reverse order
        for (int i = n - 1; i >= 0; i--)
        {
            Item item = items[i];
            int key = item.Key;
            int dest = --count[key];
            output[dest] = item;
            placed[i] = true;
            string label = FormatItem(item);

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Phase: Phase.Place,
                Title: $"Stable Placement (i = {i}, reverse)",
                Detail: $"Take input[{i}] = {label}. --count[{key}] -> {dest}, write output[{dest}] = {label}.",
                ActiveInputIndex: i,
                InputPlaced: (bool[])placed.Clone(),
                Count: (int[])count.Clone(),
                ActiveCountIndex: key,
                ReadCountIndex: null,
                CountOpText: $"--count[{key}] -> {dest}  ->  output[{dest}]",
                Output: (Item?[])output.Clone(),
                ActiveOutputIndex: dest,
                DelayMs: 1150));
        }

        steps.Add(new StepSnapshot(
            StepNumber: stepNum++,
            Phase: Phase.Done,
            Title: "Sorted & Stable Output Complete!",
            Detail: "Equal keys (2a, 2b, 2c) kept their original order in O(n + k) time.",
            ActiveInputIndex: null,
            InputPlaced: (bool[])placed.Clone(),
            Count: (int[])count.Clone(),
            ActiveCountIndex: null,
            ReadCountIndex: null,
            CountOpText: "All items placed",
            Output: (Item?[])output.Clone(),
            ActiveOutputIndex: null,
            DelayMs: 3000));

        return steps;
    }

    private static string FormatItem(Item item) =>
        string.IsNullOrEmpty(item.Tag) ? item.Key.ToString() : $"{item.Key}{item.Tag}";

    private static SKBitmap RenderFrame(Item[] items, StepSnapshot step)
    {
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bmp = new SKBitmap(info);
        using var canvas = new SKCanvas(bmp);

        var (regular, bold) = RenderHelpers.LoadFonts();
        canvas.Clear(RenderHelpers.Bg);

        RenderHelpers.DrawHeader(
            canvas,
            Width,
            $"Counting Sort  |  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var inputPanel = new SKRect(18, 84, Width - 18, 198);
        var countPanel = new SKRect(18, 208, Width - 18, 324);
        var outputPanel = new SKRect(18, 334, Width - 18, 450);

        RenderHelpers.DrawRoundedPanel(canvas, inputPanel, 12);
        RenderHelpers.DrawRoundedPanel(canvas, countPanel, 12);
        RenderHelpers.DrawRoundedPanel(canvas, outputPanel, 12);

        DrawInputPanel(canvas, inputPanel, items, step, bold, regular);
        DrawCountPanel(canvas, countPanel, step, bold, regular);
        DrawOutputPanel(canvas, outputPanel, items.Length, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Pending / Unchanged"),
            (RenderHelpers.Cyan, "Active Element / Bucket"),
            (RenderHelpers.Amber, "Prefix Read (j - 1)"),
            (RenderHelpers.Emerald, "Placed / Sorted"),
        ]);

        return bmp;
    }

    private static void DrawInputPanel(
        SKCanvas canvas,
        SKRect panel,
        Item[] items,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var subFont = new SKFont(regular, 12.5f);
        using var idxFont = new SKFont(regular, 11.5f);
        using var valFont = new SKFont(bold, 18f);
        using var tagFont = new SKFont(bold, 11f);

        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var cyanPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };

        canvas.DrawText($"Input Array (n = {items.Length})", panel.Left + 16, panel.Top + 22, SKTextAlign.Left, headFont, headPaint);

        string scanNote = step.Phase switch
        {
            Phase.Count => "Scan: left -> right (0 .. n-1)",
            Phase.Place => "Scan: right -> left (n-1 .. 0, preserves stability)",
            Phase.Done => "All 7 items processed",
            _ => "Keys in [0..5]; 2a, 2b, 2c mark equal keys"
        };
        canvas.DrawText(scanNote, panel.Right - 16, panel.Top + 22, SKTextAlign.Right, subFont,
            step.Phase is Phase.Count or Phase.Place ? cyanPaint : mutedPaint);

        const float cellW = 72f;
        const float cellH = 48f;
        const float gap = 14f;
        float totalW = items.Length * cellW + (items.Length - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float cellY = panel.Top + 52f;

        for (int i = 0; i < items.Length; i++)
        {
            float x = startX + i * (cellW + gap);
            bool isActive = step.ActiveInputIndex == i;
            bool isPlaced = step.InputPlaced[i] && !isActive;

            SKColor fill = isActive
                ? RenderHelpers.Cyan
                : isPlaced
                    ? SKColor.Parse("#131B2E")
                    : SKColor.Parse("#293548");

            SKColor border = isActive
                ? SKColor.Parse("#E0F2FE")
                : isPlaced
                    ? SKColor.Parse("#334155")
                    : RenderHelpers.PanelBorder;

            SKColor textCol = isActive
                ? SKColor.Parse("#0F172A")
                : isPlaced
                    ? SKColor.Parse("#64748B")
                    : RenderHelpers.TextPrimary;

            string idxText = isActive ? $"i={i}" : i.ToString();
            canvas.DrawText(idxText, x + cellW / 2f, cellY - 7f, SKTextAlign.Center, idxFont, isActive ? cyanPaint : mutedPaint);

            DrawItemCell(canvas, new SKRect(x, cellY, x + cellW, cellY + cellH), items[i], fill, border, textCol, isActive ? 2.4f : 1.5f, valFont, tagFont);
        }
    }

    private static void DrawCountPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var subFont = new SKFont(regular, 12.5f);
        using var idxFont = new SKFont(regular, 11.5f);
        using var valFont = new SKFont(bold, 18f);

        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var cyanPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };

        string title = step.Phase switch
        {
            Phase.PrefixSum => "Count Array -> Prefix Sums",
            Phase.Place or Phase.Done => "Count Array (write positions)",
            _ => "Count Array (frequencies)"
        };
        canvas.DrawText(title, panel.Left + 16, panel.Top + 22, SKTextAlign.Left, headFont, headPaint);
        canvas.DrawText(step.CountOpText, panel.Right - 16, panel.Top + 22, SKTextAlign.Right, subFont,
            step.ActiveCountIndex.HasValue ? cyanPaint : mutedPaint);

        const float cellW = 76f;
        const float cellH = 48f;
        const float gap = 18f;
        float totalW = KeyRange * cellW + (KeyRange - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float cellY = panel.Top + 54f;

        for (int j = 0; j < KeyRange; j++)
        {
            float x = startX + j * (cellW + gap);
            bool isActive = step.ActiveCountIndex == j;
            bool isRead = step.ReadCountIndex == j;

            SKColor fill = isActive
                ? RenderHelpers.Cyan
                : isRead
                    ? RenderHelpers.Amber
                    : SKColor.Parse("#293548");

            SKColor border = isActive
                ? SKColor.Parse("#E0F2FE")
                : isRead
                    ? SKColor.Parse("#FDE68A")
                    : RenderHelpers.PanelBorder;

            SKColor textCol = (isActive || isRead)
                ? SKColor.Parse("#0F172A")
                : RenderHelpers.TextPrimary;

            string keyLabel = isActive && step.Phase == Phase.PrefixSum ? $"j={j}" : $"key {j}";
            using var labelPaint = new SKPaint
            {
                Color = isActive ? RenderHelpers.Cyan : isRead ? RenderHelpers.Amber : RenderHelpers.TextMuted,
                IsAntialias = true
            };
            canvas.DrawText(keyLabel, x + cellW / 2f, cellY - 7f, SKTextAlign.Center, idxFont, labelPaint);

            var rect = new SKRect(x, cellY, x + cellW, cellY + cellH);
            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = (isActive || isRead) ? 2.4f : 1.5f
            };
            canvas.DrawRoundRect(rect, 8, 8, fillPaint);
            canvas.DrawRoundRect(rect, 8, 8, borderPaint);

            using var valPaint = new SKPaint { Color = textCol, IsAntialias = true };
            canvas.DrawText(step.Count[j].ToString(), x + cellW / 2f, cellY + 30f, SKTextAlign.Center, valFont, valPaint);
        }
    }

    private static void DrawOutputPanel(
        SKCanvas canvas,
        SKRect panel,
        int n,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var subFont = new SKFont(regular, 12.5f);
        using var idxFont = new SKFont(regular, 11.5f);
        using var valFont = new SKFont(bold, 18f);
        using var tagFont = new SKFont(bold, 11f);

        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var emeraldPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };

        int placedCount = step.Output.Count(x => x is not null);
        canvas.DrawText("Output Array (sorted, stable)", panel.Left + 16, panel.Top + 22, SKTextAlign.Left, headFont, headPaint);

        string statusText = step.Phase == Phase.Done
            ? "Result: [0, 2a, 2b, 2c, 3, 4, 5]"
            : $"Placed: {placedCount} / {n}";
        canvas.DrawText(statusText, panel.Right - 16, panel.Top + 22, SKTextAlign.Right, subFont,
            step.Phase == Phase.Done ? emeraldPaint : mutedPaint);

        const float cellW = 72f;
        const float cellH = 48f;
        const float gap = 14f;
        float totalW = n * cellW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;
        float cellY = panel.Top + 54f;

        for (int i = 0; i < n; i++)
        {
            float x = startX + i * (cellW + gap);
            Item? item = step.Output[i];
            bool isJustPlaced = step.ActiveOutputIndex == i;
            bool isDone = step.Phase == Phase.Done;

            canvas.DrawText(i.ToString(), x + cellW / 2f, cellY - 7f, SKTextAlign.Center, idxFont,
                isJustPlaced ? emeraldPaint : mutedPaint);

            var rect = new SKRect(x, cellY, x + cellW, cellY + cellH);

            if (item is null)
            {
                using var emptyFill = new SKPaint { Color = SKColor.Parse("#131B2E"), IsAntialias = true };
                using var emptyBorder = new SKPaint { Color = SKColor.Parse("#334155"), IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f };
                canvas.DrawRoundRect(rect, 8, 8, emptyFill);
                canvas.DrawRoundRect(rect, 8, 8, emptyBorder);

                using var dashPaint = new SKPaint { Color = SKColor.Parse("#475569"), IsAntialias = true };
                canvas.DrawText("-", x + cellW / 2f, cellY + 30f, SKTextAlign.Center, valFont, dashPaint);
            }
            else
            {
                SKColor fill = (isJustPlaced || isDone) ? RenderHelpers.Emerald : SKColor.Parse("#1E3A34");
                SKColor border = (isJustPlaced || isDone) ? SKColor.Parse("#6EE7B7") : RenderHelpers.Emerald;
                SKColor textCol = (isJustPlaced || isDone) ? SKColor.Parse("#0F172A") : RenderHelpers.TextPrimary;

                DrawItemCell(canvas, rect, item, fill, border, textCol, isJustPlaced ? 2.4f : 1.6f, valFont, tagFont);
            }
        }
    }

    private static void DrawItemCell(
        SKCanvas canvas,
        SKRect rect,
        Item item,
        SKColor fill,
        SKColor border,
        SKColor textCol,
        float strokeWidth,
        SKFont valFont,
        SKFont tagFont)
    {
        using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
        using var borderPaint = new SKPaint
        {
            Color = border,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = strokeWidth
        };
        canvas.DrawRoundRect(rect, 8, 8, fillPaint);
        canvas.DrawRoundRect(rect, 8, 8, borderPaint);

        using var valPaint = new SKPaint { Color = textCol, IsAntialias = true };
        if (string.IsNullOrEmpty(item.Tag))
        {
            canvas.DrawText(item.Key.ToString(), rect.MidX, rect.Top + 30f, SKTextAlign.Center, valFont, valPaint);
        }
        else
        {
            canvas.DrawText(item.Key.ToString(), rect.MidX - 6f, rect.Top + 30f, SKTextAlign.Center, valFont, valPaint);
            using var tagPaint = new SKPaint { Color = textCol, IsAntialias = true };
            canvas.DrawText(item.Tag, rect.MidX + 8f, rect.Top + 34f, SKTextAlign.Left, tagFont, tagPaint);
        }
    }
}

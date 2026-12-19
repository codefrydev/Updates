using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal readonly record struct VisualizerEntry(string Key, string FileName, Action<string> Generator);

internal enum BarCellState
{
    Default,
    Active,
    Compare,
    Swap,
    Pivot,
    Sorted,
    Aux
}

internal enum NodeVisState
{
    Default,
    Active,
    Queued,
    Visited,
    Path,
    Rejected,
    Highlight
}

internal enum EdgeVisState
{
    Default,
    Active,
    Relaxed,
    Path,
    Rejected,
    Dashed
}

internal record GraphNode(
    string Id,
    float X,
    float Y,
    string Label,
    string? SubLabel = null,
    NodeVisState State = NodeVisState.Default);

internal record GraphEdge(
    int From,
    int To,
    string? Label = null,
    EdgeVisState State = EdgeVisState.Default,
    bool Directed = true,
    float CurveOffset = 0f);

internal record TreeNodeVis(
    float X,
    float Y,
    string Label,
    string? SubLabel = null,
    NodeVisState State = NodeVisState.Default,
    int? ParentIndex = null,
    string? EdgeLabel = null);

internal readonly record struct PlotViewport(SKRect Bounds, double XMin, double XMax, double YMin, double YMax)
{
    public float MapX(double x)
    {
        double span = XMax - XMin;
        if (Math.Abs(span) < 1e-12)
            return Bounds.MidX;
        double t = (x - XMin) / span;
        return (float)(Bounds.Left + t * Bounds.Width);
    }

    public float MapY(double y)
    {
        double span = YMax - YMin;
        if (Math.Abs(span) < 1e-12)
            return Bounds.MidY;
        double t = (y - YMin) / span;
        return (float)(Bounds.Bottom - t * Bounds.Height);
    }

    public SKPoint Map(double x, double y) => new(MapX(x), MapY(y));
}

internal static class VisualizerPrimitives
{
    public const int Width = 900;
    public const int Height = 500;

    public static readonly SKColor Violet = SKColor.Parse("#A78BFA");
    public static readonly SKColor Slate = SKColor.Parse("#475569");
    public static readonly SKColor Teal = SKColor.Parse("#14B8A6");

    private static readonly SKColor DarkText = SKColor.Parse("#0F172A");

    public static void RenderAndSave(
        string outputPath,
        int frameCount,
        Func<int, int> delayMsForFrame,
        Action<SKCanvas, int, SKTypeface, SKTypeface> drawFrame)
    {
        if (frameCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(frameCount), "Frame count must be positive.");

        var (regular, bold) = RenderHelpers.GetSharedFonts();
        var frames = new List<GifEncoder.GifFrame>(frameCount);
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);

        try
        {
            for (int i = 0; i < frameCount; i++)
            {
                var bmp = new SKBitmap(info);
                using var canvas = new SKCanvas(bmp);
                canvas.Clear(RenderHelpers.Bg);
                drawFrame(canvas, i, regular, bold);
                frames.Add(new GifEncoder.GifFrame(bmp, delayMsForFrame(i)));
            }

            GifEncoder.Save(outputPath, frames);
        }
        finally
        {
            foreach (var frame in frames)
                frame.Bitmap.Dispose();
        }
    }

    public static void RenderSteps(
        string outputPath,
        IReadOnlyList<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)> steps)
    {
        if (steps.Count == 0)
            throw new ArgumentException("At least one step is required.", nameof(steps));

        var (regular, bold) = RenderHelpers.GetSharedFonts();
        var frames = new List<GifEncoder.GifFrame>(steps.Count);
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);

        try
        {
            for (int i = 0; i < steps.Count; i++)
            {
                var (delayMs, draw) = steps[i];
                var bmp = new SKBitmap(info);
                using var canvas = new SKCanvas(bmp);
                canvas.Clear(RenderHelpers.Bg);
                draw(canvas, regular, bold);
                frames.Add(new GifEncoder.GifFrame(bmp, delayMs));
            }

            GifEncoder.Save(outputPath, frames);
        }
        finally
        {
            foreach (var frame in frames)
                frame.Bitmap.Dispose();
        }
    }

    public static string FitText(string text, SKFont font, float maxWidth)
    {
        if (string.IsNullOrEmpty(text) || maxWidth <= 0f)
            return string.Empty;

        if (font.MeasureText(text) <= maxWidth)
            return text;

        const string ellipsis = "...";
        if (font.MeasureText(ellipsis) > maxWidth)
            return string.Empty;

        int lo = 0;
        int hi = text.Length;
        while (lo < hi)
        {
            int mid = lo + (hi - lo + 1) / 2;
            string candidate = text[..mid] + ellipsis;
            if (font.MeasureText(candidate) <= maxWidth)
                lo = mid;
            else
                hi = mid - 1;
        }

        return lo == 0 ? ellipsis : text[..lo] + ellipsis;
    }

    public static void DrawTitleHeader(
        SKCanvas canvas,
        string algoTitle,
        int stepIndex,
        int totalSteps,
        string stepTitle,
        string detail)
    {
        var (regular, bold) = RenderHelpers.GetSharedFonts();
        using var titleFont = new SKFont(bold, 20f);
        using var detailFont = new SKFont(regular, 14.5f);

        const float maxWidth = Width - 48f; // 852px
        string rawTitle = $"{algoTitle} - Step {stepIndex + 1}/{totalSteps}: {stepTitle}";
        string fittedTitle = FitText(rawTitle, titleFont, maxWidth);
        string fittedDetail = FitText(detail, detailFont, maxWidth);

        RenderHelpers.DrawHeader(canvas, Width, fittedTitle, fittedDetail, bold, regular);
    }

    public static void DrawLegendAuto(SKCanvas canvas, (SKColor Color, string Label)[] items)
    {
        if (items.Length == 0)
            return;

        var (regular, _) = RenderHelpers.GetSharedFonts();
        using var font = new SKFont(regular, 12.2f);
        using var textPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        const float leftMargin = 24f;
        const float rightLimit = Width - 24f;
        const float availableW = rightLimit - leftMargin;
        const float y = 474f;
        const float dotDiameter = 12f;
        const float dotTextGap = 6f;

        var itemWidths = new float[items.Length];
        float totalContentW = 0f;
        for (int i = 0; i < items.Length; i++)
        {
            itemWidths[i] = dotDiameter + dotTextGap + font.MeasureText(items[i].Label);
            totalContentW += itemWidths[i];
        }

        float minGap = 14f;
        float gap = items.Length > 1
            ? Math.Max(minGap, (availableW - totalContentW) / (items.Length - 1))
            : 0f;

        // If labels exceed available width, cap each label width proportionally
        float maxLabelW = float.MaxValue;
        if (totalContentW + minGap * Math.Max(0, items.Length - 1) > availableW)
        {
            float perItem = (availableW - minGap * Math.Max(0, items.Length - 1)) / items.Length;
            maxLabelW = Math.Max(30f, perItem - dotDiameter - dotTextGap);
            gap = minGap;
        }

        float x = leftMargin;
        for (int i = 0; i < items.Length; i++)
        {
            var (color, label) = items[i];
            string fitted = maxLabelW < float.MaxValue ? FitText(label, font, maxLabelW) : label;
            float w = dotDiameter + dotTextGap + font.MeasureText(fitted);

            if (x + w > rightLimit + 2f)
                break;

            using var dotPaint = new SKPaint { Color = color, IsAntialias = true };
            canvas.DrawCircle(x + 6f, y - 4f, 5.5f, dotPaint);
            canvas.DrawText(fitted, x + dotDiameter + dotTextGap, y, SKTextAlign.Left, font, textPaint);
            x += w + gap;
        }
    }

    public static void DrawPanelTitle(
        SKCanvas canvas,
        SKRect panel,
        string title,
        string? rightBadge = null,
        SKColor? badgeColor = null)
    {
        var (regular, bold) = RenderHelpers.GetSharedFonts();
        using var titleFont = new SKFont(bold, 13.5f);
        using var badgeFont = new SKFont(regular, 12f);
        using var titlePaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };

        float leftX = panel.Left + 14f;
        float titleY = panel.Top + 23f;
        float badgeReserved = 0f;

        if (!string.IsNullOrEmpty(rightBadge))
        {
            float maxBadgeW = Math.Max(40f, panel.Width * 0.48f);
            string fittedBadge = FitText(rightBadge, badgeFont, maxBadgeW);
            float badgeW = badgeFont.MeasureText(fittedBadge);
            badgeReserved = badgeW + 14f;

            using var bPaint = new SKPaint { Color = badgeColor ?? RenderHelpers.Cyan, IsAntialias = true };
            canvas.DrawText(fittedBadge, panel.Right - 14f, titleY, SKTextAlign.Right, badgeFont, bPaint);
        }

        float maxTitleW = Math.Max(20f, panel.Width - 28f - badgeReserved);
        string fittedTitle = FitText(title, titleFont, maxTitleW);
        canvas.DrawText(fittedTitle, leftX, titleY, SKTextAlign.Left, titleFont, titlePaint);
    }

    public static void DrawKeyValueLines(
        SKCanvas canvas,
        SKRect panel,
        float startY,
        IReadOnlyList<(string Label, string Value, SKColor? Color)> rows,
        float lineHeight = 22f)
    {
        var (regular, bold) = RenderHelpers.GetSharedFonts();
        using var labelFont = new SKFont(bold, 12.2f);
        using var valFont = new SKFont(regular, 12.5f);
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        float x = panel.Left + 14f;
        float maxRight = panel.Right - 14f;
        float y = startY;

        foreach (var (label, value, color) in rows)
        {
            if (y > panel.Bottom - 8f)
                break;

            using var valPaint = new SKPaint { Color = color ?? RenderHelpers.TextPrimary, IsAntialias = true };

            if (string.IsNullOrEmpty(label))
            {
                string fittedVal = FitText(value, valFont, maxRight - x);
                canvas.DrawText(fittedVal, x, y, SKTextAlign.Left, valFont, valPaint);
            }
            else
            {
                string labelPrefix = label.EndsWith(':') ? label + " " : label + ": ";
                float maxLabelW = (maxRight - x) * 0.55f;
                string fittedLabel = FitText(labelPrefix, labelFont, maxLabelW);
                float labelW = labelFont.MeasureText(fittedLabel);
                canvas.DrawText(fittedLabel, x, y, SKTextAlign.Left, labelFont, mutedPaint);

                float valX = x + labelW;
                string fittedVal = FitText(value, valFont, Math.Max(10f, maxRight - valX));
                canvas.DrawText(fittedVal, valX, y, SKTextAlign.Left, valFont, valPaint);
            }

            y += lineHeight;
        }
    }

    public static void DrawBarArray(
        SKCanvas canvas,
        SKRect panel,
        int[] values,
        int maxValue,
        BarCellState[] states,
        string?[]? bottomTags = null,
        (int Left, int Right)? activeBracket = null,
        int? splitAfterIdx = null)
    {
        int n = values.Length;
        if (n == 0)
            return;

        var (regular, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(panel);

        float padX = 18f;
        float topArea = panel.Top + (activeBracket.HasValue ? 44f : 34f);
        float bottomReserve = bottomTags is not null ? 44f : 24f;
        float baseY = panel.Bottom - bottomReserve;
        float maxBarH = Math.Max(24f, baseY - topArea - 22f);
        float minBarH = Math.Min(16f, maxBarH * 0.25f);

        float usableW = Math.Max(40f, panel.Width - 2f * padX);
        float gap = Math.Clamp(usableW / Math.Max(1, n * 4.5f), 4f, 18f);
        float barW = Math.Max(8f, (usableW - gap * (n - 1)) / n);
        if (barW > 76f)
        {
            barW = 76f;
            gap = Math.Min(22f, (usableW - barW * n) / Math.Max(1, n - 1));
        }

        float totalW = n * barW + (n - 1) * gap;
        float startX = panel.Left + (panel.Width - totalW) / 2f;

        if (activeBracket.HasValue)
        {
            int bl = Math.Clamp(activeBracket.Value.Left, 0, n - 1);
            int br = Math.Clamp(activeBracket.Value.Right, 0, n - 1);
            if (bl <= br)
            {
                float bx1 = startX + bl * (barW + gap);
                float bx2 = startX + br * (barW + gap) + barW;
                float by = panel.Top + 36f;
                using var bracketPaint = new SKPaint
                {
                    Color = RenderHelpers.Amber,
                    StrokeWidth = 2f,
                    IsAntialias = true
                };
                canvas.DrawLine(bx1, by, bx2, by, bracketPaint);
                canvas.DrawLine(bx1, by, bx1, by + 6f, bracketPaint);
                canvas.DrawLine(bx2, by, bx2, by + 6f, bracketPaint);
            }
        }

        if (splitAfterIdx.HasValue && splitAfterIdx.Value >= 0 && splitAfterIdx.Value < n - 1)
        {
            float sx = startX + splitAfterIdx.Value * (barW + gap) + barW + gap / 2f;
            using var dashEffect = SKPathEffect.CreateDash([5f, 4f], 0);
            using var splitPaint = new SKPaint
            {
                Color = RenderHelpers.Cyan,
                StrokeWidth = 2f,
                IsAntialias = true,
                PathEffect = dashEffect
            };
            canvas.DrawLine(sx, topArea - 6f, sx, baseY + 6f, splitPaint);
        }

        using var baseLinePaint = new SKPaint
        {
            Color = RenderHelpers.PanelBorder,
            StrokeWidth = 1.5f,
            IsAntialias = true
        };
        canvas.DrawLine(startX - 10f, baseY, startX + totalW + 10f, baseY, baseLinePaint);

        int denom = Math.Max(1, maxValue);
        float valFontSize = barW >= 34f ? 14f : (barW >= 22f ? 11.5f : 9.5f);
        using var valFont = new SKFont(bold, valFontSize);
        using var idxFont = new SKFont(regular, barW >= 26f ? 11.5f : 9.5f);
        using var tagFont = new SKFont(bold, 10.5f);
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        for (int i = 0; i < n; i++)
        {
            var st = i < states.Length ? states[i] : BarCellState.Default;
            var (fill, border, textColor) = GetBarColors(st);

            float frac = Math.Clamp((float)values[i] / denom, 0f, 1f);
            float h = minBarH + frac * (maxBarH - minBarH);
            float x = startX + i * (barW + gap);
            float topY = baseY - h;

            var rect = new SKRect(x, topY, x + barW, baseY);
            using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var strokePaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = st is BarCellState.Swap or BarCellState.Pivot or BarCellState.Active ? 2.2f : 1.4f
            };
            canvas.DrawRoundRect(rect, 5, 5, fillPaint);
            canvas.DrawRoundRect(rect, 5, 5, strokePaint);

            string valStr = FitText(values[i].ToString(), valFont, barW + gap * 0.6f);
            using var valPaint = new SKPaint { Color = textColor, IsAntialias = true };
            canvas.DrawText(valStr, x + barW / 2f, topY - 6f, SKTextAlign.Center, valFont, valPaint);

            string idxStr = barW >= 28f ? $"[{i}]" : i.ToString();
            canvas.DrawText(idxStr, x + barW / 2f, baseY + 15f, SKTextAlign.Center, idxFont, mutedPaint);

            if (bottomTags is not null && i < bottomTags.Length && !string.IsNullOrEmpty(bottomTags[i]))
            {
                string tag = FitText(bottomTags[i]!, tagFont, barW + 10f);
                float pillW = Math.Clamp(tagFont.MeasureText(tag) + 10f, 20f, barW + 8f);
                float px = x + (barW - pillW) / 2f;
                float py = baseY + 20f;
                var pillRect = new SKRect(px, py, px + pillW, py + 17f);
                SKColor tagBg = st == BarCellState.Default ? RenderHelpers.Cyan : fill;
                using var pBg = new SKPaint { Color = tagBg, IsAntialias = true };
                using var pTxt = new SKPaint { Color = GetContrastTextColor(tagBg), IsAntialias = true };
                canvas.DrawRoundRect(pillRect, 4, 4, pBg);
                canvas.DrawText(tag, px + pillW / 2f, py + 12.5f, SKTextAlign.Center, tagFont, pTxt);
            }
        }

        canvas.Restore();
    }

    public static void DrawCellStrip(
        SKCanvas canvas,
        SKRect rect,
        string[] labels,
        SKColor[] fills,
        string?[]? topTags = null,
        string?[]? bottomTags = null)
    {
        int n = labels.Length;
        if (n == 0)
            return;

        var (regular, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(rect);

        float topPad = topTags is not null ? 16f : 4f;
        float bottomPad = bottomTags is not null ? 16f : 4f;
        float cellH = Math.Clamp(rect.Height - topPad - bottomPad, 20f, 44f);
        float cellY = rect.Top + topPad + Math.Max(0f, (rect.Height - topPad - bottomPad - cellH) / 2f);

        float gap = n > 14 ? 3f : 5f;
        float cellW = Math.Max(12f, (rect.Width - gap * (n - 1)) / n);
        if (cellW > 56f)
        {
            cellW = 56f;
        }
        float totalW = n * cellW + (n - 1) * gap;
        float startX = rect.Left + (rect.Width - totalW) / 2f;

        using var cellFont = new SKFont(bold, cellW >= 32f ? 13f : (cellW >= 22f ? 11.5f : 10f));
        using var tagFont = new SKFont(regular, 10.5f);
        using var tagPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        for (int i = 0; i < n; i++)
        {
            float x = startX + i * (cellW + gap);
            SKColor fill = i < fills.Length ? fills[i] : RenderHelpers.NodeDefault;
            SKColor border = fill == RenderHelpers.NodeDefault ? Slate : fill;

            var box = new SKRect(x, cellY, x + cellW, cellY + cellH);
            using var bgPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.5f
            };
            canvas.DrawRoundRect(box, 5, 5, bgPaint);
            canvas.DrawRoundRect(box, 5, 5, borderPaint);

            string fitted = FitText(labels[i], cellFont, cellW - 6f);
            using var txtPaint = new SKPaint { Color = GetContrastTextColor(fill), IsAntialias = true };
            canvas.DrawText(fitted, x + cellW / 2f, cellY + cellH / 2f + 4.5f, SKTextAlign.Center, cellFont, txtPaint);

            if (topTags is not null && i < topTags.Length && !string.IsNullOrEmpty(topTags[i]))
            {
                string t = FitText(topTags[i]!, tagFont, cellW + gap);
                canvas.DrawText(t, x + cellW / 2f, cellY - 4f, SKTextAlign.Center, tagFont, tagPaint);
            }

            if (bottomTags is not null && i < bottomTags.Length && !string.IsNullOrEmpty(bottomTags[i]))
            {
                string b = FitText(bottomTags[i]!, tagFont, cellW + gap);
                canvas.DrawText(b, x + cellW / 2f, cellY + cellH + 12f, SKTextAlign.Center, tagFont, tagPaint);
            }
        }

        canvas.Restore();
    }

    public static void DrawGraph(
        SKCanvas canvas,
        SKRect panel,
        IReadOnlyList<GraphNode> nodes,
        IReadOnlyList<GraphEdge> edges,
        float nodeRadius = 22f)
    {
        if (nodes.Count == 0)
            return;

        var (regular, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(panel);

        foreach (var edge in edges)
        {
            if (edge.From < 0 || edge.From >= nodes.Count || edge.To < 0 || edge.To >= nodes.Count)
                continue;

            var from = nodes[edge.From];
            var to = nodes[edge.To];
            DrawGraphEdgeInternal(canvas, from.X, from.Y, to.X, to.Y, nodeRadius, edge.Label, edge.State, edge.Directed, edge.CurveOffset, bold);
        }

        foreach (var node in nodes)
        {
            DrawNodeCircleInternal(canvas, node.X, node.Y, nodeRadius, node.Label, node.SubLabel, node.State, regular, bold);
        }

        canvas.Restore();
    }

    public static void DrawTree(
        SKCanvas canvas,
        SKRect panel,
        IReadOnlyList<TreeNodeVis> nodes,
        float radius = 19f)
    {
        if (nodes.Count == 0)
            return;

        var (regular, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(panel);

        for (int i = 0; i < nodes.Count; i++)
        {
            var node = nodes[i];
            if (!node.ParentIndex.HasValue)
                continue;

            int pIdx = node.ParentIndex.Value;
            if (pIdx < 0 || pIdx >= nodes.Count)
                continue;

            var parent = nodes[pIdx];
            EdgeVisState eState = node.State switch
            {
                NodeVisState.Path => EdgeVisState.Path,
                NodeVisState.Active => EdgeVisState.Active,
                NodeVisState.Highlight => EdgeVisState.Relaxed,
                NodeVisState.Rejected => EdgeVisState.Rejected,
                _ => EdgeVisState.Default
            };

            DrawGraphEdgeInternal(canvas, parent.X, parent.Y, node.X, node.Y, radius, node.EdgeLabel, eState, directed: false, curveOffset: 0f, bold);
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            var n = nodes[i];
            DrawNodeCircleInternal(canvas, n.X, n.Y, radius, n.Label, n.SubLabel, n.State, regular, bold);
        }

        canvas.Restore();
    }

    public static void DrawPlotAxes(
        SKCanvas canvas,
        PlotViewport vp,
        string xLabel,
        string yLabel,
        bool drawZeroLines = true)
    {
        var (regular, bold) = RenderHelpers.GetSharedFonts();
        using var borderPaint = new SKPaint
        {
            Color = RenderHelpers.PanelBorder,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.4f
        };
        using var gridPaint = new SKPaint
        {
            Color = RenderHelpers.PanelBorder.WithAlpha(110),
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1f
        };
        using var tickFont = new SKFont(regular, 10.5f);
        using var axisFont = new SKFont(bold, 11.5f);
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        var b = vp.Bounds;
        canvas.DrawRect(b, borderPaint);

        const int ticks = 4;
        for (int i = 1; i < ticks; i++)
        {
            float fx = b.Left + b.Width * i / ticks;
            float fy = b.Top + b.Height * i / ticks;
            canvas.DrawLine(fx, b.Top, fx, b.Bottom, gridPaint);
            canvas.DrawLine(b.Left, fy, b.Right, fy, gridPaint);
        }

        if (drawZeroLines)
        {
            using var dash = SKPathEffect.CreateDash([4f, 4f], 0);
            using var zeroPaint = new SKPaint
            {
                Color = Slate,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.2f,
                PathEffect = dash
            };

            if (vp.XMin <= 0 && vp.XMax >= 0)
            {
                float zx = vp.MapX(0);
                if (zx > b.Left + 2f && zx < b.Right - 2f)
                    canvas.DrawLine(zx, b.Top, zx, b.Bottom, zeroPaint);
            }

            if (vp.YMin <= 0 && vp.YMax >= 0)
            {
                float zy = vp.MapY(0);
                if (zy > b.Top + 2f && zy < b.Bottom - 2f)
                    canvas.DrawLine(b.Left, zy, b.Right, zy, zeroPaint);
            }
        }

        // Endpoint tick labels
        canvas.DrawText(FormatAxisNum(vp.XMin), b.Left, b.Bottom + 13f, SKTextAlign.Left, tickFont, mutedPaint);
        canvas.DrawText(FormatAxisNum(vp.XMax), b.Right, b.Bottom + 13f, SKTextAlign.Right, tickFont, mutedPaint);
        canvas.DrawText(FormatAxisNum(vp.YMax), b.Left + 4f, b.Top + 12f, SKTextAlign.Left, tickFont, mutedPaint);
        canvas.DrawText(FormatAxisNum(vp.YMin), b.Left + 4f, b.Bottom - 4f, SKTextAlign.Left, tickFont, mutedPaint);

        if (!string.IsNullOrEmpty(xLabel))
        {
            string fxLabel = FitText(xLabel, axisFont, b.Width * 0.5f);
            canvas.DrawText(fxLabel, b.MidX, b.Bottom + 14f, SKTextAlign.Center, axisFont, mutedPaint);
        }

        if (!string.IsNullOrEmpty(yLabel))
        {
            string fyLabel = FitText(yLabel, axisFont, b.Width * 0.5f);
            canvas.DrawText(fyLabel, b.Right - 6f, b.Top + 14f, SKTextAlign.Right, axisFont, mutedPaint);
        }
    }

    public static void DrawCurve(
        SKCanvas canvas,
        PlotViewport vp,
        IReadOnlyList<(double X, double Y)> pts,
        SKColor color,
        float strokeWidth = 2.4f,
        bool dashed = false)
    {
        if (pts.Count < 2)
            return;

        canvas.Save();
        canvas.ClipRect(vp.Bounds);

        using var path = new SKPath();
        bool started = false;
        foreach (var (x, y) in pts)
        {
            if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y))
            {
                started = false;
                continue;
            }

            float sx = vp.MapX(x);
            float sy = vp.MapY(y);
            if (!started)
            {
                path.MoveTo(sx, sy);
                started = true;
            }
            else
            {
                path.LineTo(sx, sy);
            }
        }

        using var dash = dashed ? SKPathEffect.CreateDash([6f, 5f], 0) : null;
        using var paint = new SKPaint
        {
            Color = color,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = strokeWidth,
            StrokeCap = SKStrokeCap.Round,
            StrokeJoin = SKStrokeJoin.Round,
            PathEffect = dash
        };
        canvas.DrawPath(path, paint);

        canvas.Restore();
    }

    public static void DrawContourRings(
        SKCanvas canvas,
        PlotViewport vp,
        double cx,
        double cy,
        double rxScale,
        double ryScale,
        double[] levels,
        SKColor color)
    {
        if (levels.Length == 0)
            return;

        canvas.Save();
        canvas.ClipRect(vp.Bounds);

        float centerX = vp.MapX(cx);
        float centerY = vp.MapY(cy);
        float pxPerX = Math.Abs(vp.MapX(cx + 1.0) - centerX);
        float pxPerY = Math.Abs(vp.MapY(cy + 1.0) - centerY);

        for (int i = 0; i < levels.Length; i++)
        {
            double lv = Math.Max(0.01, levels[i]);
            float rx = (float)(lv * rxScale * pxPerX);
            float ry = (float)(lv * ryScale * pxPerY);
            byte alpha = (byte)Math.Clamp(200 - i * 24, 55, 220);

            using var paint = new SKPaint
            {
                Color = color.WithAlpha(alpha),
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.4f
            };
            canvas.DrawOval(centerX, centerY, rx, ry, paint);
        }

        canvas.Restore();
    }

    public static void DrawScatterPoints(
        SKCanvas canvas,
        PlotViewport vp,
        IReadOnlyList<(double X, double Y, SKColor Color, float Radius, string? Label)> pts)
    {
        if (pts.Count == 0)
            return;

        var (_, bold) = RenderHelpers.GetSharedFonts();
        using var labelFont = new SKFont(bold, 11f);

        canvas.Save();
        canvas.ClipRect(vp.Bounds);

        foreach (var (x, y, color, radius, label) in pts)
        {
            if (double.IsNaN(x) || double.IsNaN(y) || double.IsInfinity(x) || double.IsInfinity(y))
                continue;

            float sx = vp.MapX(x);
            float sy = vp.MapY(y);

            using var fillPaint = new SKPaint { Color = color, IsAntialias = true };
            using var ringPaint = new SKPaint
            {
                Color = DarkText,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.5f
            };
            canvas.DrawCircle(sx, sy, radius, fillPaint);
            canvas.DrawCircle(sx, sy, radius, ringPaint);

            if (!string.IsNullOrEmpty(label))
            {
                float labelW = labelFont.MeasureText(label);
                float lx = sx + radius + 5f;
                SKTextAlign align = SKTextAlign.Left;
                if (lx + labelW > vp.Bounds.Right - 4f)
                {
                    lx = sx - radius - 5f;
                    align = SKTextAlign.Right;
                }
                float ly = Math.Clamp(sy + 4f, vp.Bounds.Top + 12f, vp.Bounds.Bottom - 4f);
                using var lblPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
                canvas.DrawText(label, lx, ly, align, labelFont, lblPaint);
            }
        }

        canvas.Restore();
    }

    public static void DrawPolyline(
        SKCanvas canvas,
        PlotViewport vp,
        IReadOnlyList<(double X, double Y)> pts,
        SKColor color,
        float width = 2.5f,
        bool closed = false)
    {
        if (pts.Count < 2)
            return;

        canvas.Save();
        canvas.ClipRect(vp.Bounds);

        using var path = new SKPath();
        bool started = false;
        foreach (var (x, y) in pts)
        {
            if (double.IsNaN(x) || double.IsNaN(y) || double.IsInfinity(x) || double.IsInfinity(y))
                continue;

            float sx = vp.MapX(x);
            float sy = vp.MapY(y);
            if (!started)
            {
                path.MoveTo(sx, sy);
                started = true;
            }
            else
            {
                path.LineTo(sx, sy);
            }
        }

        if (started && closed)
            path.Close();

        if (started)
        {
            using var paint = new SKPaint
            {
                Color = color,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = width,
                StrokeCap = SKStrokeCap.Round,
                StrokeJoin = SKStrokeJoin.Round
            };
            canvas.DrawPath(path, paint);
        }

        canvas.Restore();
    }

    public static void DrawMatrixGrid(
        SKCanvas canvas,
        SKRect panel,
        string[]? rowHeaders,
        string[]? colHeaders,
        string[,] cells,
        SKColor[,] cellFills,
        (int R, int C)? activeCell = null)
    {
        int rows = cells.GetLength(0);
        int cols = cells.GetLength(1);
        if (rows == 0 || cols == 0)
            return;

        var (regular, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(panel);

        float pad = 12f;
        float rowHdrW = rowHeaders is not null ? Math.Min(68f, panel.Width * 0.18f) : 0f;
        float colHdrH = colHeaders is not null ? 22f : 0f;
        float topOffset = panel.Top + 34f; // Reserve title row when inside panel
        if (panel.Height < 140f)
            topOffset = panel.Top + 8f;

        float gridLeft = panel.Left + pad + rowHdrW;
        float gridTop = topOffset + colHdrH;
        float gridW = Math.Max(30f, panel.Right - pad - gridLeft);
        float gridH = Math.Max(30f, panel.Bottom - pad - gridTop);

        float cellW = gridW / cols;
        float cellH = gridH / rows;

        float hdrFontSize = Math.Clamp(Math.Min(cellW, cellH) * 0.42f, 9f, 12.5f);
        float cellFontSize = Math.Clamp(Math.Min(cellW * 0.38f, cellH * 0.48f), 9f, 13.5f);
        using var hdrFont = new SKFont(bold, hdrFontSize);
        using var cellFont = new SKFont(regular, cellFontSize);
        using var hdrPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        if (colHeaders is not null)
        {
            for (int c = 0; c < cols && c < colHeaders.Length; c++)
            {
                float cx = gridLeft + c * cellW + cellW / 2f;
                string txt = FitText(colHeaders[c], hdrFont, cellW - 4f);
                canvas.DrawText(txt, cx, gridTop - 6f, SKTextAlign.Center, hdrFont, hdrPaint);
            }
        }

        if (rowHeaders is not null)
        {
            for (int r = 0; r < rows && r < rowHeaders.Length; r++)
            {
                float cy = gridTop + r * cellH + cellH / 2f + hdrFontSize * 0.35f;
                string txt = FitText(rowHeaders[r], hdrFont, rowHdrW - 6f);
                canvas.DrawText(txt, gridLeft - 6f, cy, SKTextAlign.Right, hdrFont, hdrPaint);
            }
        }

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                float x = gridLeft + c * cellW;
                float y = gridTop + r * cellH;
                var cellRect = new SKRect(x + 1f, y + 1f, x + cellW - 1f, y + cellH - 1f);

                SKColor fill = (r < cellFills.GetLength(0) && c < cellFills.GetLength(1))
                    ? cellFills[r, c]
                    : RenderHelpers.NodeDefault;

                bool isActive = activeCell.HasValue && activeCell.Value.R == r && activeCell.Value.C == c;

                using var bgPaint = new SKPaint { Color = fill, IsAntialias = true };
                using var borderPaint = new SKPaint
                {
                    Color = isActive ? RenderHelpers.TextPrimary : RenderHelpers.PanelBorder,
                    IsAntialias = true,
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = isActive ? 2.2f : 1f
                };
                canvas.DrawRoundRect(cellRect, 3, 3, bgPaint);
                canvas.DrawRoundRect(cellRect, 3, 3, borderPaint);

                string text = cells[r, c] ?? string.Empty;
                if (text.Length > 0)
                {
                    string fitted = FitText(text, cellFont, Math.Max(6f, cellW - 6f));
                    using var txtPaint = new SKPaint { Color = GetContrastTextColor(fill), IsAntialias = true };
                    canvas.DrawText(fitted, cellRect.MidX, cellRect.MidY + cellFontSize * 0.36f, SKTextAlign.Center, cellFont, txtPaint);
                }
            }
        }

        canvas.Restore();
    }

    public static void DrawPixelGrid(
        SKCanvas canvas,
        SKRect rect,
        int rows,
        int cols,
        SKColor[,] colors,
        string?[,]? cellText = null)
    {
        if (rows <= 0 || cols <= 0)
            return;

        var (_, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(rect);

        float cellSize = Math.Min(rect.Width / cols, rect.Height / rows);
        float totalW = cellSize * cols;
        float totalH = cellSize * rows;
        float startX = rect.Left + (rect.Width - totalW) / 2f;
        float startY = rect.Top + (rect.Height - totalH) / 2f;

        float fontSize = Math.Clamp(cellSize * 0.38f, 8f, 14f);
        using var font = new SKFont(bold, fontSize);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                float x = startX + c * cellSize;
                float y = startY + r * cellSize;
                var cellRect = new SKRect(x, y, x + cellSize, y + cellSize);

                SKColor fill = (r < colors.GetLength(0) && c < colors.GetLength(1))
                    ? colors[r, c]
                    : RenderHelpers.NodeDefault;

                using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
                using var borderPaint = new SKPaint
                {
                    Color = RenderHelpers.Bg,
                    IsAntialias = true,
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = cellSize >= 12f ? 1.2f : 0.7f
                };
                canvas.DrawRect(cellRect, fillPaint);
                canvas.DrawRect(cellRect, borderPaint);

                if (cellText is not null && r < cellText.GetLength(0) && c < cellText.GetLength(1))
                {
                    string? txt = cellText[r, c];
                    if (!string.IsNullOrEmpty(txt))
                    {
                        string fitted = FitText(txt, font, Math.Max(4f, cellSize - 4f));
                        using var txtPaint = new SKPaint { Color = GetContrastTextColor(fill), IsAntialias = true };
                        canvas.DrawText(fitted, cellRect.MidX, cellRect.MidY + fontSize * 0.35f, SKTextAlign.Center, font, txtPaint);
                    }
                }
            }
        }

        canvas.Restore();
    }

    public static void DrawGanttRows(
        SKCanvas canvas,
        SKRect panel,
        string[] rowLabels,
        int maxTick,
        int currentTick,
        IReadOnlyList<(int Row, int Start, int End, string Label, SKColor Color)> blocks)
    {
        if (rowLabels.Length == 0 || maxTick <= 0)
            return;

        var (regular, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(panel);

        float leftLabelW = Math.Min(96f, panel.Width * 0.2f);
        float chartLeft = panel.Left + 14f + leftLabelW;
        float chartRight = panel.Right - 16f;
        float chartTop = panel.Top + 38f;
        float chartBottom = panel.Bottom - 26f;
        float chartW = Math.Max(40f, chartRight - chartLeft);
        float chartH = Math.Max(30f, chartBottom - chartTop);

        float rowH = chartH / rowLabels.Length;
        int tickStep = Math.Max(1, (int)Math.Ceiling(maxTick / 10.0));

        using var labelFont = new SKFont(bold, 11.5f);
        using var tickFont = new SKFont(regular, 10.5f);
        using var blockFont = new SKFont(bold, Math.Clamp(rowH * 0.38f, 9.5f, 12f));
        using var labelPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var gridPaint = new SKPaint { Color = RenderHelpers.PanelBorder, StrokeWidth = 1f, IsAntialias = true };

        for (int t = 0; t <= maxTick; t += tickStep)
        {
            float tx = chartLeft + (float)t / maxTick * chartW;
            canvas.DrawLine(tx, chartTop, tx, chartBottom, gridPaint);
            canvas.DrawText(t.ToString(), tx, chartBottom + 14f, SKTextAlign.Center, tickFont, mutedPaint);
        }

        for (int r = 0; r < rowLabels.Length; r++)
        {
            float ry = chartTop + r * rowH;
            float midY = ry + rowH / 2f;

            string lbl = FitText(rowLabels[r], labelFont, leftLabelW - 8f);
            canvas.DrawText(lbl, chartLeft - 8f, midY + 4f, SKTextAlign.Right, labelFont, labelPaint);

            var laneRect = new SKRect(chartLeft, ry + 3f, chartRight, ry + rowH - 3f);
            using var laneBg = new SKPaint { Color = DarkText.WithAlpha(130), IsAntialias = true };
            canvas.DrawRoundRect(laneRect, 4, 4, laneBg);
        }

        foreach (var (row, start, end, label, color) in blocks)
        {
            if (row < 0 || row >= rowLabels.Length || end <= start)
                continue;

            int s = Math.Clamp(start, 0, maxTick);
            int e = Math.Clamp(end, s, maxTick);
            float bx1 = chartLeft + (float)s / maxTick * chartW;
            float bx2 = chartLeft + (float)e / maxTick * chartW;
            float ry = chartTop + row * rowH;
            var blockRect = new SKRect(bx1 + 1f, ry + 5f, Math.Max(bx1 + 4f, bx2 - 1f), ry + rowH - 5f);

            using var bPaint = new SKPaint { Color = color, IsAntialias = true };
            canvas.DrawRoundRect(blockRect, 4, 4, bPaint);

            if (blockRect.Width >= 14f && !string.IsNullOrEmpty(label))
            {
                string fitted = FitText(label, blockFont, blockRect.Width - 6f);
                using var txtPaint = new SKPaint { Color = GetContrastTextColor(color), IsAntialias = true };
                canvas.DrawText(fitted, blockRect.MidX, blockRect.MidY + 4f, SKTextAlign.Center, blockFont, txtPaint);
            }
        }

        if (currentTick >= 0 && currentTick <= maxTick)
        {
            float cx = chartLeft + (float)currentTick / maxTick * chartW;
            using var curPaint = new SKPaint
            {
                Color = RenderHelpers.Rose,
                StrokeWidth = 2.2f,
                IsAntialias = true
            };
            canvas.DrawLine(cx, chartTop - 4f, cx, chartBottom + 2f, curPaint);
        }

        canvas.Restore();
    }

    public static void DrawBitBlocks(
        SKCanvas canvas,
        SKRect panel,
        IReadOnlyList<(string Bits, string Tag, SKColor Color)> blocks,
        int activeIndex = -1)
    {
        if (blocks.Count == 0)
            return;

        var (regular, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(panel);

        float padX = 14f;
        float x = panel.Left + padX;
        float y = panel.Top + 40f;
        float maxRight = panel.Right - padX;
        const float boxH = 30f;
        const float rowStep = 52f;
        const float gap = 8f;

        using var bitsFont = new SKFont(bold, 12.5f);
        using var tagFont = new SKFont(regular, 10.5f);
        using var tagPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        for (int i = 0; i < blocks.Count; i++)
        {
            var (bits, tag, color) = blocks[i];
            float bitsW = bitsFont.MeasureText(bits);
            float tagW = tagFont.MeasureText(tag);
            float w = Math.Clamp(Math.Max(bitsW, tagW) + 18f, 34f, panel.Width - 2f * padX);

            if (x + w > maxRight && x > panel.Left + padX)
            {
                x = panel.Left + padX;
                y += rowStep;
            }

            if (y + boxH + 14f > panel.Bottom)
                break;

            var box = new SKRect(x, y, x + w, y + boxH);
            bool isActive = i == activeIndex;

            using var bgPaint = new SKPaint { Color = color, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = isActive ? RenderHelpers.TextPrimary : color.WithAlpha(220),
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = isActive ? 2.4f : 1.2f
            };
            canvas.DrawRoundRect(box, 5, 5, bgPaint);
            canvas.DrawRoundRect(box, 5, 5, borderPaint);

            string fittedBits = FitText(bits, bitsFont, w - 8f);
            using var bitsPaint = new SKPaint { Color = GetContrastTextColor(color), IsAntialias = true };
            canvas.DrawText(fittedBits, box.MidX, box.MidY + 4.5f, SKTextAlign.Center, bitsFont, bitsPaint);

            string fittedTag = FitText(tag, tagFont, w + 4f);
            canvas.DrawText(fittedTag, box.MidX, box.Bottom + 13f, SKTextAlign.Center, tagFont, tagPaint);

            x += w + gap;
        }

        canvas.Restore();
    }

    public static void DrawPipelineFlow(
        SKCanvas canvas,
        SKRect panel,
        IReadOnlyList<(string StageName, string LiveData, bool Active, bool Done)> stages)
    {
        int count = stages.Count;
        if (count == 0)
            return;

        var (regular, bold) = RenderHelpers.GetSharedFonts();

        canvas.Save();
        canvas.ClipRect(panel);

        float padX = 16f;
        float topY = panel.Top + 40f;
        float boxH = Math.Clamp(panel.Bottom - topY - 14f, 44f, 96f);
        float boxY = topY + Math.Max(0f, (panel.Bottom - topY - 14f - boxH) / 2f);

        float arrowW = count > 5 ? 16f : 24f;
        float usableW = Math.Max(60f, panel.Width - 2f * padX - arrowW * (count - 1));
        float boxW = usableW / count;

        using var stageFont = new SKFont(bold, boxW >= 120f ? 12.5f : 11f);
        using var dataFont = new SKFont(regular, boxW >= 120f ? 11.5f : 10f);

        for (int i = 0; i < count; i++)
        {
            var (stageName, liveData, active, done) = stages[i];
            float bx = panel.Left + padX + i * (boxW + arrowW);
            var box = new SKRect(bx, boxY, bx + boxW, boxY + boxH);

            SKColor fill = active
                ? SKColor.Parse("#164E63")
                : done
                    ? SKColor.Parse("#064E3B")
                    : DarkText;
            SKColor border = active
                ? RenderHelpers.Cyan
                : done
                    ? RenderHelpers.Emerald
                    : RenderHelpers.PanelBorder;

            if (active)
            {
                using var glow = new SKPaint { Color = RenderHelpers.Cyan.WithAlpha(45), IsAntialias = true };
                var gRect = new SKRect(box.Left - 3f, box.Top - 3f, box.Right + 3f, box.Bottom + 3f);
                canvas.DrawRoundRect(gRect, 8, 8, glow);
            }

            using var bgPaint = new SKPaint { Color = fill, IsAntialias = true };
            using var borderPaint = new SKPaint
            {
                Color = border,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = active ? 2.2f : 1.5f
            };
            canvas.DrawRoundRect(box, 7, 7, bgPaint);
            canvas.DrawRoundRect(box, 7, 7, borderPaint);

            string fittedStage = FitText(stageName, stageFont, boxW - 12f);
            using var stagePaint = new SKPaint
            {
                Color = active ? RenderHelpers.Cyan : (done ? RenderHelpers.Emerald : RenderHelpers.TextPrimary),
                IsAntialias = true
            };
            canvas.DrawText(fittedStage, box.MidX, box.Top + 21f, SKTextAlign.Center, stageFont, stagePaint);

            using var sepPaint = new SKPaint { Color = border.WithAlpha(120), StrokeWidth = 1f, IsAntialias = true };
            canvas.DrawLine(box.Left + 8f, box.Top + 28f, box.Right - 8f, box.Top + 28f, sepPaint);

            string fittedData = FitText(liveData, dataFont, boxW - 12f);
            using var dataPaint = new SKPaint
            {
                Color = active || done ? RenderHelpers.TextPrimary : RenderHelpers.TextMuted,
                IsAntialias = true
            };
            canvas.DrawText(fittedData, box.MidX, box.Top + 28f + (boxH - 28f) / 2f + 4f, SKTextAlign.Center, dataFont, dataPaint);

            if (i + 1 < count)
            {
                float ax1 = box.Right + 3f;
                float ax2 = box.Right + arrowW - 3f;
                float ay = box.MidY;
                SKColor arrowColor = done ? RenderHelpers.Emerald : (active ? RenderHelpers.Cyan : Slate);

                using var linePaint = new SKPaint
                {
                    Color = arrowColor,
                    StrokeWidth = 2f,
                    IsAntialias = true
                };
                canvas.DrawLine(ax1, ay, ax2 - 4f, ay, linePaint);

                using var arrowPath = new SKPath();
                arrowPath.MoveTo(ax2, ay);
                arrowPath.LineTo(ax2 - 6f, ay - 4f);
                arrowPath.LineTo(ax2 - 6f, ay + 4f);
                arrowPath.Close();

                using var arrowPaint = new SKPaint { Color = arrowColor, IsAntialias = true };
                canvas.DrawPath(arrowPath, arrowPaint);
            }
        }

        canvas.Restore();
    }

    private static void DrawGraphEdgeInternal(
        SKCanvas canvas,
        float x1,
        float y1,
        float x2,
        float y2,
        float nodeRadius,
        string? label,
        EdgeVisState state,
        bool directed,
        float curveOffset,
        SKTypeface bold)
    {
        float dx = x2 - x1;
        float dy = y2 - y1;
        float len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 1f)
            return;

        float ux = dx / len;
        float uy = dy / len;
        float nx = -uy;
        float ny = ux;

        float ctrlX = (x1 + x2) / 2f + nx * curveOffset;
        float ctrlY = (y1 + y2) / 2f + ny * curveOffset;

        // Tangent directions at start and end
        float sdx = MathF.Abs(curveOffset) > 0.5f ? ctrlX - x1 : dx;
        float sdy = MathF.Abs(curveOffset) > 0.5f ? ctrlY - y1 : dy;
        float slen = MathF.Max(1f, MathF.Sqrt(sdx * sdx + sdy * sdy));

        float edx = MathF.Abs(curveOffset) > 0.5f ? x2 - ctrlX : dx;
        float edy = MathF.Abs(curveOffset) > 0.5f ? y2 - ctrlY : dy;
        float elen = MathF.Max(1f, MathF.Sqrt(edx * edx + edy * edy));

        float startX = x1 + (sdx / slen) * (nodeRadius + 2f);
        float startY = y1 + (sdy / slen) * (nodeRadius + 2f);
        float endPad = directed ? nodeRadius + 4f : nodeRadius + 2f;
        float endX = x2 - (edx / elen) * endPad;
        float endY = y2 - (edy / elen) * endPad;

        SKColor color = state switch
        {
            EdgeVisState.Path => RenderHelpers.Emerald,
            EdgeVisState.Active => RenderHelpers.Cyan,
            EdgeVisState.Relaxed => RenderHelpers.Amber,
            EdgeVisState.Rejected => RenderHelpers.Rose,
            _ => Slate
        };

        float strokeW = state switch
        {
            EdgeVisState.Path => 4.0f,
            EdgeVisState.Active or EdgeVisState.Relaxed => 3.2f,
            EdgeVisState.Rejected => 2.4f,
            _ => 2.0f
        };

        using var dash = state == EdgeVisState.Dashed ? SKPathEffect.CreateDash([6f, 4f], 0) : null;
        using var linePaint = new SKPaint
        {
            Color = color,
            StrokeWidth = strokeW,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeCap = SKStrokeCap.Round,
            PathEffect = dash
        };

        using var path = new SKPath();
        path.MoveTo(startX, startY);
        if (MathF.Abs(curveOffset) > 0.5f)
            path.QuadTo(ctrlX, ctrlY, endX, endY);
        else
            path.LineTo(endX, endY);
        canvas.DrawPath(path, linePaint);

        if (directed)
        {
            float angle = MathF.Atan2(edy, edx);
            const float arrowLen = 10f;
            const float arrowSpread = 0.45f;

            using var arrowPath = new SKPath();
            arrowPath.MoveTo(endX, endY);
            arrowPath.LineTo(endX - arrowLen * MathF.Cos(angle - arrowSpread), endY - arrowLen * MathF.Sin(angle - arrowSpread));
            arrowPath.LineTo(endX - arrowLen * MathF.Cos(angle + arrowSpread), endY - arrowLen * MathF.Sin(angle + arrowSpread));
            arrowPath.Close();

            using var arrowPaint = new SKPaint { Color = color, IsAntialias = true };
            canvas.DrawPath(arrowPath, arrowPaint);
        }

        if (!string.IsNullOrEmpty(label))
        {
            float midX = MathF.Abs(curveOffset) > 0.5f
                ? 0.25f * startX + 0.5f * ctrlX + 0.25f * endX
                : (startX + endX) / 2f;
            float midY = MathF.Abs(curveOffset) > 0.5f
                ? 0.25f * startY + 0.5f * ctrlY + 0.25f * endY
                : (startY + endY) / 2f;

            using var lblFont = new SKFont(bold, 11.5f);
            float txtW = lblFont.MeasureText(label);
            float pillW = Math.Max(20f, txtW + 10f);
            var pillRect = new SKRect(midX - pillW / 2f, midY - 10f, midX + pillW / 2f, midY + 10f);

            SKColor pillColor = state == EdgeVisState.Default || state == EdgeVisState.Dashed
                ? DarkText
                : color;
            SKColor textColor = state == EdgeVisState.Default || state == EdgeVisState.Dashed
                ? RenderHelpers.TextPrimary
                : GetContrastTextColor(color);

            using var pillBg = new SKPaint { Color = pillColor, IsAntialias = true };
            using var pillBorder = new SKPaint
            {
                Color = color,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.2f
            };
            using var txtPaint = new SKPaint { Color = textColor, IsAntialias = true };

            canvas.DrawRoundRect(pillRect, 5, 5, pillBg);
            canvas.DrawRoundRect(pillRect, 5, 5, pillBorder);
            canvas.DrawText(label, midX, midY + 4f, SKTextAlign.Center, lblFont, txtPaint);
        }
    }

    private static void DrawNodeCircleInternal(
        SKCanvas canvas,
        float x,
        float y,
        float radius,
        string label,
        string? subLabel,
        NodeVisState state,
        SKTypeface regular,
        SKTypeface bold)
    {
        var (fill, ring, textColor) = state switch
        {
            NodeVisState.Path => (RenderHelpers.Emerald, SKColor.Parse("#6EE7B7"), DarkText),
            NodeVisState.Active => (RenderHelpers.Cyan, SKColor.Parse("#E0F2FE"), DarkText),
            NodeVisState.Queued => (SKColor.Parse("#78350F"), RenderHelpers.Amber, RenderHelpers.TextPrimary),
            NodeVisState.Visited => (SKColor.Parse("#065F46"), RenderHelpers.Emerald, RenderHelpers.TextPrimary),
            NodeVisState.Rejected => (SKColor.Parse("#4C0519"), RenderHelpers.Rose, RenderHelpers.TextPrimary),
            NodeVisState.Highlight => (Violet, SKColor.Parse("#EDE9FE"), DarkText),
            _ => (RenderHelpers.NodeDefault, SKColor.Parse("#64748B"), RenderHelpers.TextPrimary)
        };

        if (state is NodeVisState.Active or NodeVisState.Path or NodeVisState.Highlight)
        {
            using var glow = new SKPaint { Color = ring.WithAlpha(60), IsAntialias = true };
            canvas.DrawCircle(x, y, radius + 6f, glow);
        }

        using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
        using var ringPaint = new SKPaint
        {
            Color = ring,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2.4f
        };
        canvas.DrawCircle(x, y, radius, fillPaint);
        canvas.DrawCircle(x, y, radius, ringPaint);

        float lblSize = Math.Clamp(radius * 0.72f, 11f, 17f);
        using var lblFont = new SKFont(bold, lblSize);
        string fittedLbl = FitText(label, lblFont, radius * 1.75f);
        using var lblPaint = new SKPaint { Color = textColor, IsAntialias = true };
        canvas.DrawText(fittedLbl, x, y + lblSize * 0.35f, SKTextAlign.Center, lblFont, lblPaint);

        if (!string.IsNullOrEmpty(subLabel))
        {
            using var subFont = new SKFont(regular, 10.5f);
            float maxSubW = Math.Max(42f, radius * 2.5f);
            string fittedSub = FitText(subLabel, subFont, maxSubW);
            float pillW = Math.Max(30f, subFont.MeasureText(fittedSub) + 10f);
            var badge = new SKRect(x - pillW / 2f, y + radius + 4f, x + pillW / 2f, y + radius + 20f);

            using var badgeBg = new SKPaint { Color = DarkText, IsAntialias = true };
            using var badgeBorder = new SKPaint
            {
                Color = ring,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.1f
            };
            using var subPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };

            canvas.DrawRoundRect(badge, 4, 4, badgeBg);
            canvas.DrawRoundRect(badge, 4, 4, badgeBorder);
            canvas.DrawText(fittedSub, x, y + radius + 15.5f, SKTextAlign.Center, subFont, subPaint);
        }
    }

    private static (SKColor Fill, SKColor Border, SKColor LabelColor) GetBarColors(BarCellState state) => state switch
    {
        BarCellState.Sorted => (RenderHelpers.Emerald, SKColor.Parse("#6EE7B7"), RenderHelpers.Emerald),
        BarCellState.Swap => (RenderHelpers.Rose, SKColor.Parse("#FDA4AF"), SKColor.Parse("#FDA4AF")),
        BarCellState.Pivot => (RenderHelpers.Cyan, SKColor.Parse("#E0F2FE"), RenderHelpers.Cyan),
        BarCellState.Active => (RenderHelpers.Amber, SKColor.Parse("#FCD34D"), RenderHelpers.Amber),
        BarCellState.Compare => (Violet, SKColor.Parse("#DDD6FE"), Violet),
        BarCellState.Aux => (Teal, SKColor.Parse("#99F6E4"), Teal),
        _ => (RenderHelpers.NodeDefault, Slate, RenderHelpers.TextPrimary)
    };

    private static SKColor GetContrastTextColor(SKColor bg)
    {
        // Relative luminance approximation in sRGB [0..255]
        double lum = 0.299 * bg.Red + 0.587 * bg.Green + 0.114 * bg.Blue;
        return lum > 138 ? DarkText : RenderHelpers.TextPrimary;
    }

    private static string FormatAxisNum(double v)
    {
        if (Math.Abs(v) < 1e-9)
            return "0";
        if (Math.Abs(v - Math.Round(v)) < 1e-6 && Math.Abs(v) < 1e6)
            return Math.Round(v).ToString("0");
        if (Math.Abs(v) >= 100 || Math.Abs(v) < 0.01)
            return v.ToString("0.##");
        return v.ToString("0.#");
    }
}

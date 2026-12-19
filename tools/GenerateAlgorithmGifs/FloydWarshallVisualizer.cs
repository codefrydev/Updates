using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class FloydWarshallVisualizer
{
    private const int Width = 900;
    private const int Height = 500;
    private const long Inf = long.MaxValue / 4;

    private sealed record NodeDef(int Id, float X, float Y);
    private sealed record EdgeDef(int From, int To, int Weight);

    private enum CellAction
    {
        None,
        Updated,
        Kept
    }

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        long[,] Dist,
        int? PivotK,
        int? ActiveI,
        int? ActiveJ,
        CellAction Action,
        string EquationText,
        string SubNoteText,
        IReadOnlySet<(int From, int To)> HighlightEdges,
        IReadOnlySet<(int I, int J)> UpdatedSinceLastPhase,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        var nodes = new NodeDef[]
        {
            new(0, 108, 195),
            new(1, 306, 195),
            new(2, 306, 375),
            new(3, 108, 375),
        };

        var edges = new EdgeDef[]
        {
            new(0, 1, 3),
            new(1, 2, 2),
            new(2, 3, 1),
            new(3, 0, 4),
            new(0, 2, 8),
            new(1, 3, -2),
        };

        var steps = RunFloydWarshallAndRecordSteps(nodes.Length, edges);
        var frames = new List<GifEncoder.GifFrame>(steps.Count);

        try
        {
            foreach (var step in steps)
            {
                var bmp = RenderFrame(nodes, edges, step);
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

    private static List<StepSnapshot> RunFloydWarshallAndRecordSteps(int n, EdgeDef[] edges)
    {
        var dist = new long[n, n];
        var next = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                dist[i, j] = i == j ? 0 : Inf;
                next[i, j] = i == j ? i : -1;
            }
        }

        foreach (var edge in edges)
        {
            dist[edge.From, edge.To] = edge.Weight;
            next[edge.From, edge.To] = edge.To;
        }

        var steps = new List<StepSnapshot>();
        var phaseUpdated = new HashSet<(int I, int J)>();
        int stepNum = 0;

        void AddStep(
            string title,
            string detail,
            int? pivotK,
            int? activeI,
            int? activeJ,
            CellAction action,
            string equationText,
            string subNoteText,
            IReadOnlySet<(int From, int To)>? highlightEdges = null,
            bool isComplete = false,
            int delayMs = 1150)
        {
            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: title,
                Detail: detail,
                Dist: (long[,])dist.Clone(),
                PivotK: pivotK,
                ActiveI: activeI,
                ActiveJ: activeJ,
                Action: action,
                EquationText: equationText,
                SubNoteText: subNoteText,
                HighlightEdges: highlightEdges is null
                    ? new HashSet<(int, int)>()
                    : new HashSet<(int, int)>(highlightEdges),
                UpdatedSinceLastPhase: new HashSet<(int, int)>(phaseUpdated),
                IsComplete: isComplete,
                DelayMs: delayMs));
        }

        AddStep(
            "Initialize Distance Matrix",
            "Load edge weights into d[i, j] (diagonal = 0, missing edges = INF).",
            pivotK: null,
            activeI: null,
            activeJ: null,
            action: CellAction.None,
            equationText: "d^(0)[i, j] = direct edge weight w(i, j)",
            subNoteText: "Negative edge 1 -> 3 (w = -2) is supported (no negative cycles).",
            delayMs: 1350);

        for (int k = 0; k < n; k++)
        {
            phaseUpdated.Clear();
            AddStep(
                $"Select Pivot k = {k}",
                $"Allow vertices {{0..{k}}} as intermediates. Inspect paths i -> {k} -> j.",
                pivotK: k,
                activeI: null,
                activeJ: null,
                action: CellAction.None,
                equationText: $"Phase k = {k}: check d[i, {k}] + d[{k}, j] < d[i, j]",
                subNoteText: $"Using column {k} (d[i, {k}]) and row {k} (d[{k}, j]) as pivot.",
                delayMs: 1050);

            for (int i = 0; i < n; i++)
            {
                if (dist[i, k] >= Inf)
                    continue;

                for (int j = 0; j < n; j++)
                {
                    if (dist[k, j] >= Inf)
                        continue;

                    long dik = dist[i, k];
                    long dkj = dist[k, j];
                    long alt = dik + dkj;
                    long oldVal = dist[i, j];

                    if (alt < oldVal)
                    {
                        var pathEdges = BuildCandidateEdges(next, i, k, j);
                        string oldStr = FormatDist(oldVal);
                        dist[i, j] = alt;
                        next[i, j] = next[i, k];
                        phaseUpdated.Add((i, j));

                        var fullPath = ReconstructPath(next, i, j);
                        AddStep(
                            $"Update d[{i}, {j}] = {alt}",
                            $"Via k = {k}: {dik} + {dkj} = {alt} < {oldStr}. Shorten {i} -> {j}.",
                            pivotK: k,
                            activeI: i,
                            activeJ: j,
                            action: CellAction.Updated,
                            equationText: $"d[{i}, {k}] + d[{k}, {j}] = {dik} + {dkj} = {alt} < {oldStr}  ->  {alt}",
                            subNoteText: $"Improved path: {string.Join(" -> ", fullPath)} (cost {alt})",
                            highlightEdges: pathEdges,
                            delayMs: 1200);
                    }
                    else if (k == 2 && i != j && i != k && j != k && oldVal < Inf)
                    {
                        // Show non-improving checks during the k=2 pass so all branches are visible.
                        var pathEdges = BuildCandidateEdges(next, i, k, j);
                        AddStep(
                            $"Keep d[{i}, {j}] = {oldVal}",
                            $"Via k = {k}: {dik} + {dkj} = {alt} >= {oldVal}. Keep existing path.",
                            pivotK: k,
                            activeI: i,
                            activeJ: j,
                            action: CellAction.Kept,
                            equationText: $"d[{i}, {k}] + d[{k}, {j}] = {dik} + {dkj} = {alt} >= {oldVal}  ->  keep {oldVal}",
                            subNoteText: $"Direct/prior path {i} -> {j} remains shorter ({oldVal}).",
                            highlightEdges: pathEdges,
                            delayMs: 1000);
                    }
                }
            }
        }

        bool hasNegativeCycle = false;
        for (int i = 0; i < n; i++)
        {
            if (dist[i, i] < 0)
            {
                hasNegativeCycle = true;
                break;
            }
        }

        phaseUpdated.Clear();
        AddStep(
            "All-Pairs Shortest Paths Complete",
            hasNegativeCycle
                ? "Negative cycle detected on diagonal (d[i, i] < 0)."
                : "Completed k = 0..3. All diagonal entries d[i, i] >= 0 (no negative cycles).",
            pivotK: null,
            activeI: null,
            activeJ: null,
            action: CellAction.None,
            equationText: hasNegativeCycle
                ? "Check diagonal: found d[i, i] < 0  ->  negative cycle!"
                : "Check diagonal: d[0..3, 0..3] == 0  ->  all paths optimal",
            subNoteText: "Final 4x4 matrix stores shortest distance for every pair (i, j).",
            isComplete: true,
            delayMs: 3200);

        return steps;
    }

    private static HashSet<(int From, int To)> BuildCandidateEdges(int[,] next, int i, int k, int j)
    {
        var edgeSet = new HashSet<(int, int)>();
        AddPathEdges(edgeSet, ReconstructPath(next, i, k));
        AddPathEdges(edgeSet, ReconstructPath(next, k, j));
        return edgeSet;
    }

    private static void AddPathEdges(HashSet<(int From, int To)> edgeSet, List<int> path)
    {
        for (int idx = 0; idx + 1 < path.Count; idx++)
            edgeSet.Add((path[idx], path[idx + 1]));
    }

    private static List<int> ReconstructPath(int[,] next, int u, int v)
    {
        var path = new List<int>();
        if (next[u, v] == -1)
            return path;

        int curr = u;
        path.Add(curr);
        int guard = 0;
        while (curr != v && guard++ < 8)
        {
            curr = next[curr, v];
            if (curr == -1)
                break;
            path.Add(curr);
        }

        return path;
    }

    private static string FormatDist(long value) => value >= Inf ? "INF" : value.ToString();

    private static SKBitmap RenderFrame(NodeDef[] nodes, EdgeDef[] edges, StepSnapshot step)
    {
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bmp = new SKBitmap(info);
        using var canvas = new SKCanvas(bmp);

        var (regular, bold) = RenderHelpers.LoadFonts();
        canvas.Clear(RenderHelpers.Bg);

        RenderHelpers.DrawHeader(
            canvas,
            Width,
            $"Floyd-Warshall Algorithm  •  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var graphRect = new SKRect(18, 90, 396, 444);
        RenderHelpers.DrawRoundedPanel(canvas, graphRect, 12);

        var matrixRect = new SKRect(412, 90, Width - 18, 344);
        RenderHelpers.DrawRoundedPanel(canvas, matrixRect, 12);

        var formulaRect = new SKRect(412, 356, Width - 18, 444);
        RenderHelpers.DrawRoundedPanel(canvas, formulaRect, 12);

        DrawGraphPanel(canvas, graphRect, nodes, edges, step, bold, regular);
        DrawMatrixPanel(canvas, matrixRect, nodes.Length, step, bold, regular);
        DrawFormulaPanel(canvas, formulaRect, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.Cyan, "Pivot k (row/col)"),
            (RenderHelpers.Amber, "Via d[i,k]+d[k,j]"),
            (RenderHelpers.Emerald, "Updated / Optimal"),
            (RenderHelpers.Rose, "Kept (Not Shorter)"),
            (RenderHelpers.NodeDefault, "Unchanged"),
        ]);

        return bmp;
    }

    private static void DrawGraphPanel(
        SKCanvas canvas,
        SKRect panel,
        NodeDef[] nodes,
        EdgeDef[] edges,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var titleFont = new SKFont(bold, 14f);
        using var subFont = new SKFont(regular, 12f);
        using var titlePaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("Directed Weighted Graph (V = 4)", panel.Left + 18, panel.Top + 26, SKTextAlign.Left, titleFont, titlePaint);
        string subText = step.PivotK is int pk
            ? $"Active intermediate vertex: k = {pk}"
            : step.IsComplete
                ? "All-pairs shortest paths finalized"
                : "Initial directed edges (6 edges)";
        canvas.DrawText(subText, panel.Left + 18, panel.Top + 45, SKTextAlign.Left, subFont, mutedPaint);

        var nodeMap = nodes.ToDictionary(n => n.Id);
        foreach (var edge in edges)
        {
            bool highlighted = step.HighlightEdges.Contains((edge.From, edge.To));
            DrawDirectedEdge(canvas, nodeMap[edge.From], nodeMap[edge.To], edge.Weight, highlighted, step.Action, bold);
        }

        foreach (var node in nodes)
        {
            bool isPivot = step.PivotK == node.Id;
            bool isEndpoint = step.ActiveI == node.Id || step.ActiveJ == node.Id;
            DrawNode(canvas, node, isPivot, isEndpoint, step.IsComplete, bold, regular);
        }
    }

    private static void DrawDirectedEdge(
        SKCanvas canvas,
        NodeDef from,
        NodeDef to,
        int weight,
        bool highlighted,
        CellAction action,
        SKTypeface bold)
    {
        const float nodeRadius = 24f;
        float dx = to.X - from.X;
        float dy = to.Y - from.Y;
        float len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 1f)
            return;

        float ux = dx / len;
        float uy = dy / len;

        float startX = from.X + ux * (nodeRadius + 2);
        float startY = from.Y + uy * (nodeRadius + 2);
        float endX = to.X - ux * (nodeRadius + 5);
        float endY = to.Y - uy * (nodeRadius + 5);

        SKColor color = SKColor.Parse("#475569");
        float strokeWidth = 2.2f;

        if (highlighted)
        {
            color = action switch
            {
                CellAction.Updated => RenderHelpers.Emerald,
                CellAction.Kept => RenderHelpers.Rose,
                _ => RenderHelpers.Amber
            };
            strokeWidth = 3.8f;
        }
        else if (weight < 0)
        {
            color = SKColor.Parse("#64748B");
        }

        using var linePaint = new SKPaint
        {
            Color = color,
            StrokeWidth = strokeWidth,
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };
        canvas.DrawLine(startX, startY, endX, endY, linePaint);

        // Arrowhead
        const float arrowLen = 10f;
        const float arrowAngle = 0.45f;
        float angle = MathF.Atan2(uy, ux);
        var p1 = new SKPoint(endX, endY);
        var p2 = new SKPoint(
            endX - arrowLen * MathF.Cos(angle - arrowAngle),
            endY - arrowLen * MathF.Sin(angle - arrowAngle));
        var p3 = new SKPoint(
            endX - arrowLen * MathF.Cos(angle + arrowAngle),
            endY - arrowLen * MathF.Sin(angle + arrowAngle));

        using var arrowPath = new SKPath();
        arrowPath.MoveTo(p1);
        arrowPath.LineTo(p2);
        arrowPath.LineTo(p3);
        arrowPath.Close();

        using var arrowPaint = new SKPaint { Color = color, IsAntialias = true, Style = SKPaintStyle.Fill };
        canvas.DrawPath(arrowPath, arrowPaint);

        // Offset diagonal edge weight pills away from the center crossing
        float t = (from.Id, to.Id) is (0, 2) or (1, 3) ? 0.28f : 0.50f;
        float midX = startX + (endX - startX) * t;
        float midY = startY + (endY - startY) * t;

        var pillRect = new SKRect(midX - 13, midY - 11, midX + 13, midY + 11);
        using var pillBg = new SKPaint
        {
            Color = highlighted ? color : RenderHelpers.Bg,
            IsAntialias = true
        };
        using var pillBorder = new SKPaint
        {
            Color = color,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.3f
        };
        canvas.DrawRoundRect(pillRect, 6, 6, pillBg);
        canvas.DrawRoundRect(pillRect, 6, 6, pillBorder);

        using var weightFont = new SKFont(bold, 12f);
        using var weightPaint = new SKPaint
        {
            Color = highlighted ? RenderHelpers.Bg : RenderHelpers.TextPrimary,
            IsAntialias = true
        };
        canvas.DrawText(weight.ToString(), midX, midY + 4.2f, SKTextAlign.Center, weightFont, weightPaint);
    }

    private static void DrawNode(
        SKCanvas canvas,
        NodeDef node,
        bool isPivot,
        bool isEndpoint,
        bool isComplete,
        SKTypeface bold,
        SKTypeface regular)
    {
        const float r = 24f;

        SKColor fill;
        SKColor ring;
        SKColor textColor;

        if (isPivot)
        {
            fill = RenderHelpers.Cyan;
            ring = SKColor.Parse("#E0F2FE");
            textColor = RenderHelpers.Bg;
        }
        else if (isEndpoint)
        {
            fill = SKColor.Parse("#78350F");
            ring = RenderHelpers.Amber;
            textColor = RenderHelpers.TextPrimary;
        }
        else if (isComplete)
        {
            fill = SKColor.Parse("#065F46");
            ring = RenderHelpers.Emerald;
            textColor = RenderHelpers.TextPrimary;
        }
        else
        {
            fill = RenderHelpers.NodeDefault;
            ring = SKColor.Parse("#64748B");
            textColor = RenderHelpers.TextPrimary;
        }

        if (isPivot || isEndpoint)
        {
            using var glowPaint = new SKPaint
            {
                Color = ring.WithAlpha(60),
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };
            canvas.DrawCircle(node.X, node.Y, r + 6, glowPaint);
        }

        using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
        using var ringPaint = new SKPaint { Color = ring, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2.5f };
        canvas.DrawCircle(node.X, node.Y, r, fillPaint);
        canvas.DrawCircle(node.X, node.Y, r, ringPaint);

        using var idFont = new SKFont(bold, 18f);
        using var idPaint = new SKPaint { Color = textColor, IsAntialias = true };
        canvas.DrawText(node.Id.ToString(), node.X, node.Y + 6.5f, SKTextAlign.Center, idFont, idPaint);

        if (isPivot)
        {
            using var tagFont = new SKFont(bold, 10.5f);
            using var tagPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };
            float tagY = node.Id is 0 or 1 ? node.Y - r - 8 : node.Y + r + 16;
            canvas.DrawText("PIVOT k", node.X, tagY, SKTextAlign.Center, tagFont, tagPaint);
        }
        else if (isEndpoint)
        {
            using var tagFont = new SKFont(regular, 10.5f);
            using var tagPaint = new SKPaint { Color = RenderHelpers.Amber, IsAntialias = true };
            float tagY = node.Id is 0 or 1 ? node.Y - r - 8 : node.Y + r + 16;
            canvas.DrawText("i / j", node.X, tagY, SKTextAlign.Center, tagFont, tagPaint);
        }
    }

    private static void DrawMatrixPanel(
        SKCanvas canvas,
        SKRect panel,
        int n,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var titleFont = new SKFont(bold, 14f);
        using var badgeFont = new SKFont(bold, 12f);
        using var hdrFont = new SKFont(bold, 13f);
        using var cellFont = new SKFont(bold, 15.5f);
        using var titlePaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("Distance Matrix d[i, j]", panel.Left + 18, panel.Top + 26, SKTextAlign.Left, titleFont, titlePaint);

        string phaseText = step.PivotK is int pk
            ? $"k = {pk}"
            : step.IsComplete ? "Done" : "Init";
        SKColor badgeColor = step.PivotK is not null
            ? RenderHelpers.Cyan
            : step.IsComplete ? RenderHelpers.Emerald : RenderHelpers.TextMuted;

        var badgeRect = new SKRect(panel.Right - 88, panel.Top + 10, panel.Right - 18, panel.Top + 32);
        using var badgeBg = new SKPaint { Color = badgeColor.WithAlpha(35), IsAntialias = true };
        using var badgeBorder = new SKPaint { Color = badgeColor, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
        using var badgePaint = new SKPaint { Color = badgeColor, IsAntialias = true };
        canvas.DrawRoundRect(badgeRect, 6, 6, badgeBg);
        canvas.DrawRoundRect(badgeRect, 6, 6, badgeBorder);
        canvas.DrawText(phaseText, badgeRect.MidX, badgeRect.MidY + 4.2f, SKTextAlign.Center, badgeFont, badgePaint);

        const float cellW = 92f;
        const float cellH = 38f;
        const float gap = 6f;
        float gridLeft = panel.Left + 60f;
        float gridTop = panel.Top + 68f;

        // Corner label
        canvas.DrawText("i \\ j", panel.Left + 34, gridTop - 11, SKTextAlign.Center, hdrFont, mutedPaint);

        // Column headers j
        for (int j = 0; j < n; j++)
        {
            float cx = gridLeft + j * (cellW + gap) + cellW / 2f;
            bool isPivotCol = step.PivotK == j;
            bool isActiveJ = step.ActiveJ == j;
            SKColor colHdrColor = isPivotCol
                ? RenderHelpers.Cyan
                : isActiveJ ? RenderHelpers.Amber : RenderHelpers.TextMuted;
            using var colHdrPaint = new SKPaint { Color = colHdrColor, IsAntialias = true };
            canvas.DrawText(j.ToString(), cx, gridTop - 11, SKTextAlign.Center, hdrFont, colHdrPaint);
        }

        // Rows i and matrix cells
        for (int i = 0; i < n; i++)
        {
            float cellTop = gridTop + i * (cellH + gap);
            float rowMidY = cellTop + cellH / 2f + 4.5f;

            bool isPivotRow = step.PivotK == i;
            bool isActiveI = step.ActiveI == i;
            SKColor rowHdrColor = isPivotRow
                ? RenderHelpers.Cyan
                : isActiveI ? RenderHelpers.Amber : RenderHelpers.TextMuted;
            using var rowHdrPaint = new SKPaint { Color = rowHdrColor, IsAntialias = true };
            canvas.DrawText(i.ToString(), panel.Left + 34, rowMidY, SKTextAlign.Center, hdrFont, rowHdrPaint);

            for (int j = 0; j < n; j++)
            {
                float cellLeft = gridLeft + j * (cellW + gap);
                var cellRect = new SKRect(cellLeft, cellTop, cellLeft + cellW, cellTop + cellH);

                bool isTarget = step.ActiveI == i && step.ActiveJ == j;
                bool isOperandIK = step.PivotK is int k1 && step.ActiveI == i && j == k1 && !isTarget;
                bool isOperandKJ = step.PivotK is int k2 && i == k2 && step.ActiveJ == j && !isTarget;
                bool inPivotCross = step.PivotK is int kp && (i == kp || j == kp);
                bool wasUpdatedInPhase = step.UpdatedSinceLastPhase.Contains((i, j));

                SKColor fill = RenderHelpers.Bg;
                SKColor border = RenderHelpers.PanelBorder;
                SKColor valColor = step.Dist[i, j] >= Inf ? RenderHelpers.TextMuted : RenderHelpers.TextPrimary;
                float strokeWidth = 1.2f;

                if (step.IsComplete)
                {
                    if (i == j)
                    {
                        fill = SKColor.Parse("#064E3B");
                        border = RenderHelpers.Emerald;
                        valColor = RenderHelpers.Emerald;
                        strokeWidth = 1.8f;
                    }
                    else
                    {
                        fill = SKColor.Parse("#0F2922");
                        border = RenderHelpers.Emerald.WithAlpha(140);
                    }
                }
                else if (isTarget)
                {
                    SKColor accent = step.Action == CellAction.Updated ? RenderHelpers.Emerald : RenderHelpers.Rose;
                    fill = accent.WithAlpha(48);
                    border = accent;
                    valColor = accent;
                    strokeWidth = 2.4f;
                }
                else if (isOperandIK || isOperandKJ)
                {
                    fill = RenderHelpers.Amber.WithAlpha(42);
                    border = RenderHelpers.Amber;
                    valColor = RenderHelpers.Amber;
                    strokeWidth = 2.0f;
                }
                else if (inPivotCross)
                {
                    fill = RenderHelpers.Cyan.WithAlpha(24);
                    border = RenderHelpers.Cyan.WithAlpha(135);
                    if (wasUpdatedInPhase)
                        valColor = RenderHelpers.Emerald;
                }
                else if (wasUpdatedInPhase)
                {
                    fill = RenderHelpers.Emerald.WithAlpha(24);
                    border = RenderHelpers.Emerald.WithAlpha(150);
                    valColor = RenderHelpers.Emerald;
                }

                using var cellFill = new SKPaint { Color = fill, IsAntialias = true };
                using var cellBorder = new SKPaint
                {
                    Color = border,
                    IsAntialias = true,
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = strokeWidth
                };
                canvas.DrawRoundRect(cellRect, 6, 6, cellFill);
                canvas.DrawRoundRect(cellRect, 6, 6, cellBorder);

                using var valPaint = new SKPaint { Color = valColor, IsAntialias = true };
                string text = FormatDist(step.Dist[i, j]);
                canvas.DrawText(text, cellRect.MidX, cellRect.MidY + 5.5f, SKTextAlign.Center, cellFont, valPaint);
            }
        }
    }

    private static void DrawFormulaPanel(
        SKCanvas canvas,
        SKRect panel,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headerFont = new SKFont(bold, 12.5f);
        using var eqFont = new SKFont(bold, 13.5f);
        using var subFont = new SKFont(regular, 12.5f);

        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
        using var primaryPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };

        SKColor eqColor = step.Action switch
        {
            CellAction.Updated => RenderHelpers.Emerald,
            CellAction.Kept => RenderHelpers.Rose,
            _ => step.IsComplete ? RenderHelpers.Emerald : RenderHelpers.Cyan
        };
        using var eqPaint = new SKPaint { Color = eqColor, IsAntialias = true };

        canvas.DrawText("Recurrence: d[i, j] = min(d[i, j], d[i, k] + d[k, j])", panel.Left + 18, panel.Top + 23, SKTextAlign.Left, headerFont, mutedPaint);
        canvas.DrawText(step.EquationText, panel.Left + 18, panel.Top + 49, SKTextAlign.Left, eqFont, eqPaint);
        canvas.DrawText(step.SubNoteText, panel.Left + 18, panel.Top + 72, SKTextAlign.Left, subFont, primaryPaint);
    }
}

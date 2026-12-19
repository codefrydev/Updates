using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class BellmanFordVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record NodeDef(int Id, float X, float Y, bool BadgeAbove, string? Tag = null);
    private sealed record EdgeDef(int From, int To, int Weight);

    private enum EdgeState
    {
        Default,
        Tree,
        Relaxed,
        Rejected
    }

    private enum NodeState
    {
        Unreached,
        Reached,
        ActiveSource,
        Updated,
        Complete
    }

    private sealed record StepSnapshot(
        int StepNumber,
        string PassLabel,
        string Title,
        string Detail,
        long[] Dist,
        int[] Prev,
        int? ActiveEdgeIndex,
        EdgeState ActiveEdgeState,
        int? ActiveSourceNode,
        int? HighlightedNode,
        bool UpdatedThisPass,
        bool IsCycleCheck,
        bool HasNegativeCycle,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        var nodes = new NodeDef[]
        {
            new(0, 84,  267, BadgeAbove: false, Tag: "SOURCE"),
            new(1, 240, 172, BadgeAbove: true),
            new(2, 212, 368, BadgeAbove: false),
            new(3, 400, 344, BadgeAbove: false),
            new(4, 526, 248, BadgeAbove: true),
        };

        // Planar directed graph with a negative edge (2 -> 1, weight -4)
        // ordered so Pass 2 relaxes a cascading shorter path 0 -> 2 -> 1 -> 3 -> 4.
        var edges = new EdgeDef[]
        {
            new(2, 1, -4),
            new(1, 3, 3),
            new(3, 4, 2),
            new(0, 1, 5),
            new(0, 2, 6),
            new(2, 3, 4),
            new(1, 4, 7),
        };

        var steps = RunBellmanFordAndRecordSteps(nodes.Length, edges, source: 0);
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

    private static List<StepSnapshot> RunBellmanFordAndRecordSteps(
        int vertexCount,
        EdgeDef[] edges,
        int source)
    {
        var dist = new long[vertexCount];
        var prev = new int[vertexCount];
        Array.Fill(dist, long.MaxValue);
        Array.Fill(prev, -1);
        dist[source] = 0;

        var steps = new List<StepSnapshot>();
        int stepNum = 0;

        void AddStep(
            string passLabel,
            string title,
            string detail,
            int? activeEdgeIndex = null,
            EdgeState activeEdgeState = EdgeState.Default,
            int? activeSourceNode = null,
            int? highlightedNode = null,
            bool updatedThisPass = false,
            bool isCycleCheck = false,
            bool hasNegativeCycle = false,
            bool isComplete = false,
            int delayMs = 1100)
        {
            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                PassLabel: passLabel,
                Title: title,
                Detail: detail,
                Dist: (long[])dist.Clone(),
                Prev: (int[])prev.Clone(),
                ActiveEdgeIndex: activeEdgeIndex,
                ActiveEdgeState: activeEdgeState,
                ActiveSourceNode: activeSourceNode,
                HighlightedNode: highlightedNode,
                UpdatedThisPass: updatedThisPass,
                IsCycleCheck: isCycleCheck,
                HasNegativeCycle: hasNegativeCycle,
                IsComplete: isComplete,
                DelayMs: delayMs));
        }

        AddStep(
            passLabel: $"Init  |  |V|-1 = {vertexCount - 1} passes",
            title: "Initialize Distances",
            detail: $"Set dist[{source}] = 0 and all other dist[v] = inf. Ready for {vertexCount - 1} edge passes.",
            activeSourceNode: source,
            highlightedNode: source,
            delayMs: 1300);

        int maxPasses = vertexCount - 1;
        for (int pass = 1; pass <= maxPasses; pass++)
        {
            bool updated = false;
            var passSnapshots = new List<StepSnapshot>();
            var skippedLabels = new List<string>();

            void FlushSkipped()
            {
                if (skippedLabels.Count == 0)
                    return;

                string edgeList = string.Join(", ", skippedLabels);
                passSnapshots.Add(new StepSnapshot(
                    StepNumber: 0,
                    PassLabel: $"Pass {pass} / {maxPasses}  |  updated={updated.ToString().ToLowerInvariant()}",
                    Title: $"Pass {pass}: Skip Unreachable Edges",
                    Detail: $"Edges {edgeList} have dist[u] = inf; skip until u is reached.",
                    Dist: (long[])dist.Clone(),
                    Prev: (int[])prev.Clone(),
                    ActiveEdgeIndex: null,
                    ActiveEdgeState: EdgeState.Default,
                    ActiveSourceNode: null,
                    HighlightedNode: null,
                    UpdatedThisPass: updated,
                    IsCycleCheck: false,
                    HasNegativeCycle: false,
                    IsComplete: false,
                    DelayMs: 950));
                skippedLabels.Clear();
            }

            for (int i = 0; i < edges.Length; i++)
            {
                var e = edges[i];
                if (dist[e.From] == long.MaxValue)
                {
                    skippedLabels.Add($"{e.From}->{e.To}");
                    continue;
                }

                FlushSkipped();

                long oldDist = dist[e.To];
                long alt = dist[e.From] + e.Weight;
                string oldStr = oldDist == long.MaxValue ? "inf" : oldDist.ToString();
                string weightExpr = e.Weight < 0 ? $"({e.Weight})" : e.Weight.ToString();

                if (alt < oldDist)
                {
                    dist[e.To] = alt;
                    prev[e.To] = e.From;
                    updated = true;

                    passSnapshots.Add(new StepSnapshot(
                        StepNumber: 0,
                        PassLabel: $"Pass {pass} / {maxPasses}  |  updated=true",
                        Title: $"Pass {pass}: Relax {e.From} -> {e.To} (w={e.Weight})",
                        Detail: $"{dist[e.From]} + {weightExpr} = {alt} < {oldStr}. Update dist[{e.To}] = {alt}, prev[{e.To}] = {e.From}.",
                        Dist: (long[])dist.Clone(),
                        Prev: (int[])prev.Clone(),
                        ActiveEdgeIndex: i,
                        ActiveEdgeState: EdgeState.Relaxed,
                        ActiveSourceNode: e.From,
                        HighlightedNode: e.To,
                        UpdatedThisPass: true,
                        IsCycleCheck: false,
                        HasNegativeCycle: false,
                        IsComplete: false,
                        DelayMs: e.Weight < 0 ? 1300 : 1150));
                }
                else
                {
                    passSnapshots.Add(new StepSnapshot(
                        StepNumber: 0,
                        PassLabel: $"Pass {pass} / {maxPasses}  |  updated={updated.ToString().ToLowerInvariant()}",
                        Title: $"Pass {pass}: Check {e.From} -> {e.To} (w={e.Weight})",
                        Detail: $"{dist[e.From]} + {weightExpr} = {alt} >= {oldStr}. Keep dist[{e.To}] = {oldStr}.",
                        Dist: (long[])dist.Clone(),
                        Prev: (int[])prev.Clone(),
                        ActiveEdgeIndex: i,
                        ActiveEdgeState: EdgeState.Rejected,
                        ActiveSourceNode: e.From,
                        HighlightedNode: null,
                        UpdatedThisPass: updated,
                        IsCycleCheck: false,
                        HasNegativeCycle: false,
                        IsComplete: false,
                        DelayMs: 900));
                }
            }

            FlushSkipped();

            if (!updated)
            {
                AddStep(
                    passLabel: $"Pass {pass} / {maxPasses}  |  updated=false",
                    title: $"Pass {pass}: Early Exit (No Updates)",
                    detail: $"Scanned all {edges.Length} edges with 0 relaxations; stop passes early.",
                    updatedThisPass: false,
                    delayMs: 1150);
                break;
            }

            foreach (var snap in passSnapshots)
            {
                steps.Add(snap with { StepNumber = stepNum++ });
            }
        }

        // Extra pass: verify no reachable negative-weight cycle
        bool hasNegativeCycle = false;
        int? cycleEdgeIndex = null;
        for (int i = 0; i < edges.Length; i++)
        {
            var e = edges[i];
            if (dist[e.From] != long.MaxValue && dist[e.From] + e.Weight < dist[e.To])
            {
                hasNegativeCycle = true;
                cycleEdgeIndex = i;
                break;
            }
        }

        AddStep(
            passLabel: "Cycle Check  |  extra pass",
            title: hasNegativeCycle ? "Negative-Weight Cycle Detected!" : "Negative-Cycle Check Passed",
            detail: hasNegativeCycle
                ? $"Edge {edges[cycleEdgeIndex!.Value].From}->{edges[cycleEdgeIndex.Value].To} still relaxes -> negative cycle."
                : $"Extra pass over {edges.Length} edges: no edge relaxes -> no negative cycle.",
            activeEdgeIndex: cycleEdgeIndex,
            activeEdgeState: hasNegativeCycle ? EdgeState.Rejected : EdgeState.Default,
            isCycleCheck: true,
            hasNegativeCycle: hasNegativeCycle,
            delayMs: 1200);

        string summaryDist = string.Join(", ", dist.Select(d => d == long.MaxValue ? "inf" : d.ToString()));
        AddStep(
            passLabel: "Done  |  No negative cycle",
            title: "Shortest Paths Complete",
            detail: $"Final dist[] = [{summaryDist}]. Green edges form the shortest-path tree.",
            isComplete: true,
            delayMs: 3200);

        return steps;
    }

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
            $"Bellman-Ford Algorithm  |  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var graphRect = new SKRect(18, 90, 586, 444);
        RenderHelpers.DrawRoundedPanel(canvas, graphRect, 12);

        var edgesRect = new SKRect(602, 90, Width - 18, 274);
        RenderHelpers.DrawRoundedPanel(canvas, edgesRect, 12);

        var distRect = new SKRect(602, 286, Width - 18, 444);
        RenderHelpers.DrawRoundedPanel(canvas, distRect, 12);

        DrawPassBadge(canvas, graphRect, step, bold, regular);

        var treeEdges = new HashSet<(int From, int To)>();
        for (int v = 0; v < step.Prev.Length; v++)
        {
            if (step.Prev[v] != -1)
                treeEdges.Add((step.Prev[v], v));
        }

        var nodeMap = nodes.ToDictionary(n => n.Id);
        for (int i = 0; i < edges.Length; i++)
        {
            var edge = edges[i];
            var from = nodeMap[edge.From];
            var to = nodeMap[edge.To];

            EdgeState eState = EdgeState.Default;
            if (step.ActiveEdgeIndex == i && !step.IsComplete)
                eState = step.ActiveEdgeState;
            else if (treeEdges.Contains((edge.From, edge.To)))
                eState = EdgeState.Tree;

            DrawDirectedEdge(canvas, from, to, edge.Weight, eState, bold);
        }

        foreach (var node in nodes)
        {
            bool isReached = step.Dist[node.Id] != long.MaxValue;
            NodeState nState = step.IsComplete && isReached
                ? NodeState.Complete
                : step.HighlightedNode == node.Id
                    ? NodeState.Updated
                    : step.ActiveSourceNode == node.Id
                        ? NodeState.ActiveSource
                        : isReached
                            ? NodeState.Reached
                            : NodeState.Unreached;

            string distLabel = isReached ? $"d={step.Dist[node.Id]}" : "d=inf";
            DrawNode(canvas, node, nState, distLabel, bold, regular);
        }

        DrawEdgesPanel(canvas, edgesRect, edges, treeEdges, step, bold, regular);
        DrawDistanceTablePanel(canvas, distRect, nodes, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Unreached"),
            (RenderHelpers.Cyan, "Active Source u"),
            (RenderHelpers.Amber, "Relaxed Edge / v"),
            (RenderHelpers.Emerald, "Shortest-Path Tree"),
            (RenderHelpers.Rose, "No Improvement"),
        ]);

        return bmp;
    }

    private static void DrawPassBadge(
        SKCanvas canvas,
        SKRect graphRect,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        SKColor accent = step.IsComplete
            ? RenderHelpers.Emerald
            : step.IsCycleCheck
                ? RenderHelpers.Cyan
                : step.UpdatedThisPass
                    ? RenderHelpers.Amber
                    : RenderHelpers.TextMuted;

        using var font = new SKFont(bold, 11.5f);
        float textW = font.MeasureText(step.PassLabel);
        var badgeRect = new SKRect(graphRect.Left + 14, graphRect.Top + 12, graphRect.Left + 34 + textW, graphRect.Top + 36);

        using var bgPaint = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        using var borderPaint = new SKPaint
        {
            Color = accent.WithAlpha(180),
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.2f
        };
        using var textPaint = new SKPaint { Color = accent, IsAntialias = true };

        canvas.DrawRoundRect(badgeRect, 6, 6, bgPaint);
        canvas.DrawRoundRect(badgeRect, 6, 6, borderPaint);
        canvas.DrawText(step.PassLabel, badgeRect.Left + 10, badgeRect.Top + 16.5f, SKTextAlign.Left, font, textPaint);

        using var hintFont = new SKFont(regular, 11f);
        using var hintPaint = new SKPaint { Color = SKColor.Parse("#64748B"), IsAntialias = true };
        canvas.DrawText("Negative weight edge: 2 -> 1 (-4)", graphRect.Right - 14, graphRect.Top + 28, SKTextAlign.Right, hintFont, hintPaint);
    }

    private static void DrawDirectedEdge(
        SKCanvas canvas,
        NodeDef from,
        NodeDef to,
        int weight,
        EdgeState state,
        SKTypeface bold)
    {
        const float nodeRadius = 24f;
        float dx = to.X - from.X;
        float dy = to.Y - from.Y;
        float len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 1f) return;

        float ux = dx / len;
        float uy = dy / len;

        float startX = from.X + ux * (nodeRadius + 2);
        float startY = from.Y + uy * (nodeRadius + 2);
        float endX = to.X - ux * (nodeRadius + 5);
        float endY = to.Y - uy * (nodeRadius + 5);

        SKColor color = state switch
        {
            EdgeState.Tree => RenderHelpers.Emerald,
            EdgeState.Relaxed => RenderHelpers.Amber,
            EdgeState.Rejected => RenderHelpers.Rose,
            _ => SKColor.Parse("#475569")
        };

        float strokeWidth = state switch
        {
            EdgeState.Tree => 4.0f,
            EdgeState.Relaxed => 3.8f,
            EdgeState.Rejected => 3.0f,
            _ => 2.2f
        };

        using var linePaint = new SKPaint
        {
            Color = color,
            StrokeWidth = strokeWidth,
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };

        if (state == EdgeState.Rejected)
            linePaint.PathEffect = SKPathEffect.CreateDash([6, 5], 0);

        canvas.DrawLine(startX, startY, endX, endY, linePaint);

        // Arrowhead
        const float arrowLen = 10.5f;
        const float arrowAngle = 0.44f;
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

        // Weight pill at edge midpoint
        float midX = (startX + endX) * 0.5f;
        float midY = (startY + endY) * 0.5f;

        float pillHalfW = weight < 0 ? 15f : 12f;
        var pillRect = new SKRect(midX - pillHalfW, midY - 10.5f, midX + pillHalfW, midY + 10.5f);

        SKColor pillFill = state == EdgeState.Default
            ? (weight < 0 ? SKColor.Parse("#1E1B4B") : RenderHelpers.Bg)
            : color;
        SKColor pillStroke = state == EdgeState.Default && weight < 0
            ? RenderHelpers.Cyan
            : color;
        SKColor textColor = state == EdgeState.Default
            ? (weight < 0 ? RenderHelpers.Cyan : SKColor.Parse("#E2E8F0"))
            : SKColor.Parse("#0F172A");

        using var pillBg = new SKPaint { Color = pillFill, IsAntialias = true };
        using var pillBorder = new SKPaint
        {
            Color = pillStroke,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.3f
        };
        canvas.DrawRoundRect(pillRect, 6, 6, pillBg);
        canvas.DrawRoundRect(pillRect, 6, 6, pillBorder);

        using var weightFont = new SKFont(bold, 12f);
        using var weightPaint = new SKPaint { Color = textColor, IsAntialias = true };
        canvas.DrawText(weight.ToString(), midX, midY + 4.2f, SKTextAlign.Center, weightFont, weightPaint);
    }

    private static void DrawNode(
        SKCanvas canvas,
        NodeDef node,
        NodeState state,
        string distLabel,
        SKTypeface bold,
        SKTypeface regular)
    {
        const float r = 24f;

        SKColor fill = state switch
        {
            NodeState.ActiveSource => RenderHelpers.Cyan,
            NodeState.Updated => SKColor.Parse("#78350F"),
            NodeState.Complete => SKColor.Parse("#065F46"),
            NodeState.Reached => SKColor.Parse("#1E3A5F"),
            _ => RenderHelpers.NodeDefault
        };

        SKColor ring = state switch
        {
            NodeState.ActiveSource => SKColor.Parse("#E0F2FE"),
            NodeState.Updated => RenderHelpers.Amber,
            NodeState.Complete => RenderHelpers.Emerald,
            NodeState.Reached => RenderHelpers.Emerald.WithAlpha(180),
            _ => SKColor.Parse("#64748B")
        };

        SKColor idColor = state == NodeState.ActiveSource
            ? SKColor.Parse("#0F172A")
            : RenderHelpers.TextPrimary;

        if (state is NodeState.ActiveSource or NodeState.Updated)
        {
            using var glow = new SKPaint { Color = ring.WithAlpha(65), IsAntialias = true };
            canvas.DrawCircle(node.X, node.Y, r + 7, glow);
        }

        using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
        using var ringPaint = new SKPaint { Color = ring, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2.5f };
        canvas.DrawCircle(node.X, node.Y, r, fillPaint);
        canvas.DrawCircle(node.X, node.Y, r, ringPaint);

        using var idFont = new SKFont(bold, 18f);
        using var idPaint = new SKPaint { Color = idColor, IsAntialias = true };
        canvas.DrawText(node.Id.ToString(), node.X, node.Y + 6f, SKTextAlign.Center, idFont, idPaint);

        float badgeTop = node.BadgeAbove ? node.Y - r - 21 : node.Y + r + 4;
        float badgeBottom = badgeTop + 17;
        var badgeRect = new SKRect(node.X - 24, badgeTop, node.X + 24, badgeBottom);

        using var badgeBg = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        using var badgeBorder = new SKPaint { Color = ring, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBg);
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBorder);

        using var distFont = new SKFont(regular, 11f);
        using var distPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        canvas.DrawText(distLabel, node.X, badgeTop + 12.5f, SKTextAlign.Center, distFont, distPaint);

        if (node.Tag is not null)
        {
            using var tagFont = new SKFont(bold, 10f);
            using var tagPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };
            canvas.DrawText(node.Tag, node.X, node.Y - r - 7, SKTextAlign.Center, tagFont, tagPaint);
        }
    }

    private static void DrawEdgesPanel(
        SKCanvas canvas,
        SKRect rect,
        EdgeDef[] edges,
        HashSet<(int From, int To)> treeEdges,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var rowFont = new SKFont(regular, 12f);
        using var rowBoldFont = new SKFont(bold, 12f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };

        canvas.DrawText("Edge List (u -> v, weight)", rect.Left + 14, rect.Top + 22, SKTextAlign.Left, headFont, headPaint);

        float y = rect.Top + 44;
        for (int i = 0; i < edges.Length; i++)
        {
            var e = edges[i];
            bool isActive = step.ActiveEdgeIndex == i && !step.IsComplete;
            bool isTree = treeEdges.Contains((e.From, e.To));

            if (isActive)
            {
                SKColor hlColor = step.ActiveEdgeState == EdgeState.Relaxed
                    ? RenderHelpers.Amber.WithAlpha(48)
                    : RenderHelpers.Rose.WithAlpha(48);
                var rowRect = new SKRect(rect.Left + 10, y - 13, rect.Right - 10, y + 5);
                using var hlPaint = new SKPaint { Color = hlColor, IsAntialias = true };
                canvas.DrawRoundRect(rowRect, 4, 4, hlPaint);
            }

            SKColor rowColor = isActive
                ? (step.ActiveEdgeState == EdgeState.Relaxed ? RenderHelpers.Amber : RenderHelpers.Rose)
                : isTree
                    ? RenderHelpers.Emerald
                    : RenderHelpers.TextPrimary;

            string statusText = isActive
                ? (step.ActiveEdgeState == EdgeState.Relaxed ? "relaxed" : "no change")
                : isTree
                    ? "in tree"
                    : e.Weight < 0
                        ? "negative"
                        : "";

            SKColor statusColor = isActive
                ? rowColor
                : isTree
                    ? RenderHelpers.Emerald
                    : RenderHelpers.Cyan;

            using var edgePaint = new SKPaint { Color = rowColor, IsAntialias = true };
            using var statusPaint = new SKPaint { Color = statusColor, IsAntialias = true };

            canvas.DrawText($"{i + 1}.  {e.From} -> {e.To}", rect.Left + 16, y, SKTextAlign.Left, isActive ? rowBoldFont : rowFont, edgePaint);
            canvas.DrawText($"w = {e.Weight}", rect.Left + 114, y, SKTextAlign.Left, e.Weight < 0 ? rowBoldFont : rowFont, edgePaint);
            if (statusText.Length > 0)
                canvas.DrawText(statusText, rect.Right - 16, y, SKTextAlign.Right, rowFont, statusPaint);

            y += 19.5f;
        }
    }

    private static void DrawDistanceTablePanel(
        SKCanvas canvas,
        SKRect rect,
        NodeDef[] nodes,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var colFont = new SKFont(bold, 11.5f);
        using var rowFont = new SKFont(regular, 12f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("State Table (dist[] / prev[])", rect.Left + 14, rect.Top + 22, SKTextAlign.Left, headFont, headPaint);

        float colNode = rect.Left + 20;
        float colDist = rect.Left + 76;
        float colPrev = rect.Left + 136;
        float colState = rect.Left + 194;

        float headerY = rect.Top + 43;
        canvas.DrawText("v", colNode + 4, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("dist", colDist, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("prev", colPrev, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("status", colState, headerY, SKTextAlign.Left, colFont, mutedPaint);

        float y = headerY + 20;
        foreach (var node in nodes)
        {
            bool highlighted = step.HighlightedNode == node.Id;
            if (highlighted)
            {
                var rowRect = new SKRect(rect.Left + 10, y - 13, rect.Right - 10, y + 5);
                using var hlPaint = new SKPaint { Color = RenderHelpers.Amber.WithAlpha(45), IsAntialias = true };
                canvas.DrawRoundRect(rowRect, 4, 4, hlPaint);
            }

            long d = step.Dist[node.Id];
            int p = step.Prev[node.Id];

            string dStr = d == long.MaxValue ? "inf" : d.ToString();
            string pStr = p == -1 ? "-" : p.ToString();
            string sStr = step.IsComplete && d != long.MaxValue ? "final"
                : highlighted ? "updated"
                : step.ActiveSourceNode == node.Id ? "source u"
                : d != long.MaxValue ? "reached"
                : "inf";

            SKColor sColor = sStr switch
            {
                "final" => RenderHelpers.Emerald,
                "updated" => RenderHelpers.Amber,
                "source u" => RenderHelpers.Cyan,
                "reached" => RenderHelpers.Emerald,
                _ => RenderHelpers.TextMuted
            };

            using var valPaint = new SKPaint { Color = highlighted ? RenderHelpers.Amber : RenderHelpers.TextPrimary, IsAntialias = true };
            using var statusPaint = new SKPaint { Color = sColor, IsAntialias = true };

            canvas.DrawText(node.Id.ToString(), colNode + 4, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(dStr, colDist + 4, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(pStr, colPrev + 10, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(sStr, colState, y, SKTextAlign.Left, rowFont, statusPaint);

            y += 19f;
        }
    }
}

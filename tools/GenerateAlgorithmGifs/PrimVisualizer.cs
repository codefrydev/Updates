using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class PrimVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record NodeDef(int Id, float X, float Y, string? Tag = null);
    private sealed record EdgeDef(int From, int To, int Weight);
    private sealed record MstEdge(int From, int To, int Weight);

    private enum NodeState
    {
        Unvisited,
        InQueue,
        Current,
        Visited
    }

    private enum EdgeState
    {
        Default,
        InQueue,
        MstEdge,
        ActiveAdd,
        ActiveEnqueue,
        Rejected
    }

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        IReadOnlyList<MstEdge> QueueItems,
        IReadOnlyList<MstEdge> MstEdges,
        long TotalWeight,
        int? ActiveNode,
        (int From, int To)? ActiveEdge,
        EdgeState ActiveEdgeState,
        IReadOnlySet<(int From, int To)> EnqueuedHighlightEdges,
        IReadOnlySet<int> VisitedNodes,
        bool HighlightNewestMstEdge,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        var nodes = new NodeDef[]
        {
            new(0, 92,  268, "START"),
            new(1, 242, 152),
            new(2, 242, 382),
            new(3, 412, 152),
            new(4, 412, 382),
            new(5, 542, 268),
        };

        var edges = new EdgeDef[]
        {
            new(0, 1, 4),
            new(0, 2, 2),
            new(1, 2, 1),
            new(1, 3, 5),
            new(1, 4, 3),
            new(2, 4, 7),
            new(3, 4, 6),
            new(3, 5, 2),
            new(4, 5, 4),
        };

        var steps = RunPrimAndRecordSteps(nodes, edges, start: 0);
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

    private static List<StepSnapshot> RunPrimAndRecordSteps(
        NodeDef[] nodes,
        EdgeDef[] edges,
        int start)
    {
        var adj = nodes.ToDictionary(n => n.Id, _ => new List<EdgeDef>());
        foreach (var e in edges)
        {
            adj[e.From].Add(new EdgeDef(e.From, e.To, e.Weight));
            adj[e.To].Add(new EdgeDef(e.To, e.From, e.Weight));
        }

        foreach (var list in adj.Values)
            list.Sort((a, b) => a.Weight != b.Weight ? a.Weight.CompareTo(b.Weight) : a.To.CompareTo(b.To));

        var visited = new HashSet<int>();
        var mst = new List<MstEdge>(nodes.Length - 1);
        var pq = new List<MstEdge>();
        long total = 0;
        var steps = new List<StepSnapshot>();
        int stepNum = 0;

        void AddStep(
            string title,
            string detail,
            int? activeNode = null,
            (int From, int To)? activeEdge = null,
            EdgeState activeEdgeState = EdgeState.Default,
            IEnumerable<(int From, int To)>? enqueuedHighlight = null,
            bool highlightNewestMst = false,
            bool isComplete = false,
            int delayMs = 1150)
        {
            var sortedPq = pq
                .OrderBy(e => e.Weight)
                .ThenBy(e => e.From)
                .ThenBy(e => e.To)
                .ToList();

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: title,
                Detail: detail,
                QueueItems: sortedPq,
                MstEdges: mst.ToList(),
                TotalWeight: total,
                ActiveNode: activeNode,
                ActiveEdge: activeEdge,
                ActiveEdgeState: activeEdgeState,
                EnqueuedHighlightEdges: enqueuedHighlight is null
                    ? new HashSet<(int, int)>()
                    : new HashSet<(int, int)>(enqueuedHighlight),
                VisitedNodes: new HashSet<int>(visited),
                HighlightNewestMstEdge: highlightNewestMst,
                IsComplete: isComplete,
                DelayMs: delayMs));
        }

        List<MstEdge> EnqueueUnvisitedNeighbors(int u)
        {
            var added = new List<MstEdge>();
            foreach (var e in adj[u])
            {
                if (!visited.Contains(e.To))
                {
                    var item = new MstEdge(u, e.To, e.Weight);
                    pq.Add(item);
                    added.Add(item);
                }
            }
            return added;
        }

        visited.Add(start);
        var initialEdges = EnqueueUnvisitedNeighbors(start);
        AddStep(
            $"Initialize at start vertex {start}",
            $"Mark {start} visited and push edges {FormatEdgeList(initialEdges)} into PQ.",
            activeNode: start,
            enqueuedHighlight: initialEdges.Select(e => (e.From, e.To)),
            delayMs: 1400);

        while (pq.Count > 0 && mst.Count < nodes.Length - 1)
        {
            pq.Sort((a, b) =>
            {
                int cmp = a.Weight.CompareTo(b.Weight);
                if (cmp != 0) return cmp;
                cmp = a.From.CompareTo(b.From);
                return cmp != 0 ? cmp : a.To.CompareTo(b.To);
            });

            var edge = pq[0];
            pq.RemoveAt(0);

            if (visited.Contains(edge.To))
            {
                AddStep(
                    $"Skip stale edge ({edge.From} -> {edge.To}, w={edge.Weight})",
                    $"Popped ({edge.From} -> {edge.To}, w={edge.Weight}), but vertex {edge.To} is already visited.",
                    activeEdge: (edge.From, edge.To),
                    activeEdgeState: EdgeState.Rejected,
                    delayMs: 1150);
                continue;
            }

            mst.Add(edge);
            total += edge.Weight;
            visited.Add(edge.To);

            AddStep(
                $"Pop min edge ({edge.From} -> {edge.To}, w={edge.Weight})",
                $"Vertex {edge.To} unvisited: add ({edge.From} -> {edge.To}, w={edge.Weight}) to MST (total = {total}).",
                activeNode: edge.To,
                activeEdge: (edge.From, edge.To),
                activeEdgeState: EdgeState.ActiveAdd,
                highlightNewestMst: true,
                delayMs: 1150);

            if (mst.Count == nodes.Length - 1)
                break;

            var newlyQueued = EnqueueUnvisitedNeighbors(edge.To);
            if (newlyQueued.Count > 0)
            {
                AddStep(
                    $"Enqueue edges from vertex {edge.To}",
                    $"Push unvisited-neighbor edges {FormatEdgeList(newlyQueued)} into PQ.",
                    activeNode: edge.To,
                    enqueuedHighlight: newlyQueued.Select(e => (e.From, e.To)),
                    delayMs: 1050);
            }
        }

        AddStep(
            "Minimum Spanning Tree Complete",
            $"Added |V| - 1 = {mst.Count} edges spanning all {nodes.Length} vertices (total weight = {total}).",
            isComplete: true,
            delayMs: 3200);

        return steps;
    }

    private static string FormatEdgeList(IReadOnlyList<MstEdge> edges)
    {
        return string.Join(", ", edges.Select(e => $"({e.From} -> {e.To}, w={e.Weight})"));
    }

    private static bool IsSameUndirectedEdge((int From, int To) edge, int u, int v)
    {
        return (edge.From == u && edge.To == v) || (edge.From == v && edge.To == u);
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
            $"Prim's Algorithm  •  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var graphRect = new SKRect(18, 90, 610, 444);
        RenderHelpers.DrawRoundedPanel(canvas, graphRect, 12);

        var pqRect = new SKRect(626, 90, Width - 18, 250);
        RenderHelpers.DrawRoundedPanel(canvas, pqRect, 12);

        var mstRect = new SKRect(626, 264, Width - 18, 444);
        RenderHelpers.DrawRoundedPanel(canvas, mstRect, 12);

        using (var graphTitleFont = new SKFont(bold, 13f))
        using (var graphTitlePaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true })
        {
            canvas.DrawText(
                $"Undirected Weighted Graph (|V| = {nodes.Length}, |E| = {edges.Length})",
                graphRect.Left + 16,
                graphRect.Top + 24,
                SKTextAlign.Left,
                graphTitleFont,
                graphTitlePaint);
        }

        var nodeMap = nodes.ToDictionary(n => n.Id);
        foreach (var edge in edges)
        {
            var from = nodeMap[edge.From];
            var to = nodeMap[edge.To];

            EdgeState eState = EdgeState.Default;
            if (step.ActiveEdge is var (af, at) && IsSameUndirectedEdge((af, at), edge.From, edge.To))
            {
                eState = step.ActiveEdgeState;
            }
            else if (step.EnqueuedHighlightEdges.Any(e => IsSameUndirectedEdge(e, edge.From, edge.To)))
            {
                eState = EdgeState.ActiveEnqueue;
            }
            else if (step.MstEdges.Any(m => IsSameUndirectedEdge((m.From, m.To), edge.From, edge.To)))
            {
                eState = EdgeState.MstEdge;
            }
            else if (!step.IsComplete && step.QueueItems.Any(q => IsSameUndirectedEdge((q.From, q.To), edge.From, edge.To)))
            {
                eState = EdgeState.InQueue;
            }

            DrawWeightedEdge(canvas, from, to, edge.Weight, eState, bold);
        }

        var queuedTargetNodes = step.QueueItems
            .Select(q => q.To)
            .ToHashSet();

        foreach (var node in nodes)
        {
            NodeState nState = step.ActiveNode == node.Id
                ? NodeState.Current
                : step.VisitedNodes.Contains(node.Id)
                    ? NodeState.Visited
                    : queuedTargetNodes.Contains(node.Id)
                        ? NodeState.InQueue
                        : NodeState.Unvisited;

            string badgeText;
            if (step.VisitedNodes.Contains(node.Id))
            {
                badgeText = node.Id == 0 ? "ROOT" : "MST";
            }
            else
            {
                var bestEdge = step.QueueItems.FirstOrDefault(q => q.To == node.Id);
                badgeText = bestEdge is not null ? $"pq={bestEdge.Weight}" : "---";
            }

            DrawNode(canvas, node, nState, badgeText, bold, regular);
        }

        DrawPriorityQueuePanel(canvas, pqRect, step, bold, regular);
        DrawMstPanel(canvas, mstRect, nodes.Length - 1, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Unvisited"),
            (RenderHelpers.Amber, "In PriorityQueue"),
            (RenderHelpers.Cyan, "Current Vertex"),
            (RenderHelpers.Emerald, "Visited / MST"),
            (RenderHelpers.Rose, "Skipped (Visited)"),
        ]);

        return bmp;
    }

    private static void DrawWeightedEdge(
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

        float startX = from.X + ux * (nodeRadius + 1);
        float startY = from.Y + uy * (nodeRadius + 1);
        float endX = to.X - ux * (nodeRadius + 1);
        float endY = to.Y - uy * (nodeRadius + 1);

        SKColor color = state switch
        {
            EdgeState.ActiveAdd => RenderHelpers.Cyan,
            EdgeState.MstEdge => RenderHelpers.Emerald,
            EdgeState.ActiveEnqueue => RenderHelpers.Amber,
            EdgeState.InQueue => RenderHelpers.Amber.WithAlpha(165),
            EdgeState.Rejected => RenderHelpers.Rose,
            _ => SKColor.Parse("#475569")
        };

        float width = state switch
        {
            EdgeState.ActiveAdd => 4.6f,
            EdgeState.MstEdge => 4.0f,
            EdgeState.ActiveEnqueue => 3.6f,
            EdgeState.Rejected => 3.0f,
            EdgeState.InQueue => 2.5f,
            _ => 2.0f
        };

        using var linePaint = new SKPaint
        {
            Color = color,
            StrokeWidth = width,
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };

        if (state == EdgeState.Rejected)
            linePaint.PathEffect = SKPathEffect.CreateDash([6, 5], 0);
        else if (state == EdgeState.InQueue)
            linePaint.PathEffect = SKPathEffect.CreateDash([5, 4], 0);

        canvas.DrawLine(startX, startY, endX, endY, linePaint);

        float midX = (startX + endX) / 2f;
        float midY = (startY + endY) / 2f;

        bool highlighted = state is EdgeState.ActiveAdd or EdgeState.MstEdge or EdgeState.ActiveEnqueue or EdgeState.Rejected;
        var pillRect = new SKRect(midX - 12, midY - 11, midX + 12, midY + 11);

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

        using var weightFont = new SKFont(bold, 12.5f);
        using var weightPaint = new SKPaint
        {
            Color = highlighted ? SKColor.Parse("#0F172A") : SKColor.Parse("#E2E8F0"),
            IsAntialias = true
        };
        canvas.DrawText(weight.ToString(), midX, midY + 4.5f, SKTextAlign.Center, weightFont, weightPaint);
    }

    private static void DrawNode(
        SKCanvas canvas,
        NodeDef node,
        NodeState state,
        string badgeText,
        SKTypeface bold,
        SKTypeface regular)
    {
        const float r = 24f;

        SKColor fill = state switch
        {
            NodeState.Current => RenderHelpers.Cyan,
            NodeState.Visited => SKColor.Parse("#065F46"),
            NodeState.InQueue => SKColor.Parse("#78350F"),
            _ => RenderHelpers.NodeDefault
        };

        SKColor ring = state switch
        {
            NodeState.Current => SKColor.Parse("#E0F2FE"),
            NodeState.Visited => RenderHelpers.Emerald,
            NodeState.InQueue => RenderHelpers.Amber,
            _ => SKColor.Parse("#64748B")
        };

        SKColor idColor = state == NodeState.Current
            ? SKColor.Parse("#0F172A")
            : RenderHelpers.TextPrimary;

        if (state == NodeState.Current)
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

        var badgeRect = new SKRect(node.X - 24, node.Y + r + 4, node.X + 24, node.Y + r + 21);
        using var badgeBg = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        using var badgeBorder = new SKPaint { Color = ring, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBg);
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBorder);

        using var badgeFont = new SKFont(regular, 11f);
        using var badgePaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        canvas.DrawText(badgeText, node.X, node.Y + r + 16.5f, SKTextAlign.Center, badgeFont, badgePaint);

        if (node.Tag is not null)
        {
            using var tagFont = new SKFont(bold, 10f);
            using var tagPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };
            canvas.DrawText(node.Tag, node.X, node.Y - r - 6, SKTextAlign.Center, tagFont, tagPaint);
        }
    }

    private static void DrawPriorityQueuePanel(
        SKCanvas canvas,
        SKRect rect,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var itemFont = new SKFont(regular, 11.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("Min-PriorityQueue (u -> v, w)", rect.Left + 14, rect.Top + 24, SKTextAlign.Left, headFont, headPaint);

        if (step.IsComplete)
        {
            canvas.DrawText("(done: |V| - 1 MST edges found)", rect.Left + 14, rect.Top + 56, SKTextAlign.Left, itemFont, mutedPaint);
            return;
        }

        if (step.QueueItems.Count == 0)
        {
            canvas.DrawText("(empty)", rect.Left + 14, rect.Top + 56, SKTextAlign.Left, itemFont, mutedPaint);
            return;
        }

        float x = rect.Left + 14;
        float y = rect.Top + 40;
        const float chipW = 108f;
        const float chipH = 26f;
        const float colGap = 12f;
        const float rowGap = 8f;

        for (int i = 0; i < step.QueueItems.Count && i < 6; i++)
        {
            var e = step.QueueItems[i];
            int col = i % 2;
            int row = i / 2;
            float cx = x + col * (chipW + colGap);
            float cy = y + row * (chipH + rowGap);

            bool isMin = i == 0;
            bool isStale = step.VisitedNodes.Contains(e.To);

            var chipRect = new SKRect(cx, cy, cx + chipW, cy + chipH);
            using var chipBg = new SKPaint
            {
                Color = isMin ? SKColor.Parse("#164E63") : RenderHelpers.Bg,
                IsAntialias = true
            };
            using var chipBorder = new SKPaint
            {
                Color = isMin
                    ? RenderHelpers.Cyan
                    : isStale
                        ? RenderHelpers.Rose.WithAlpha(160)
                        : RenderHelpers.Amber.WithAlpha(170),
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.3f
            };
            canvas.DrawRoundRect(chipRect, 6, 6, chipBg);
            canvas.DrawRoundRect(chipRect, 6, 6, chipBorder);

            using var chipPaint = new SKPaint
            {
                Color = isStale ? RenderHelpers.TextMuted : RenderHelpers.TextPrimary,
                IsAntialias = true
            };
            canvas.DrawText($"{e.From} -> {e.To}  w={e.Weight}", cx + chipW / 2, cy + 17.5f, SKTextAlign.Center, itemFont, chipPaint);
        }
    }

    private static void DrawMstPanel(
        SKCanvas canvas,
        SKRect rect,
        int targetEdgeCount,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var colFont = new SKFont(bold, 11.5f);
        using var rowFont = new SKFont(regular, 12f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText($"MST Edges ({step.MstEdges.Count}/{targetEdgeCount})", rect.Left + 14, rect.Top + 24, SKTextAlign.Left, headFont, headPaint);

        var totalPill = new SKRect(rect.Right - 96, rect.Top + 9, rect.Right - 14, rect.Top + 31);
        using var pillBg = new SKPaint
        {
            Color = step.IsComplete ? SKColor.Parse("#065F46") : RenderHelpers.Bg,
            IsAntialias = true
        };
        using var pillBorder = new SKPaint
        {
            Color = step.IsComplete ? RenderHelpers.Emerald : RenderHelpers.PanelBorder,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.3f
        };
        canvas.DrawRoundRect(totalPill, 6, 6, pillBg);
        canvas.DrawRoundRect(totalPill, 6, 6, pillBorder);

        using var totalPaint = new SKPaint
        {
            Color = step.IsComplete ? RenderHelpers.Emerald : RenderHelpers.TextPrimary,
            IsAntialias = true
        };
        canvas.DrawText($"Total = {step.TotalWeight}", totalPill.MidX, totalPill.Top + 15.5f, SKTextAlign.Center, colFont, totalPaint);

        float colIdx = rect.Left + 18;
        float colEdge = rect.Left + 56;
        float colWeight = rect.Left + 142;
        float colCum = rect.Left + 202;

        float headerY = rect.Top + 48;
        canvas.DrawText("#", colIdx, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("Edge", colEdge, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("Weight", colWeight, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("Sum", colCum, headerY, SKTextAlign.Left, colFont, mutedPaint);

        if (step.MstEdges.Count == 0)
        {
            canvas.DrawText("(no edges added yet)", rect.Left + 18, headerY + 24, SKTextAlign.Left, rowFont, mutedPaint);
            return;
        }

        long runningSum = 0;
        float y = headerY + 22;
        for (int i = 0; i < step.MstEdges.Count; i++)
        {
            var e = step.MstEdges[i];
            runningSum += e.Weight;
            bool isNewest = step.HighlightNewestMstEdge && i == step.MstEdges.Count - 1;

            if (isNewest)
            {
                var rowRect = new SKRect(rect.Left + 10, y - 13, rect.Right - 10, y + 6);
                using var hlPaint = new SKPaint { Color = RenderHelpers.Cyan.WithAlpha(45), IsAntialias = true };
                canvas.DrawRoundRect(rowRect, 4, 4, hlPaint);
            }

            using var valPaint = new SKPaint
            {
                Color = isNewest ? RenderHelpers.Cyan : RenderHelpers.Emerald,
                IsAntialias = true
            };
            using var numPaint = new SKPaint
            {
                Color = isNewest ? RenderHelpers.TextPrimary : RenderHelpers.TextMuted,
                IsAntialias = true
            };

            canvas.DrawText((i + 1).ToString(), colIdx, y, SKTextAlign.Left, rowFont, numPaint);
            canvas.DrawText($"{e.From} -> {e.To}", colEdge, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(e.Weight.ToString(), colWeight + 14, y, SKTextAlign.Left, rowFont, numPaint);
            canvas.DrawText(runningSum.ToString(), colCum + 4, y, SKTextAlign.Left, rowFont, numPaint);

            y += 22f;
        }
    }
}

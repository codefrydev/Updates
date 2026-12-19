using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class DijkstraVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record NodeDef(int Id, float X, float Y, string? Tag = null);
    private sealed record EdgeDef(int From, int To, int Weight);

    private enum NodeState
    {
        Unvisited,
        InQueue,
        Current,
        Settled,
        Path
    }

    private enum EdgeState
    {
        Default,
        Relaxed,
        Rejected,
        Path
    }

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        IReadOnlyDictionary<int, int> Dist,
        IReadOnlyDictionary<int, int> Prev,
        IReadOnlyList<(int Node, int Dist)> QueueItems,
        int? ActiveNode,
        (int From, int To)? ActiveEdge,
        EdgeState ActiveEdgeState,
        IReadOnlySet<int> SettledNodes,
        IReadOnlySet<int> HighlightedDistNodes,
        IReadOnlyList<int> FinalPath,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        var nodes = new NodeDef[]
        {
            new(0, 95, 255, "SRC"),
            new(1, 275, 145),
            new(2, 235, 365),
            new(3, 445, 145),
            new(4, 415, 365),
            new(5, 555, 255, "DST"),
        };

        var edges = new EdgeDef[]
        {
            new(0, 1, 4),
            new(0, 2, 1),
            new(2, 1, 2),
            new(1, 3, 5),
            new(1, 4, 3),
            new(2, 3, 8),
            new(2, 4, 6),
            new(3, 5, 2),
            new(4, 5, 3),
        };

        var steps = RunDijkstraAndRecordSteps(nodes, edges, source: 0, target: 5);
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

    private static List<StepSnapshot> RunDijkstraAndRecordSteps(
        NodeDef[] nodes,
        EdgeDef[] edges,
        int source,
        int target)
    {
        var adj = nodes.ToDictionary(n => n.Id, _ => new List<EdgeDef>());
        foreach (var e in edges)
            adj[e.From].Add(e);

        var dist = new Dictionary<int, int> { [source] = 0 };
        var prev = new Dictionary<int, int>();
        var pq = new List<(int Node, int Dist)>();
        var settled = new HashSet<int>();
        var steps = new List<StepSnapshot>();
        int stepNum = 0;

        void AddStep(
            string title,
            string detail,
            int? activeNode = null,
            (int From, int To)? activeEdge = null,
            EdgeState activeEdgeState = EdgeState.Default,
            IEnumerable<int>? highlightedDist = null,
            IReadOnlyList<int>? finalPath = null,
            int delayMs = 1250)
        {
            var sortedQueue = pq
                .OrderBy(x => x.Dist)
                .ThenBy(x => x.Node)
                .ToList();

            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: title,
                Detail: detail,
                Dist: new Dictionary<int, int>(dist),
                Prev: new Dictionary<int, int>(prev),
                QueueItems: sortedQueue,
                ActiveNode: activeNode,
                ActiveEdge: activeEdge,
                ActiveEdgeState: activeEdgeState,
                SettledNodes: new HashSet<int>(settled),
                HighlightedDistNodes: highlightedDist is null ? new HashSet<int>() : new HashSet<int>(highlightedDist),
                FinalPath: finalPath ?? Array.Empty<int>(),
                DelayMs: delayMs));
        }

        pq.Add((source, 0));
        AddStep(
            "Initialize",
            $"Set dist[{source}] = 0, others = ∞. Enqueue ({source}, 0).",
            activeNode: source,
            highlightedDist: [source],
            delayMs: 1400);

        while (pq.Count > 0)
        {
            pq.Sort((a, b) => a.Dist != b.Dist ? a.Dist.CompareTo(b.Dist) : a.Node.CompareTo(b.Node));
            var (u, d) = pq[0];
            pq.RemoveAt(0);

            if (d > dist[u])
            {
                AddStep(
                    $"Skip stale ({u}, {d})",
                    $"Popped ({u}, {d}), but dist[{u}] is already {dist[u]} (< {d}). Ignore.",
                    activeNode: u,
                    delayMs: 1300);
                continue;
            }

            if (u == target)
            {
                settled.Add(u);
                var path = ReconstructPath(prev, source, target);
                AddStep(
                    $"Target {target} reached!",
                    $"Popped ({u}, {d}). Shortest path: {string.Join(" -> ", path)} (total cost = {d}).",
                    activeNode: u,
                    finalPath: path,
                    delayMs: 3200);
                break;
            }

            AddStep(
                $"Pop node {u} (dist = {d})",
                $"Inspect outgoing edges from {u} to relax neighbors.",
                activeNode: u,
                delayMs: 1050);

            foreach (var edge in adj[u])
            {
                int alt = d + edge.Weight;
                int oldDist = dist.GetValueOrDefault(edge.To, int.MaxValue);
                string oldStr = oldDist == int.MaxValue ? "∞" : oldDist.ToString();

                if (alt < oldDist)
                {
                    dist[edge.To] = alt;
                    prev[edge.To] = u;
                    pq.Add((edge.To, alt));
                    AddStep(
                        $"Relax {u} -> {edge.To} (w={edge.Weight})",
                        $"{d} + {edge.Weight} = {alt} < {oldStr}. Update dist[{edge.To}] = {alt}, enqueue ({edge.To}, {alt}).",
                        activeNode: u,
                        activeEdge: (u, edge.To),
                        activeEdgeState: EdgeState.Relaxed,
                        highlightedDist: [edge.To],
                        delayMs: 1300);
                }
                else
                {
                    AddStep(
                        $"Check {u} -> {edge.To} (w={edge.Weight})",
                        $"{d} + {edge.Weight} = {alt} ≥ {oldStr}. Keep dist[{edge.To}] = {oldStr}.",
                        activeNode: u,
                        activeEdge: (u, edge.To),
                        activeEdgeState: EdgeState.Rejected,
                        delayMs: 1000);
                }
            }

            settled.Add(u);
        }

        return steps;
    }

    private static List<int> ReconstructPath(IReadOnlyDictionary<int, int> prev, int source, int target)
    {
        var path = new List<int>();
        for (int curr = target; ; curr = prev[curr])
        {
            path.Add(curr);
            if (curr == source)
                break;
        }
        path.Reverse();
        return path;
    }

    private static SKBitmap RenderFrame(NodeDef[] nodes, EdgeDef[] edges, StepSnapshot step)
    {
        var info = new SKImageInfo(Width, Height, SKColorType.Rgba8888, SKAlphaType.Premul);
        var bmp = new SKBitmap(info);
        using var canvas = new SKCanvas(bmp);

        // Palette (modern dark slate)
        var bg = SKColor.Parse("#0F172A");
        var panelBg = SKColor.Parse("#1E293B");
        var panelBorder = SKColor.Parse("#334155");
        var textPrimary = SKColor.Parse("#F8FAFC");
        var textMuted = SKColor.Parse("#94A3B8");
        var cyan = SKColor.Parse("#38BDF8");
        var amber = SKColor.Parse("#F59E0B");
        var emerald = SKColor.Parse("#10B981");
        var rose = SKColor.Parse("#F43F5E");
        var nodeDefault = SKColor.Parse("#334155");

        canvas.Clear(bg);

        using var typeface = SKTypeface.FromFamilyName("Helvetica", SKFontStyle.Normal)
            ?? SKTypeface.Default;
        using var boldTypeface = SKTypeface.FromFamilyName("Helvetica", SKFontStyle.Bold)
            ?? SKTypeface.Default;

        // Top header bar
        using (var headerPaint = new SKPaint { Color = panelBg, IsAntialias = true })
            canvas.DrawRect(0, 0, Width, 74, headerPaint);
        using (var linePaint = new SKPaint { Color = panelBorder, StrokeWidth = 1.5f })
            canvas.DrawLine(0, 74, Width, 74, linePaint);

        using var titleFont = new SKFont(boldTypeface, 20f);
        using var detailFont = new SKFont(typeface, 14.5f);
        using var badgeFont = new SKFont(boldTypeface, 12.5f);
        using var textPaint = new SKPaint { Color = textPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = textMuted, IsAntialias = true };

        canvas.DrawText($"Dijkstra's Algorithm  •  Step {step.StepNumber}: {step.Title}", 24, 30, SKTextAlign.Left, titleFont, textPaint);
        canvas.DrawText(step.Detail, 24, 56, SKTextAlign.Left, detailFont, mutedPaint);

        // Graph container
        var graphRect = new SKRect(18, 90, 610, 444);
        DrawRoundedPanel(canvas, graphRect, 12, panelBg, panelBorder);

        // Right sidebar: Priority Queue + Distance Table
        var pqRect = new SKRect(626, 90, Width - 18, 232);
        DrawRoundedPanel(canvas, pqRect, 12, panelBg, panelBorder);

        var distRect = new SKRect(626, 246, Width - 18, 444);
        DrawRoundedPanel(canvas, distRect, 12, panelBg, panelBorder);

        // Draw edges first
        var pathEdges = new HashSet<(int, int)>();
        for (int i = 0; i + 1 < step.FinalPath.Count; i++)
            pathEdges.Add((step.FinalPath[i], step.FinalPath[i + 1]));

        var nodeMap = nodes.ToDictionary(n => n.Id);
        foreach (var edge in edges)
        {
            var from = nodeMap[edge.From];
            var to = nodeMap[edge.To];

            EdgeState eState = EdgeState.Default;
            if (pathEdges.Contains((edge.From, edge.To)))
                eState = EdgeState.Path;
            else if (step.ActiveEdge == (edge.From, edge.To))
                eState = step.ActiveEdgeState;

            DrawDirectedEdge(canvas, from, to, edge.Weight, eState, boldTypeface);
        }

        // Draw nodes
        var queuedSet = step.QueueItems.Select(q => q.Node).ToHashSet();
        var pathNodeSet = step.FinalPath.ToHashSet();

        foreach (var node in nodes)
        {
            NodeState nState;
            if (pathNodeSet.Contains(node.Id))
                nState = NodeState.Path;
            else if (step.ActiveNode == node.Id)
                nState = NodeState.Current;
            else if (step.SettledNodes.Contains(node.Id))
                nState = NodeState.Settled;
            else if (queuedSet.Contains(node.Id))
                nState = NodeState.InQueue;
            else
                nState = NodeState.Unvisited;

            string distLabel = step.Dist.TryGetValue(node.Id, out int dVal) ? $"d={dVal}" : "d=∞";
            DrawNode(canvas, node, nState, distLabel, boldTypeface, typeface, nodeDefault, cyan, amber, emerald);
        }

        // Draw Priority Queue panel
        DrawPriorityQueuePanel(canvas, pqRect, step, boldTypeface, typeface, textPrimary, textMuted, amber, cyan);

        // Draw Distance Table panel
        DrawDistanceTablePanel(canvas, distRect, nodes, step, boldTypeface, typeface, textPrimary, textMuted, emerald, amber);

        // Bottom legend
        DrawLegend(canvas, typeface, textMuted, nodeDefault, amber, cyan, emerald, rose);

        return bmp;
    }

    private static void DrawRoundedPanel(SKCanvas canvas, SKRect rect, float radius, SKColor fill, SKColor stroke)
    {
        using var rr = new SKRoundRect(rect, radius);
        using var fillPaint = new SKPaint { Color = fill, IsAntialias = true, Style = SKPaintStyle.Fill };
        using var strokePaint = new SKPaint { Color = stroke, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f };
        canvas.DrawRoundRect(rr, fillPaint);
        canvas.DrawRoundRect(rr, strokePaint);
    }

    private static void DrawDirectedEdge(
        SKCanvas canvas,
        NodeDef from,
        NodeDef to,
        int weight,
        EdgeState state,
        SKTypeface boldTypeface)
    {
        const float nodeRadius = 26f;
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
            EdgeState.Path => SKColor.Parse("#10B981"),
            EdgeState.Relaxed => SKColor.Parse("#F59E0B"),
            EdgeState.Rejected => SKColor.Parse("#F43F5E"),
            _ => SKColor.Parse("#475569")
        };

        float strokeWidth = state switch
        {
            EdgeState.Path => 4.5f,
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
        canvas.DrawLine(startX, startY, endX, endY, linePaint);

        // Arrowhead
        float arrowLen = 11f;
        float arrowAngle = 0.45f;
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

        // Weight pill along edge (offset from exact midpoint when edges cross in the center)
        float t = (from.Id, to.Id) is (1, 4) or (2, 3) ? 0.32f : 0.50f;
        float midX = startX + (endX - startX) * t;
        float midY = startY + (endY - startY) * t;

        var pillRect = new SKRect(midX - 12, midY - 11, midX + 12, midY + 11);
        using var pillBg = new SKPaint
        {
            Color = state == EdgeState.Default ? SKColor.Parse("#0F172A") : color,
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

        using var weightFont = new SKFont(boldTypeface, 12.5f);
        using var weightPaint = new SKPaint
        {
            Color = state == EdgeState.Default ? SKColor.Parse("#E2E8F0") : SKColor.Parse("#0F172A"),
            IsAntialias = true
        };
        canvas.DrawText(weight.ToString(), midX, midY + 4.5f, SKTextAlign.Center, weightFont, weightPaint);
    }

    private static void DrawNode(
        SKCanvas canvas,
        NodeDef node,
        NodeState state,
        string distLabel,
        SKTypeface boldTypeface,
        SKTypeface regularTypeface,
        SKColor nodeDefault,
        SKColor cyan,
        SKColor amber,
        SKColor emerald)
    {
        const float r = 26f;

        SKColor fill = state switch
        {
            NodeState.Path => emerald,
            NodeState.Current => cyan,
            NodeState.Settled => SKColor.Parse("#065F46"),
            NodeState.InQueue => SKColor.Parse("#78350F"),
            _ => nodeDefault
        };

        SKColor ring = state switch
        {
            NodeState.Path => SKColor.Parse("#6EE7B7"),
            NodeState.Current => SKColor.Parse("#E0F2FE"),
            NodeState.Settled => emerald,
            NodeState.InQueue => amber,
            _ => SKColor.Parse("#64748B")
        };

        SKColor idColor = state is NodeState.Path or NodeState.Current
            ? SKColor.Parse("#0F172A")
            : SKColor.Parse("#F8FAFC");

        if (state is NodeState.Current or NodeState.Path)
        {
            using var glowPaint = new SKPaint
            {
                Color = ring.WithAlpha(65),
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };
            canvas.DrawCircle(node.X, node.Y, r + 7, glowPaint);
        }

        using var fillPaint = new SKPaint { Color = fill, IsAntialias = true };
        using var ringPaint = new SKPaint { Color = ring, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2.6f };
        canvas.DrawCircle(node.X, node.Y, r, fillPaint);
        canvas.DrawCircle(node.X, node.Y, r, ringPaint);

        using var idFont = new SKFont(boldTypeface, 19f);
        using var idPaint = new SKPaint { Color = idColor, IsAntialias = true };
        canvas.DrawText(node.Id.ToString(), node.X, node.Y + 6.5f, SKTextAlign.Center, idFont, idPaint);

        // Distance pill below node
        var badgeRect = new SKRect(node.X - 24, node.Y + r + 5, node.X + 24, node.Y + r + 23);
        using var badgeBg = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
        using var badgeBorder = new SKPaint { Color = ring, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBg);
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBorder);

        using var distFont = new SKFont(regularTypeface, 11.5f);
        using var distPaint = new SKPaint { Color = SKColor.Parse("#F8FAFC"), IsAntialias = true };
        canvas.DrawText(distLabel, node.X, node.Y + r + 18, SKTextAlign.Center, distFont, distPaint);

        if (node.Tag is not null)
        {
            using var tagFont = new SKFont(boldTypeface, 10.5f);
            using var tagPaint = new SKPaint { Color = cyan, IsAntialias = true };
            canvas.DrawText(node.Tag, node.X, node.Y - r - 7, SKTextAlign.Center, tagFont, tagPaint);
        }
    }

    private static void DrawPriorityQueuePanel(
        SKCanvas canvas,
        SKRect rect,
        StepSnapshot step,
        SKTypeface boldTypeface,
        SKTypeface regularTypeface,
        SKColor textPrimary,
        SKColor textMuted,
        SKColor amber,
        SKColor cyan)
    {
        using var headFont = new SKFont(boldTypeface, 13.5f);
        using var itemFont = new SKFont(regularTypeface, 12.5f);
        using var headPaint = new SKPaint { Color = textPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = textMuted, IsAntialias = true };

        canvas.DrawText("PriorityQueue (node, dist)", rect.Left + 14, rect.Top + 24, SKTextAlign.Left, headFont, headPaint);

        if (step.QueueItems.Count == 0)
        {
            canvas.DrawText("(empty)", rect.Left + 14, rect.Top + 54, SKTextAlign.Left, itemFont, mutedPaint);
            return;
        }

        float x = rect.Left + 14;
        float y = rect.Top + 42;
        const float chipW = 72f;
        const float chipH = 26f;
        const float gap = 8f;

        for (int i = 0; i < step.QueueItems.Count && i < 9; i++)
        {
            var (n, d) = step.QueueItems[i];
            int col = i % 3;
            int row = i / 3;
            float cx = x + col * (chipW + gap);
            float cy = y + row * (chipH + 6);

            bool isTop = i == 0;
            var chipRect = new SKRect(cx, cy, cx + chipW, cy + chipH);
            using var chipBg = new SKPaint
            {
                Color = isTop ? SKColor.Parse("#164E63") : SKColor.Parse("#0F172A"),
                IsAntialias = true
            };
            using var chipBorder = new SKPaint
            {
                Color = isTop ? cyan : amber.WithAlpha(160),
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.3f
            };
            canvas.DrawRoundRect(chipRect, 6, 6, chipBg);
            canvas.DrawRoundRect(chipRect, 6, 6, chipBorder);

            using var chipPaint = new SKPaint { Color = textPrimary, IsAntialias = true };
            canvas.DrawText($"({n}, {d})", cx + chipW / 2, cy + 17.5f, SKTextAlign.Center, itemFont, chipPaint);
        }
    }

    private static void DrawDistanceTablePanel(
        SKCanvas canvas,
        SKRect rect,
        NodeDef[] nodes,
        StepSnapshot step,
        SKTypeface boldTypeface,
        SKTypeface regularTypeface,
        SKColor textPrimary,
        SKColor textMuted,
        SKColor emerald,
        SKColor amber)
    {
        using var headFont = new SKFont(boldTypeface, 13.5f);
        using var colFont = new SKFont(boldTypeface, 11.5f);
        using var rowFont = new SKFont(regularTypeface, 12.5f);
        using var headPaint = new SKPaint { Color = textPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = textMuted, IsAntialias = true };

        canvas.DrawText("State Table (dist[] / prev[])", rect.Left + 14, rect.Top + 24, SKTextAlign.Left, headFont, headPaint);

        float colNode = rect.Left + 22;
        float colDist = rect.Left + 92;
        float colPrev = rect.Left + 158;
        float colStatus = rect.Left + 206;

        float headerY = rect.Top + 46;
        canvas.DrawText("Node", colNode, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("dist", colDist, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("prev", colPrev, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("state", colStatus, headerY, SKTextAlign.Left, colFont, mutedPaint);

        float y = headerY + 22;
        foreach (var node in nodes)
        {
            bool highlighted = step.HighlightedDistNodes.Contains(node.Id);
            if (highlighted)
            {
                var rowRect = new SKRect(rect.Left + 10, y - 14, rect.Right - 10, y + 6);
                using var hlPaint = new SKPaint { Color = amber.WithAlpha(45), IsAntialias = true };
                canvas.DrawRoundRect(rowRect, 4, 4, hlPaint);
            }

            string dStr = step.Dist.TryGetValue(node.Id, out int d) ? d.ToString() : "∞";
            string pStr = step.Prev.TryGetValue(node.Id, out int p) ? p.ToString() : "—";
            string sStr = step.FinalPath.Contains(node.Id) ? "path"
                : step.ActiveNode == node.Id ? "active"
                : step.SettledNodes.Contains(node.Id) ? "settled"
                : step.QueueItems.Any(q => q.Node == node.Id) ? "queued"
                : "unseen";

            SKColor sColor = sStr switch
            {
                "path" => emerald,
                "active" => SKColor.Parse("#38BDF8"),
                "settled" => emerald,
                "queued" => amber,
                _ => textMuted
            };

            using var valPaint = new SKPaint { Color = highlighted ? amber : textPrimary, IsAntialias = true };
            using var statusPaint = new SKPaint { Color = sColor, IsAntialias = true };

            canvas.DrawText(node.Id.ToString(), colNode + 10, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(dStr, colDist + 4, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(pStr, colPrev + 6, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(sStr, colStatus, y, SKTextAlign.Left, rowFont, statusPaint);

            y += 22f;
        }
    }

    private static void DrawLegend(
        SKCanvas canvas,
        SKTypeface typeface,
        SKColor textMuted,
        SKColor nodeDefault,
        SKColor amber,
        SKColor cyan,
        SKColor emerald,
        SKColor rose)
    {
        using var font = new SKFont(typeface, 12.5f);
        using var textPaint = new SKPaint { Color = textMuted, IsAntialias = true };

        (SKColor Color, string Label)[] items =
        [
            (nodeDefault, "Unvisited"),
            (amber, "Queued / Relaxed"),
            (cyan, "Current (Popped)"),
            (emerald, "Settled / Shortest Path"),
            (rose, "Not Improved"),
        ];

        float x = 24;
        float y = 472;
        foreach (var (color, label) in items)
        {
            using var dotPaint = new SKPaint { Color = color, IsAntialias = true };
            canvas.DrawCircle(x + 6, y - 4, 6, dotPaint);
            canvas.DrawText(label, x + 18, y, SKTextAlign.Left, font, textPaint);
            x += 172;
        }
    }
}

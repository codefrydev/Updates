using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class BfsVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record NodeDef(int Id, float X, float Y, int Level, string? Tag = null);
    private sealed record EdgeDef(int From, int To);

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
        TreeEdge,
        ActiveDiscover,
        AlreadyVisited
    }

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        IReadOnlyDictionary<int, int> Dist,
        IReadOnlyDictionary<int, int> Parent,
        IReadOnlyList<int> QueueItems,
        int? ActiveNode,
        (int From, int To)? ActiveEdge,
        EdgeState ActiveEdgeState,
        IReadOnlySet<(int From, int To)> TreeEdges,
        IReadOnlySet<int> VisitedNodes,
        IReadOnlySet<int> HighlightedNodes,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        // Arranged left-to-right by BFS level (0 -> 1 -> 2 -> 3)
        var nodes = new NodeDef[]
        {
            new(0, 90,  260, 0, "START"),
            new(1, 235, 165, 1),
            new(2, 235, 355, 1),
            new(3, 390, 145, 2),
            new(4, 390, 268, 2),
            new(5, 390, 390, 2),
            new(6, 540, 260, 3),
        };

        var edges = new EdgeDef[]
        {
            new(0, 1),
            new(0, 2),
            new(1, 3),
            new(1, 4),
            new(2, 4), // cross-link to already-discovered node 4!
            new(2, 5),
            new(3, 6),
            new(4, 6), // cross-link to already-discovered node 6!
            new(5, 6),
        };

        var steps = RunBfsAndRecordSteps(nodes, edges, start: 0);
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

    private static List<StepSnapshot> RunBfsAndRecordSteps(
        NodeDef[] nodes,
        EdgeDef[] edges,
        int start)
    {
        var adj = nodes.ToDictionary(n => n.Id, _ => new List<int>());
        foreach (var e in edges)
        {
            adj[e.From].Add(e.To);
            adj[e.To].Add(e.From);
        }

        var dist = new Dictionary<int, int> { [start] = 0 };
        var parent = new Dictionary<int, int>();
        var queue = new Queue<int>();
        var visited = new HashSet<int>();
        var treeEdges = new HashSet<(int From, int To)>();
        var steps = new List<StepSnapshot>();
        int stepNum = 0;

        void AddStep(
            string title,
            string detail,
            int? activeNode = null,
            (int From, int To)? activeEdge = null,
            EdgeState activeEdgeState = EdgeState.Default,
            IEnumerable<int>? highlighted = null,
            bool isComplete = false,
            int delayMs = 1100)
        {
            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: title,
                Detail: detail,
                Dist: new Dictionary<int, int>(dist),
                Parent: new Dictionary<int, int>(parent),
                QueueItems: queue.ToList(),
                ActiveNode: activeNode,
                ActiveEdge: activeEdge,
                ActiveEdgeState: activeEdgeState,
                TreeEdges: new HashSet<(int, int)>(treeEdges),
                VisitedNodes: new HashSet<int>(visited),
                HighlightedNodes: highlighted is null ? new HashSet<int>() : new HashSet<int>(highlighted),
                IsComplete: isComplete,
                DelayMs: delayMs));
        }

        queue.Enqueue(start);
        AddStep(
            "Initialize",
            $"Set dist[{start}] = 0 and enqueue {start} into FIFO queue.",
            activeNode: start,
            highlighted: [start],
            delayMs: 1350);

        while (queue.TryDequeue(out int u))
        {
            visited.Add(u);
            AddStep(
                $"Dequeue {u} (level d={dist[u]})",
                $"Pop {u} from front of queue. Explore its unvisited neighbors.",
                activeNode: u,
                delayMs: 1000);

            int nextDist = dist[u] + 1;
            foreach (int v in adj[u])
            {
                if (parent.TryGetValue(u, out int p) && v == p)
                    continue; // don't clutter animation by re-checking immediate parent edge

                if (!dist.ContainsKey(v))
                {
                    dist[v] = nextDist;
                    parent[v] = u;
                    queue.Enqueue(v);
                    treeEdges.Add((u, v));
                    treeEdges.Add((v, u));

                    AddStep(
                        $"Discover {v} from {u}",
                        $"Node {v} unseen: set dist[{v}] = {nextDist}, parent[{v}] = {u}, enqueue {v}.",
                        activeNode: u,
                        activeEdge: (u, v),
                        activeEdgeState: EdgeState.ActiveDiscover,
                        highlighted: [v],
                        delayMs: 1150);
                }
                else
                {
                    AddStep(
                        $"Skip visited {v}",
                        $"Neighbor {v} already has dist[{v}] = {dist[v]}. Do not re-enqueue.",
                        activeNode: u,
                        activeEdge: (u, v),
                        activeEdgeState: EdgeState.AlreadyVisited,
                        delayMs: 850);
                }
            }
        }

        AddStep(
            "Traversal Complete",
            "Queue is empty! Green edges form the BFS shortest-path tree by level.",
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
            $"Breadth-First Search (BFS)  •  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var graphRect = new SKRect(18, 90, 610, 444);
        RenderHelpers.DrawRoundedPanel(canvas, graphRect, 12);

        var queueRect = new SKRect(626, 90, Width - 18, 206);
        RenderHelpers.DrawRoundedPanel(canvas, queueRect, 12);

        var tableRect = new SKRect(626, 220, Width - 18, 444);
        RenderHelpers.DrawRoundedPanel(canvas, tableRect, 12);

        DrawLevelColumns(canvas, graphRect, regular);

        var nodeMap = nodes.ToDictionary(n => n.Id);
        foreach (var edge in edges)
        {
            var from = nodeMap[edge.From];
            var to = nodeMap[edge.To];

            EdgeState eState = EdgeState.Default;
            if (step.ActiveEdge is var (af, at) && ((af == edge.From && at == edge.To) || (af == edge.To && at == edge.From)))
                eState = step.ActiveEdgeState;
            else if (step.TreeEdges.Contains((edge.From, edge.To)))
                eState = EdgeState.TreeEdge;

            DrawUndirectedEdge(canvas, from, to, eState);
        }

        var queuedSet = step.QueueItems.ToHashSet();
        foreach (var node in nodes)
        {
            NodeState nState = step.ActiveNode == node.Id
                ? NodeState.Current
                : step.VisitedNodes.Contains(node.Id)
                    ? NodeState.Visited
                    : queuedSet.Contains(node.Id)
                        ? NodeState.InQueue
                        : NodeState.Unvisited;

            string distLabel = step.Dist.TryGetValue(node.Id, out int d) ? $"d={d}" : "d=∞";
            DrawNode(canvas, node, nState, distLabel, bold, regular);
        }

        DrawQueuePanel(canvas, queueRect, step, bold, regular);
        DrawStateTablePanel(canvas, tableRect, nodes, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Unvisited"),
            (RenderHelpers.Amber, "In FIFO Queue"),
            (RenderHelpers.Cyan, "Current (Dequeued)"),
            (RenderHelpers.Emerald, "Visited / BFS Tree"),
            (RenderHelpers.Rose, "Already Visited"),
        ]);

        return bmp;
    }

    private static void DrawLevelColumns(SKCanvas canvas, SKRect graphRect, SKTypeface regular)
    {
        using var font = new SKFont(regular, 11f);
        using var labelPaint = new SKPaint { Color = SKColor.Parse("#475569"), IsAntialias = true };
        using var dashPaint = new SKPaint
        {
            Color = SKColor.Parse("#1E293B").WithAlpha(180),
            StrokeWidth = 1f,
            PathEffect = SKPathEffect.CreateDash([4, 4], 0)
        };

        (float X, string Label)[] levels =
        [
            (90, "Level 0"),
            (235, "Level 1"),
            (390, "Level 2"),
            (540, "Level 3"),
        ];

        foreach (var (x, label) in levels)
        {
            canvas.DrawText(label, x, graphRect.Top + 20, SKTextAlign.Center, font, labelPaint);
        }
    }

    private static void DrawUndirectedEdge(SKCanvas canvas, NodeDef from, NodeDef to, EdgeState state)
    {
        SKColor color = state switch
        {
            EdgeState.ActiveDiscover => RenderHelpers.Amber,
            EdgeState.TreeEdge => RenderHelpers.Emerald,
            EdgeState.AlreadyVisited => RenderHelpers.Rose,
            _ => SKColor.Parse("#475569")
        };

        float width = state switch
        {
            EdgeState.ActiveDiscover => 4.2f,
            EdgeState.TreeEdge => 3.8f,
            EdgeState.AlreadyVisited => 3.0f,
            _ => 2.0f
        };

        using var paint = new SKPaint
        {
            Color = color,
            StrokeWidth = width,
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };

        if (state == EdgeState.AlreadyVisited)
            paint.PathEffect = SKPathEffect.CreateDash([6, 5], 0);

        canvas.DrawLine(from.X, from.Y, to.X, to.Y, paint);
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

        var badgeRect = new SKRect(node.X - 22, node.Y + r + 4, node.X + 22, node.Y + r + 21);
        using var badgeBg = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        using var badgeBorder = new SKPaint { Color = ring, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBg);
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBorder);

        using var distFont = new SKFont(regular, 11f);
        using var distPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        canvas.DrawText(distLabel, node.X, node.Y + r + 16.5f, SKTextAlign.Center, distFont, distPaint);

        if (node.Tag is not null)
        {
            using var tagFont = new SKFont(bold, 10f);
            using var tagPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };
            canvas.DrawText(node.Tag, node.X, node.Y - r - 6, SKTextAlign.Center, tagFont, tagPaint);
        }
    }

    private static void DrawQueuePanel(
        SKCanvas canvas,
        SKRect rect,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13.5f);
        using var itemFont = new SKFont(regular, 12.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("FIFO Queue<int> (front -> back)", rect.Left + 14, rect.Top + 24, SKTextAlign.Left, headFont, headPaint);

        if (step.QueueItems.Count == 0)
        {
            canvas.DrawText("(empty)", rect.Left + 14, rect.Top + 56, SKTextAlign.Left, itemFont, mutedPaint);
            return;
        }

        float x = rect.Left + 14;
        float y = rect.Top + 44;
        const float boxW = 34f;
        const float boxH = 30f;
        const float gap = 7f;

        for (int i = 0; i < step.QueueItems.Count && i < 6; i++)
        {
            float cx = x + i * (boxW + gap);
            bool isFront = i == 0;
            var boxRect = new SKRect(cx, y, cx + boxW, y + boxH);

            using var bg = new SKPaint
            {
                Color = isFront ? SKColor.Parse("#164E63") : RenderHelpers.Bg,
                IsAntialias = true
            };
            using var border = new SKPaint
            {
                Color = isFront ? RenderHelpers.Cyan : RenderHelpers.Amber.WithAlpha(180),
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.4f
            };
            canvas.DrawRoundRect(boxRect, 6, 6, bg);
            canvas.DrawRoundRect(boxRect, 6, 6, border);

            canvas.DrawText(step.QueueItems[i].ToString(), cx + boxW / 2, y + 20f, SKTextAlign.Center, itemFont, headPaint);
        }
    }

    private static void DrawStateTablePanel(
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

        canvas.DrawText("State Table (dist[] / parent[])", rect.Left + 14, rect.Top + 24, SKTextAlign.Left, headFont, headPaint);

        float colNode = rect.Left + 20;
        float colDist = rect.Left + 88;
        float colParent = rect.Left + 144;
        float colState = rect.Left + 200;

        float headerY = rect.Top + 46;
        canvas.DrawText("Node", colNode, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("dist", colDist, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("parent", colParent, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("state", colState, headerY, SKTextAlign.Left, colFont, mutedPaint);

        float y = headerY + 21;
        foreach (var node in nodes)
        {
            bool highlighted = step.HighlightedNodes.Contains(node.Id);
            if (highlighted)
            {
                var rowRect = new SKRect(rect.Left + 10, y - 13, rect.Right - 10, y + 5);
                using var hlPaint = new SKPaint { Color = RenderHelpers.Amber.WithAlpha(45), IsAntialias = true };
                canvas.DrawRoundRect(rowRect, 4, 4, hlPaint);
            }

            string dStr = step.Dist.TryGetValue(node.Id, out int d) ? d.ToString() : "∞";
            string pStr = step.Parent.TryGetValue(node.Id, out int p) ? p.ToString() : "—";
            string sStr = step.ActiveNode == node.Id ? "active"
                : step.VisitedNodes.Contains(node.Id) ? "visited"
                : step.QueueItems.Contains(node.Id) ? "queued"
                : "unseen";

            SKColor sColor = sStr switch
            {
                "active" => RenderHelpers.Cyan,
                "visited" => RenderHelpers.Emerald,
                "queued" => RenderHelpers.Amber,
                _ => RenderHelpers.TextMuted
            };

            using var valPaint = new SKPaint { Color = highlighted ? RenderHelpers.Amber : RenderHelpers.TextPrimary, IsAntialias = true };
            using var statusPaint = new SKPaint { Color = sColor, IsAntialias = true };

            canvas.DrawText(node.Id.ToString(), colNode + 10, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(dStr, colDist + 4, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(pStr, colParent + 12, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(sStr, colState, y, SKTextAlign.Left, rowFont, statusPaint);

            y += 20.5f;
        }
    }
}

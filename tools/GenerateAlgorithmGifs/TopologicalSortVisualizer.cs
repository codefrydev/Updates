using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class TopologicalSortVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record NodeDef(int Id, float X, float Y);
    private sealed record EdgeDef(int From, int To);

    private enum NodeState
    {
        Pending,
        InQueue,
        Active,
        Ordered
    }

    private enum EdgeState
    {
        Default,
        Processed,
        RelaxedDecr,
        RelaxedZero
    }

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        int[] InDegree,
        IReadOnlyList<int> QueueItems,
        IReadOnlyList<int> Order,
        int? ActiveNode,
        (int From, int To)? ActiveEdge,
        EdgeState ActiveEdgeState,
        IReadOnlySet<(int From, int To)> ProcessedEdges,
        IReadOnlySet<int> OrderedNodes,
        IReadOnlySet<int> HighlightedNodes,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        // Planar 6-node DAG arranged left-to-right by dependency depth
        var nodes = new NodeDef[]
        {
            new(0, 115, 190),
            new(1, 115, 345),
            new(2, 310, 145),
            new(3, 310, 268),
            new(4, 310, 390),
            new(5, 505, 268),
        };

        var edges = new EdgeDef[]
        {
            new(0, 2),
            new(0, 3),
            new(1, 3),
            new(1, 4),
            new(2, 5),
            new(3, 5),
            new(4, 5),
        };

        var steps = RunKahnAndRecordSteps(nodes, edges);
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

    private static List<StepSnapshot> RunKahnAndRecordSteps(NodeDef[] nodes, EdgeDef[] edges)
    {
        int n = nodes.Length;
        var adj = new List<int>[n];
        var inDegree = new int[n];
        for (int i = 0; i < n; i++)
            adj[i] = new List<int>();

        foreach (var e in edges)
        {
            adj[e.From].Add(e.To);
            inDegree[e.To]++;
        }

        var queue = new Queue<int>();
        var initialZero = new List<int>();
        for (int i = 0; i < n; i++)
        {
            if (inDegree[i] == 0)
            {
                queue.Enqueue(i);
                initialZero.Add(i);
            }
        }

        var order = new List<int>(n);
        var orderedNodes = new HashSet<int>();
        var processedEdges = new HashSet<(int From, int To)>();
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
                InDegree: (int[])inDegree.Clone(),
                QueueItems: queue.ToList(),
                Order: order.ToList(),
                ActiveNode: activeNode,
                ActiveEdge: activeEdge,
                ActiveEdgeState: activeEdgeState,
                ProcessedEdges: new HashSet<(int, int)>(processedEdges),
                OrderedNodes: new HashSet<int>(orderedNodes),
                HighlightedNodes: highlighted is null ? new HashSet<int>() : new HashSet<int>(highlighted),
                IsComplete: isComplete,
                DelayMs: delayMs));
        }

        string initialList = string.Join(", ", initialZero);
        AddStep(
            "Initialize inDegree[] & Queue",
            $"Nodes [{initialList}] have inDegree == 0. Enqueue them into FIFO queue.",
            highlighted: initialZero,
            delayMs: 1300);

        while (queue.TryDequeue(out int u))
        {
            order.Add(u);
            orderedNodes.Add(u);

            string outgoingMsg = adj[u].Count > 0
                ? "Inspect outgoing edges."
                : "No outgoing edges.";

            AddStep(
                $"Dequeue {u} -> order[{order.Count - 1}]",
                $"Pop {u} (inDegree == 0) and append to order[]. {outgoingMsg}",
                activeNode: u,
                delayMs: 1000);

            foreach (int v in adj[u])
            {
                int prev = inDegree[v];
                inDegree[v]--;
                processedEdges.Add((u, v));

                if (inDegree[v] == 0)
                {
                    queue.Enqueue(v);
                    AddStep(
                        $"Relax {u} -> {v} (Enqueue {v})",
                        $"inDegree[{v}]: {prev} -> 0. All prerequisites done, enqueue {v}.",
                        activeNode: u,
                        activeEdge: (u, v),
                        activeEdgeState: EdgeState.RelaxedZero,
                        highlighted: [v],
                        delayMs: 1150);
                }
                else
                {
                    AddStep(
                        $"Relax {u} -> {v}",
                        $"inDegree[{v}]: {prev} -> {inDegree[v]} (still > 0, wait for remaining edges).",
                        activeNode: u,
                        activeEdge: (u, v),
                        activeEdgeState: EdgeState.RelaxedDecr,
                        highlighted: [v],
                        delayMs: 1100);
                }
            }
        }

        string finalOrder = string.Join(" -> ", order);
        AddStep(
            "Topological Sort Complete",
            $"order.Count == {n} (valid DAG). Order: {finalOrder}.",
            isComplete: true,
            delayMs: 3000);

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
            $"Topological Sort (Kahn's)  -  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var graphRect = new SKRect(18, 90, 610, 444);
        RenderHelpers.DrawRoundedPanel(canvas, graphRect, 12);

        var queueRect = new SKRect(626, 90, Width - 18, 172);
        RenderHelpers.DrawRoundedPanel(canvas, queueRect, 12);

        var orderRect = new SKRect(626, 182, Width - 18, 264);
        RenderHelpers.DrawRoundedPanel(canvas, orderRect, 12);

        var tableRect = new SKRect(626, 274, Width - 18, 444);
        RenderHelpers.DrawRoundedPanel(canvas, tableRect, 12);

        var nodeMap = nodes.ToDictionary(n => n.Id);
        foreach (var edge in edges)
        {
            var from = nodeMap[edge.From];
            var to = nodeMap[edge.To];

            EdgeState eState = EdgeState.Default;
            if (step.ActiveEdge is var (af, at) && af == edge.From && at == edge.To)
                eState = step.ActiveEdgeState;
            else if (step.ProcessedEdges.Contains((edge.From, edge.To)))
                eState = EdgeState.Processed;

            DrawDirectedEdge(canvas, from, to, eState, bold);
        }

        var orderIndex = new Dictionary<int, int>();
        for (int i = 0; i < step.Order.Count; i++)
            orderIndex[step.Order[i]] = i + 1;

        var queuedSet = step.QueueItems.ToHashSet();
        foreach (var node in nodes)
        {
            NodeState nState = step.ActiveNode == node.Id
                ? NodeState.Active
                : step.OrderedNodes.Contains(node.Id)
                    ? NodeState.Ordered
                    : queuedSet.Contains(node.Id)
                        ? NodeState.InQueue
                        : NodeState.Pending;

            string inDegLabel = $"in={step.InDegree[node.Id]}";
            bool degHighlighted = step.HighlightedNodes.Contains(node.Id);
            int? rank = orderIndex.TryGetValue(node.Id, out int r) ? r : null;

            DrawNode(canvas, node, nState, inDegLabel, degHighlighted, rank, bold, regular);
        }

        DrawQueuePanel(canvas, queueRect, step, bold, regular);
        DrawOrderPanel(canvas, orderRect, step, bold, regular);
        DrawInDegreeTablePanel(canvas, tableRect, nodes, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Pending (in > 0)"),
            (RenderHelpers.Amber, "Ready (in Queue)"),
            (RenderHelpers.Cyan, "Active (Dequeued)"),
            (RenderHelpers.Emerald, "Ordered (order[])"),
            (RenderHelpers.Rose, "Decrement inDeg"),
        ]);

        return bmp;
    }

    private static void DrawDirectedEdge(
        SKCanvas canvas,
        NodeDef from,
        NodeDef to,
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
            EdgeState.RelaxedZero => RenderHelpers.Amber,
            EdgeState.RelaxedDecr => RenderHelpers.Rose,
            EdgeState.Processed => SKColor.Parse("#059669"),
            _ => SKColor.Parse("#475569")
        };

        float strokeWidth = state switch
        {
            EdgeState.RelaxedZero => 4.0f,
            EdgeState.RelaxedDecr => 3.6f,
            EdgeState.Processed => 2.4f,
            _ => 2.0f
        };

        using var dashEffect = state == EdgeState.Processed
            ? SKPathEffect.CreateDash([6, 4], 0)
            : null;

        using var linePaint = new SKPaint
        {
            Color = color,
            StrokeWidth = strokeWidth,
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round,
            PathEffect = dashEffect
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

        if (state is EdgeState.RelaxedZero or EdgeState.RelaxedDecr)
        {
            float midX = (startX + endX) * 0.5f;
            float midY = (startY + endY) * 0.5f;
            var pillRect = new SKRect(midX - 14, midY - 10, midX + 14, midY + 10);

            using var pillBg = new SKPaint { Color = color, IsAntialias = true };
            using var pillFont = new SKFont(bold, 11.5f);
            using var pillText = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };

            canvas.DrawRoundRect(pillRect, 6, 6, pillBg);
            canvas.DrawText("-1", midX, midY + 4f, SKTextAlign.Center, pillFont, pillText);
        }
    }

    private static void DrawNode(
        SKCanvas canvas,
        NodeDef node,
        NodeState state,
        string inDegLabel,
        bool degHighlighted,
        int? orderRank,
        SKTypeface bold,
        SKTypeface regular)
    {
        const float r = 24f;

        SKColor fill = state switch
        {
            NodeState.Active => RenderHelpers.Cyan,
            NodeState.Ordered => SKColor.Parse("#065F46"),
            NodeState.InQueue => SKColor.Parse("#78350F"),
            _ => RenderHelpers.NodeDefault
        };

        SKColor ring = state switch
        {
            NodeState.Active => SKColor.Parse("#E0F2FE"),
            NodeState.Ordered => RenderHelpers.Emerald,
            NodeState.InQueue => RenderHelpers.Amber,
            _ => SKColor.Parse("#64748B")
        };

        SKColor idColor = state == NodeState.Active
            ? SKColor.Parse("#0F172A")
            : RenderHelpers.TextPrimary;

        if (state == NodeState.Active)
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

        // inDegree badge underneath node
        SKColor badgeRing = degHighlighted
            ? (state == NodeState.InQueue ? RenderHelpers.Amber : RenderHelpers.Rose)
            : ring;
        var badgeRect = new SKRect(node.X - 22, node.Y + r + 4, node.X + 22, node.Y + r + 21);
        using var badgeBg = new SKPaint { Color = RenderHelpers.Bg, IsAntialias = true };
        using var badgeBorder = new SKPaint
        {
            Color = badgeRing,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = degHighlighted ? 1.8f : 1.2f
        };
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBg);
        canvas.DrawRoundRect(badgeRect, 5, 5, badgeBorder);

        using var degFont = new SKFont(regular, 11f);
        using var degPaint = new SKPaint
        {
            Color = degHighlighted ? badgeRing : RenderHelpers.TextPrimary,
            IsAntialias = true
        };
        canvas.DrawText(inDegLabel, node.X, node.Y + r + 16.5f, SKTextAlign.Center, degFont, degPaint);

        if (orderRank is int rank)
        {
            using var rankFont = new SKFont(bold, 10.5f);
            using var rankPaint = new SKPaint
            {
                Color = state == NodeState.Active ? RenderHelpers.Cyan : RenderHelpers.Emerald,
                IsAntialias = true
            };
            canvas.DrawText($"#{rank}", node.X, node.Y - r - 6, SKTextAlign.Center, rankFont, rankPaint);
        }
    }

    private static void DrawQueuePanel(
        SKCanvas canvas,
        SKRect rect,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13f);
        using var itemFont = new SKFont(regular, 12.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("Queue<int> (front -> back)", rect.Left + 14, rect.Top + 22, SKTextAlign.Left, headFont, headPaint);

        if (step.QueueItems.Count == 0)
        {
            canvas.DrawText("(empty)", rect.Left + 14, rect.Top + 52, SKTextAlign.Left, itemFont, mutedPaint);
            return;
        }

        float x = rect.Left + 14;
        float y = rect.Top + 36;
        const float boxW = 32f;
        const float boxH = 28f;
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

            canvas.DrawText(step.QueueItems[i].ToString(), cx + boxW / 2, y + 19f, SKTextAlign.Center, itemFont, headPaint);
        }
    }

    private static void DrawOrderPanel(
        SKCanvas canvas,
        SKRect rect,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13f);
        using var itemFont = new SKFont(bold, 12.5f);
        using var mutedFont = new SKFont(regular, 12.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("Output order[] (u -> v)", rect.Left + 14, rect.Top + 22, SKTextAlign.Left, headFont, headPaint);

        if (step.Order.Count == 0)
        {
            canvas.DrawText("(empty)", rect.Left + 14, rect.Top + 52, SKTextAlign.Left, mutedFont, mutedPaint);
            return;
        }

        float x = rect.Left + 14;
        float y = rect.Top + 36;
        const float boxW = 26f;
        const float boxH = 28f;
        const float gap = 12f;

        for (int i = 0; i < step.Order.Count && i < 6; i++)
        {
            float cx = x + i * (boxW + gap);
            int id = step.Order[i];
            bool isNewest = step.ActiveNode == id;
            var boxRect = new SKRect(cx, y, cx + boxW, y + boxH);

            using var bg = new SKPaint
            {
                Color = isNewest ? SKColor.Parse("#164E63") : SKColor.Parse("#065F46"),
                IsAntialias = true
            };
            using var border = new SKPaint
            {
                Color = isNewest ? RenderHelpers.Cyan : RenderHelpers.Emerald,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.4f
            };
            canvas.DrawRoundRect(boxRect, 6, 6, bg);
            canvas.DrawRoundRect(boxRect, 6, 6, border);

            canvas.DrawText(id.ToString(), cx + boxW / 2, y + 19f, SKTextAlign.Center, itemFont, headPaint);

            if (i + 1 < step.Order.Count && i + 1 < 6)
            {
                using var arrowFont = new SKFont(regular, 11f);
                canvas.DrawText("->", cx + boxW + gap / 2, y + 18f, SKTextAlign.Center, arrowFont, mutedPaint);
            }
        }
    }

    private static void DrawInDegreeTablePanel(
        SKCanvas canvas,
        SKRect rect,
        NodeDef[] nodes,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13f);
        using var colFont = new SKFont(bold, 11.5f);
        using var rowFont = new SKFont(regular, 12f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("inDegree[] & Vertex State", rect.Left + 14, rect.Top + 21, SKTextAlign.Left, headFont, headPaint);

        float colNode = rect.Left + 20;
        float colDeg = rect.Left + 92;
        float colState = rect.Left + 162;

        float headerY = rect.Top + 41;
        canvas.DrawText("Node", colNode, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("inDeg", colDeg, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("State", colState, headerY, SKTextAlign.Left, colFont, mutedPaint);

        float y = headerY + 20;
        var queuedSet = step.QueueItems.ToHashSet();

        foreach (var node in nodes)
        {
            bool highlighted = step.HighlightedNodes.Contains(node.Id);
            if (highlighted)
            {
                var rowRect = new SKRect(rect.Left + 10, y - 13, rect.Right - 10, y + 5);
                using var hlPaint = new SKPaint { Color = RenderHelpers.Amber.WithAlpha(45), IsAntialias = true };
                canvas.DrawRoundRect(rowRect, 4, 4, hlPaint);
            }

            int deg = step.InDegree[node.Id];
            string sStr = step.ActiveNode == node.Id ? "active"
                : step.OrderedNodes.Contains(node.Id) ? "ordered"
                : queuedSet.Contains(node.Id) ? "queued"
                : "pending";

            SKColor sColor = sStr switch
            {
                "active" => RenderHelpers.Cyan,
                "ordered" => RenderHelpers.Emerald,
                "queued" => RenderHelpers.Amber,
                _ => RenderHelpers.TextMuted
            };

            using var valPaint = new SKPaint { Color = highlighted ? RenderHelpers.Amber : RenderHelpers.TextPrimary, IsAntialias = true };
            using var statusPaint = new SKPaint { Color = sColor, IsAntialias = true };

            canvas.DrawText(node.Id.ToString(), colNode + 10, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(deg.ToString(), colDeg + 12, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(sStr, colState, y, SKTextAlign.Left, rowFont, statusPaint);

            y += 19.5f;
        }
    }
}

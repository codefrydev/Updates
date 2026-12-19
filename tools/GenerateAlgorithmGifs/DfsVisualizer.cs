using SkiaSharp;

namespace GenerateAlgorithmGifs;

public static class DfsVisualizer
{
    private const int Width = 900;
    private const int Height = 500;

    private sealed record NodeDef(int Id, float X, float Y, string? Tag = null);
    private sealed record EdgeDef(int From, int To);

    private enum NodeState
    {
        Unvisited,
        OnStack,
        Current,
        BacktrackOrSkipped,
        Visited
    }

    private enum EdgeState
    {
        Default,
        TreeEdge,
        ActivePush,
        Skipped
    }

    private sealed record StepSnapshot(
        int StepNumber,
        string Title,
        string Detail,
        IReadOnlyList<int> Order,
        IReadOnlyDictionary<int, int> VisitStep,
        IReadOnlyDictionary<int, int> Parent,
        IReadOnlyList<int> StackItems,
        int? ActiveNode,
        IReadOnlySet<(int From, int To)> ActiveEdges,
        EdgeState ActiveEdgeState,
        IReadOnlySet<(int From, int To)> TreeEdges,
        IReadOnlySet<int> VisitedNodes,
        IReadOnlySet<int> HighlightedNodes,
        bool IsBacktrack,
        bool IsSkipped,
        bool IsComplete,
        int DelayMs);

    public static void Generate(string outputPath)
    {
        var nodes = new NodeDef[]
        {
            new(0, 95,  260, "START"),
            new(1, 235, 165),
            new(2, 235, 355),
            new(3, 385, 125),
            new(4, 385, 240),
            new(5, 525, 290),
            new(6, 385, 385),
        };

        var edges = new EdgeDef[]
        {
            new(0, 1),
            new(0, 2),
            new(1, 3),
            new(1, 4),
            new(2, 5),
            new(2, 6),
            new(4, 5),
        };

        var steps = RunDfsAndRecordSteps(nodes, edges, start: 0);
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

    private static List<StepSnapshot> RunDfsAndRecordSteps(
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
        foreach (var list in adj.Values)
            list.Sort();

        var order = new List<int>();
        var visitStep = new Dictionary<int, int>();
        var parent = new Dictionary<int, int>();
        var visited = new HashSet<int>();
        var stack = new Stack<(int Node, int? From)>();
        var treeEdges = new HashSet<(int From, int To)>();
        var steps = new List<StepSnapshot>();
        int stepNum = 0;

        void AddStep(
            string title,
            string detail,
            int? activeNode = null,
            IEnumerable<(int From, int To)>? activeEdges = null,
            EdgeState activeEdgeState = EdgeState.Default,
            IEnumerable<int>? highlighted = null,
            bool isBacktrack = false,
            bool isSkipped = false,
            bool isComplete = false,
            int delayMs = 1050)
        {
            steps.Add(new StepSnapshot(
                StepNumber: stepNum++,
                Title: title,
                Detail: detail,
                Order: order.ToList(),
                VisitStep: new Dictionary<int, int>(visitStep),
                Parent: new Dictionary<int, int>(parent),
                StackItems: stack.Select(x => x.Node).ToList(),
                ActiveNode: activeNode,
                ActiveEdges: activeEdges is null ? new HashSet<(int, int)>() : new HashSet<(int, int)>(activeEdges),
                ActiveEdgeState: activeEdgeState,
                TreeEdges: new HashSet<(int, int)>(treeEdges),
                VisitedNodes: new HashSet<int>(visited),
                HighlightedNodes: highlighted is null ? new HashSet<int>() : new HashSet<int>(highlighted),
                IsBacktrack: isBacktrack,
                IsSkipped: isSkipped,
                IsComplete: isComplete,
                DelayMs: delayMs));
        }

        stack.Push((start, null));
        AddStep(
            "Initialize",
            $"Push start node {start} onto LIFO stack. visited = {{}}, order = [].",
            activeNode: start,
            highlighted: [start],
            delayMs: 1300);

        while (stack.TryPop(out var entry))
        {
            var (u, from) = entry;

            if (!visited.Add(u))
            {
                AddStep(
                    $"Skip Already-Visited {u}",
                    $"Pop stale {u}{(from is int p ? $" (pushed by {p})" : "")}: visited.Add({u}) is false -> continue.",
                    activeNode: u,
                    activeEdges: from is int fp ? [(fp, u)] : null,
                    activeEdgeState: EdgeState.Skipped,
                    highlighted: [u],
                    isSkipped: true,
                    delayMs: 1100);
                continue;
            }

            if (from is int parentNode)
            {
                parent[u] = parentNode;
                treeEdges.Add((parentNode, u));
                treeEdges.Add((u, parentNode));
            }

            order.Add(u);
            visitStep[u] = order.Count;

            AddStep(
                $"Pop {u} -> Visit (#{visitStep[u]})",
                from is int fn
                    ? $"Pop {u} from stack (via {fn} -> {u}). Mark visited, order = [{string.Join(", ", order)}]."
                    : $"Pop {u} from top of stack. Mark visited, order = [{string.Join(", ", order)}].",
                activeNode: u,
                highlighted: [u],
                delayMs: 1000);

            var neighbors = adj[u];
            var unvisitedNeighbors = neighbors.Where(v => !visited.Contains(v)).ToList();

            if (unvisitedNeighbors.Count == 0)
            {
                if (stack.Count > 0)
                {
                    AddStep(
                        $"Dead End at {u} (Backtrack)",
                        $"All neighbors of {u} are visited. Backtrack to stack top ({stack.Peek().Node}).",
                        activeNode: u,
                        isBacktrack: true,
                        delayMs: 1000);
                }
                continue;
            }

            var pushedEdges = new List<(int, int)>();
            // Push in reverse so neighbors are popped in natural order
            for (int i = neighbors.Count - 1; i >= 0; i--)
            {
                int v = neighbors[i];
                if (!visited.Contains(v))
                {
                    stack.Push((v, u));
                    pushedEdges.Add((u, v));
                }
            }

            string pushDetail = unvisitedNeighbors.Count == 1
                ? $"Push unvisited neighbor [{unvisitedNeighbors[0]}] onto stack -> top is {stack.Peek().Node}."
                : $"Push [{string.Join(", ", unvisitedNeighbors)}] in reverse ({string.Join(", ", unvisitedNeighbors.AsEnumerable().Reverse())}) -> top is {stack.Peek().Node}.";

            AddStep(
                unvisitedNeighbors.Count == 1 ? $"Push Neighbor of {u}" : $"Push Neighbors of {u}",
                pushDetail,
                activeNode: u,
                activeEdges: pushedEdges,
                activeEdgeState: EdgeState.ActivePush,
                highlighted: unvisitedNeighbors,
                delayMs: 1150);
        }

        AddStep(
            "Traversal Complete",
            $"Stack empty! DFS order: {string.Join(" -> ", order)} (green = DFS tree).",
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
            $"Depth-First Search (DFS)  |  Step {step.StepNumber}: {step.Title}",
            step.Detail,
            bold,
            regular);

        var graphRect = new SKRect(18, 90, 610, 444);
        RenderHelpers.DrawRoundedPanel(canvas, graphRect, 12);

        var stackPanelRect = new SKRect(626, 90, Width - 18, 212);
        RenderHelpers.DrawRoundedPanel(canvas, stackPanelRect, 12);

        var tableRect = new SKRect(626, 224, Width - 18, 444);
        RenderHelpers.DrawRoundedPanel(canvas, tableRect, 12);

        DrawGraphHeading(canvas, graphRect, step, regular);

        var nodeMap = nodes.ToDictionary(n => n.Id);
        foreach (var edge in edges)
        {
            var from = nodeMap[edge.From];
            var to = nodeMap[edge.To];

            EdgeState eState = EdgeState.Default;
            if (step.ActiveEdges.Contains((edge.From, edge.To)) || step.ActiveEdges.Contains((edge.To, edge.From)))
                eState = step.ActiveEdgeState;
            else if (step.TreeEdges.Contains((edge.From, edge.To)))
                eState = EdgeState.TreeEdge;

            DrawUndirectedEdge(canvas, from, to, eState);
        }

        var stackedSet = step.StackItems.ToHashSet();
        foreach (var node in nodes)
        {
            NodeState nState = step.ActiveNode == node.Id
                ? (step.IsBacktrack || step.IsSkipped ? NodeState.BacktrackOrSkipped : NodeState.Current)
                : step.VisitedNodes.Contains(node.Id)
                    ? NodeState.Visited
                    : stackedSet.Contains(node.Id)
                        ? NodeState.OnStack
                        : NodeState.Unvisited;

            string badgeLabel = step.VisitStep.TryGetValue(node.Id, out int visitIdx)
                ? $"#{visitIdx}"
                : stackedSet.Contains(node.Id)
                    ? "stack"
                    : "-";

            DrawNode(canvas, node, nState, badgeLabel, bold, regular);
        }

        DrawStackAndOrderPanel(canvas, stackPanelRect, step, bold, regular);
        DrawStateTablePanel(canvas, tableRect, nodes, step, bold, regular);

        RenderHelpers.DrawLegend(canvas, regular,
        [
            (RenderHelpers.NodeDefault, "Unvisited"),
            (RenderHelpers.Amber, "On Stack (Pending)"),
            (RenderHelpers.Cyan, "Current (Popped)"),
            (RenderHelpers.Emerald, "Visited / DFS Tree"),
            (RenderHelpers.Rose, "Backtrack / Skipped"),
        ]);

        return bmp;
    }

    private static void DrawGraphHeading(SKCanvas canvas, SKRect graphRect, StepSnapshot step, SKTypeface regular)
    {
        using var font = new SKFont(regular, 11.5f);
        using var labelPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        string subtitle = step.IsComplete
            ? "Graph Traversal Complete (DFS Spanning Tree)"
            : "Undirected Graph (neighbors pushed in reverse for natural pop order)";
        canvas.DrawText(subtitle, graphRect.Left + 16, graphRect.Top + 22, SKTextAlign.Left, font, labelPaint);
    }

    private static void DrawUndirectedEdge(SKCanvas canvas, NodeDef from, NodeDef to, EdgeState state)
    {
        SKColor color = state switch
        {
            EdgeState.ActivePush => RenderHelpers.Amber,
            EdgeState.TreeEdge => RenderHelpers.Emerald,
            EdgeState.Skipped => RenderHelpers.Rose,
            _ => SKColor.Parse("#475569")
        };

        float width = state switch
        {
            EdgeState.ActivePush => 4.2f,
            EdgeState.TreeEdge => 3.8f,
            EdgeState.Skipped => 3.0f,
            _ => 2.0f
        };

        using var dashEffect = state == EdgeState.Skipped ? SKPathEffect.CreateDash([6, 5], 0) : null;
        using var paint = new SKPaint
        {
            Color = color,
            StrokeWidth = width,
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round,
            PathEffect = dashEffect
        };

        canvas.DrawLine(from.X, from.Y, to.X, to.Y, paint);
    }

    private static void DrawNode(
        SKCanvas canvas,
        NodeDef node,
        NodeState state,
        string badgeLabel,
        SKTypeface bold,
        SKTypeface regular)
    {
        const float r = 24f;

        SKColor fill = state switch
        {
            NodeState.Current => RenderHelpers.Cyan,
            NodeState.BacktrackOrSkipped => SKColor.Parse("#881337"),
            NodeState.Visited => SKColor.Parse("#065F46"),
            NodeState.OnStack => SKColor.Parse("#78350F"),
            _ => RenderHelpers.NodeDefault
        };

        SKColor ring = state switch
        {
            NodeState.Current => SKColor.Parse("#E0F2FE"),
            NodeState.BacktrackOrSkipped => RenderHelpers.Rose,
            NodeState.Visited => RenderHelpers.Emerald,
            NodeState.OnStack => RenderHelpers.Amber,
            _ => SKColor.Parse("#64748B")
        };

        SKColor idColor = state == NodeState.Current
            ? SKColor.Parse("#0F172A")
            : RenderHelpers.TextPrimary;

        if (state is NodeState.Current or NodeState.BacktrackOrSkipped)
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

        using var badgeFont = new SKFont(regular, 11f);
        using var badgePaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        canvas.DrawText(badgeLabel, node.X, node.Y + r + 16.5f, SKTextAlign.Center, badgeFont, badgePaint);

        if (node.Tag is not null)
        {
            using var tagFont = new SKFont(bold, 10f);
            using var tagPaint = new SKPaint { Color = RenderHelpers.Cyan, IsAntialias = true };
            canvas.DrawText(node.Tag, node.X, node.Y - r - 6, SKTextAlign.Center, tagFont, tagPaint);
        }
    }

    private static void DrawStackAndOrderPanel(
        SKCanvas canvas,
        SKRect rect,
        StepSnapshot step,
        SKTypeface bold,
        SKTypeface regular)
    {
        using var headFont = new SKFont(bold, 13f);
        using var itemFont = new SKFont(regular, 12.5f);
        using var smallFont = new SKFont(regular, 10.5f);
        using var headPaint = new SKPaint { Color = RenderHelpers.TextPrimary, IsAntialias = true };
        using var mutedPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };

        canvas.DrawText("LIFO Stack<int> (top -> bottom)", rect.Left + 14, rect.Top + 22, SKTextAlign.Left, headFont, headPaint);

        float x = rect.Left + 14;
        float stackY = rect.Top + 32;

        if (step.StackItems.Count == 0)
        {
            canvas.DrawText("(empty)", x, stackY + 19, SKTextAlign.Left, itemFont, mutedPaint);
        }
        else
        {
            const float boxW = 32f;
            const float boxH = 26f;
            const float gap = 7f;

            for (int i = 0; i < step.StackItems.Count && i < 6; i++)
            {
                float cx = x + i * (boxW + gap);
                bool isTop = i == 0;
                var boxRect = new SKRect(cx, stackY, cx + boxW, stackY + boxH);

                using var bg = new SKPaint
                {
                    Color = isTop ? SKColor.Parse("#164E63") : RenderHelpers.Bg,
                    IsAntialias = true
                };
                using var border = new SKPaint
                {
                    Color = isTop ? RenderHelpers.Cyan : RenderHelpers.Amber.WithAlpha(180),
                    IsAntialias = true,
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = 1.4f
                };
                canvas.DrawRoundRect(boxRect, 6, 6, bg);
                canvas.DrawRoundRect(boxRect, 6, 6, border);

                canvas.DrawText(step.StackItems[i].ToString(), cx + boxW / 2, stackY + 17.5f, SKTextAlign.Center, itemFont, headPaint);
            }
        }

        canvas.DrawText("Visited Order (order[])", rect.Left + 14, rect.Top + 80, SKTextAlign.Left, headFont, headPaint);

        float orderY = rect.Top + 90;
        if (step.Order.Count == 0)
        {
            canvas.DrawText("(none yet)", x, orderY + 16, SKTextAlign.Left, itemFont, mutedPaint);
            return;
        }

        const float chipW = 21f;
        const float chipH = 22f;
        const float arrowGap = 11f;

        for (int i = 0; i < step.Order.Count; i++)
        {
            float cx = x + i * (chipW + arrowGap);
            bool isLatest = i == step.Order.Count - 1 && !step.IsComplete;
            var chipRect = new SKRect(cx, orderY, cx + chipW, orderY + chipH);

            using var chipBg = new SKPaint
            {
                Color = isLatest ? SKColor.Parse("#164E63") : SKColor.Parse("#065F46"),
                IsAntialias = true
            };
            using var chipBorder = new SKPaint
            {
                Color = isLatest ? RenderHelpers.Cyan : RenderHelpers.Emerald,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1.2f
            };
            canvas.DrawRoundRect(chipRect, 5, 5, chipBg);
            canvas.DrawRoundRect(chipRect, 5, 5, chipBorder);

            canvas.DrawText(step.Order[i].ToString(), cx + chipW / 2, orderY + 15f, SKTextAlign.Center, itemFont, headPaint);

            if (i < step.Order.Count - 1)
                canvas.DrawText("->", cx + chipW + arrowGap / 2, orderY + 14.5f, SKTextAlign.Center, smallFont, mutedPaint);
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

        canvas.DrawText("State Table (visited / parent)", rect.Left + 14, rect.Top + 24, SKTextAlign.Left, headFont, headPaint);

        float colNode = rect.Left + 18;
        float colVisit = rect.Left + 74;
        float colParent = rect.Left + 132;
        float colState = rect.Left + 190;

        float headerY = rect.Top + 46;
        canvas.DrawText("Node", colNode, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("visit", colVisit, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("parent", colParent, headerY, SKTextAlign.Left, colFont, mutedPaint);
        canvas.DrawText("state", colState, headerY, SKTextAlign.Left, colFont, mutedPaint);

        var stackedSet = step.StackItems.ToHashSet();
        float y = headerY + 21;
        foreach (var node in nodes)
        {
            bool highlighted = step.HighlightedNodes.Contains(node.Id);
            if (highlighted)
            {
                SKColor hlColor = step.IsSkipped
                    ? RenderHelpers.Rose.WithAlpha(45)
                    : RenderHelpers.Amber.WithAlpha(45);
                var rowRect = new SKRect(rect.Left + 10, y - 13, rect.Right - 10, y + 5);
                using var hlPaint = new SKPaint { Color = hlColor, IsAntialias = true };
                canvas.DrawRoundRect(rowRect, 4, 4, hlPaint);
            }

            string vStr = step.VisitStep.TryGetValue(node.Id, out int v) ? $"#{v}" : "-";
            string pStr = step.Parent.TryGetValue(node.Id, out int p) ? p.ToString() : "-";
            string sStr = step.ActiveNode == node.Id
                ? (step.IsSkipped ? "skipped" : step.IsBacktrack ? "backtrk" : "active")
                : step.VisitedNodes.Contains(node.Id)
                    ? "visited"
                    : stackedSet.Contains(node.Id)
                        ? "stacked"
                        : "unseen";

            SKColor sColor = sStr switch
            {
                "active" => RenderHelpers.Cyan,
                "visited" => RenderHelpers.Emerald,
                "stacked" => RenderHelpers.Amber,
                "skipped" or "backtrk" => RenderHelpers.Rose,
                _ => RenderHelpers.TextMuted
            };

            SKColor valColor = highlighted
                ? (step.IsSkipped ? RenderHelpers.Rose : RenderHelpers.Amber)
                : RenderHelpers.TextPrimary;

            using var valPaint = new SKPaint { Color = valColor, IsAntialias = true };
            using var statusPaint = new SKPaint { Color = sColor, IsAntialias = true };

            canvas.DrawText(node.Id.ToString(), colNode + 10, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(vStr, colVisit + 6, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(pStr, colParent + 14, y, SKTextAlign.Left, rowFont, valPaint);
            canvas.DrawText(sStr, colState, y, SKTextAlign.Left, rowFont, statusPaint);

            y += 20.5f;
        }
    }
}

using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class GraphPathfindingVisualizers
{
    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("johnsons-algorithm", "johnsons-algorithm.gif", GenerateJohnsonsAlgorithm),
        new("best-first-search", "best-first-search.gif", GenerateBestFirstSearch),
        new("bidirectional-search", "bidirectional-search.gif", GenerateBidirectionalSearch),
        new("lee-algorithm", "lee-algorithm.gif", GenerateLeeAlgorithm),
        new("pathfinding", "pathfinding.gif", GeneratePathfinding),
        new("shortest-path-problem", "shortest-path-problem.gif", GenerateShortestPathProblem),
        new("strongly-connected-component", "strongly-connected-component.gif", GenerateStronglyConnectedComponent),
        new("tarjans-strongly-connected-components-algorithm", "tarjans-strongly-connected-components-algorithm.gif", GenerateTarjanScc),
        new("kosarajus-algorithm", "kosarajus-algorithm.gif", GenerateKosarajuScc),
        new("biconnected-component", "biconnected-component.gif", GenerateBiconnectedComponent),
        new("maximum-flow-problem", "maximum-flow-problem.gif", GenerateMaximumFlowProblem),
        new("flow-network", "flow-network.gif", GenerateFlowNetwork),
        new("ford-fulkerson-algorithm", "ford-fulkerson-algorithm.gif", GenerateFordFulkerson),
        new("edmonds-karp-algorithm", "edmonds-karp-algorithm.gif", GenerateEdmondsKarp),
        new("dinics-algorithm", "dinics-algorithm.gif", GenerateDinics),
        new("push-relabel-maximum-flow-algorithm", "push-relabel-maximum-flow-algorithm.gif", GeneratePushRelabel),
        new("hungarian-algorithm", "hungarian-algorithm.gif", GenerateHungarianAlgorithm),
        new("assignment-problem", "assignment-problem.gif", GenerateAssignmentProblem),
        new("independent-set", "independent-set.gif", GenerateIndependentSet),
        new("bron-kerbosch-algorithm", "bron-kerbosch-algorithm.gif", GenerateBronKerbosch),
        new("transitive-reduction", "transitive-reduction.gif", GenerateTransitiveReduction),
        new("cuthill-mckee-algorithm", "cuthill-mckee-algorithm.gif", GenerateCuthillMckee),
        new("lowest-common-ancestor", "lowest-common-ancestor.gif", GenerateLowestCommonAncestor),
        new("nearest-neighbour-algorithm", "nearest-neighbour-algorithm.gif", GenerateNearestNeighbour),
        new("graph-and-pathfinding", "graph-and-pathfinding.gif", GenerateGraphAndPathfindingGuide),
    ];

    private static readonly SKRect MainLeftPanel = new(18, 88, 576, 446);
    private static readonly SKRect MainRightPanel = new(590, 88, 882, 446);
    private static readonly SKRect TopRightPanel = new(590, 88, 882, 250);
    private static readonly SKRect BottomRightPanel = new(590, 262, 882, 446);

    private static string FmtInf(int v) => v >= 1_000_000 ? "inf" : v.ToString();

    private static void DrawStandardTwoPanel(
        SKCanvas canvas,
        string algoTitle,
        int stepIdx,
        int totalSteps,
        string stepTitle,
        string detail,
        string leftTitle,
        string? leftBadge,
        SKColor? leftBadgeColor,
        string rightTitle,
        string? rightBadge,
        Action<SKCanvas, SKRect> drawLeft,
        Action<SKCanvas, SKRect> drawRight,
        (SKColor Color, string Label)[] legend)
    {
        VisualizerPrimitives.DrawTitleHeader(canvas, algoTitle, stepIdx, totalSteps, stepTitle, detail);
        RenderHelpers.DrawRoundedPanel(canvas, MainLeftPanel, 12);
        RenderHelpers.DrawRoundedPanel(canvas, MainRightPanel, 12);
        VisualizerPrimitives.DrawPanelTitle(canvas, MainLeftPanel, leftTitle, leftBadge, leftBadgeColor);
        VisualizerPrimitives.DrawPanelTitle(canvas, MainRightPanel, rightTitle, rightBadge, RenderHelpers.Cyan);
        drawLeft(canvas, MainLeftPanel);
        drawRight(canvas, MainRightPanel);
        VisualizerPrimitives.DrawLegendAuto(canvas, legend);
    }

    // =========================================================================
    // 1. Johnson's Algorithm
    // =========================================================================
    private static void GenerateJohnsonsAlgorithm(string outputPath)
    {
        var basePos = new (string Id, float X, float Y)[]
        {
            ("q", 92, 276),
            ("0", 232, 168),
            ("1", 438, 168),
            ("2", 232, 374),
            ("3", 438, 374),
        };

        var origEdges = new (int U, int V, int W)[]
        {
            (1, 2, -3),
            (2, 4, 2),
            (1, 3, 4),
            (3, 4, 1),
            (4, 2, -1),
        };

        // Run Bellman-Ford from q (index 0) with 0-weight edges q -> 0..3
        int nAll = 5;
        var h = new int[nAll];
        for (int i = 1; i < nAll; i++) h[i] = 0; // q->i weight 0

        var hSnapshots = new List<(string Label, int[] H, int? ActiveU, int? ActiveV, string Note)>
        {
            ("Init potentials", (int[])h.Clone(), 0, null, "Add dummy q with w(q,v)=0; h=[0,0,0,0]"),
        };

        for (int pass = 1; pass <= 2; pass++)
        {
            bool changed = false;
            foreach (var (u, v, w) in origEdges)
            {
                if (h[u] + w < h[v])
                {
                    h[v] = h[u] + w;
                    changed = true;
                    hSnapshots.Add((
                        $"BF Pass {pass}: relax {u - 1}->{v - 1}",
                        (int[])h.Clone(),
                        u,
                        v,
                        $"h[{v - 1}] = min({h[v]}.. ) -> {h[v]}"));
                }
            }
            if (!changed) break;
        }

        // Compute reweighted weights w'(u,v) = w(u,v) + h[u] - h[v]
        var reweighted = origEdges.Select(e => (e.U, e.V, WOrig: e.W, WPrime: e.W + h[e.U] - h[e.V])).ToArray();

        // Run Dijkstra on reweighted edges from vertex 0 (idx 1) and vertex 1 (idx 2)
        int[][] dPrime = new int[4][];
        int[][] dTrue = new int[4][];
        for (int s = 0; s < 4; s++)
        {
            dPrime[s] = new int[4];
            dTrue[s] = new int[4];
            Array.Fill(dPrime[s], 1_000_000);
            Array.Fill(dTrue[s], 1_000_000);
            dPrime[s][s] = 0;
            dTrue[s][s] = 0;
            var used = new bool[4];
            for (int iter = 0; iter < 4; iter++)
            {
                int u = -1;
                for (int i = 0; i < 4; i++)
                    if (!used[i] && (u == -1 || dPrime[s][i] < dPrime[s][u]))
                        u = i;
                if (u == -1 || dPrime[s][u] >= 1_000_000) break;
                used[u] = true;
                foreach (var e in reweighted)
                {
                    if (e.U - 1 == u)
                    {
                        int v = e.V - 1;
                        if (dPrime[s][u] + e.WPrime < dPrime[s][v])
                            dPrime[s][v] = dPrime[s][u] + e.WPrime;
                    }
                }
            }
            for (int t = 0; t < 4; t++)
                if (dPrime[s][t] < 1_000_000)
                    dTrue[s][t] = dPrime[s][t] - h[s + 1] + h[t + 1];
        }

        int totalJohnsonSteps = hSnapshots.Count + 4;
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        // Frames 0..2: Bellman-Ford phase from dummy node q
        for (int si = 0; si < hSnapshots.Count; si++)
        {
            var snap = hSnapshots[si];
            int idx = si;
            steps.Add((1100, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Johnson's Algorithm",
                    idx,
                    totalJohnsonSteps,
                    snap.Label,
                    snap.Note,
                    "Augmented Graph (with dummy q)",
                    "Phase 1: Bellman-Ford",
                    RenderHelpers.Amber,
                    "Vertex Potentials h(v)",
                    "No neg cycles",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int i = 0; i < nAll; i++)
                        {
                            var st = i == 0 ? NodeVisState.Active
                                : snap.ActiveV == i ? NodeVisState.Highlight
                                : NodeVisState.Default;
                            string sub = i == 0 ? "src" : $"h={snap.H[i]}";
                            nodes.Add(new GraphNode(basePos[i].Id, basePos[i].X, basePos[i].Y, basePos[i].Id, sub, st));
                        }
                        var edges = new List<GraphEdge>();
                        for (int v = 1; v < nAll; v++)
                            edges.Add(new GraphEdge(0, v, "0", EdgeVisState.Dashed));
                        foreach (var (u, v, w) in origEdges)
                        {
                            var es = (snap.ActiveU == u && snap.ActiveV == v) ? EdgeVisState.Relaxed : EdgeVisState.Default;
                            float curve = (u == 2 && v == 4) ? 20f : (u == 4 && v == 2 ? 20f : 0f);
                            edges.Add(new GraphEdge(u, v, w.ToString(), es, true, curve));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, edges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Phase", "1. Bellman-Ford from q", RenderHelpers.Amber),
                            ("h(0)", snap.H[1].ToString(), snap.ActiveV == 1 ? RenderHelpers.Amber : null),
                            ("h(1)", snap.H[2].ToString(), snap.ActiveV == 2 ? RenderHelpers.Amber : null),
                            ("h(2)", snap.H[3].ToString(), snap.ActiveV == 3 ? RenderHelpers.Amber : null),
                            ("h(3)", snap.H[4].ToString(), snap.ActiveV == 4 ? RenderHelpers.Amber : null),
                            ("Rule", "w'(u,v) = w + h(u) - h(v)", RenderHelpers.Cyan),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "Dummy q"), (RenderHelpers.Amber, "Potential h(v)"), (RenderHelpers.Emerald, "Non-negative w'")]);
            }));
        }

        // Frame 3: Reweight edges (drop q)
        int reweightIdx = steps.Count;
        steps.Add((1200, (canvas, _, _) =>
        {
            DrawStandardTwoPanel(
                canvas,
                "Johnson's Algorithm",
                reweightIdx,
                totalJohnsonSteps,
                "Reweight All Edges (w' >= 0)",
                "Apply w'(u,v) = w(u,v) + h(u) - h(v); remove q. All weights now >= 0.",
                "Reweighted Graph (w' >= 0)",
                "Phase 2: Reweight",
                RenderHelpers.Emerald,
                "Edge Reweighting Table",
                "w' >= 0",
                (c, r) =>
                {
                    var nodes = new List<GraphNode>();
                    for (int i = 1; i < nAll; i++)
                        nodes.Add(new GraphNode(basePos[i].Id, basePos[i].X - 30f, basePos[i].Y, basePos[i].Id, $"h={h[i]}", NodeVisState.Visited));
                    var edges = new List<GraphEdge>();
                    foreach (var e in reweighted)
                    {
                        float curve = (e.U == 2 && e.V == 4) ? 22f : (e.U == 4 && e.V == 2 ? 22f : 0f);
                        edges.Add(new GraphEdge(e.U - 1, e.V - 1, $"{e.WOrig}->{e.WPrime}", EdgeVisState.Path, true, curve));
                    }
                    VisualizerPrimitives.DrawGraph(c, r, nodes, edges, 22f);
                },
                (c, r) =>
                {
                    var rows = reweighted.Select(e =>
                        ($"{e.U - 1}->{e.V - 1}", $"{e.WOrig} + ({h[e.U]}) - ({h[e.V]}) = {e.WPrime}", (SKColor?)RenderHelpers.Emerald)).ToList();
                    rows.Add(("Next", "Run Dijkstra from each u", RenderHelpers.Cyan));
                    VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                },
                [(RenderHelpers.Emerald, "Reweighted w' >= 0"), (RenderHelpers.Cyan, "Dijkstra Ready")]);
        }));

        // Frames 4..5: Dijkstra from s=0 and s=1
        for (int s = 0; s < 2; s++)
        {
            int src = s;
            int stepNumber = hSnapshots.Count + 1 + s;
            steps.Add((1200, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Johnson's Algorithm",
                    stepNumber,
                    totalJohnsonSteps,
                    $"Dijkstra from Source {src}",
                    $"Compute d'({src}, t) on w' >= 0, then restore d = d' - h({src}) + h(t).",
                    $"Dijkstra Run (s = {src})",
                    $"Phase 3: s = {src}",
                    RenderHelpers.Cyan,
                    $"Row {src}: d' -> True d",
                    "Restored",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int i = 1; i < nAll; i++)
                        {
                            int v = i - 1;
                            var st = v == src ? NodeVisState.Active : (dTrue[src][v] < 1_000_000 ? NodeVisState.Path : NodeVisState.Default);
                            nodes.Add(new GraphNode(basePos[i].Id, basePos[i].X - 30f, basePos[i].Y, basePos[i].Id, $"d={FmtInf(dTrue[src][v])}", st));
                        }
                        var edges = new List<GraphEdge>();
                        foreach (var e in reweighted)
                        {
                            float curve = (e.U == 2 && e.V == 4) ? 22f : (e.U == 4 && e.V == 2 ? 22f : 0f);
                            var es = e.U - 1 == src ? EdgeVisState.Active : EdgeVisState.Default;
                            edges.Add(new GraphEdge(e.U - 1, e.V - 1, $"w'={e.WPrime}", es, true, curve));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, edges, 22f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Source", $"s = {src} (h={h[src + 1]})", RenderHelpers.Cyan),
                        };
                        for (int t = 0; t < 4; t++)
                        {
                            string val = dPrime[src][t] >= 1_000_000
                                ? "inf"
                                : $"d'={dPrime[src][t]} => d={dTrue[src][t]}";
                            rows.Add(($"{src}->{t}", val, dTrue[src][t] < 1_000_000 ? RenderHelpers.Emerald : RenderHelpers.TextMuted));
                        }
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Active Source"), (RenderHelpers.Emerald, "Restored d(s,t)")]);
            }));
        }

        // Frame 6: Final All-Pairs Matrix
        int finalJohnsonIdx = steps.Count;
        steps.Add((2600, (canvas, _, _) =>
        {
            DrawStandardTwoPanel(
                canvas,
                "Johnson's Algorithm",
                finalJohnsonIdx,
                totalJohnsonSteps,
                "All-Pairs Shortest Paths Restored",
                "All 4x4 shortest-path distances recovered in O(VE + V^2 log V + VE log V).",
                "Original Graph (True Weights)",
                "Complete",
                RenderHelpers.Emerald,
                "All-Pairs Distance Matrix",
                "4x4 Exact",
                (c, r) =>
                {
                    var nodes = new List<GraphNode>();
                    for (int i = 1; i < nAll; i++)
                        nodes.Add(new GraphNode(basePos[i].Id, basePos[i].X - 30f, basePos[i].Y, basePos[i].Id, $"h={h[i]}", NodeVisState.Path));
                    var edges = new List<GraphEdge>();
                    foreach (var e in reweighted)
                    {
                        float curve = (e.U == 2 && e.V == 4) ? 22f : (e.U == 4 && e.V == 2 ? 22f : 0f);
                        edges.Add(new GraphEdge(e.U - 1, e.V - 1, e.WOrig.ToString(), EdgeVisState.Path, true, curve));
                    }
                    VisualizerPrimitives.DrawGraph(c, r, nodes, edges, 22f);
                },
                (c, r) =>
                {
                    string[] hdrs = ["0", "1", "2", "3"];
                    var cells = new string[4, 4];
                    var fills = new SKColor[4, 4];
                    for (int i = 0; i < 4; i++)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            cells[i, j] = FmtInf(dTrue[i][j]);
                            fills[i, j] = i == j ? RenderHelpers.PanelBorder
                                : dTrue[i][j] < 1_000_000 ? SKColor.Parse("#064E3B") : RenderHelpers.NodeDefault;
                        }
                    }
                    VisualizerPrimitives.DrawMatrixGrid(c, r, hdrs, hdrs, cells, fills);
                },
                [(RenderHelpers.Amber, "Bellman-Ford h(v)"), (RenderHelpers.Cyan, "Dijkstra on w'"), (RenderHelpers.Emerald, "Restored d(u,v)")]);
        }));

        // Fix stepIndex passed inside closures by wrapping
        var fixedSteps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(steps.Count);
        for (int i = 0; i < steps.Count; i++)
        {
            var (delay, draw) = steps[i];
            fixedSteps.Add((delay, draw));
        }
        VisualizerPrimitives.RenderSteps(outputPath, fixedSteps);
    }

    // =========================================================================
    // 2. Best-first search
    // =========================================================================
    private static void GenerateBestFirstSearch(string outputPath)
    {
        var coords = new (string Id, float X, float Y, int H)[]
        {
            ("S", 82, 272, 10),
            ("A", 206, 168, 5),
            ("B", 206, 372, 8),
            ("C", 360, 152, 7),
            ("D", 360, 272, 4),
            ("E", 360, 386, 6),
            ("G", 514, 272, 0),
        };
        var adj = new (int To, int W)[][]
        {
            [(1, 3), (2, 2)],
            [(3, 4), (4, 6)],
            [(4, 2), (5, 3)],
            [(6, 8)],
            [(6, 3)],
            [(6, 4)],
            [],
        };

        var visited = new bool[7];
        var parent = new int[7];
        Array.Fill(parent, -1);
        var pq = new List<(int Node, int H)> { (0, coords[0].H) };
        visited[0] = true;

        var trace = new List<(string Title, string Detail, int? Current, int[] Open, bool[] Visited, int[] Path, int Cost)>();
        trace.Add(("Init Greedy Best-First", "Push S (h=10) into priority queue ordered by h(n).", null, [0], (bool[])visited.Clone(), [], 0));

        while (pq.Count > 0)
        {
            pq.Sort((a, b) => a.H.CompareTo(b.H));
            var (u, hu) = pq[0];
            pq.RemoveAt(0);

            if (u == 6)
            {
                var path = new List<int>();
                int cur = 6;
                int totalW = 0;
                while (cur != -1)
                {
                    path.Add(cur);
                    int p = parent[cur];
                    if (p != -1)
                    {
                        foreach (var (to, w) in adj[p])
                            if (to == cur) { totalW += w; break; }
                    }
                    cur = p;
                }
                path.Reverse();
                trace.Add(("Goal G Reached!", $"Greedy path {string.Join(" -> ", path.Select(x => coords[x].Id))} (cost={totalW}).", 6, pq.Select(x => x.Node).ToArray(), (bool[])visited.Clone(), path.ToArray(), totalW));
                break;
            }

            foreach (var (v, _) in adj[u])
            {
                if (!visited[v])
                {
                    visited[v] = true;
                    parent[v] = u;
                    pq.Add((v, coords[v].H));
                }
            }
            pq.Sort((a, b) => a.H.CompareTo(b.H));
            string openStr = pq.Count == 0 ? "empty" : string.Join(", ", pq.Select(x => $"{coords[x.Node].Id}({x.H})"));
            trace.Add(($"Expand {coords[u].Id} (h={hu})", $"Popped min h={hu}; open queue: [{openStr}].", u, pq.Select(x => x.Node).ToArray(), (bool[])visited.Clone(), [], 0));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < trace.Count; i++)
        {
            var snap = trace[i];
            int idx = i;
            int total = trace.Count;
            int delay = i == trace.Count - 1 ? 2600 : 1100;
            steps.Add((delay, (canvas, _, _) =>
            {
                var openSet = snap.Open.ToHashSet();
                var pathSet = snap.Path.ToHashSet();
                var pathEdges = new HashSet<(int, int)>();
                for (int k = 0; k + 1 < snap.Path.Length; k++)
                    pathEdges.Add((snap.Path[k], snap.Path[k + 1]));

                DrawStandardTwoPanel(
                    canvas,
                    "Best-first search",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Heuristic Graph f(n) = h(n)",
                    snap.Path.Length > 0 ? $"Cost = {snap.Cost}" : $"Open: {snap.Open.Length}",
                    snap.Path.Length > 0 ? RenderHelpers.Emerald : RenderHelpers.Amber,
                    "Priority Queue (min h)",
                    "Greedy GBFS",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int n = 0; n < coords.Length; n++)
                        {
                            var st = pathSet.Contains(n) ? NodeVisState.Path
                                : snap.Current == n ? NodeVisState.Active
                                : openSet.Contains(n) ? NodeVisState.Queued
                                : snap.Visited[n] ? NodeVisState.Visited
                                : NodeVisState.Default;
                            nodes.Add(new GraphNode(coords[n].Id, coords[n].X, coords[n].Y, coords[n].Id, $"h={coords[n].H}", st));
                        }
                        var edges = new List<GraphEdge>();
                        for (int u = 0; u < adj.Length; u++)
                        {
                            foreach (var (v, w) in adj[u])
                            {
                                var es = pathEdges.Contains((u, v)) ? EdgeVisState.Path
                                    : snap.Current == u ? EdgeVisState.Active
                                    : EdgeVisState.Default;
                                edges.Add(new GraphEdge(u, v, $"w={w}", es));
                            }
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, edges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Rule", "Expand min h(n)", RenderHelpers.Cyan),
                            ("Current", snap.Current.HasValue ? $"{coords[snap.Current.Value].Id} (h={coords[snap.Current.Value].H})" : "-", RenderHelpers.Amber),
                        };
                        for (int q = 0; q < snap.Open.Length && q < 5; q++)
                        {
                            int node = snap.Open[q];
                            rows.Add(($"PQ[{q}]", $"{coords[node].Id} : h={coords[node].H}", q == 0 ? RenderHelpers.Cyan : RenderHelpers.TextPrimary));
                        }
                        if (snap.Path.Length > 0)
                            rows.Add(("Result", string.Join("->", snap.Path.Select(x => coords[x].Id)), RenderHelpers.Emerald));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "Expanded"), (RenderHelpers.Amber, "In Queue"), (RenderHelpers.Emerald, "Visited / Path")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 3. Bidirectional search
    // =========================================================================
    private static void GenerateBidirectionalSearch(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 76, 268),
            ("1", 174, 162),
            ("2", 174, 374),
            ("3", 296, 162),
            ("4", 296, 374),
            ("5", 418, 268),
            ("6", 518, 168),
            ("T", 518, 368),
        };
        int[][] adj =
        [
            [1, 2],
            [0, 3],
            [0, 4],
            [1, 5],
            [2, 5],
            [3, 4, 6, 7],
            [5, 7],
            [5, 6]
        ];

        var distF = new int[8];
        var distB = new int[8];
        var parF = new int[8];
        var parB = new int[8];
        Array.Fill(distF, -1);
        Array.Fill(distB, -1);
        Array.Fill(parF, -1);
        Array.Fill(parB, -1);

        var qF = new Queue<int>();
        var qB = new Queue<int>();
        distF[0] = 0;
        distB[7] = 0;
        qF.Enqueue(0);
        qB.Enqueue(7);

        var framesData = new List<(string Title, string Detail, int[] DF, int[] DB, int[] QF, int[] QB, int? Meet, int[] Path)>();
        framesData.Add(("Init Two Frontiers", "Start forward BFS at S (dF=0) and backward BFS at T (dB=0).", (int[])distF.Clone(), (int[])distB.Clone(), qF.ToArray(), qB.ToArray(), null, []));

        int? meetNode = null;
        bool forwardTurn = true;
        while (qF.Count > 0 && qB.Count > 0 && meetNode is null)
        {
            if (forwardTurn)
            {
                int count = qF.Count;
                for (int c = 0; c < count; c++)
                {
                    int u = qF.Dequeue();
                    foreach (int v in adj[u])
                    {
                        if (distF[v] == -1)
                        {
                            distF[v] = distF[u] + 1;
                            parF[v] = u;
                            qF.Enqueue(v);
                            if (distB[v] != -1)
                            {
                                meetNode = v;
                                break;
                            }
                        }
                    }
                    if (meetNode is not null) break;
                }
                framesData.Add((
                    meetNode is null ? "Forward BFS Layer" : $"Frontiers Meet at Node {coords[meetNode.Value].Id}!",
                    meetNode is null ? $"Expanded forward layer; frontier: [{string.Join(",", qF.Select(x => coords[x].Id))}]." : $"Forward reached {coords[meetNode.Value].Id} already visited by Backward.",
                    (int[])distF.Clone(), (int[])distB.Clone(), qF.ToArray(), qB.ToArray(), meetNode, []));
            }
            else
            {
                int count = qB.Count;
                for (int c = 0; c < count; c++)
                {
                    int u = qB.Dequeue();
                    foreach (int v in adj[u])
                    {
                        if (distB[v] == -1)
                        {
                            distB[v] = distB[u] + 1;
                            parB[v] = u;
                            qB.Enqueue(v);
                            if (distF[v] != -1)
                            {
                                meetNode = v;
                                break;
                            }
                        }
                    }
                    if (meetNode is not null) break;
                }
                framesData.Add((
                    meetNode is null ? "Backward BFS Layer" : $"Frontiers Meet at Node {coords[meetNode.Value].Id}!",
                    meetNode is null ? $"Expanded backward layer; frontier: [{string.Join(",", qB.Select(x => coords[x].Id))}]." : $"Backward reached {coords[meetNode.Value].Id} already visited by Forward.",
                    (int[])distF.Clone(), (int[])distB.Clone(), qF.ToArray(), qB.ToArray(), meetNode, []));
            }
            forwardTurn = !forwardTurn;
        }

        if (meetNode is int m)
        {
            var left = new List<int>();
            for (int cur = m; cur != -1; cur = parF[cur]) left.Add(cur);
            left.Reverse();
            var right = new List<int>();
            for (int cur = parB[m]; cur != -1; cur = parB[cur]) right.Add(cur);
            left.AddRange(right);
            framesData.Add((
                "Join Shortest Path",
                $"Path {string.Join(" -> ", left.Select(x => coords[x].Id))} (hops = {left.Count - 1}) in O(b^(d/2)).",
                (int[])distF.Clone(), (int[])distB.Clone(), [], [], m, left.ToArray()));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < framesData.Count; i++)
        {
            var snap = framesData[i];
            int idx = i;
            int total = framesData.Count;
            int delay = i == framesData.Count - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                var pathSet = snap.Path.ToHashSet();
                var pathEdges = new HashSet<(int, int)>();
                for (int k = 0; k + 1 < snap.Path.Length; k++)
                {
                    pathEdges.Add((snap.Path[k], snap.Path[k + 1]));
                    pathEdges.Add((snap.Path[k + 1], snap.Path[k]));
                }

                DrawStandardTwoPanel(
                    canvas,
                    "Bidirectional search",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Meet-in-the-Middle Search Graph",
                    snap.Meet.HasValue ? $"Meet: {coords[snap.Meet.Value].Id}" : "Expanding",
                    snap.Meet.HasValue ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "Dual Frontier State",
                    "O(b^(d/2))",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int n = 0; n < coords.Length; n++)
                        {
                            var st = pathSet.Contains(n) ? NodeVisState.Path
                                : snap.Meet == n ? NodeVisState.Highlight
                                : snap.DF[n] >= 0 ? NodeVisState.Active
                                : snap.DB[n] >= 0 ? NodeVisState.Queued
                                : NodeVisState.Default;
                            string sub = snap.DF[n] >= 0 && snap.DB[n] >= 0
                                ? $"F{snap.DF[n]}/B{snap.DB[n]}"
                                : snap.DF[n] >= 0 ? $"dF={snap.DF[n]}"
                                : snap.DB[n] >= 0 ? $"dB={snap.DB[n]}" : "unseen";
                            nodes.Add(new GraphNode(coords[n].Id, coords[n].X, coords[n].Y, coords[n].Id, sub, st));
                        }
                        var edges = new List<GraphEdge>();
                        for (int u = 0; u < adj.Length; u++)
                            foreach (int v in adj[u])
                                if (u < v)
                                    edges.Add(new GraphEdge(u, v, null, pathEdges.Contains((u, v)) ? EdgeVisState.Path : EdgeVisState.Default, false));
                        VisualizerPrimitives.DrawGraph(c, r, nodes, edges, 20f);
                    },
                    (c, r) =>
                    {
                        string fList = snap.QF.Length == 0 ? "-" : string.Join(", ", snap.QF.Select(x => coords[x].Id));
                        string bList = snap.QB.Length == 0 ? "-" : string.Join(", ", snap.QB.Select(x => coords[x].Id));
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Forward Q", fList, RenderHelpers.Cyan),
                            ("Backward Q", bList, RenderHelpers.Amber),
                            ("Visited F", snap.DF.Count(x => x >= 0).ToString(), RenderHelpers.Cyan),
                            ("Visited B", snap.DB.Count(x => x >= 0).ToString(), RenderHelpers.Amber),
                            ("Meet Node", snap.Meet.HasValue ? coords[snap.Meet.Value].Id : "none", snap.Meet.HasValue ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                            ("Path", snap.Path.Length > 0 ? string.Join("->", snap.Path.Select(x => coords[x].Id)) : "searching...", RenderHelpers.Emerald),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Forward Search"), (RenderHelpers.Amber, "Backward Search"), (VisualizerPrimitives.Violet, "Meet Vertex"), (RenderHelpers.Emerald, "Joined Path")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 4. Lee algorithm
    // =========================================================================
    private static void GenerateLeeAlgorithm(string outputPath)
    {
        const int R = 6, C = 8;
        int[,] walls =
        {
            {0,0,1,0,0,0,0,0},
            {0,0,1,0,1,1,0,0},
            {0,0,0,0,1,0,0,0},
            {0,1,1,0,1,0,1,0},
            {0,0,0,0,0,0,1,0},
            {0,0,1,0,0,0,0,0},
        };
        var start = (R: 1, C: 0);
        var target = (R: 4, C: 7);

        var dist = new int[R, C];
        for (int r = 0; r < R; r++)
            for (int c = 0; c < C; c++)
                dist[r, c] = -1;

        dist[start.R, start.C] = 0;
        var frontier = new List<(int R, int C)> { start };
        var snapshots = new List<(string Title, string Detail, int[,] Dist, HashSet<(int, int)> Path, int Wave)>();
        snapshots.Add(("Init Wave at S", "Label start cell S = 0; walls are blocked (#).", (int[,])dist.Clone(), [], 0));

        int[] dr = [-1, 1, 0, 0];
        int[] dc = [0, 0, -1, 1];
        bool reached = false;
        int wave = 0;

        while (frontier.Count > 0 && !reached)
        {
            wave++;
            var next = new List<(int R, int C)>();
            foreach (var (r, c) in frontier)
            {
                for (int k = 0; k < 4; k++)
                {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < R && nc >= 0 && nc < C && walls[nr, nc] == 0 && dist[nr, nc] == -1)
                    {
                        dist[nr, nc] = wave;
                        next.Add((nr, nc));
                        if (nr == target.R && nc == target.C) reached = true;
                    }
                }
            }
            frontier = next;
            if (wave <= 4 || wave % 2 == 0 || reached)
            {
                snapshots.Add((
                    reached ? $"Wave {wave} Reaches T!" : $"Wave Expansion d = {wave}",
                    reached ? $"Target T reached at distance {wave}. Ready for backtrace." : $"Labeled {next.Count} orthogonal cells at distance {wave}.",
                    (int[,])dist.Clone(), [], wave));
            }
        }

        // Backtrace from T to S
        var pathCells = new HashSet<(int, int)>();
        var cur = target;
        pathCells.Add(cur);
        while (cur != start)
        {
            int curD = dist[cur.R, cur.C];
            for (int k = 0; k < 4; k++)
            {
                int nr = cur.R + dr[k], nc = cur.C + dc[k];
                if (nr >= 0 && nr < R && nc >= 0 && nc < C && dist[nr, nc] == curD - 1)
                {
                    cur = (nr, nc);
                    pathCells.Add(cur);
                    break;
                }
            }
        }
        snapshots.Add((
            "Backtrace Shortest Wire",
            $"Trace d = {dist[target.R, target.C]} down to 0 from T to S ({pathCells.Count} cells).",
            (int[,])dist.Clone(), pathCells, dist[target.R, target.C]));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < snapshots.Count; i++)
        {
            var snap = snapshots[i];
            int idx = i;
            int total = snapshots.Count;
            int delay = i == snapshots.Count - 1 ? 2600 : 850;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Lee algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "6x8 Maze Routing Grid",
                    snap.Path.Count > 0 ? $"Len = {snap.Wave}" : $"Wave d={snap.Wave}",
                    snap.Path.Count > 0 ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "Lee Phase Status",
                    "BFS Grid",
                    (c, r) =>
                    {
                        var colors = new SKColor[R, C];
                        var labels = new string?[R, C];
                        for (int rr = 0; rr < R; rr++)
                        {
                            for (int cc = 0; cc < C; cc++)
                            {
                                if (walls[rr, cc] == 1)
                                {
                                    colors[rr, cc] = SKColor.Parse("#0F172A");
                                    labels[rr, cc] = "#";
                                }
                                else if (snap.Path.Contains((rr, cc)))
                                {
                                    colors[rr, cc] = RenderHelpers.Emerald;
                                    labels[rr, cc] = (rr, cc) == start ? "S" : (rr, cc) == target ? "T" : snap.Dist[rr, cc].ToString();
                                }
                                else if ((rr, cc) == start)
                                {
                                    colors[rr, cc] = RenderHelpers.Cyan;
                                    labels[rr, cc] = "S0";
                                }
                                else if ((rr, cc) == target)
                                {
                                    colors[rr, cc] = snap.Dist[rr, cc] >= 0 ? RenderHelpers.Emerald : RenderHelpers.Rose;
                                    labels[rr, cc] = snap.Dist[rr, cc] >= 0 ? $"T{snap.Dist[rr, cc]}" : "T";
                                }
                                else if (snap.Dist[rr, cc] == snap.Wave && snap.Wave > 0)
                                {
                                    colors[rr, cc] = RenderHelpers.Amber;
                                    labels[rr, cc] = snap.Dist[rr, cc].ToString();
                                }
                                else if (snap.Dist[rr, cc] >= 0)
                                {
                                    colors[rr, cc] = SKColor.Parse("#164E63");
                                    labels[rr, cc] = snap.Dist[rr, cc].ToString();
                                }
                                else
                                {
                                    colors[rr, cc] = RenderHelpers.NodeDefault;
                                    labels[rr, cc] = "";
                                }
                            }
                        }
                        var gridRect = new SKRect(r.Left + 18, r.Top + 42, r.Right - 18, r.Bottom - 16);
                        VisualizerPrimitives.DrawPixelGrid(c, gridRect, R, C, colors, labels);
                    },
                    (c, r) =>
                    {
                        int visitedCount = 0;
                        for (int rr = 0; rr < R; rr++)
                            for (int cc = 0; cc < C; cc++)
                                if (snap.Dist[rr, cc] >= 0) visitedCount++;
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Phase", snap.Path.Count > 0 ? "2. Backtrace" : "1. Wave Expansion", RenderHelpers.Cyan),
                            ("Wave d", snap.Wave.ToString(), RenderHelpers.Amber),
                            ("Cells Labeled", $"{visitedCount} / {R * C}", null),
                            ("Start S", $"({start.R}, {start.C})", RenderHelpers.Cyan),
                            ("Target T", $"({target.R}, {target.C})", RenderHelpers.Emerald),
                            ("Opt Path", snap.Path.Count > 0 ? $"{snap.Wave} steps" : "pending", RenderHelpers.Emerald),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Source S / Wave"), (RenderHelpers.Amber, "Current Wave"), (RenderHelpers.Rose, "Target T"), (RenderHelpers.Emerald, "Backtraced Wire")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 5. Pathfinding (Dijkstra vs A* heuristic search)
    // =========================================================================
    private static void GeneratePathfinding(string outputPath)
    {
        const int R = 6, C = 8;
        int[,] walls =
        {
            {0,0,0,0,0,0,0,0},
            {0,0,1,1,1,0,0,0},
            {0,0,0,0,1,0,0,0},
            {0,0,0,0,1,0,0,0},
            {0,0,1,0,0,0,0,0},
            {0,0,0,0,0,0,0,0},
        };
        var s = (R: 2, C: 1);
        var g = (R: 2, C: 6);
        int Heuristic(int r, int c) => Math.Abs(r - g.R) + Math.Abs(c - g.C);

        // Run A* step by step
        var gScore = new int[R, C];
        for (int r = 0; r < R; r++) for (int c = 0; c < C; c++) gScore[r, c] = 1_000_000;
        gScore[s.R, s.C] = 0;
        var parent = new (int R, int C)?[R, C];
        var closed = new bool[R, C];
        var open = new List<(int R, int C, int F)> { (s.R, s.C, Heuristic(s.R, s.C)) };

        var frames = new List<(string Title, string Detail, bool[,] Closed, HashSet<(int, int)> OpenSet, (int R, int C)? Cur, HashSet<(int, int)> Path, int ExpandedCount)>();
        frames.Add(("Initialize A* Pathfinding", $"Start (2,1) -> Goal (2,6) with Manhattan h(n)={Heuristic(s.R, s.C)}.", (bool[,])closed.Clone(), [s], null, [], 0));

        int[] dr = [-1, 1, 0, 0];
        int[] dc = [0, 0, -1, 1];
        int expanded = 0;

        while (open.Count > 0)
        {
            open.Sort((a, b) => a.F != b.F ? a.F.CompareTo(b.F) : Heuristic(a.R, a.C).CompareTo(Heuristic(b.R, b.C)));
            var cur = open[0];
            open.RemoveAt(0);
            if (closed[cur.R, cur.C]) continue;
            closed[cur.R, cur.C] = true;
            expanded++;

            if ((cur.R, cur.C) == g)
            {
                var path = new HashSet<(int, int)>();
                (int R, int C)? p = g;
                while (p.HasValue)
                {
                    path.Add(p.Value);
                    p = parent[p.Value.R, p.Value.C];
                }
                frames.Add(("Optimal Path Found!", $"A* reached Goal in {gScore[g.R, g.C]} steps, expanding only {expanded} cells.", (bool[,])closed.Clone(), open.Select(x => (x.R, x.C)).ToHashSet(), (cur.R, cur.C), path, expanded));
                break;
            }

            for (int k = 0; k < 4; k++)
            {
                int nr = cur.R + dr[k], nc = cur.C + dc[k];
                if (nr >= 0 && nr < R && nc >= 0 && nc < C && walls[nr, nc] == 0 && !closed[nr, nc])
                {
                    int ng = gScore[cur.R, cur.C] + 1;
                    if (ng < gScore[nr, nc])
                    {
                        gScore[nr, nc] = ng;
                        parent[nr, nc] = (cur.R, cur.C);
                        open.Add((nr, nc, ng + Heuristic(nr, nc)));
                    }
                }
            }

            if (expanded % 2 == 1 || open.Any(x => (x.R, x.C) == g))
            {
                frames.Add(($"Expand ({cur.R},{cur.C}) f={cur.F}", $"g={gScore[cur.R, cur.C]}, h={Heuristic(cur.R, cur.C)} -> open={open.Count}, closed={expanded}.", (bool[,])closed.Clone(), open.Select(x => (x.R, x.C)).ToHashSet(), (cur.R, cur.C), [], expanded));
            }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 950;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Pathfinding",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "A* Grid Search (f = g + h)",
                    $"Expanded: {snap.ExpandedCount}",
                    RenderHelpers.Cyan,
                    "Frontier Metrics",
                    "f(n) = g(n) + h(n)",
                    (c, r) =>
                    {
                        var colors = new SKColor[R, C];
                        var labels = new string?[R, C];
                        for (int rr = 0; rr < R; rr++)
                        {
                            for (int cc = 0; cc < C; cc++)
                            {
                                if (walls[rr, cc] == 1)
                                {
                                    colors[rr, cc] = SKColor.Parse("#0F172A");
                                    labels[rr, cc] = "X";
                                }
                                else if (snap.Path.Contains((rr, cc)))
                                {
                                    colors[rr, cc] = RenderHelpers.Emerald;
                                    labels[rr, cc] = (rr, cc) == s ? "S" : (rr, cc) == g ? "G" : "*";
                                }
                                else if ((rr, cc) == s)
                                {
                                    colors[rr, cc] = RenderHelpers.Cyan;
                                    labels[rr, cc] = "S";
                                }
                                else if ((rr, cc) == g)
                                {
                                    colors[rr, cc] = RenderHelpers.Rose;
                                    labels[rr, cc] = "G";
                                }
                                else if (snap.Cur.HasValue && snap.Cur.Value == (rr, cc))
                                {
                                    colors[rr, cc] = RenderHelpers.Cyan;
                                    labels[rr, cc] = "cur";
                                }
                                else if (snap.OpenSet.Contains((rr, cc)))
                                {
                                    colors[rr, cc] = RenderHelpers.Amber;
                                    labels[rr, cc] = $"h{Heuristic(rr, cc)}";
                                }
                                else if (snap.Closed[rr, cc])
                                {
                                    colors[rr, cc] = SKColor.Parse("#164E63");
                                    labels[rr, cc] = ".";
                                }
                                else
                                {
                                    colors[rr, cc] = RenderHelpers.NodeDefault;
                                }
                            }
                        }
                        var gridRect = new SKRect(r.Left + 18, r.Top + 42, r.Right - 18, r.Bottom - 16);
                        VisualizerPrimitives.DrawPixelGrid(c, gridRect, R, C, colors, labels);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Algorithm", "A* (Admissible h)", RenderHelpers.Cyan),
                            ("Heuristic", "Manhattan |dr|+|dc|", null),
                            ("Expanded", snap.ExpandedCount.ToString(), RenderHelpers.Amber),
                            ("Open Set", snap.OpenSet.Count.ToString(), RenderHelpers.Amber),
                            ("Status", snap.Path.Count > 0 ? $"Goal! Cost={snap.Path.Count - 1}" : "Guided search", snap.Path.Count > 0 ? RenderHelpers.Emerald : RenderHelpers.TextPrimary),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 32f);
                    },
                    [(RenderHelpers.Cyan, "Start / Current"), (RenderHelpers.Amber, "Open Frontier"), (RenderHelpers.Rose, "Goal G"), (RenderHelpers.Emerald, "Optimal Path")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 6. Shortest path problem (DAG Topological Relaxation)
    // =========================================================================
    private static void GenerateShortestPathProblem(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 82, 268),
            ("A", 202, 168),
            ("B", 202, 368),
            ("C", 348, 168),
            ("D", 348, 368),
            ("T", 502, 268),
        };
        var edges = new (int U, int V, int W)[]
        {
            (0, 1, 5),
            (0, 2, 2),
            (2, 1, 1),
            (1, 3, 4),
            (2, 4, 6),
            (1, 4, 2),
            (3, 5, 3),
            (4, 5, 4),
        };
        int[] topoOrder = [0, 2, 1, 4, 3, 5];

        var dist = new int[6];
        var pred = new int[6];
        Array.Fill(dist, 1_000_000);
        Array.Fill(pred, -1);
        dist[0] = 0;

        var trace = new List<(string Title, string Detail, int[] Dist, int[] Pred, int? ActiveU, int? ActiveEdgeIdx, bool Relaxed, bool Done)>();
        trace.Add(("Initialize DAG Distances", "Set dist[S]=0, others=inf. Topological order: S, B, A, D, C, T.", (int[])dist.Clone(), (int[])pred.Clone(), 0, null, false, false));

        foreach (int u in topoOrder)
        {
            for (int ei = 0; ei < edges.Length; ei++)
            {
                var (eu, ev, w) = edges[ei];
                if (eu != u) continue;
                int alt = dist[u] + w;
                bool rel = alt < dist[ev];
                if (rel)
                {
                    dist[ev] = alt;
                    pred[ev] = u;
                }
                trace.Add((
                    rel ? $"Relax {coords[u].Id}->{coords[ev].Id} (w={w})" : $"Check {coords[u].Id}->{coords[ev].Id} (w={w})",
                    rel ? $"dist[{coords[ev].Id}] updated to {alt} via {coords[u].Id}." : $"{alt} >= {FmtInf(dist[ev])}; keep dist[{coords[ev].Id}]={FmtInf(dist[ev])}.",
                    (int[])dist.Clone(), (int[])pred.Clone(), u, ei, rel, false));
            }
        }
        trace.Add(("Shortest-Path Tree Complete", "All vertices settled in O(V + E) topological order. dist[T] = 9.", (int[])dist.Clone(), (int[])pred.Clone(), null, null, false, true));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < trace.Count; i++)
        {
            var snap = trace[i];
            int idx = i;
            int total = trace.Count;
            int delay = i == trace.Count - 1 ? 2600 : 950;
            steps.Add((delay, (canvas, _, _) =>
            {
                var treeEdges = new HashSet<(int, int)>();
                for (int v = 0; v < 6; v++)
                    if (snap.Pred[v] != -1) treeEdges.Add((snap.Pred[v], v));

                DrawStandardTwoPanel(
                    canvas,
                    "Shortest path problem",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "DAG Topological Edge Relaxation",
                    snap.Done ? "dist[T] = 9" : "O(V + E)",
                    snap.Done ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "Distance & Predecessor Table",
                    "dist[] / pred[]",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int n = 0; n < 6; n++)
                        {
                            var st = snap.Done ? NodeVisState.Path
                                : snap.ActiveU == n ? NodeVisState.Active
                                : snap.Dist[n] < 1_000_000 ? NodeVisState.Visited
                                : NodeVisState.Default;
                            nodes.Add(new GraphNode(coords[n].Id, coords[n].X, coords[n].Y, coords[n].Id, $"d={FmtInf(snap.Dist[n])}", st));
                        }
                        var gEdges = new List<GraphEdge>();
                        for (int ei = 0; ei < edges.Length; ei++)
                        {
                            var (u, v, w) = edges[ei];
                            var es = snap.ActiveEdgeIdx == ei
                                ? (snap.Relaxed ? EdgeVisState.Relaxed : EdgeVisState.Rejected)
                                : treeEdges.Contains((u, v)) ? EdgeVisState.Path
                                : EdgeVisState.Default;
                            gEdges.Add(new GraphEdge(u, v, w.ToString(), es));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Order", "S, B, A, D, C, T", RenderHelpers.Cyan),
                        };
                        for (int v = 0; v < 6; v++)
                        {
                            string pStr = snap.Pred[v] == -1 ? "-" : coords[snap.Pred[v]].Id;
                            rows.Add(($"Node {coords[v].Id}", $"dist={FmtInf(snap.Dist[v])}, pred={pStr}", snap.Dist[v] < 1_000_000 ? RenderHelpers.Emerald : RenderHelpers.TextMuted));
                        }
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Active u"), (RenderHelpers.Amber, "Relaxed Edge"), (RenderHelpers.Rose, "Not Improved"), (RenderHelpers.Emerald, "Shortest-Path Tree")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 7. Strongly connected component
    // =========================================================================
    private static void GenerateStronglyConnectedComponent(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("0", 104, 176),
            ("1", 214, 134),
            ("2", 162, 290),
            ("3", 336, 176),
            ("4", 336, 326),
            ("5", 488, 176),
            ("6", 488, 326),
        };
        var edges = new (int U, int V)[]
        {
            (0, 1), (1, 2), (2, 0),
            (1, 3), (2, 4),
            (3, 4), (4, 3),
            (3, 5), (4, 6), (5, 6),
        };

        // SCC partition steps -> condensation DAG
        int[][] sccs = [[0, 1, 2], [3, 4], [5], [6]];
        var stepsData = new (string Title, string Detail, int HighlightScc, bool ShowCondensation)[]
        {
            ("Original Directed Graph G", "7 vertices with cycles: {0,1,2} and {3,4} plus singletons {5}, {6}.", -1, false),
            ("Identify Cycle SCC C0 = {0,1,2}", "0 -> 1 -> 2 -> 0: every pair in C0 is mutually reachable.", 0, false),
            ("Identify Cycle SCC C1 = {3,4}", "3 <-> 4: mutually reachable; bridges C0->C1 are one-way.", 1, false),
            ("Identify Singleton SCCs C2={5}, C3={6}", "Edge 5 -> 6 has no return path, so {5} and {6} are separate SCCs.", 2, false),
            ("Contract SCCs into Super-Vertices", "Collapse each equivalence class C_i into a single DAG vertex.", 3, false),
            ("Condensation Graph G^SCC (DAG)", "Resulting condensation graph C0 -> C1 -> C2 -> C3 is always acyclic.", 3, true),
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < stepsData.Length; i++)
        {
            var snap = stepsData[i];
            int idx = i;
            int total = stepsData.Length;
            int delay = i == stepsData.Length - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Strongly connected component",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    snap.ShowCondensation ? "Condensation DAG G^SCC" : "Directed Graph G",
                    snap.ShowCondensation ? "Acyclic DAG" : "4 SCCs",
                    snap.ShowCondensation ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "SCC Decomposition",
                    "Equivalence Classes",
                    (c, r) =>
                    {
                        if (snap.ShowCondensation)
                        {
                            var cNodes = new GraphNode[]
                            {
                                new("C0", 112, 268, "C0", "{0,1,2}", NodeVisState.Path),
                                new("C1", 252, 268, "C1", "{3,4}", NodeVisState.Active),
                                new("C2", 392, 200, "C2", "{5}", NodeVisState.Visited),
                                new("C3", 498, 324, "C3", "{6}", NodeVisState.Highlight),
                            };
                            var cEdges = new GraphEdge[]
                            {
                                new(0, 1, "cross", EdgeVisState.Path),
                                new(1, 2, "cross", EdgeVisState.Path),
                                new(1, 3, "cross", EdgeVisState.Path),
                                new(2, 3, "cross", EdgeVisState.Path),
                            };
                            VisualizerPrimitives.DrawGraph(c, r, cNodes, cEdges, 26f);
                        }
                        else
                        {
                            var nodes = new List<GraphNode>();
                            for (int n = 0; n < coords.Length; n++)
                            {
                                int sccId = Array.FindIndex(sccs, s => s.Contains(n));
                                var st = sccId <= snap.HighlightScc
                                    ? (sccId == 0 ? NodeVisState.Path : sccId == 1 ? NodeVisState.Active : sccId == 2 ? NodeVisState.Queued : NodeVisState.Highlight)
                                    : NodeVisState.Default;
                                nodes.Add(new GraphNode(coords[n].Id, coords[n].X, coords[n].Y, coords[n].Id, sccId <= snap.HighlightScc ? $"C{sccId}" : null, st));
                            }
                            var gEdges = edges.Select(e =>
                            {
                                int s1 = Array.FindIndex(sccs, s => s.Contains(e.U));
                                int s2 = Array.FindIndex(sccs, s => s.Contains(e.V));
                                bool intra = s1 == s2 && s1 <= snap.HighlightScc;
                                float curve = (e.U == 3 && e.V == 4) || (e.U == 4 && e.V == 3) ? 16f : 0f;
                                return new GraphEdge(e.U, e.V, null, intra ? EdgeVisState.Path : EdgeVisState.Default, true, curve);
                            }).ToArray();
                            VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 20f);
                        }
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("C0", "{0, 1, 2} (3-cycle)", snap.HighlightScc >= 0 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                            ("C1", "{3, 4} (2-cycle)", snap.HighlightScc >= 1 ? RenderHelpers.Cyan : RenderHelpers.TextMuted),
                            ("C2", "{5} (singleton)", snap.HighlightScc >= 2 ? RenderHelpers.Amber : RenderHelpers.TextMuted),
                            ("C3", "{6} (singleton)", snap.HighlightScc >= 3 ? VisualizerPrimitives.Violet : RenderHelpers.TextMuted),
                            ("Property", "G^SCC has zero cycles", RenderHelpers.Emerald),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 32f);
                    },
                    [(RenderHelpers.Emerald, "SCC C0"), (RenderHelpers.Cyan, "SCC C1"), (RenderHelpers.Amber, "SCC C2"), (VisualizerPrimitives.Violet, "SCC C3")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 8. Tarjan's strongly connected components algorithm
    // =========================================================================
    private static void GenerateTarjanScc(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("0", 110, 260),
            ("1", 238, 160),
            ("2", 238, 360),
            ("3", 386, 160),
            ("4", 386, 360),
            ("5", 506, 260),
        };
        int[][] adj =
        [
            [1],
            [2, 3],
            [0],
            [4],
            [3, 5],
            []
        ];

        int n = 6, timer = 0;
        var disc = new int[n];
        var low = new int[n];
        var onStack = new bool[n];
        Array.Fill(disc, -1);
        var stk = new List<int>();
        var sccs = new List<int[]>();
        var assigned = new int[n];
        Array.Fill(assigned, -1);

        var trace = new List<(string Title, string Detail, int[] Disc, int[] Low, int[] Stack, int[] Assigned, int? Active, (int U, int V)? Edge, EdgeVisState EState)>();
        trace.Add(("Init Tarjan DFS", "Set disc[] = -1, empty stack S. Start DFS at vertex 0.", (int[])disc.Clone(), (int[])low.Clone(), [], (int[])assigned.Clone(), null, null, EdgeVisState.Default));

        void Dfs(int u)
        {
            disc[u] = low[u] = timer++;
            stk.Add(u);
            onStack[u] = true;
            trace.Add(($"Visit {u} (disc={disc[u]})", $"Push {u} onto active stack S: [{string.Join(",", stk)}].", (int[])disc.Clone(), (int[])low.Clone(), stk.ToArray(), (int[])assigned.Clone(), u, null, EdgeVisState.Default));

            foreach (int v in adj[u])
            {
                if (disc[v] == -1)
                {
                    trace.Add(($"Tree Edge {u} -> {v}", $"Recurse into unvisited neighbor {v}.", (int[])disc.Clone(), (int[])low.Clone(), stk.ToArray(), (int[])assigned.Clone(), u, (u, v), EdgeVisState.Active));
                    Dfs(v);
                    low[u] = Math.Min(low[u], low[v]);
                }
                else if (onStack[v])
                {
                    low[u] = Math.Min(low[u], disc[v]);
                    trace.Add(($"Back-Edge {u} -> {v}", $"{v} is on stack! Update low[{u}] = min(low[{u}], disc[{v}]) = {low[u]}.", (int[])disc.Clone(), (int[])low.Clone(), stk.ToArray(), (int[])assigned.Clone(), u, (u, v), EdgeVisState.Relaxed));
                }
            }

            if (low[u] == disc[u])
            {
                var comp = new List<int>();
                int sccId = sccs.Count;
                while (true)
                {
                    int w = stk[^1];
                    stk.RemoveAt(stk.Count - 1);
                    onStack[w] = false;
                    assigned[w] = sccId;
                    comp.Add(w);
                    if (w == u) break;
                }
                sccs.Add(comp.ToArray());
                trace.Add(($"Pop SCC #{sccId} at Root {u}", $"low[{u}] == disc[{u}]: pop {{{string.Join(",", comp)}}} from S.", (int[])disc.Clone(), (int[])low.Clone(), stk.ToArray(), (int[])assigned.Clone(), u, null, EdgeVisState.Path));
            }
        }

        for (int i = 0; i < n; i++)
            if (disc[i] == -1) Dfs(i);

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < trace.Count; i++)
        {
            var snap = trace[i];
            int idx = i;
            int total = trace.Count;
            int delay = i == trace.Count - 1 ? 2600 : 900;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Tarjan's strongly connected components algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Single-Pass DFS (disc / low)",
                    $"Stack: [{string.Join(",", snap.Stack)}]",
                    RenderHelpers.Amber,
                    "disc[] / low[] / SCC",
                    "O(V + E)",
                    (c, r) =>
                    {
                        var stkSet = snap.Stack.ToHashSet();
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < n; u++)
                        {
                            var st = snap.Assigned[u] >= 0 ? NodeVisState.Path
                                : snap.Active == u ? NodeVisState.Active
                                : stkSet.Contains(u) ? NodeVisState.Queued
                                : NodeVisState.Default;
                            string sub = snap.Disc[u] >= 0 ? $"d={snap.Disc[u]},l={snap.Low[u]}" : "unseen";
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, sub, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        for (int u = 0; u < n; u++)
                            foreach (int v in adj[u])
                            {
                                var es = snap.Edge == (u, v) ? snap.EState
                                    : (snap.Assigned[u] >= 0 && snap.Assigned[u] == snap.Assigned[v]) ? EdgeVisState.Path
                                    : EdgeVisState.Default;
                                float curve = (u == 3 && v == 4) || (u == 4 && v == 3) ? 18f : 0f;
                                gEdges.Add(new GraphEdge(u, v, null, es, true, curve));
                            }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Active Stack", snap.Stack.Length == 0 ? "(empty)" : string.Join(" -> ", snap.Stack), RenderHelpers.Amber),
                        };
                        for (int u = 0; u < n; u++)
                        {
                            string sccTag = snap.Assigned[u] >= 0 ? $"SCC#{snap.Assigned[u]}" : "-";
                            string val = snap.Disc[u] >= 0 ? $"d={snap.Disc[u]}  l={snap.Low[u]}  {sccTag}" : "unvisited";
                            rows.Add(($"v={u}", val, snap.Assigned[u] >= 0 ? RenderHelpers.Emerald : null));
                        }
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "Active DFS u"), (RenderHelpers.Amber, "On Stack S"), (RenderHelpers.Emerald, "Popped SCC")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 9. Kosaraju's algorithm
    // =========================================================================
    private static void GenerateKosarajuScc(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("0", 110, 260),
            ("1", 238, 160),
            ("2", 238, 360),
            ("3", 386, 160),
            ("4", 386, 360),
            ("5", 506, 260),
        };
        int[][] adj = [[1], [2, 3], [0], [4], [3, 5], []];
        int[][] adjT = [[2], [0], [1], [1, 4], [3], [4]];

        // Pass 1 finish order
        var vis1 = new bool[6];
        var finishStack = new List<int>();
        void Dfs1(int u)
        {
            vis1[u] = true;
            foreach (int v in adj[u])
                if (!vis1[v]) Dfs1(v);
            finishStack.Add(u);
        }
        for (int i = 0; i < 6; i++) if (!vis1[i]) Dfs1(i);

        var frames = new List<(string Title, string Detail, bool Transposed, int[] Stack, int[] Comp, int? Active)>();
        frames.Add(("Pass 1: Start DFS on G", "Traverse G to push vertices by post-order finish time onto stack L.", false, [], [-1, -1, -1, -1, -1, -1], 0));
        frames.Add(("Pass 1: Finish Inner SCCs", $"Finished 5, 3, 4 first; continuing DFS post-order.", false, finishStack.Take(4).ToArray(), [-1, -1, -1, -1, -1, -1], 1));
        frames.Add(("Pass 1 Complete: Stack L", $"Finish stack L (bottom->top): [{string.Join(", ", finishStack)}].", false, finishStack.ToArray(), [-1, -1, -1, -1, -1, -1], null));
        frames.Add(("Build Transpose Graph G^T", "Reverse every directed edge (u->v becomes v->u).", true, finishStack.ToArray(), [-1, -1, -1, -1, -1, -1], null));

        var comp = new int[6];
        Array.Fill(comp, -1);
        int sccId = 0;
        var remStack = new List<int>(finishStack);
        while (remStack.Count > 0)
        {
            int root = remStack[^1];
            remStack.RemoveAt(remStack.Count - 1);
            if (comp[root] != -1) continue;
            var q = new Queue<int>();
            q.Enqueue(root);
            comp[root] = sccId;
            var members = new List<int>();
            while (q.Count > 0)
            {
                int u = q.Dequeue();
                members.Add(u);
                foreach (int v in adjT[u])
                    if (comp[v] == -1) { comp[v] = sccId; q.Enqueue(v); }
            }
            frames.Add((
                $"Pass 2: Pop {root} -> SCC #{sccId}",
                $"DFS from {root} in G^T extracts SCC #{sccId}: {{{string.Join(",", members)}}}.",
                true, remStack.ToArray(), (int[])comp.Clone(), root));
            sccId++;
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Kosaraju's algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    snap.Transposed ? "Transpose Graph G^T" : "Original Graph G",
                    snap.Transposed ? "Pass 2 (G^T)" : "Pass 1 (G)",
                    snap.Transposed ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "Finish Stack L & SCCs",
                    "2-Pass DFS",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < 6; u++)
                        {
                            var st = snap.Active == u ? NodeVisState.Active
                                : snap.Comp[u] == 0 ? NodeVisState.Path
                                : snap.Comp[u] == 1 ? NodeVisState.Queued
                                : snap.Comp[u] == 2 ? NodeVisState.Highlight
                                : snap.Stack.Contains(u) ? NodeVisState.Visited
                                : NodeVisState.Default;
                            string? sub = snap.Comp[u] >= 0 ? $"SCC#{snap.Comp[u]}" : null;
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, sub, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        var srcAdj = snap.Transposed ? adjT : adj;
                        for (int u = 0; u < 6; u++)
                            foreach (int v in srcAdj[u])
                            {
                                float curve = (u == 3 && v == 4) || (u == 4 && v == 3) ? 18f : 0f;
                                var es = (snap.Comp[u] >= 0 && snap.Comp[u] == snap.Comp[v]) ? EdgeVisState.Path : EdgeVisState.Default;
                                gEdges.Add(new GraphEdge(u, v, null, es, true, curve));
                            }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Graph", snap.Transposed ? "G^T (Reversed)" : "G (Forward)", RenderHelpers.Cyan),
                            ("Stack L", snap.Stack.Length == 0 ? "(empty)" : string.Join(", ", snap.Stack), RenderHelpers.Amber),
                        };
                        for (int u = 0; u < 6; u++)
                            rows.Add(($"Node {u}", snap.Comp[u] >= 0 ? $"SCC #{snap.Comp[u]}" : "pending", snap.Comp[u] >= 0 ? RenderHelpers.Emerald : RenderHelpers.TextMuted));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "Active Root"), (RenderHelpers.Emerald, "SCC #0"), (RenderHelpers.Amber, "SCC #1"), (VisualizerPrimitives.Violet, "SCC #2")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 10. Biconnected component
    // =========================================================================
    private static void GenerateBiconnectedComponent(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("0", 96, 200),
            ("1", 196, 146),
            ("2", 196, 336),
            ("3", 318, 240),
            ("4", 446, 156),
            ("5", 522, 246),
            ("6", 446, 344),
        };
        var edges = new (int U, int V)[]
        {
            (0, 1), (1, 2), (2, 0), (1, 3), (2, 3),
            (3, 4), (4, 5), (5, 6), (6, 4),
        };
        var adj = Enumerable.Range(0, 7).Select(_ => new List<int>()).ToArray();
        foreach (var (u, v) in edges) { adj[u].Add(v); adj[v].Add(u); }

        int timer = 0;
        var tin = new int[7];
        var low = new int[7];
        Array.Fill(tin, -1);
        var edgeStack = new Stack<(int U, int V)>();
        var blocks = new List<List<(int U, int V)>>();
        var artPoints = new HashSet<int>();
        var edgeBlockMap = new Dictionary<(int, int), int>();

        var trace = new List<(string Title, string Detail, int[] Tin, int[] Low, HashSet<int> Art, Dictionary<(int, int), int> EMap, int? Active, int BlockCount)>();
        trace.Add(("Init Hopcroft-Tarjan DFS", "Start DFS at 0 to partition edges into biconnected blocks.", (int[])tin.Clone(), (int[])low.Clone(), new HashSet<int>(artPoints), new Dictionary<(int, int), int>(edgeBlockMap), null, 0));

        void Dfs(int u, int p)
        {
            tin[u] = low[u] = timer++;
            if (u == 2 || u == 4)
            {
                trace.Add((
                    $"DFS Visit Vertex {u} (tin={tin[u]})",
                    $"Assigned tin[{u}]={tin[u]}; pushing incident tree/back edges to edge stack.",
                    (int[])tin.Clone(), (int[])low.Clone(), new HashSet<int>(artPoints), new Dictionary<(int, int), int>(edgeBlockMap), u, blocks.Count));
            }
            int children = 0;
            foreach (int v in adj[u])
            {
                if (v == p) continue;
                if (tin[v] != -1)
                {
                    if (tin[v] < tin[u])
                    {
                        edgeStack.Push((u, v));
                        low[u] = Math.Min(low[u], tin[v]);
                    }
                }
                else
                {
                    children++;
                    edgeStack.Push((u, v));
                    Dfs(v, u);
                    low[u] = Math.Min(low[u], low[v]);
                    if ((p == -1 && children > 1) || (p != -1 && low[v] >= tin[u]))
                    {
                        if (p != -1) artPoints.Add(u);
                        var blk = new List<(int, int)>();
                        int bId = blocks.Count;
                        while (edgeStack.Count > 0)
                        {
                            var e = edgeStack.Pop();
                            blk.Add(e);
                            edgeBlockMap[(Math.Min(e.U, e.V), Math.Max(e.U, e.V))] = bId;
                            if (e == (u, v)) break;
                        }
                        blocks.Add(blk);
                        trace.Add((
                            $"Pop Block B{bId} at Cut Vertex {u}",
                            $"low[{v}]={low[v]} >= tin[{u}]={tin[u]}: pop {blk.Count} edge(s); vertex {u} is articulation point.",
                            (int[])tin.Clone(), (int[])low.Clone(), new HashSet<int>(artPoints), new Dictionary<(int, int), int>(edgeBlockMap), u, blocks.Count));
                    }
                }
            }
            if (p == -1 && children > 1) artPoints.Add(u);
        }

        Dfs(0, -1);
        if (edgeStack.Count > 0)
        {
            var blk = new List<(int, int)>();
            int bId = blocks.Count;
            while (edgeStack.Count > 0)
            {
                var e = edgeStack.Pop();
                blk.Add(e);
                edgeBlockMap[(Math.Min(e.U, e.V), Math.Max(e.U, e.V))] = bId;
            }
            blocks.Add(blk);
            trace.Add(($"Pop Final Block B{bId}", $"Remaining {blk.Count} edges form biconnected block B{bId}.", (int[])tin.Clone(), (int[])low.Clone(), new HashSet<int>(artPoints), new Dictionary<(int, int), int>(edgeBlockMap), null, blocks.Count));
        }
        trace.Add(("Block-Cut Decomposition Complete", $"Found {blocks.Count} biconnected blocks joined at articulation point(s) {{{string.Join(",", artPoints)}}}.", (int[])tin.Clone(), (int[])low.Clone(), new HashSet<int>(artPoints), new Dictionary<(int, int), int>(edgeBlockMap), null, blocks.Count));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < trace.Count; i++)
        {
            var snap = trace[i];
            int idx = i;
            int total = trace.Count;
            int delay = i == trace.Count - 1 ? 2600 : 1050;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Biconnected component",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Undirected Graph & Cut Vertices",
                    $"Blocks: {snap.BlockCount}",
                    RenderHelpers.Emerald,
                    "Blocks & Articulation Points",
                    "Hopcroft-Tarjan",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < 7; u++)
                        {
                            var st = snap.Art.Contains(u) ? NodeVisState.Rejected
                                : snap.Active == u ? NodeVisState.Active
                                : snap.Tin[u] >= 0 ? NodeVisState.Visited
                                : NodeVisState.Default;
                            string sub = snap.Art.Contains(u) ? "CUT" : (snap.Tin[u] >= 0 ? $"t={snap.Tin[u]},l={snap.Low[u]}" : "unseen");
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, sub, st));
                        }
                        var gEdges = edges.Select(e =>
                        {
                            var key = (Math.Min(e.U, e.V), Math.Max(e.U, e.V));
                            var es = EdgeVisState.Default;
                            string? lbl = null;
                            if (snap.EMap.TryGetValue(key, out int bId))
                            {
                                lbl = $"B{bId}";
                                es = bId == 0 ? EdgeVisState.Path : bId == 1 ? EdgeVisState.Relaxed : EdgeVisState.Active;
                            }
                            return new GraphEdge(e.U, e.V, lbl, es, false);
                        }).ToArray();
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 20f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Cut Vertices", snap.Art.Count == 0 ? "none yet" : string.Join(", ", snap.Art), RenderHelpers.Rose),
                        };
                        for (int b = 0; b < snap.BlockCount; b++)
                        {
                            var bEdges = snap.EMap.Where(kv => kv.Value == b).Select(kv => $"({kv.Key.Item1},{kv.Key.Item2})");
                            rows.Add(($"Block B{b}", string.Join(" ", bEdges), b == 0 ? RenderHelpers.Emerald : b == 1 ? RenderHelpers.Amber : RenderHelpers.Cyan));
                        }
                        rows.Add(("Invariant", "low[v] >= tin[u] => cut", RenderHelpers.TextMuted));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Rose, "Articulation Point"), (RenderHelpers.Emerald, "Block B0"), (RenderHelpers.Amber, "Block B1"), (RenderHelpers.Cyan, "Block B2")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 11. Maximum flow problem
    // =========================================================================
    private static void GenerateMaximumFlowProblem(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 80, 268),
            ("A", 224, 166),
            ("B", 224, 370),
            ("C", 386, 166),
            ("D", 386, 370),
            ("T", 518, 268),
        };
        var edges = new (int U, int V, int Cap)[]
        {
            (0, 1, 6), (0, 2, 5),
            (1, 3, 4), (1, 4, 2),
            (2, 4, 5),
            (3, 5, 5), (4, 5, 6),
        };

        var augmentations = new (int[] Path, int Bottle, string Label)[]
        {
            ([0, 1, 3, 5], 4, "Push 4 along S -> A -> C -> T"),
            ([0, 2, 4, 5], 5, "Push 5 along S -> B -> D -> T"),
            ([0, 1, 4, 5], 1, "Push 1 along S -> A -> D -> T"),
        };

        var flow = new int[edges.Length];
        var frames = new List<(string Title, string Detail, int[] Flow, int TotalFlow, int[]? ActivePath, bool ShowCut)>();
        frames.Add(("Initialize Zero Flow", "All edges start with f = 0 / cap. Goal: maximize flow S -> T.", (int[])flow.Clone(), 0, null, false));

        int totalFlow = 0;
        foreach (var (path, bottle, lbl) in augmentations)
        {
            for (int k = 0; k + 1 < path.Length; k++)
            {
                int ei = Array.FindIndex(edges, e => e.U == path[k] && e.V == path[k + 1]);
                flow[ei] += bottle;
            }
            totalFlow += bottle;
            frames.Add((
                $"Augment +{bottle} (Total = {totalFlow})",
                $"{lbl}. Bottleneck = {bottle}.",
                (int[])flow.Clone(), totalFlow, path, false));
        }

        // Intermediate saturated check + final min-cut frame
        frames.Add(("No More Augmenting Paths", "Edges (A,C)=4/4, (B,D)=5/5, (A,D)=1/2? Wait: (D,T)=6/6 saturated!", (int[])flow.Clone(), totalFlow, null, false));
        frames.Add(("Max-Flow = Min-Cut = 10", "Cut edges {(A,C)=4, (D,T)=6} saturate with capacity 4 + 6 = 10.", (int[])flow.Clone(), totalFlow, null, true));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                var pathEdges = new HashSet<(int, int)>();
                if (snap.ActivePath is not null)
                    for (int k = 0; k + 1 < snap.ActivePath.Length; k++)
                        pathEdges.Add((snap.ActivePath[k], snap.ActivePath[k + 1]));

                DrawStandardTwoPanel(
                    canvas,
                    "Maximum flow problem",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Capacitated s-t Flow Network",
                    $"|f| = {snap.TotalFlow}",
                    RenderHelpers.Emerald,
                    "Edge Flows & Min-Cut",
                    "f / cap",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int n = 0; n < 6; n++)
                        {
                            var st = (n == 0 || n == 5) ? NodeVisState.Active
                                : snap.ShowCut && (n == 1 || n == 2 || n == 4) ? NodeVisState.Visited
                                : NodeVisState.Default;
                            nodes.Add(new GraphNode(coords[n].Id, coords[n].X, coords[n].Y, coords[n].Id, n == 0 ? "SRC" : n == 5 ? "SNK" : null, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        for (int ei = 0; ei < edges.Length; ei++)
                        {
                            var (u, v, cap) = edges[ei];
                            bool isCutEdge = snap.ShowCut && ((u == 1 && v == 3) || (u == 4 && v == 5));
                            var es = isCutEdge ? EdgeVisState.Rejected
                                : pathEdges.Contains((u, v)) ? EdgeVisState.Active
                                : snap.Flow[ei] == cap ? EdgeVisState.Path
                                : snap.Flow[ei] > 0 ? EdgeVisState.Relaxed
                                : EdgeVisState.Default;
                            gEdges.Add(new GraphEdge(u, v, $"{snap.Flow[ei]}/{cap}", es));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Total Flow |f|", $"{snap.TotalFlow} / 10 max", RenderHelpers.Emerald),
                        };
                        for (int ei = 0; ei < edges.Length; ei++)
                        {
                            var (u, v, cap) = edges[ei];
                            bool sat = snap.Flow[ei] == cap;
                            rows.Add(($"{coords[u].Id}->{coords[v].Id}", $"{snap.Flow[ei]} / {cap}" + (sat ? " [SAT]" : ""), sat ? RenderHelpers.Emerald : null));
                        }
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "Augmenting Path"), (RenderHelpers.Amber, "Partial Flow"), (RenderHelpers.Emerald, "Saturated Edge"), (RenderHelpers.Rose, "Min-Cut Edge")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 12. Flow network (Capacity + Conservation + Residual Check)
    // =========================================================================
    private static void GenerateFlowNetwork(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 84, 268),
            ("u", 248, 162),
            ("v", 248, 374),
            ("w", 408, 268),
            ("T", 522, 268),
        };
        var edges = new (int U, int V, int Cap)[]
        {
            (0, 1, 5), (0, 2, 4),
            (1, 3, 4), (2, 3, 3),
            (1, 2, 2), (3, 4, 8),
        };

        var stepsData = new (string Title, string Detail, int[] Flow, int? FocusNode, bool ShowResidual)[]
        {
            ("Network Constraints: 0 <= f <= c", "Directed graph with capacities c(e) and source S, sink T.", [0, 0, 0, 0, 0, 0], null, false),
            ("Route 3 Units along S -> u -> w -> T", "Check capacity: 3 <= 5, 3 <= 4, 3 <= 8.", [3, 0, 3, 0, 0, 3], 1, false),
            ("Check Conservation at Node u", "in(u) = 3 from S, out(u) = 3 to w => net(u) = 0.", [3, 0, 3, 0, 0, 3], 1, false),
            ("Route 3 Units along S -> v -> w -> T", "Now out(S)=6, in(v)=3=out(v), in(w)=6=out(w).", [3, 3, 3, 3, 0, 6], 3, false),
            ("Split 1 Unit: S -> u -> v -> w? Check (v,w)", "v->w is 3/3 saturated! Can only route if residual path exists.", [4, 3, 3, 3, 1, 6], 2, false),
            ("Residual Network G_f (Forward & Backward)", "Forward c_f = c - f; backward c_f(v,u) = f(u,v) lets flow cancel.", [3, 3, 3, 3, 0, 6], null, true),
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < stepsData.Length; i++)
        {
            var snap = stepsData[i];
            int idx = i;
            int total = stepsData.Length;
            int delay = i == stepsData.Length - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Flow network",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    snap.ShowResidual ? "Residual Graph G_f" : "Flow Network (f / cap)",
                    snap.ShowResidual ? "Fwd + Back" : "Conservation",
                    snap.ShowResidual ? RenderHelpers.Amber : RenderHelpers.Cyan,
                    "Node Balance (in - out)",
                    "Axiom Check",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int n = 0; n < 5; n++)
                        {
                            int inF = 0, outF = 0;
                            for (int ei = 0; ei < edges.Length; ei++)
                            {
                                if (edges[ei].V == n) inF += snap.Flow[ei];
                                if (edges[ei].U == n) outF += snap.Flow[ei];
                            }
                            var st = snap.FocusNode == n ? NodeVisState.Active
                                : (n == 0 || n == 4) ? NodeVisState.Path
                                : (inF == outF ? NodeVisState.Visited : NodeVisState.Rejected);
                            string sub = n == 0 ? $"out={outF}" : n == 4 ? $"in={inF}" : $"{inF}=={outF}";
                            nodes.Add(new GraphNode(coords[n].Id, coords[n].X, coords[n].Y, coords[n].Id, sub, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        for (int ei = 0; ei < edges.Length; ei++)
                        {
                            var (u, v, cap) = edges[ei];
                            int f = snap.Flow[ei];
                            if (snap.ShowResidual)
                            {
                                int rem = cap - f;
                                if (rem > 0) gEdges.Add(new GraphEdge(u, v, $"+{rem}", EdgeVisState.Active, true, f > 0 ? 14f : 0f));
                                if (f > 0) gEdges.Add(new GraphEdge(v, u, $"b:{f}", EdgeVisState.Relaxed, true, 14f));
                            }
                            else
                            {
                                var es = f == cap ? EdgeVisState.Path : f > 0 ? EdgeVisState.Active : EdgeVisState.Default;
                                gEdges.Add(new GraphEdge(u, v, $"{f}/{cap}", es));
                            }
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Capacity", "0 <= f(e) <= c(e)", RenderHelpers.Emerald),
                        };
                        for (int n = 1; n <= 3; n++)
                        {
                            int inF = 0, outF = 0;
                            for (int ei = 0; ei < edges.Length; ei++)
                            {
                                if (edges[ei].V == n) inF += snap.Flow[ei];
                                if (edges[ei].U == n) outF += snap.Flow[ei];
                            }
                            bool ok = inF == outF;
                            rows.Add(($"Node {coords[n].Id}", $"in={inF}, out={outF} ({(ok ? "OK" : "EXCESS")})", ok ? RenderHelpers.Emerald : RenderHelpers.Rose));
                        }
                        rows.Add(("Flow Value", $"|f| = {snap.Flow[0] + snap.Flow[1]}", RenderHelpers.Cyan));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Active Flow / Fwd"), (RenderHelpers.Amber, "Backward Residual"), (RenderHelpers.Emerald, "Conserved / Sat"), (RenderHelpers.Rose, "Violated")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 13. Ford-Fulkerson algorithm (Demonstrating Backward Cancellation Edge!)
    // =========================================================================
    private static void GenerateFordFulkerson(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 84, 268),
            ("A", 290, 152),
            ("B", 290, 384),
            ("T", 498, 268),
        };
        // Classic 4-node diamond where A->B has cap 1
        var edges = new (int U, int V, int Cap)[]
        {
            (0, 1, 1), // S->A
            (0, 2, 1), // S->B
            (1, 2, 1), // A->B
            (1, 3, 1), // A->T
            (2, 3, 1), // B->T
        };

        var frames = new List<(string Title, string Detail, int[] Flow, int[]? Path, bool ShowBackward, int Total)>();
        frames.Add(("Initialize Residual Graph G_f", "5 edges each with capacity 1. Max flow is 2.", [0, 0, 0, 0, 0], null, false, 0));
        frames.Add(("DFS Picks S -> A -> B -> T (+1)", "Greedy DFS takes cross-edge A->B, saturating S->A, A->B, B->T.", [1, 0, 1, 0, 1], [0, 1, 2, 3], false, 1));
        frames.Add(("Update Residual Graph G_f", "Saturated A->B creates backward residual edge B -> A (cap=1).", [1, 0, 1, 0, 1], null, true, 1));
        frames.Add(("Augment via Backward Edge: S -> B -> A -> T", "DFS pushes +1 along S->B, cancels A->B via B->A, exits A->T!", [1, 1, 0, 1, 1], [0, 2, 1, 3], true, 2));
        frames.Add(("Cancel Flow on A -> B (Net f=0)", "Flow on A->B cancelled to 0/1; S->A->T and S->B->T carry 1 each.", [1, 1, 0, 1, 1], null, false, 2));
        frames.Add(("Terminate: Max Flow = 2", "No s-t path remains in G_f. Backward residual edges ensure optimality.", [1, 1, 0, 1, 1], null, false, 2));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1200;
            steps.Add((delay, (canvas, _, _) =>
            {
                var pathEdges = new HashSet<(int, int)>();
                if (snap.Path is not null)
                    for (int k = 0; k + 1 < snap.Path.Length; k++)
                        pathEdges.Add((snap.Path[k], snap.Path[k + 1]));

                DrawStandardTwoPanel(
                    canvas,
                    "Ford-Fulkerson algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Residual Network G_f (Diamond)",
                    $"Flow |f| = {snap.Total}",
                    RenderHelpers.Emerald,
                    "Augmenting Trace",
                    "DFS + Backward",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int n = 0; n < 4; n++)
                        {
                            var st = (snap.Path is not null && snap.Path.Contains(n)) ? NodeVisState.Active
                                : (n == 0 || n == 3) ? NodeVisState.Path
                                : NodeVisState.Default;
                            nodes.Add(new GraphNode(coords[n].Id, coords[n].X, coords[n].Y, coords[n].Id, n == 0 ? "SRC" : n == 3 ? "SNK" : null, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        for (int ei = 0; ei < edges.Length; ei++)
                        {
                            var (u, v, cap) = edges[ei];
                            var es = pathEdges.Contains((u, v)) ? EdgeVisState.Active
                                : snap.Flow[ei] == cap ? EdgeVisState.Path
                                : EdgeVisState.Default;
                            gEdges.Add(new GraphEdge(u, v, $"{snap.Flow[ei]}/{cap}", es, true, (u == 1 && v == 2 && snap.ShowBackward) ? -18f : 0f));
                        }
                        if (snap.ShowBackward)
                        {
                            var bes = pathEdges.Contains((2, 1)) ? EdgeVisState.Relaxed : EdgeVisState.Dashed;
                            gEdges.Add(new GraphEdge(2, 1, "back:1", bes, true, 22f));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 22f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Total Flow", $"{snap.Total} / 2", RenderHelpers.Emerald),
                            ("S -> A", $"{snap.Flow[0]} / 1", snap.Flow[0] == 1 ? RenderHelpers.Emerald : null),
                            ("S -> B", $"{snap.Flow[1]} / 1", snap.Flow[1] == 1 ? RenderHelpers.Emerald : null),
                            ("A -> B", $"{snap.Flow[2]} / 1", snap.ShowBackward ? RenderHelpers.Amber : null),
                            ("A -> T", $"{snap.Flow[3]} / 1", snap.Flow[3] == 1 ? RenderHelpers.Emerald : null),
                            ("B -> T", $"{snap.Flow[4]} / 1", snap.Flow[4] == 1 ? RenderHelpers.Emerald : null),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Augmenting Path"), (RenderHelpers.Amber, "Backward Residual Edge"), (RenderHelpers.Emerald, "Saturated Flow")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 14. Edmonds-Karp algorithm (BFS Shortest Augmenting Paths)
    // =========================================================================
    private static void GenerateEdmondsKarp(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 82, 268),
            ("A", 224, 162),
            ("B", 224, 374),
            ("C", 386, 162),
            ("D", 386, 374),
            ("T", 518, 268),
        };
        var edges = new (int U, int V, int Cap)[]
        {
            (0, 1, 7), (0, 2, 4),
            (1, 3, 5), (1, 2, 2),
            (2, 4, 6), (3, 5, 6),
            (4, 3, 3), (4, 5, 4),
        };

        // Run real Edmonds-Karp BFS
        int n = 6;
        var cap = new int[n, n];
        var flow = new int[n, n];
        foreach (var (u, v, c) in edges) cap[u, v] = c;

        var frames = new List<(string Title, string Detail, int[,] Flow, int[]? Path, int[]? BfsDist, int Bottle, int Total)>();
        frames.Add(("Initialize Residual Network", "Edmonds-Karp uses BFS in G_f to select shortest-hop augmenting paths.", (int[,])flow.Clone(), null, null, 0, 0));

        int totalFlow = 0;
        while (true)
        {
            var parent = new int[n];
            var dist = new int[n];
            Array.Fill(parent, -1);
            Array.Fill(dist, -1);
            var q = new Queue<int>();
            dist[0] = 0;
            q.Enqueue(0);
            while (q.Count > 0)
            {
                int u = q.Dequeue();
                for (int v = 0; v < n; v++)
                {
                    if (dist[v] == -1 && cap[u, v] - flow[u, v] > 0)
                    {
                        dist[v] = dist[u] + 1;
                        parent[v] = u;
                        q.Enqueue(v);
                    }
                }
            }

            if (dist[5] == -1)
            {
                frames.Add(("BFS: Sink T Unreachable", $"No s-t path in G_f. Maximum flow |f| = {totalFlow} certified.", (int[,])flow.Clone(), null, dist, 0, totalFlow));
                break;
            }

            var path = new List<int>();
            int bottle = int.MaxValue;
            for (int v = 5; v != 0; v = parent[v])
            {
                int u = parent[v];
                bottle = Math.Min(bottle, cap[u, v] - flow[u, v]);
                path.Add(v);
            }
            path.Add(0);
            path.Reverse();

            frames.Add((
                $"BFS Shortest Path (hops={path.Count - 1})",
                $"Found {string.Join("->", path.Select(x => coords[x].Id))} with bottleneck delta = {bottle}.",
                (int[,])flow.Clone(), path.ToArray(), dist, bottle, totalFlow));

            for (int k = 0; k + 1 < path.Count; k++)
            {
                int u = path[k], v = path[k + 1];
                flow[u, v] += bottle;
                flow[v, u] -= bottle;
            }
            totalFlow += bottle;

            frames.Add((
                $"Augment +{bottle} => Total = {totalFlow}",
                $"Updated residual capacities along {string.Join("->", path.Select(x => coords[x].Id))}.",
                (int[,])flow.Clone(), path.ToArray(), dist, bottle, totalFlow));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1050;
            steps.Add((delay, (canvas, _, _) =>
            {
                var pathEdges = new HashSet<(int, int)>();
                if (snap.Path is not null)
                    for (int k = 0; k + 1 < snap.Path.Length; k++)
                        pathEdges.Add((snap.Path[k], snap.Path[k + 1]));

                DrawStandardTwoPanel(
                    canvas,
                    "Edmonds-Karp algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Residual Network & BFS Levels",
                    $"Max Flow = {snap.Total}",
                    RenderHelpers.Emerald,
                    "BFS Shortest-Path State",
                    "O(V E^2)",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < n; u++)
                        {
                            var st = (snap.Path is not null && snap.Path.Contains(u)) ? NodeVisState.Active
                                : (u == 0 || u == 5) ? NodeVisState.Path
                                : (snap.BfsDist is not null && snap.BfsDist[u] >= 0) ? NodeVisState.Visited
                                : NodeVisState.Default;
                            string? sub = snap.BfsDist is not null ? $"bfs={(snap.BfsDist[u] >= 0 ? snap.BfsDist[u].ToString() : "inf")}" : null;
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, sub, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        foreach (var (u, v, cCap) in edges)
                        {
                            int f = snap.Flow[u, v];
                            var es = pathEdges.Contains((u, v)) ? EdgeVisState.Active
                                : f == cCap ? EdgeVisState.Path
                                : f > 0 ? EdgeVisState.Relaxed
                                : EdgeVisState.Default;
                            gEdges.Add(new GraphEdge(u, v, $"{f}/{cCap}", es));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Total Flow", snap.Total.ToString(), RenderHelpers.Emerald),
                            ("Path Hops", snap.Path is not null ? (snap.Path.Length - 1).ToString() : "-", RenderHelpers.Cyan),
                            ("Bottleneck", snap.Bottle > 0 ? snap.Bottle.ToString() : "-", RenderHelpers.Amber),
                        };
                        foreach (var (u, v, cCap) in edges.Take(5))
                            rows.Add(($"{coords[u].Id}->{coords[v].Id}", $"{snap.Flow[u, v]} / {cCap}", snap.Flow[u, v] == cCap ? RenderHelpers.Emerald : null));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "BFS Path"), (RenderHelpers.Amber, "Partial Flow"), (RenderHelpers.Emerald, "Saturated")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 15. Dinic's algorithm (Level Graph + Blocking Flow)
    // =========================================================================
    private static void GenerateDinics(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 82, 268),
            ("1", 216, 158),
            ("2", 216, 378),
            ("3", 386, 158),
            ("4", 386, 378),
            ("T", 518, 268),
        };
        var edges = new (int U, int V, int Cap)[]
        {
            (0, 1, 10), (0, 2, 10),
            (1, 2, 2),  (1, 3, 4), (1, 4, 8),
            (2, 4, 9),
            (3, 5, 10), (4, 3, 6), (4, 5, 10),
        };

        int n = 6;
        var cap = new int[n, n];
        var flow = new int[n, n];
        foreach (var (u, v, c) in edges) cap[u, v] = c;

        var frames = new List<(string Title, string Detail, int[,] Flow, int[] Level, int[]? ActivePath, int Phase, int Total)>();
        frames.Add(("Initialize Dinic's Algorithm", "Alternates BFS level graphs G_L and DFS blocking flows.", (int[,])flow.Clone(), [-1, -1, -1, -1, -1, -1], null, 0, 0));

        int totalFlow = 0;
        int phase = 0;
        while (true)
        {
            var level = new int[n];
            Array.Fill(level, -1);
            var q = new Queue<int>();
            level[0] = 0;
            q.Enqueue(0);
            while (q.Count > 0)
            {
                int u = q.Dequeue();
                for (int v = 0; v < n; v++)
                    if (level[v] == -1 && cap[u, v] - flow[u, v] > 0)
                    {
                        level[v] = level[u] + 1;
                        q.Enqueue(v);
                    }
            }

            if (level[5] == -1)
            {
                frames.Add(("Sink Unreachable -> Done", $"No level path to T. Maximum flow = {totalFlow}.", (int[,])flow.Clone(), level, null, phase, totalFlow));
                break;
            }

            phase++;
            frames.Add((
                $"Phase {phase}: Build Level Graph G_L",
                $"BFS levels assigned (T at level {level[5]}). Only level[v]==level[u]+1 allowed.",
                (int[,])flow.Clone(), (int[])level.Clone(), null, phase, totalFlow));

            var ptr = new int[n];
            while (true)
            {
                var path = new List<int>();
                int Dfs(int u, int pushed)
                {
                    if (pushed == 0 || u == 5)
                    {
                        if (u == 5) path.Add(5);
                        return pushed;
                    }
                    for (; ptr[u] < n; ptr[u]++)
                    {
                        int v = ptr[u];
                        int rem = cap[u, v] - flow[u, v];
                        if (level[v] == level[u] + 1 && rem > 0)
                        {
                            int tr = Dfs(v, Math.Min(pushed, rem));
                            if (tr > 0)
                            {
                                flow[u, v] += tr;
                                flow[v, u] -= tr;
                                path.Add(u);
                                return tr;
                            }
                        }
                    }
                    return 0;
                }

                int pushed = Dfs(0, int.MaxValue);
                if (pushed == 0) break;
                path.Reverse();
                totalFlow += pushed;
                frames.Add((
                    $"Phase {phase} DFS: Push +{pushed}",
                    $"Blocking-flow path {string.Join("->", path.Select(x => coords[x].Id))}; total = {totalFlow}.",
                    (int[,])flow.Clone(), (int[])level.Clone(), path.ToArray(), phase, totalFlow));
            }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1000;
            steps.Add((delay, (canvas, _, _) =>
            {
                var pathEdges = new HashSet<(int, int)>();
                if (snap.ActivePath is not null)
                    for (int k = 0; k + 1 < snap.ActivePath.Length; k++)
                        pathEdges.Add((snap.ActivePath[k], snap.ActivePath[k + 1]));

                DrawStandardTwoPanel(
                    canvas,
                    "Dinic's algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Level Graph G_L & Blocking Flow",
                    $"Phase {snap.Phase} | f={snap.Total}",
                    RenderHelpers.Cyan,
                    "Level[] & Flow Progress",
                    "O(V^2 E)",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < n; u++)
                        {
                            var st = (snap.ActivePath is not null && snap.ActivePath.Contains(u)) ? NodeVisState.Active
                                : snap.Level[u] >= 0 ? NodeVisState.Visited
                                : NodeVisState.Default;
                            string sub = snap.Level[u] >= 0 ? $"L={snap.Level[u]}" : "L=-";
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, sub, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        foreach (var (u, v, cCap) in edges)
                        {
                            int f = snap.Flow[u, v];
                            bool inLevel = snap.Level[u] >= 0 && snap.Level[v] == snap.Level[u] + 1;
                            var es = pathEdges.Contains((u, v)) ? EdgeVisState.Active
                                : f == cCap ? EdgeVisState.Path
                                : inLevel ? EdgeVisState.Relaxed
                                : EdgeVisState.Dashed;
                            gEdges.Add(new GraphEdge(u, v, $"{f}/{cCap}", es));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Phase", snap.Phase.ToString(), RenderHelpers.Cyan),
                            ("Total Flow", snap.Total.ToString(), RenderHelpers.Emerald),
                            ("T Level", snap.Level[5] >= 0 ? snap.Level[5].ToString() : "unreachable", snap.Level[5] >= 0 ? RenderHelpers.Amber : RenderHelpers.Rose),
                        };
                        for (int u = 0; u < n; u++)
                            rows.Add(($"level[{coords[u].Id}]", snap.Level[u] >= 0 ? snap.Level[u].ToString() : "-1", null));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "DFS Blocking Path"), (RenderHelpers.Amber, "Level Edge"), (RenderHelpers.Emerald, "Saturated")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 16. Push-relabel maximum flow algorithm
    // =========================================================================
    private static void GeneratePushRelabel(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 84, 268),
            ("A", 290, 156),
            ("B", 290, 380),
            ("T", 498, 268),
        };
        var edges = new (int U, int V, int Cap)[]
        {
            (0, 1, 5),
            (0, 2, 3),
            (1, 2, 2),
            (1, 3, 2),
            (2, 3, 6),
        };

        int n = 4;
        var cap = new int[n, n];
        var flow = new int[n, n];
        foreach (var (u, v, c) in edges) cap[u, v] = c;
        var h = new int[n];
        var ex = new int[n];

        var frames = new List<(string Title, string Detail, int[,] Flow, int[] H, int[] Ex, int? ActiveNode, (int U, int V)? ActiveEdge)>();

        // Initialize preflow
        h[0] = n;
        for (int v = 0; v < n; v++)
        {
            if (cap[0, v] > 0)
            {
                flow[0, v] = cap[0, v];
                flow[v, 0] = -cap[0, v];
                ex[v] = cap[0, v];
                ex[0] -= cap[0, v];
            }
        }
        frames.Add(("Init Preflow: h[S]=4, Saturate Out(S)", "Set h[S]=|V|=4; push cap from S: ex[A]=5, ex[B]=3.", (int[,])flow.Clone(), (int[])h.Clone(), (int[])ex.Clone(), 0, null));

        // Run Push-Relabel loop
        int guard = 0;
        while (guard++ < 30)
        {
            int u = -1;
            for (int i = 1; i < n - 1; i++)
                if (ex[i] > 0) { u = i; break; }
            if (u == -1) break;

            bool pushed = false;
            for (int v = 0; v < n; v++)
            {
                int rem = cap[u, v] - flow[u, v];
                if (rem > 0 && h[u] == h[v] + 1)
                {
                    int d = Math.Min(ex[u], rem);
                    flow[u, v] += d;
                    flow[v, u] -= d;
                    ex[u] -= d;
                    ex[v] += d;
                    pushed = true;
                    frames.Add((
                        $"Push({coords[u].Id}->{coords[v].Id}, +{d})",
                        $"h[{coords[u].Id}]={h[u]} == h[{coords[v].Id}]+1. Pushed {d}; ex[{coords[u].Id}]={ex[u]}, ex[{coords[v].Id}]={ex[v]}.",
                        (int[,])flow.Clone(), (int[])h.Clone(), (int[])ex.Clone(), u, (u, v)));
                    break;
                }
            }
            if (!pushed)
            {
                int minH = int.MaxValue;
                for (int v = 0; v < n; v++)
                    if (cap[u, v] - flow[u, v] > 0)
                        minH = Math.Min(minH, h[v]);
                h[u] = minH + 1;
                frames.Add((
                    $"Relabel({coords[u].Id}) => h={h[u]}",
                    $"No admissible edge from {coords[u].Id} (ex={ex[u]}). Raise h[{coords[u].Id}] to 1 + min h(nbr) = {h[u]}.",
                    (int[,])flow.Clone(), (int[])h.Clone(), (int[])ex.Clone(), u, null));
            }
        }

        frames.Add(("No Active Nodes -> Valid Max Flow!", $"All excess drained; max flow arriving at T is ex[T] = {ex[3]}.", (int[,])flow.Clone(), (int[])h.Clone(), (int[])ex.Clone(), null, null));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1000;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Push-relabel maximum flow algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Preflow Network (Height h / Excess e)",
                    $"Flow to T: {snap.Ex[3]}",
                    RenderHelpers.Emerald,
                    "Height h[] & Excess e[]",
                    "Local Push/Relabel",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < n; u++)
                        {
                            var st = snap.ActiveNode == u ? NodeVisState.Active
                                : (u != 0 && u != 3 && snap.Ex[u] > 0) ? NodeVisState.Queued
                                : (u == 3 && snap.Ex[3] > 0) ? NodeVisState.Path
                                : NodeVisState.Default;
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, $"h={snap.H[u]},e={snap.Ex[u]}", st));
                        }
                        var gEdges = new List<GraphEdge>();
                        foreach (var (u, v, cCap) in edges)
                        {
                            int f = snap.Flow[u, v];
                            var es = snap.ActiveEdge == (u, v) ? EdgeVisState.Active
                                : f == cCap ? EdgeVisState.Path
                                : f > 0 ? EdgeVisState.Relaxed
                                : EdgeVisState.Default;
                            gEdges.Add(new GraphEdge(u, v, $"{f}/{cCap}", es));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 22f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Invariant", "h[u] <= h[v] + 1 in G_f", RenderHelpers.Cyan),
                        };
                        for (int u = 0; u < n; u++)
                        {
                            bool act = u != 0 && u != 3 && snap.Ex[u] > 0;
                            rows.Add(($"Node {coords[u].Id}", $"h={snap.H[u]}   e={snap.Ex[u]}", act ? RenderHelpers.Amber : (u == 3 ? RenderHelpers.Emerald : null)));
                        }
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 32f);
                    },
                    [(RenderHelpers.Cyan, "Active Op"), (RenderHelpers.Amber, "Active Excess e>0"), (RenderHelpers.Emerald, "Sink / Saturated")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 17. Hungarian algorithm (4x4 Cost Matrix Reduction & Matching)
    // =========================================================================
    private static void GenerateHungarianAlgorithm(string outputPath)
    {
        int[,] m3 =
        {
            { 7, 2, 8, 9 },
            { 6, 5, 3, 3 },
            { 8, 2, 7, 9 },
            { 4, 6, 7, 8 },
        };

        var frames = new List<(string Title, string Detail, int[,] M, (int R, int C)[] Match, bool[] RowCov, bool[] ColCov)>();
        int[,] cur = (int[,])m3.Clone();
        frames.Add(("Original 4x4 Cost Matrix", "4 workers (W0..W3) and 4 jobs (J0..J3). Find minimum total cost.", (int[,])cur.Clone(), [], new bool[4], new bool[4]));

        for (int r = 0; r < 4; r++)
        {
            int mn = int.MaxValue;
            for (int c = 0; c < 4; c++) mn = Math.Min(mn, cur[r, c]);
            for (int c = 0; c < 4; c++) cur[r, c] -= mn;
        }
        frames.Add(("Step 1: Row Minima Subtracted", "Subtracted [2, 3, 2, 4] from rows. Max independent zero matching = 3 (< 4).", (int[,])cur.Clone(), [(0, 1), (1, 2), (3, 0)], new bool[4], new bool[4]));

        bool[] rCov = [false, true, false, true];
        bool[] cCov = [false, true, false, false];
        frames.Add(("Step 2: Cover Zeros with 3 Lines", "Cover Row 1, Row 3, Col 1 (3 lines < 4). Min uncovered entry = 5.", (int[,])cur.Clone(), [], rCov, cCov));

        int delta = 5;
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
            {
                if (!rCov[r] && !cCov[c]) cur[r, c] -= delta;
                else if (rCov[r] && cCov[c]) cur[r, c] += delta;
            }
        frames.Add(("Step 3: Dual Potential Shift (delta=5)", "Subtracted 5 from uncovered cells; added 5 at double-covered intersections.", (int[,])cur.Clone(), [], new bool[4], new bool[4]));

        (int R, int C)[] finalMatch = [(0, 1), (1, 3), (2, 2), (3, 0)];
        int optCost = finalMatch.Sum(p => m3[p.R, p.C]);
        frames.Add(("Step 4: Find 4 Independent Zeros", "New zero at (2,2) resolves conflict between W0 and W2!", (int[,])cur.Clone(), finalMatch, new bool[4], new bool[4]));
        frames.Add(("Optimal Assignment Complete!", $"W0->J1(2), W1->J3(3), W2->J2(7), W3->J0(4). Minimum Cost = {optCost}.", (int[,])m3.Clone(), finalMatch, new bool[4], new bool[4]));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1200;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Hungarian algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    idx == total - 1 ? "Original Costs + Optimal Match" : "Reduced Cost Matrix C'",
                    idx == total - 1 ? $"Min Cost = {optCost}" : "Primal-Dual O(n^3)",
                    idx == total - 1 ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "Assignment Summary",
                    "4x4 Bipartite",
                    (c, r) =>
                    {
                        string[] rHdrs = ["W0", "W1", "W2", "W3"];
                        string[] cHdrs = ["J0", "J1", "J2", "J3"];
                        var cells = new string[4, 4];
                        var fills = new SKColor[4, 4];
                        var matchSet = snap.Match.ToHashSet();
                        for (int rr = 0; rr < 4; rr++)
                        {
                            for (int cc = 0; cc < 4; cc++)
                            {
                                cells[rr, cc] = snap.M[rr, cc].ToString();
                                if (matchSet.Contains((rr, cc)))
                                    fills[rr, cc] = RenderHelpers.Emerald;
                                else if (snap.RowCov[rr] && snap.ColCov[cc])
                                    fills[rr, cc] = RenderHelpers.Rose;
                                else if (snap.RowCov[rr] || snap.ColCov[cc])
                                    fills[rr, cc] = SKColor.Parse("#78350F");
                                else if (snap.M[rr, cc] == 0)
                                    fills[rr, cc] = RenderHelpers.Cyan;
                                else
                                    fills[rr, cc] = RenderHelpers.NodeDefault;
                            }
                        }
                        VisualizerPrimitives.DrawMatrixGrid(c, r, rHdrs, cHdrs, cells, fills);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Rule", "Tight zero edges only", RenderHelpers.Cyan),
                            ("Match Size", $"{snap.Match.Length} / 4", snap.Match.Length == 4 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                        };
                        foreach (var (mr, mc) in snap.Match)
                            rows.Add(($"W{mr} -> J{mc}", $"orig cost = {m3[mr, mc]}", RenderHelpers.Emerald));
                        if (idx == total - 1)
                            rows.Add(("Total Cost", optCost.ToString(), RenderHelpers.Emerald));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Zero Entry"), (RenderHelpers.Amber, "Covered Line"), (RenderHelpers.Rose, "Double Covered"), (RenderHelpers.Emerald, "Matched Assignment")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 18. Assignment problem (Bipartite Matching & Augmenting Path)
    // =========================================================================
    private static void GenerateAssignmentProblem(string outputPath)
    {
        var nodesPos = new (string Id, float X, float Y)[]
        {
            ("A0", 118, 146), ("A1", 118, 232), ("A2", 118, 318), ("A3", 118, 404),
            ("T0", 456, 146), ("T1", 456, 232), ("T2", 456, 318), ("T3", 456, 404),
        };
        int[,] cost =
        {
            { 3, 5, 8, 9 },
            { 4, 9, 6, 7 },
            { 7, 4, 2, 5 },
            { 8, 6, 3, 2 },
        };
        // Optimal matching: A0->T0(3), A1->T2(6)? Wait A0->T1(5)+A1->T0(4)+A2->T2(2)+A3->T3(2) = 13!
        // Vs greedy: A0->T0(3), A1->T2(6), A2->T1(4), A3->T3(2) = 15.
        var frames = new List<(string Title, string Detail, (int A, int T)[] Matched, (int A, int T)? HighlightEdge, string Note)>
        {
            ("Bipartite Agent-Task Model", "Assign each Agent A0..A3 to a distinct Task T0..T3 minimizing total cost.", [], null, "4! = 24 permutations"),
            ("Match A0 -> T0 (cost=3)", "Cheapest initial task for A0 is T0 (w=3).", [(0, 0)], (0, 0), "Running cost = 3"),
            ("A1 Wants T0 (cost=4), Blocked!", "A1's cheapest is T0 (4), next is T2 (6). Try augmenting path!", [(0, 0), (1, 2)], (1, 0), "Greedy would pay 4+6?"),
            ("Augmenting Flip: A0->T1(5), A1->T0(4)", "Flipping A0->T0 to A0->T1 & A1->T0 saves cost when A2 takes T2!", [(0, 1), (1, 0)], (0, 1), "Swap saves overall"),
            ("Match A2 -> T2 (cost=2)", "T2 is free for A2 at minimum cost 2.", [(0, 1), (1, 0), (2, 2)], (2, 2), "Running cost = 11"),
            ("Match A3 -> T3 (cost=2) => Opt = 13", "Perfect bijection found: 5 + 4 + 2 + 2 = 13 (beats greedy 15).", [(0, 1), (1, 0), (2, 2), (3, 3)], (3, 3), "Total Cost = 13"),
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                var matchedSet = snap.Matched.ToHashSet();
                var matchedA = snap.Matched.Select(x => x.A).ToHashSet();
                var matchedT = snap.Matched.Select(x => x.T).ToHashSet();

                DrawStandardTwoPanel(
                    canvas,
                    "Assignment problem",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Weighted Bipartite Graph K_{4,4}",
                    snap.Note,
                    idx == total - 1 ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "Matching & Cost Sum",
                    "Bijection",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int k = 0; k < 8; k++)
                        {
                            bool isM = k < 4 ? matchedA.Contains(k) : matchedT.Contains(k - 4);
                            var st = isM ? NodeVisState.Path : NodeVisState.Default;
                            nodes.Add(new GraphNode(nodesPos[k].Id, nodesPos[k].X, nodesPos[k].Y, nodesPos[k].Id, null, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        for (int a = 0; a < 4; a++)
                        {
                            for (int t = 0; t < 4; t++)
                            {
                                bool isM = matchedSet.Contains((a, t));
                                bool isH = snap.HighlightEdge == (a, t);
                                if (!isM && !isH && cost[a, t] > 6) continue; // keep view clean by showing low-cost candidate edges
                                var es = isM ? EdgeVisState.Path : isH ? EdgeVisState.Active : EdgeVisState.Default;
                                gEdges.Add(new GraphEdge(a, 4 + t, isM || isH ? cost[a, t].ToString() : null, es, false));
                            }
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 19f);
                    },
                    (c, r) =>
                    {
                        int sum = snap.Matched.Sum(p => cost[p.A, p.T]);
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Assigned", $"{snap.Matched.Length} / 4 pairs", RenderHelpers.Cyan),
                            ("Total Cost", sum.ToString(), idx == total - 1 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                        };
                        foreach (var (a, t) in snap.Matched)
                            rows.Add(($"A{a} <-> T{t}", $"cost = {cost[a, t]}", RenderHelpers.Emerald));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Candidate / Augment"), (RenderHelpers.Emerald, "Assigned Pair")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 19. Independent set (Min-Degree Greedy + Neighborhood Pruning)
    // =========================================================================
    private static void GenerateIndependentSet(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("0", 116, 178),
            ("1", 116, 354),
            ("2", 258, 266),
            ("3", 380, 158),
            ("4", 380, 374),
            ("5", 502, 200),
            ("6", 502, 336),
        };
        var edges = new (int U, int V)[]
        {
            (0, 2), (1, 2), (2, 3), (2, 4),
            (3, 4), (3, 5), (4, 6), (5, 6),
        };
        var adj = Enumerable.Range(0, 7).Select(_ => new List<int>()).ToArray();
        foreach (var (u, v) in edges) { adj[u].Add(v); adj[v].Add(u); }

        var selected = new HashSet<int>();
        var removed = new HashSet<int>();
        var frames = new List<(string Title, string Detail, HashSet<int> Sel, HashSet<int> Rem, int? Pick)>();
        frames.Add(("Initialize Graph G", "Find a maximal independent set S: no two vertices in S share an edge.", new HashSet<int>(), new HashSet<int>(), null));

        while (selected.Count + removed.Count < 7)
        {
            int best = -1, bestDeg = int.MaxValue;
            for (int u = 0; u < 7; u++)
            {
                if (selected.Contains(u) || removed.Contains(u)) continue;
                int deg = adj[u].Count(v => !selected.Contains(v) && !removed.Contains(v));
                if (deg < bestDeg) { bestDeg = deg; best = u; }
            }
            if (best == -1) break;

            selected.Add(best);
            var newlyRemoved = new List<int>();
            foreach (int v in adj[best])
            {
                if (!selected.Contains(v) && removed.Add(v))
                    newlyRemoved.Add(v);
            }
            frames.Add((
                $"Pick Min-Degree Vertex {best} (deg={bestDeg})",
                $"Add {best} to S; exclude closed neighborhood N({best}) = {{{string.Join(",", newlyRemoved)}}}.",
                new HashSet<int>(selected), new HashSet<int>(removed), best));
        }

        frames.Add((
            $"Maximal Independent Set |S| = {selected.Count}",
            $"S = {{{string.Join(", ", selected.OrderBy(x => x))}}} is independent; V\\S is a vertex cover.",
            new HashSet<int>(selected), new HashSet<int>(removed), null));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Independent set",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Min-Degree Independent Set",
                    $"|S| = {snap.Sel.Count}",
                    RenderHelpers.Emerald,
                    "Gallai Identity: |S|+|VC|=|V|",
                    "Stable Set",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < 7; u++)
                        {
                            var st = snap.Pick == u ? NodeVisState.Active
                                : snap.Sel.Contains(u) ? NodeVisState.Path
                                : snap.Rem.Contains(u) ? NodeVisState.Rejected
                                : NodeVisState.Default;
                            int remDeg = adj[u].Count(v => !snap.Sel.Contains(v) && !snap.Rem.Contains(v));
                            string sub = snap.Sel.Contains(u) ? "IN S" : snap.Rem.Contains(u) ? "excl" : $"deg={remDeg}";
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, sub, st));
                        }
                        var gEdges = edges.Select(e =>
                        {
                            bool dead = snap.Rem.Contains(e.U) || snap.Rem.Contains(e.V) || snap.Sel.Contains(e.U) || snap.Sel.Contains(e.V);
                            return new GraphEdge(e.U, e.V, null, dead ? EdgeVisState.Dashed : EdgeVisState.Default, false);
                        }).ToArray();
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 20f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Set S", snap.Sel.Count == 0 ? "{}" : $"{{{string.Join(",", snap.Sel.OrderBy(x => x))}}}", RenderHelpers.Emerald),
                            ("Excluded", snap.Rem.Count == 0 ? "{}" : $"{{{string.Join(",", snap.Rem.OrderBy(x => x))}}}", RenderHelpers.Rose),
                            ("Remaining", (7 - snap.Sel.Count - snap.Rem.Count).ToString(), RenderHelpers.Cyan),
                            ("Gallai Check", $"|S|={snap.Sel.Count}, |V\\S|={7 - snap.Sel.Count}", RenderHelpers.Amber),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 32f);
                    },
                    [(RenderHelpers.Cyan, "Picked Min-Deg"), (RenderHelpers.Emerald, "In Independent Set S"), (RenderHelpers.Rose, "Neighbor Excluded")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 20. Bron-Kerbosch algorithm (Maximal Cliques (R, P, X))
    // =========================================================================
    private static void GenerateBronKerbosch(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("0", 110, 268),
            ("1", 232, 160),
            ("2", 232, 376),
            ("3", 368, 268),
            ("4", 502, 168),
            ("5", 502, 368),
        };
        var edges = new (int U, int V)[]
        {
            (0, 1), (0, 2), (1, 2),
            (1, 3), (2, 3),
            (3, 4), (3, 5), (4, 5),
        };
        var adj = Enumerable.Range(0, 6).Select(_ => new HashSet<int>()).ToArray();
        foreach (var (u, v) in edges) { adj[u].Add(v); adj[v].Add(u); }

        var trace = new List<(string Title, string Detail, int[] R, int[] P, int[] X, List<string> Cliques, int? Active)>();
        var foundCliques = new List<string>();

        string FmtSet(IEnumerable<int> s) => "{" + string.Join(",", s.OrderBy(x => x)) + "}";

        void Bk(HashSet<int> R, HashSet<int> P, HashSet<int> X, string note)
        {
            trace.Add((
                P.Count == 0 && X.Count == 0 ? $"Maximal Clique {FmtSet(R)}!" : $"Recurse R={FmtSet(R)}",
                note,
                R.OrderBy(x => x).ToArray(), P.OrderBy(x => x).ToArray(), X.OrderBy(x => x).ToArray(),
                new List<string>(foundCliques), R.Count > 0 ? R.Last() : null));

            if (P.Count == 0 && X.Count == 0)
            {
                foundCliques.Add(FmtSet(R));
                trace[^1] = (
                    $"Maximal Clique {FmtSet(R)}!",
                    $"P=empty and X=empty -> report maximal clique {FmtSet(R)}.",
                    R.OrderBy(x => x).ToArray(), [], [], new List<string>(foundCliques), null);
                return;
            }

            foreach (int v in P.OrderBy(x => x).ToArray())
            {
                var rNext = new HashSet<int>(R) { v };
                var pNext = new HashSet<int>(P.Where(u => adj[v].Contains(u)));
                var xNext = new HashSet<int>(X.Where(u => adj[v].Contains(u)));
                Bk(rNext, pNext, xNext, $"Branch on v={v}: P' = P intersect N({v}) = {FmtSet(pNext)}.");
                P.Remove(v);
                X.Add(v);
            }
        }

        Bk(new HashSet<int>(), new HashSet<int> { 0, 1, 2, 3, 4, 5 }, new HashSet<int>(), "Start with R={}, P={0..5}, X={}.");
        // Trim or keep concise (~9-11 frames)
        var compact = trace.Count > 10 ? trace.Where((_, idx) => idx == 0 || idx % 2 == 1 || trace[idx].Title.StartsWith("Maximal")).Take(10).ToList() : trace;
        if (compact[^1].Cliques.Count < foundCliques.Count)
            compact.Add(("Enumeration Complete", $"Found all {foundCliques.Count} maximal cliques: {string.Join(", ", foundCliques)}.", [], [], [0, 1, 2, 3, 4, 5], foundCliques, null));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < compact.Count; i++)
        {
            var snap = compact[i];
            int idx = i;
            int total = compact.Count;
            int delay = i == compact.Count - 1 ? 2600 : 1000;
            steps.Add((delay, (canvas, _, _) =>
            {
                var rSet = snap.R.ToHashSet();
                var pSet = snap.P.ToHashSet();
                var xSet = snap.X.ToHashSet();

                DrawStandardTwoPanel(
                    canvas,
                    "Bron-Kerbosch algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Maximal Clique Search (R, P, X)",
                    $"Cliques: {snap.Cliques.Count}",
                    RenderHelpers.Emerald,
                    "Recursion Sets & Output",
                    "Backtracking",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < 6; u++)
                        {
                            var st = rSet.Contains(u) ? NodeVisState.Path
                                : pSet.Contains(u) ? NodeVisState.Active
                                : xSet.Contains(u) ? NodeVisState.Rejected
                                : NodeVisState.Default;
                            string sub = rSet.Contains(u) ? "R" : pSet.Contains(u) ? "P" : xSet.Contains(u) ? "X" : "-";
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, sub, st));
                        }
                        var gEdges = edges.Select(e =>
                        {
                            bool inR = rSet.Contains(e.U) && rSet.Contains(e.V);
                            return new GraphEdge(e.U, e.V, null, inR ? EdgeVisState.Path : EdgeVisState.Default, false);
                        }).ToArray();
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("R (Clique)", FmtSet(snap.R), RenderHelpers.Emerald),
                            ("P (Cand)", FmtSet(snap.P), RenderHelpers.Cyan),
                            ("X (Excl)", FmtSet(snap.X), RenderHelpers.Rose),
                            ("Found", snap.Cliques.Count == 0 ? "none yet" : string.Join(" ", snap.Cliques), RenderHelpers.Amber),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 32f);
                    },
                    [(RenderHelpers.Emerald, "R (In Clique)"), (RenderHelpers.Cyan, "P (Candidates)"), (RenderHelpers.Rose, "X (Excluded)")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 21. Transitive reduction
    // =========================================================================
    private static void GenerateTransitiveReduction(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("0", 96, 268),
            ("1", 226, 158),
            ("2", 226, 378),
            ("3", 386, 268),
            ("4", 514, 268),
        };
        var edges = new (int U, int V, bool Redundant, string Via)[]
        {
            (0, 1, false, ""),
            (1, 2, false, ""),
            (0, 2, true, "0 -> 1 -> 2"),
            (1, 3, false, ""),
            (2, 3, false, ""),
            (0, 3, true, "0 -> 1 -> 3"),
            (3, 4, false, ""),
            (2, 4, true, "2 -> 3 -> 4"),
            (0, 4, true, "0 -> 1 -> 3 -> 4"),
        };

        var frames = new List<(string Title, string Detail, int? CheckingIdx, HashSet<int> Removed)>();
        frames.Add(("Input DAG (9 Edges)", "Preserve identical reachability (transitive closure) with minimum edges.", null, []));

        var removed = new HashSet<int>();
        for (int i = 0; i < edges.Length; i++)
        {
            var e = edges[i];
            if (e.Redundant)
            {
                frames.Add((
                    $"Test Edge {e.U} -> {e.V}",
                    $"Found alternate path {e.Via} of length >= 2. Edge {e.U}->{e.V} is redundant!",
                    i, new HashSet<int>(removed)));
                removed.Add(i);
            }
            else if (i == 0 || i == 3)
            {
                frames.Add((
                    $"Keep Essential Edge {e.U} -> {e.V}",
                    $"No path of length >= 2 connects {e.U} to {e.V}. Must retain.",
                    i, new HashSet<int>(removed)));
            }
        }
        frames.Add(("Transitive Reduction Complete (Hasse DAG)", $"Reduced 9 edges -> {edges.Length - removed.Count} essential edges with same closure.", null, removed));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1050;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Transitive reduction",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "DAG Reachability Pruning",
                    $"Edges: {edges.Length - snap.Removed.Count} / {edges.Length}",
                    RenderHelpers.Emerald,
                    "Edge Status",
                    "Hasse Diagram",
                    (c, r) =>
                    {
                        var nodes = coords.Select(p => new GraphNode(p.Id, p.X, p.Y, p.Id, null, NodeVisState.Visited)).ToArray();
                        var gEdges = new List<GraphEdge>();
                        for (int ei = 0; ei < edges.Length; ei++)
                        {
                            if (snap.Removed.Contains(ei)) continue;
                            var (u, v, red, _) = edges[ei];
                            var es = snap.CheckingIdx == ei
                                ? (red ? EdgeVisState.Rejected : EdgeVisState.Path)
                                : EdgeVisState.Default;
                            float curve = (u == 0 && v == 4) ? -58f : (u == 0 && v == 3) ? -22f : (u == 2 && v == 4) ? 32f : 0f;
                            gEdges.Add(new GraphEdge(u, v, null, es, true, curve));
                        }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Essential", $"{edges.Count(x => !x.Redundant)} edges", RenderHelpers.Emerald),
                            ("Pruned", $"{snap.Removed.Count} / 4 redundant", RenderHelpers.Rose),
                        };
                        for (int ei = 0; ei < edges.Length; ei++)
                        {
                            var e = edges[ei];
                            if (!e.Redundant) continue;
                            bool pr = snap.Removed.Contains(ei);
                            rows.Add(($"{e.U} -> {e.V}", pr ? $"PRUNED ({e.Via})" : "redundant", pr ? RenderHelpers.Rose : RenderHelpers.Amber));
                        }
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Emerald, "Essential Edge"), (RenderHelpers.Rose, "Redundant Edge Pruned")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 22. Cuthill-McKee algorithm (Degree-Sorted BFS Bandwidth Reduction)
    // =========================================================================
    private static void GenerateCuthillMckee(string outputPath)
    {
        // 6-vertex graph whose initial numbering 0..5 has wide bandwidth (0 connected to 5, etc.)
        int n = 6;
        int[][] adj =
        [
            [3, 5],       // 0 (deg 2)
            [2, 4, 5],    // 1 (deg 3)
            [1, 4],       // 2 (deg 2)
            [0, 5],       // 3 (deg 2)
            [1, 2],       // 4 (deg 2)
            [0, 1, 3],    // 5 (deg 3)
        ];

        int Bandwidth(int[] order)
        {
            var pos = new int[n];
            for (int i = 0; i < n; i++) pos[order[i]] = i;
            int bw = 0;
            for (int u = 0; u < n; u++)
                foreach (int v in adj[u])
                    bw = Math.Max(bw, Math.Abs(pos[u] - pos[v]));
            return bw;
        }

        // Run real Cuthill-McKee from min-degree peripheral node 4 (deg 2)
        int[] origOrder = [0, 1, 2, 3, 4, 5];
        var visited = new bool[n];
        var cmOrder = new List<int> { 4 };
        visited[4] = true;

        var snapshots = new List<(string Title, string Detail, int[] Order, int? Active)>();
        snapshots.Add(($"Initial Order [0..5] (bw={Bandwidth(origOrder)})", "Sparse matrix has non-zeros far from main diagonal (bandwidth = 5).", origOrder, null));
        snapshots.Add(("Start at Min-Degree Vertex 4 (deg=2)", "Pick peripheral low-degree vertex 4 as BFS root; R = [4].", cmOrder.ToArray(), 4));

        int ptr = 0;
        while (ptr < cmOrder.Count)
        {
            int u = cmOrder[ptr++];
            var nbrs = adj[u].Where(v => !visited[v]).OrderBy(v => adj[v].Length).ThenBy(v => v).ToList();
            foreach (int v in nbrs)
            {
                visited[v] = true;
                cmOrder.Add(v);
            }
            if (nbrs.Count > 0)
            {
                snapshots.Add((
                    $"Expand {u}: Append [{string.Join(",", nbrs)}]",
                    $"Sorted unvisited neighbors of {u} by ascending degree; R = [{string.Join(",", cmOrder)}].",
                    cmOrder.ToArray(), u));
            }
        }

        int[] finalCm = cmOrder.ToArray();
        int[] rcm = finalCm.Reverse().ToArray();
        snapshots.Add(($"Cuthill-McKee Complete (bw={Bandwidth(finalCm)})", $"Permutation [{string.Join(",", finalCm)}] reduces bandwidth 5 -> {Bandwidth(finalCm)}!", finalCm, null));
        snapshots.Add(($"Reverse Cuthill-McKee (bw={Bandwidth(rcm)})", $"Reversing yields RCM [{string.Join(",", rcm)}], reducing factorization fill-in.", rcm, null));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < snapshots.Count; i++)
        {
            var snap = snapshots[i];
            int idx = i;
            int total = snapshots.Count;
            int delay = i == snapshots.Count - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                int k = snap.Order.Length;
                int bw = k == n ? Bandwidth(snap.Order) : 0;
                DrawStandardTwoPanel(
                    canvas,
                    "Cuthill-McKee algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Permuted Sparsity Matrix A[pi(i), pi(j)]",
                    k == n ? $"Bandwidth = {bw}" : $"Ordered {k}/6",
                    bw <= 3 && k == n ? RenderHelpers.Emerald : RenderHelpers.Amber,
                    "Degree-Sorted BFS Order",
                    "Sparse Matrix",
                    (c, r) =>
                    {
                        int sz = snap.Order.Length;
                        string[] hdrs = snap.Order.Select(v => v.ToString()).ToArray();
                        var cells = new string[sz, sz];
                        var fills = new SKColor[sz, sz];
                        for (int rr = 0; rr < sz; rr++)
                        {
                            for (int cc = 0; cc < sz; cc++)
                            {
                                int u = snap.Order[rr], v = snap.Order[cc];
                                bool nz = u == v || adj[u].Contains(v);
                                cells[rr, cc] = u == v ? "D" : nz ? "1" : ".";
                                fills[rr, cc] = u == v ? RenderHelpers.Cyan
                                    : nz ? RenderHelpers.Emerald
                                    : RenderHelpers.NodeDefault;
                            }
                        }
                        VisualizerPrimitives.DrawMatrixGrid(c, r, hdrs, hdrs, cells, fills);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Order R", $"[{string.Join(",", snap.Order)}]", RenderHelpers.Cyan),
                            ("Active u", snap.Active.HasValue ? snap.Active.Value.ToString() : "-", RenderHelpers.Amber),
                            ("Bandwidth", k == n ? bw.ToString() : "building...", bw <= 3 && k == n ? RenderHelpers.Emerald : RenderHelpers.Amber),
                        };
                        for (int v = 0; v < n; v++)
                            rows.Add(($"deg({v})", adj[v].Length.ToString(), null));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "Main Diagonal"), (RenderHelpers.Emerald, "Non-Zero Entry A_ij")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 23. Lowest common ancestor (Binary Lifting)
    // =========================================================================
    private static void GenerateLowestCommonAncestor(string outputPath)
    {
        // 9-node rooted tree
        var treeCoords = new (string Label, float X, float Y, int? Parent, int Depth)[]
        {
            ("0", 296, 146, null, 0),
            ("1", 190, 218, 0, 1),
            ("2", 404, 218, 0, 1),
            ("3", 122, 294, 1, 2),
            ("4", 252, 294, 1, 2),
            ("5", 358, 294, 2, 2),
            ("6", 464, 294, 2, 2),
            ("7", 122, 374, 3, 3),
            ("8", 252, 374, 4, 3),
        };
        // Query LCA(u=7, v=6): depth[7]=3, depth[6]=2 -> wait let's query LCA(7, 4) or LCA(7, 8) -> LCA(7, 8) = 1!
        // Let's query LCA(u=7, v=6)? No, LCA(7, 4) = 1 has unequal depths (3 vs 2)! That demonstrates BOTH depth alignment AND binary lifting!
        // Wait: depth[7]=3, depth[4]=2 => lift 7 by 1 to 3 (depth 2) -> both at depth 2 (3 vs 4) -> lift both by 2^0=1 to 1 == 1! LCA = 1.
        // Or even deeper: if 8 is child of 4, and we query LCA(7, 8), they both start at depth 3 -> let's query LCA(7, 4) so depth alignment is shown!
        var frames = new List<(string Title, string Detail, int U, int V, int? Lca, string LiftOp)>
        {
            ("Query LCA(u=7, v=4) via Binary Lifting", "Precomputed up[x][k] = 2^k-th ancestor. depth[7]=3, depth[4]=2.", 7, 4, null, "Init query"),
            ("Step 1: Check Depth Difference |3 - 2| = 1", "u=7 is deeper than v=4. Lift u up by 2^0 = 1 step to align depths.", 7, 4, null, "diff = 1 (bit 0)"),
            ("Aligned at Depth 2: u = 3, v = 4", "Moved u from 7 -> up[7][0] = 3. Now depth[3] == depth[4] == 2.", 3, 4, null, "u = up[7][0] = 3"),
            ("Step 2: Try Jump k=1 (2^1=2 steps)", "up[3][1]=0 == up[4][1]=0 (overshoots/equal); do NOT jump.", 3, 4, null, "k=1: skip (0 == 0)"),
            ("Step 3: Try Jump k=0 (2^0=1 step)", "up[3][0]=1 == up[4][0]=1 (equal); parent up[3][0]=1 is the LCA!", 3, 4, 1, "k=0: LCA = up[3][0]"),
            ("LCA(7, 4) = 1 Found in O(log n)!", "Distance(7, 4) = depth[7]+depth[4]-2*depth[1] = 3+2-2(1) = 3 edges.", 7, 4, 1, "dist = 3 edges"),
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1150;
            steps.Add((delay, (canvas, _, _) =>
            {
                DrawStandardTwoPanel(
                    canvas,
                    "Lowest common ancestor",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Rooted Tree + Binary Lifting",
                    snap.LiftOp,
                    snap.Lca.HasValue ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "up[x][k] Ancestor Table",
                    "Query(7, 4)",
                    (c, r) =>
                    {
                        var tNodes = new List<TreeNodeVis>();
                        for (int n = 0; n < treeCoords.Length; n++)
                        {
                            var st = snap.Lca == n ? NodeVisState.Path
                                : snap.U == n ? NodeVisState.Active
                                : snap.V == n ? NodeVisState.Queued
                                : NodeVisState.Default;
                            string sub = snap.Lca == n ? "LCA"
                                : snap.U == n ? $"u(d{treeCoords[n].Depth})"
                                : snap.V == n ? $"v(d{treeCoords[n].Depth})"
                                : $"d={treeCoords[n].Depth}";
                            tNodes.Add(new TreeNodeVis(treeCoords[n].X, treeCoords[n].Y, treeCoords[n].Label, sub, st, treeCoords[n].Parent));
                        }
                        VisualizerPrimitives.DrawTree(c, r, tNodes, 18f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Pointer u", $"{snap.U} (depth {treeCoords[snap.U].Depth})", RenderHelpers.Cyan),
                            ("Pointer v", $"{snap.V} (depth {treeCoords[snap.V].Depth})", RenderHelpers.Amber),
                            ("up[7][0], [1]", "3 , 1", null),
                            ("up[3][0], [1]", "1 , 0", null),
                            ("up[4][0], [1]", "1 , 0", null),
                            ("Result LCA", snap.Lca.HasValue ? snap.Lca.Value.ToString() : "computing...", snap.Lca.HasValue ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 30f);
                    },
                    [(RenderHelpers.Cyan, "Pointer u"), (RenderHelpers.Amber, "Pointer v"), (RenderHelpers.Emerald, "Lowest Common Ancestor")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 24. Nearest neighbour algorithm (Greedy TSP)
    // =========================================================================
    private static void GenerateNearestNeighbour(string outputPath)
    {
        var cities = new (string Id, float X, float Y)[]
        {
            ("A", 110, 260),
            ("B", 220, 152),
            ("C", 360, 168),
            ("D", 498, 252),
            ("E", 390, 382),
            ("F", 204, 376),
        };
        int n = cities.Length;
        int Dist(int i, int j)
        {
            double dx = cities[i].X - cities[j].X;
            double dy = cities[i].Y - cities[j].Y;
            return (int)Math.Round(Math.Sqrt(dx * dx + dy * dy) / 10.0);
        }

        var visited = new bool[n];
        var tour = new List<int> { 0 };
        visited[0] = true;
        int totalDist = 0;

        var frames = new List<(string Title, string Detail, int[] Tour, int? Cand, int Cost)>();
        frames.Add(("Start TSP Tour at City A", "Nearest Neighbour greedily moves to the closest unvisited city.", tour.ToArray(), null, 0));

        while (tour.Count < n)
        {
            int u = tour[^1];
            int best = -1, bestD = int.MaxValue;
            for (int v = 0; v < n; v++)
            {
                if (!visited[v])
                {
                    int d = Dist(u, v);
                    if (d < bestD) { bestD = d; best = v; }
                }
            }
            visited[best] = true;
            tour.Add(best);
            totalDist += bestD;
            frames.Add((
                $"Move {cities[u].Id} -> {cities[best].Id} (d={bestD})",
                $"Closest unvisited city from {cities[u].Id} is {cities[best].Id}. Cumulative cost = {totalDist}.",
                tour.ToArray(), best, totalDist));
        }

        int closeD = Dist(tour[^1], 0);
        totalDist += closeD;
        tour.Add(0);
        frames.Add((
            $"Close Tour {cities[tour[^2]].Id} -> A (d={closeD})",
            $"Complete tour {string.Join(" -> ", tour.Select(x => cities[x].Id))}. Total length = {totalDist}.",
            tour.ToArray(), 0, totalDist));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1050;
            steps.Add((delay, (canvas, _, _) =>
            {
                var tourEdges = new HashSet<(int, int)>();
                for (int k = 0; k + 1 < snap.Tour.Length; k++)
                    tourEdges.Add((snap.Tour[k], snap.Tour[k + 1]));
                var visSet = snap.Tour.ToHashSet();

                DrawStandardTwoPanel(
                    canvas,
                    "Nearest neighbour algorithm",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    "Greedy TSP Tour Construction",
                    $"Cost = {snap.Cost}",
                    idx == total - 1 ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                    "Tour Sequence & Distances",
                    "O(N^2) Heuristic",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < n; u++)
                        {
                            var st = snap.Tour[^1] == u ? NodeVisState.Active
                                : visSet.Contains(u) ? NodeVisState.Path
                                : NodeVisState.Default;
                            nodes.Add(new GraphNode(cities[u].Id, cities[u].X, cities[u].Y, cities[u].Id, u == 0 ? "start" : null, st));
                        }
                        var gEdges = new List<GraphEdge>();
                        for (int u = 0; u < n; u++)
                            for (int v = 0; v < n; v++)
                            {
                                if (u == v) continue;
                                if (tourEdges.Contains((u, v)))
                                    gEdges.Add(new GraphEdge(u, v, Dist(u, v).ToString(), EdgeVisState.Path, true));
                                else if (u < v && (u == snap.Tour[^1] || v == snap.Tour[^1]))
                                    gEdges.Add(new GraphEdge(u, v, null, EdgeVisState.Dashed, false));
                            }
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 20f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("Tour", string.Join(" -> ", snap.Tour.Select(x => cities[x].Id)), RenderHelpers.Emerald),
                            ("Total Cost", snap.Cost.ToString(), RenderHelpers.Cyan),
                        };
                        for (int k = 0; k + 1 < snap.Tour.Length; k++)
                            rows.Add(($"{cities[snap.Tour[k]].Id} -> {cities[snap.Tour[k + 1]].Id}", $"d = {Dist(snap.Tour[k], snap.Tour[k + 1])}", null));
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 28f);
                    },
                    [(RenderHelpers.Cyan, "Current City"), (RenderHelpers.Emerald, "Visited / Tour Edge")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 25. Graph and Pathfinding Algorithms (Category Guide Overview)
    // =========================================================================
    private static void GenerateGraphAndPathfindingGuide(string outputPath)
    {
        var coords = new (string Id, float X, float Y)[]
        {
            ("S", 84, 268),
            ("A", 224, 158),
            ("B", 224, 378),
            ("C", 386, 158),
            ("D", 386, 378),
            ("T", 518, 268),
        };
        var edges = new (int U, int V, int W)[]
        {
            (0, 1, 4), (0, 2, 2),
            (1, 2, 1), (1, 3, 5),
            (2, 4, 3), (3, 4, 2),
            (3, 5, 3), (4, 5, 4),
        };

        var frames = new List<(string Title, string Detail, string Pillar, int Stage, int[] ActiveNodes, (int, int)[] ActiveEdges, string Metric)>
        {
            ("1. Traversal: BFS Layer-Order", "Breadth-First Search visits vertices by hop distance from S in O(V + E).", "BFS", 0, [0, 1, 2], [(0, 1), (0, 2)], "Hops(S->T) = 3"),
            ("2. Traversal: DFS & Topological Order", "Depth-First Search explores deep subtrees; underpins SCCs and DAG order.", "DFS / SCC", 0, [0, 1, 3, 5], [(0, 1), (1, 3), (3, 5)], "Order: S,A,C,T"),
            ("3. Shortest Path: Dijkstra Relaxation", "Greedy priority queue relaxes weights >= 0: S -> B -> D -> T (cost=9).", "Shortest Path", 1, [0, 2, 4, 5], [(0, 2), (2, 4), (4, 5)], "Min Cost = 9"),
            ("4. Spanning Tree: Prim's MST", "Connects all 6 vertices with minimum total edge weight (2+1+3+2+3 = 11).", "MST", 2, [0, 1, 2, 3, 4, 5], [(0, 2), (2, 1), (2, 4), (4, 3), (3, 5)], "MST Weight = 11"),
            ("5. Network Flow: Max-Flow / Min-Cut", "Augmenting paths push 6 units S -> T saturating outgoing capacities from S.", "Max Flow", 3, [0, 1, 2, 3, 4, 5], [(0, 1), (0, 2), (1, 3), (2, 4), (3, 5), (4, 5)], "Max Flow = 6"),
            ("6. Unified Graph Toolkit Summary", "Choose BFS/DFS (structure), Dijkstra/BF (paths), MST (trees), Dinic (flow).", "Overview", 4, [0, 2, 4, 5], [(0, 2), (2, 4), (4, 5)], "4 Core Pillars"),
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Count; i++)
        {
            var snap = frames[i];
            int idx = i;
            int total = frames.Count;
            int delay = i == frames.Count - 1 ? 2600 : 1200;
            steps.Add((delay, (canvas, _, _) =>
            {
                var nSet = snap.ActiveNodes.ToHashSet();
                var eSet = snap.ActiveEdges.ToHashSet();

                DrawStandardTwoPanel(
                    canvas,
                    "Graph and Pathfinding Algorithms",
                    idx,
                    total,
                    snap.Title,
                    snap.Detail,
                    $"Shared Network - {snap.Pillar}",
                    snap.Metric,
                    RenderHelpers.Emerald,
                    "4 Pillars of Graph Algorithms",
                    "Category Guide",
                    (c, r) =>
                    {
                        var nodes = new List<GraphNode>();
                        for (int u = 0; u < 6; u++)
                        {
                            var st = nSet.Contains(u) ? NodeVisState.Path : NodeVisState.Default;
                            nodes.Add(new GraphNode(coords[u].Id, coords[u].X, coords[u].Y, coords[u].Id, u == 0 ? "SRC" : u == 5 ? "SNK" : null, st));
                        }
                        var gEdges = edges.Select(e =>
                        {
                            bool act = eSet.Contains((e.U, e.V)) || eSet.Contains((e.V, e.U));
                            return new GraphEdge(e.U, e.V, e.W.ToString(), act ? EdgeVisState.Path : EdgeVisState.Default, snap.Stage != 2);
                        }).ToArray();
                        VisualizerPrimitives.DrawGraph(c, r, nodes, gEdges, 21f);
                    },
                    (c, r) =>
                    {
                        var rows = new List<(string, string, SKColor?)>
                        {
                            ("1. Traversal", "BFS / DFS / SCC  O(V+E)", snap.Stage == 0 ? RenderHelpers.Cyan : RenderHelpers.Emerald),
                            ("2. Shortest", "Dijkstra / BF / Johnson", snap.Stage == 1 ? RenderHelpers.Cyan : (snap.Stage > 1 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)),
                            ("3. MST", "Prim / Kruskal  O(E log V)", snap.Stage == 2 ? RenderHelpers.Cyan : (snap.Stage > 2 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)),
                            ("4. Max Flow", "Edmonds-Karp / Dinic", snap.Stage == 3 ? RenderHelpers.Cyan : (snap.Stage > 3 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)),
                            ("Active Output", snap.Metric, RenderHelpers.Amber),
                        };
                        VisualizerPrimitives.DrawKeyValueLines(c, r, r.Top + 48f, rows, 32f);
                    },
                    [(RenderHelpers.Cyan, "Active Pillar"), (RenderHelpers.Emerald, "Selected Nodes / Edges"), (RenderHelpers.Amber, "Live Metric")]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }
}

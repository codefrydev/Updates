namespace AlgoSimCore;

public sealed record GraphNode(int Id, double X, double Y, string? Tag = null);

public sealed record GraphEdge(int From, int To, int Weight);

public enum GraphEdgeState
{
    Default,
    Relaxed,
    Rejected,
    Path
}

public sealed record DijkstraStep(
    int StepNumber,
    string Title,
    string Detail,
    IReadOnlyDictionary<int, int> Dist,
    IReadOnlyDictionary<int, int> Prev,
    IReadOnlyList<(int Node, int Dist)> QueueItems,
    int? ActiveNode,
    (int From, int To)? ActiveEdge,
    GraphEdgeState ActiveEdgeState,
    IReadOnlySet<int> SettledNodes,
    IReadOnlySet<int> HighlightedNodes,
    IReadOnlyList<int> FinalPath);

public static class DijkstraEngine
{
    public static GraphNode[] DefaultNodes { get; } =
    [
        new(0, 95, 210, "SRC"),
        new(1, 255, 100),
        new(2, 225, 315),
        new(3, 420, 100),
        new(4, 395, 315),
        new(5, 530, 210, "DST"),
    ];

    public static GraphEdge[] DefaultEdges { get; } =
    [
        new(0, 1, 4),
        new(0, 2, 1),
        new(2, 1, 2),
        new(1, 3, 5),
        new(1, 4, 3),
        new(2, 3, 8),
        new(2, 4, 6),
        new(3, 5, 2),
        new(4, 5, 3),
    ];

    public static IReadOnlyList<DijkstraStep> Run(
        IReadOnlyList<GraphNode> nodes,
        IReadOnlyList<GraphEdge> edges,
        int source = 0,
        int target = 5)
    {
        var adj = nodes.ToDictionary(n => n.Id, _ => new List<GraphEdge>());
        foreach (var e in edges)
        {
            if (e.Weight < 0)
                throw new InvalidOperationException("Dijkstra requires non-negative edge weights.");
            adj[e.From].Add(e);
        }

        var dist = new Dictionary<int, int> { [source] = 0 };
        var prev = new Dictionary<int, int>();
        var pq = new List<(int Node, int Dist)>();
        var settled = new HashSet<int>();
        var steps = new List<DijkstraStep>();
        int stepNum = 0;

        void AddStep(
            string title,
            string detail,
            int? activeNode = null,
            (int From, int To)? activeEdge = null,
            GraphEdgeState activeEdgeState = GraphEdgeState.Default,
            IEnumerable<int>? highlighted = null,
            IReadOnlyList<int>? finalPath = null)
        {
            var sortedQueue = pq
                .OrderBy(x => x.Dist)
                .ThenBy(x => x.Node)
                .ToList();

            steps.Add(new DijkstraStep(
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
                HighlightedNodes: highlighted is null ? new HashSet<int>() : new HashSet<int>(highlighted),
                FinalPath: finalPath ?? []));
        }

        pq.Add((source, 0));
        AddStep(
            "Initialize",
            $"Set dist[{source}] = 0, others = INF. Enqueue ({source}, 0).",
            activeNode: source,
            highlighted: [source]);

        bool targetReached = false;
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
                    activeNode: u);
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
                    finalPath: path);
                targetReached = true;
                break;
            }

            AddStep(
                $"Pop node {u} (dist = {d})",
                $"Inspect outgoing edges from {u} to relax neighbors.",
                activeNode: u);

            foreach (var edge in adj[u])
            {
                int alt = d + edge.Weight;
                int oldDist = dist.GetValueOrDefault(edge.To, int.MaxValue);
                string oldStr = oldDist == int.MaxValue ? "INF" : oldDist.ToString();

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
                        activeEdgeState: GraphEdgeState.Relaxed,
                        highlighted: [edge.To]);
                }
                else
                {
                    AddStep(
                        $"Check {u} -> {edge.To} (w={edge.Weight})",
                        $"{d} + {edge.Weight} = {alt} >= {oldStr}. Keep dist[{edge.To}] = {oldStr}.",
                        activeNode: u,
                        activeEdge: (u, edge.To),
                        activeEdgeState: GraphEdgeState.Rejected);
                }
            }

            settled.Add(u);
        }

        if (!targetReached)
        {
            AddStep(
                $"Target {target} unreachable",
                $"Queue exhausted without reaching node {target}.");
        }

        return steps;
    }

    private static List<int> ReconstructPath(IReadOnlyDictionary<int, int> prev, int source, int target)
    {
        var path = new List<int>();
        if (source != target && !prev.ContainsKey(target))
            return path;

        for (int curr = target; ; curr = prev[curr])
        {
            path.Add(curr);
            if (curr == source)
                break;
        }

        path.Reverse();
        return path;
    }
}

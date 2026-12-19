namespace AlgoSimCore;

public static class GraphFamilyEngine
{
    public static IReadOnlyList<DijkstraStep> Run(
        string algoSlug,
        IReadOnlyList<GraphNode> nodes,
        IReadOnlyList<GraphEdge> edges,
        int source,
        int target)
    {
        return algoSlug switch
        {
            "breadth-first-search" or "bfs" => RunBfs(nodes, edges, source, target),
            "depth-first-search" or "dfs" => RunDfs(nodes, edges, source, target),
            "bellman-ford-algorithm" => RunBellmanFord(nodes, edges, source, target),
            "prims-algorithm" => RunPrim(nodes, edges, source),
            _ => DijkstraEngine.Run(nodes, edges, source, target)
        };
    }

    private static IReadOnlyList<DijkstraStep> RunBfs(
        IReadOnlyList<GraphNode> nodes,
        IReadOnlyList<GraphEdge> edges,
        int source,
        int target)
    {
        var adj = nodes.ToDictionary(n => n.Id, _ => new List<int>());
        foreach (var e in edges)
        {
            adj[e.From].Add(e.To);
            if (!adj[e.To].Contains(e.From))
                adj[e.To].Add(e.From);
        }

        var dist = new Dictionary<int, int> { [source] = 0 };
        var prev = new Dictionary<int, int>();
        var queue = new Queue<int>();
        var visited = new HashSet<int>();
        var steps = new List<DijkstraStep>();
        int stepNum = 0;

        void Add(string title, string detail, int? active = null, (int, int)? edge = null, GraphEdgeState es = GraphEdgeState.Default, int[]? hl = null, int[]? path = null)
        {
            steps.Add(new DijkstraStep(
                stepNum++, title, detail,
                new Dictionary<int, int>(dist),
                new Dictionary<int, int>(prev),
                queue.Select(x => (x, dist[x])).ToList(),
                active, edge, es,
                new HashSet<int>(visited),
                hl is null ? [] : new HashSet<int>(hl),
                path ?? []));
        }

        queue.Enqueue(source);
        Add("Initialize BFS", $"Enqueue source {source} with hop distance 0.", source, hl: [source]);

        while (queue.TryDequeue(out int u))
        {
            visited.Add(u);
            if (u == target)
            {
                var path = Reconstruct(prev, source, target);
                Add($"Reached Target {target}", $"BFS shortest hop path: {string.Join(" -> ", path)} ({dist[u]} hops).", u, path: [.. path]);
                return steps;
            }

            Add($"Dequeue {u} (hops={dist[u]})", $"Explore unvisited neighbors of {u}.", u);
            foreach (int v in adj[u])
            {
                if (!dist.ContainsKey(v))
                {
                    dist[v] = dist[u] + 1;
                    prev[v] = u;
                    queue.Enqueue(v);
                    Add($"Discover {v}", $"Set dist[{v}] = {dist[v]}, parent = {u}, enqueue {v}.", u, (u, v), GraphEdgeState.Relaxed, [v]);
                }
            }
        }

        Add("BFS Complete", "Explored all reachable vertices.");
        return steps;
    }

    private static IReadOnlyList<DijkstraStep> RunDfs(
        IReadOnlyList<GraphNode> nodes,
        IReadOnlyList<GraphEdge> edges,
        int source,
        int target)
    {
        var adj = nodes.ToDictionary(n => n.Id, _ => new List<int>());
        foreach (var e in edges)
            adj[e.From].Add(e.To);

        var dist = new Dictionary<int, int> { [source] = 0 };
        var prev = new Dictionary<int, int>();
        var stack = new Stack<int>();
        var visited = new HashSet<int>();
        var steps = new List<DijkstraStep>();
        int stepNum = 0;

        void Add(string title, string detail, int? active = null, (int, int)? edge = null, GraphEdgeState es = GraphEdgeState.Default, int[]? hl = null, int[]? path = null)
        {
            steps.Add(new DijkstraStep(
                stepNum++, title, detail,
                new Dictionary<int, int>(dist),
                new Dictionary<int, int>(prev),
                stack.Select(x => (x, dist.GetValueOrDefault(x, 0))).ToList(),
                active, edge, es,
                new HashSet<int>(visited),
                hl is null ? [] : new HashSet<int>(hl),
                path ?? []));
        }

        stack.Push(source);
        Add("Initialize DFS", $"Push source {source} onto stack.", source, hl: [source]);

        while (stack.TryPop(out int u))
        {
            if (!visited.Add(u))
                continue;

            if (u == target)
            {
                var path = Reconstruct(prev, source, target);
                Add($"Reached Target {target}", $"DFS path found: {string.Join(" -> ", path)}.", u, path: [.. path]);
                return steps;
            }

            Add($"Visit {u}", $"Popped {u} from stack; push unvisited neighbors.", u);
            foreach (int v in Enumerable.Reverse(adj[u]))
            {
                if (!visited.Contains(v))
                {
                    dist[v] = dist[u] + 1;
                    prev[v] = u;
                    stack.Push(v);
                    Add($"Push {v}", $"Push neighbor {v} from {u}.", u, (u, v), GraphEdgeState.Relaxed, [v]);
                }
            }
        }

        Add("DFS Complete", "Stack is empty.");
        return steps;
    }

    private static IReadOnlyList<DijkstraStep> RunBellmanFord(
        IReadOnlyList<GraphNode> nodes,
        IReadOnlyList<GraphEdge> edges,
        int source,
        int target)
    {
        var dist = new Dictionary<int, int> { [source] = 0 };
        var prev = new Dictionary<int, int>();
        var settled = new HashSet<int>();
        var steps = new List<DijkstraStep>();
        int stepNum = 0;

        void Add(string title, string detail, (int, int)? edge = null, GraphEdgeState es = GraphEdgeState.Default, int[]? hl = null, int[]? path = null)
        {
            steps.Add(new DijkstraStep(
                stepNum++, title, detail,
                new Dictionary<int, int>(dist),
                new Dictionary<int, int>(prev),
                [], null, edge, es,
                new HashSet<int>(settled),
                hl is null ? [] : new HashSet<int>(hl),
                path ?? []));
        }

        Add("Initialize Bellman-Ford", $"Set dist[{source}] = 0, others = INF. Run |V|-1 = {nodes.Count - 1} passes.");

        for (int pass = 1; pass <= nodes.Count - 1; pass++)
        {
            bool changed = false;
            foreach (var e in edges)
            {
                if (!dist.TryGetValue(e.From, out int du))
                    continue;
                int alt = du + e.Weight;
                int old = dist.GetValueOrDefault(e.To, int.MaxValue);
                if (alt < old)
                {
                    dist[e.To] = alt;
                    prev[e.To] = e.From;
                    changed = true;
                    Add($"Pass {pass}: Relax {e.From} -> {e.To}", $"dist[{e.To}] improved from {(old == int.MaxValue ? "INF" : old)} to {alt}.", (e.From, e.To), GraphEdgeState.Relaxed, [e.To]);
                }
            }
            if (!changed)
            {
                Add($"Pass {pass}: Early Stop", "No edges relaxed in this pass; distances converged.");
                break;
            }
        }

        var finalPath = Reconstruct(prev, source, target);
        foreach (var n in finalPath) settled.Add(n);
        Add("Bellman-Ford Complete", finalPath.Count > 0 ? $"Shortest path to {target}: {string.Join(" -> ", finalPath)} (cost={dist[target]})." : $"Target {target} unreachable.", path: [.. finalPath]);
        return steps;
    }

    private static IReadOnlyList<DijkstraStep> RunPrim(
        IReadOnlyList<GraphNode> nodes,
        IReadOnlyList<GraphEdge> edges,
        int source)
    {
        var adj = nodes.ToDictionary(n => n.Id, _ => new List<GraphEdge>());
        foreach (var e in edges)
        {
            adj[e.From].Add(e);
            adj[e.To].Add(new GraphEdge(e.To, e.From, e.Weight));
        }

        var dist = new Dictionary<int, int> { [source] = 0 };
        var prev = new Dictionary<int, int>();
        var inMst = new HashSet<int>();
        var pq = new List<(int Node, int Key)> { (source, 0) };
        var steps = new List<DijkstraStep>();
        int stepNum = 0;

        void Add(string title, string detail, int? active = null, (int, int)? edge = null, GraphEdgeState es = GraphEdgeState.Default, int[]? hl = null)
        {
            steps.Add(new DijkstraStep(
                stepNum++, title, detail,
                new Dictionary<int, int>(dist),
                new Dictionary<int, int>(prev),
                pq.OrderBy(x => x.Key).ToList(),
                active, edge, es,
                new HashSet<int>(inMst),
                hl is null ? [] : new HashSet<int>(hl),
                []));
        }

        Add("Initialize Prim's MST", $"Start MST from node {source} (key = 0).", source, hl: [source]);

        while (pq.Count > 0)
        {
            pq.Sort((a, b) => a.Key.CompareTo(b.Key));
            var (u, k) = pq[0];
            pq.RemoveAt(0);
            if (!inMst.Add(u)) continue;

            Add($"Add {u} to MST (w={k})", $"Total MST nodes: {inMst.Count}/{nodes.Count}.", u);
            foreach (var e in adj[u])
            {
                if (!inMst.Contains(e.To) && e.Weight < dist.GetValueOrDefault(e.To, int.MaxValue))
                {
                    dist[e.To] = e.Weight;
                    prev[e.To] = u;
                    pq.Add((e.To, e.Weight));
                    Add($"Update key[{e.To}] = {e.Weight}", $"Edge {u} - {e.To} (w={e.Weight}) is best cut edge to {e.To}.", u, (u, e.To), GraphEdgeState.Relaxed, [e.To]);
                }
            }
        }

        int total = prev.Keys.Sum(v => dist[v]);
        Add("MST Complete", $"Minimum spanning tree total weight = {total}.");
        return steps;
    }

    private static List<int> Reconstruct(IReadOnlyDictionary<int, int> prev, int source, int target)
    {
        var path = new List<int>();
        if (source != target && !prev.ContainsKey(target)) return path;
        for (int c = target; ; c = prev[c])
        {
            path.Add(c);
            if (c == source) break;
        }
        path.Reverse();
        return path;
    }
}

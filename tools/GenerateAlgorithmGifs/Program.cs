using System.Collections.Concurrent;

namespace GenerateAlgorithmGifs;

internal static class Program
{
    private static readonly VisualizerEntry[] Visualizers = BuildRegistry();

    private static VisualizerEntry[] BuildRegistry()
    {
        var list = new List<VisualizerEntry>
        {
            new("dijkstra", "dijkstras-algorithm.gif", DijkstraVisualizer.Generate),
            new("bfs", "breadth-first-search.gif", BfsVisualizer.Generate),
            new("binary-search", "binary-search-algorithm.gif", BinarySearchVisualizer.Generate),
            new("quicksort", "quicksort.gif", QuicksortVisualizer.Generate),
            new("merge-sort", "merge-sort.gif", MergeSortVisualizer.Generate),
            new("heapsort", "heapsort.gif", HeapsortVisualizer.Generate),
            new("insertion-sort", "insertion-sort.gif", InsertionSortVisualizer.Generate),
            new("bubble-sort", "bubble-sort.gif", BubbleSortVisualizer.Generate),
            new("selection-sort", "selection-sort.gif", SelectionSortVisualizer.Generate),
            new("counting-sort", "counting-sort.gif", CountingSortVisualizer.Generate),
            new("dfs", "depth-first-search.gif", DfsVisualizer.Generate),
            new("bellman-ford", "bellman-ford-algorithm.gif", BellmanFordVisualizer.Generate),
            new("floyd-warshall", "floyd-warshall-algorithm.gif", FloydWarshallVisualizer.Generate),
            new("prim", "prims-algorithm.gif", PrimVisualizer.Generate),
            new("topological-sort", "topological-sorting.gif", TopologicalSortVisualizer.Generate),
        };

        list.AddRange(AudioImageCodecVisualizers.All);
        list.AddRange(CompressionCodingVisualizers.All);
        list.AddRange(ContinuousOptimizationVisualizers.All);
        list.AddRange(GraphPathfindingVisualizers.All);
        list.AddRange(MetaheuristicSearchVisualizers.All);
        list.AddRange(NumericalSignalVisionVisualizers.All);
        list.AddRange(ParadigmSchedulingGuideVisualizers.All);
        list.AddRange(SearchingTreeHashVisualizers.All);
        list.AddRange(SortingSelectionVisualizers.All);

        return [.. list];
    }

    private static int Main(string[] args)
    {
        string? algoFilter = null;
        string? outputDir = null;
        bool missingOnly = false;

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] is "--algo" or "-a" && i + 1 < args.Length)
                algoFilter = args[++i];
            else if (args[i] is "--missing-only" or "-m")
                missingOnly = true;
            else if (!args[i].StartsWith('-'))
                outputDir = Path.GetFullPath(args[i]);
        }

        outputDir ??= Path.Combine(FindRepoRoot(), "static", "algorithms", "gifs");
        Directory.CreateDirectory(outputDir);

        var selected = algoFilter is null
            ? Visualizers
            : Visualizers.Where(v => v.Key.Equals(algoFilter, StringComparison.OrdinalIgnoreCase)).ToArray();

        if (selected.Length == 0)
        {
            Console.Error.WriteLine($"Unknown algorithm '{algoFilter}'. Available ({Visualizers.Length}): {string.Join(", ", Visualizers.Select(v => v.Key))}");
            return 1;
        }

        if (missingOnly)
        {
            selected = selected
                .Where(v => !File.Exists(Path.Combine(outputDir, v.FileName)))
                .ToArray();
        }

        Console.WriteLine($"Generating {selected.Length} algorithm GIF(s) into {outputDir} (total registered: {Visualizers.Length})...");

        var errors = new ConcurrentBag<string>();
        int done = 0;

        Parallel.ForEach(
            selected,
            new ParallelOptions { MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount) },
            entry =>
            {
                var path = Path.Combine(outputDir, entry.FileName);
                try
                {
                    entry.Generator(path);
                    int count = Interlocked.Increment(ref done);
                    if (count % 25 == 0 || count == selected.Length)
                        Console.WriteLine($"Progress: {count}/{selected.Length}");
                }
                catch (Exception ex)
                {
                    errors.Add($"{entry.Key} ({entry.FileName}): {ex.GetType().Name}: {ex.Message}");
                }
            });

        if (!errors.IsEmpty)
        {
            Console.Error.WriteLine($"Failed ({errors.Count}):");
            foreach (var err in errors.OrderBy(e => e, StringComparer.Ordinal))
                Console.Error.WriteLine("  " + err);
            return 1;
        }

        Console.WriteLine($"Completed all {selected.Length} GIF(s) successfully.");
        return 0;
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(Environment.CurrentDirectory);
        while (dir != null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "content")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new InvalidOperationException("Could not find repository root containing 'content/'.");
    }
}

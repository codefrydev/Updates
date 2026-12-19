---
title: "Heuristic"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Heuristic algorithms trade guaranteed optimality or completeness for speed, using domain-specific evaluation functions, greedy rules, or guided search."
tags: ["Algorithms", "Optimization"]
keywords: ["Heuristic", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/heuristic.png"
    alt: "Heuristic algorithm thumbnail"
---

A **heuristic** in computer science and mathematical optimization is a practical strategy that finds a *satisfactory* solution quickly when exact methods (such as exhaustive search or integer linear programming) are computationally intractable. Rather than exploring every possible state, a heuristic uses domain-specific structure to estimate progress or prioritize promising choices.

## Categories of Heuristics

{{< algo-sim algo="heuristic" family="optimization" gif="../../algorithms/gifs/heuristic.gif" alt="Step-by-step visualization of Heuristic" >}}

### 1. Informed Search Heuristics ($h(n)$)
In graph search algorithms like **A\*** and **Greedy Best-First Search**, a heuristic function $h(n)$ estimates the remaining cost from state $n$ to a goal state. Nodes are prioritized by:
$$f(n) = g(n) + h(n)$$
where $g(n)$ is the exact cost incurred so far.

Two mathematical properties govern optimality:
- **Admissibility**: $h(n) \le h^*(n)$ for every node $n$, where $h^*(n)$ is the true minimum remaining cost. An admissible heuristic never overestimates, guaranteeing that A\* finds an optimal path.
- **Consistency (Monotonicity)**: $h(n) \le c(n, n') + h(n')$ for every edge $(n, n')$ with step cost $c(n, n')$. Consistency ensures each node is expanded at most once in A\*.

### 2. Constructive Heuristics
Constructive heuristics build a feasible solution step-by-step using a greedy decision rule (for example, the **Nearest Neighbor** heuristic for the Traveling Salesperson Problem or **Largest Processing Time first** for job scheduling). They typically run in $O(n \log n)$ or $O(n^2)$ time, though without optimality guarantees unless proven as an approximation algorithm.

### 3. Improvement Heuristics and Metaheuristics
Starting from an initial solution, improvement heuristics iteratively apply local moves (e.g., **2-opt** edge swaps) until reaching a local optimum. **Metaheuristics**—such as Simulated Annealing, Tabu Search, and Genetic Algorithms—add mechanisms to escape local optima.

## Heuristics vs. Approximation Algorithms

| Property | Heuristic | Approximation Algorithm |
| :--- | :--- | :--- |
| **Optimality guarantee** | None (empirical quality) | Proven worst-case ratio $\rho$ |
| **Runtime** | Fast, often polynomial or budgeted | Polynomial in input size |
| **Typical use** | NP-hard routing, scheduling, AI search | Problems requiring formal bounds |

## Complexity and Trade-offs

- **Speed vs. Quality**: Stronger heuristics (closer to $h^*(n)$) dramatically reduce the search space, but computing $h(n)$ itself must be cheap—evaluating a slow heuristic at every node can outweigh the nodes saved.
- **Suboptimality**: Weighted A\* uses $f(n) = g(n) + w \cdot h(n)$ with $w > 1$ to trade optimality for speed; the resulting path cost is bounded by $w \cdot \text{OPT}$ when $h$ is admissible.
- **Local Optima**: Pure greedy or hill-climbing heuristics can get trapped in poor local optima on non-convex landscapes.

## C# Implementation

The following C# example implements A\* search on a 2D grid with a pluggable heuristic function, comparing uninformed search ($h = 0$, equivalent to Dijkstra's algorithm) against the admissible Manhattan distance heuristic:

```csharp
using System;
using System.Collections.Generic;

public readonly record struct GridPos(int Row, int Col);

public static class HeuristicSearch
{
    private static readonly GridPos[] Directions =
    [
        new(-1, 0), new(1, 0), new(0, -1), new(0, 1)
    ];

    public static double ZeroHeuristic(GridPos a, GridPos b) => 0.0;

    public static double ManhattanHeuristic(GridPos a, GridPos b) =>
        Math.Abs(a.Row - b.Row) + Math.Abs(a.Col - b.Col);

    public static (List<GridPos> Path, int NodesExpanded) FindPath(
        bool[,] walkable,
        GridPos start,
        GridPos goal,
        Func<GridPos, GridPos, double> heuristic)
    {
        int rows = walkable.GetLength(0);
        int cols = walkable.GetLength(1);

        var gScore = new Dictionary<GridPos, double> { [start] = 0.0 };
        var cameFrom = new Dictionary<GridPos, GridPos>();
        var open = new PriorityQueue<GridPos, double>();
        var closed = new HashSet<GridPos>();

        open.Enqueue(start, heuristic(start, goal));
        int expanded = 0;

        while (open.Count > 0)
        {
            GridPos current = open.Dequeue();
            if (!closed.Add(current))
            {
                continue;
            }

            expanded++;
            if (current == goal)
            {
                return (ReconstructPath(cameFrom, current), expanded);
            }

            foreach (GridPos dir in Directions)
            {
                GridPos next = new(current.Row + dir.Row, current.Col + dir.Col);
                if (next.Row < 0 || next.Row >= rows || next.Col < 0 || next.Col >= cols)
                {
                    continue;
                }
                if (!walkable[next.Row, next.Col] || closed.Contains(next))
                {
                    continue;
                }

                double tentativeG = gScore[current] + 1.0;
                if (!gScore.TryGetValue(next, out double existingG) || tentativeG < existingG)
                {
                    cameFrom[next] = current;
                    gScore[next] = tentativeG;
                    open.Enqueue(next, tentativeG + heuristic(next, goal));
                }
            }
        }

        return ([], expanded);
    }

    private static List<GridPos> ReconstructPath(Dictionary<GridPos, GridPos> cameFrom, GridPos current)
    {
        var path = new List<GridPos> { current };
        while (cameFrom.TryGetValue(current, out GridPos prev))
        {
            current = prev;
            path.Add(current);
        }
        path.Reverse();
        return path;
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})

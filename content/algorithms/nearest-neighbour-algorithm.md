---
title: "Nearest neighbour algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The nearest neighbour algorithm is a greedy heuristic for the travelling salesman problem that repeatedly visits the closest unvisited vertex."
tags: ["Algorithms", "Graphs"]
keywords: ["Nearest neighbour algorithm", "Travelling salesman problem", "Greedy heuristic", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/nearest-neighbour-algorithm.png"
    alt: "Nearest neighbour algorithm algorithm thumbnail"
---

The **nearest neighbour algorithm** is a greedy constructive heuristic for the **travelling salesman problem (TSP)**. Starting from an arbitrary vertex, it repeatedly moves to the closest unvisited vertex until all vertices have been visited, then returns to the starting vertex.

## Algorithm

{{< algo-sim algo="nearest-neighbour-algorithm" family="graph" gif="../../algorithms/gifs/nearest-neighbour-algorithm.gif" alt="Step-by-step visualization of Nearest neighbour algorithm" >}}

Given a weighted graph $G = (V, E)$ with $N = \lvert V \rvert$ vertices and a starting vertex $s \in V$:

1. Mark all vertices as unvisited, and set the current vertex $u \leftarrow s$. Mark $s$ as visited.
2. Find an unvisited vertex $v$ that minimizes the edge weight $w(u, v)$.
3. Append $v$ to the tour, mark $v$ as visited, and set $u \leftarrow v$.
4. Repeat steps 2–3 until all vertices are visited, then add edge $(u, s)$ to close the tour.

## Complexity and Properties

- **Time Complexity**: $O(N^2)$ for a single starting vertex, since each of the $N$ steps scans up to $N$ unvisited candidates. Running **multi-start nearest neighbour** (trying every vertex as $s$ and keeping the shortest tour) takes $O(N^3)$ time.
- **Space Complexity**: $O(N)$ auxiliary space to track visited vertices and the tour.
- **Approximation Quality**: Because choices are purely local, the algorithm often paints itself into a corner, forcing long edges at the end of the tour.
  - In **metric TSP** (where edge weights satisfy the triangle inequality), the tour length is at most $\frac{1}{2}(\lceil \log_2 N \rceil + 1)$ times the optimal tour length.
  - In **general (non-metric) TSP**, there is no constant approximation bound: for any $r > 1$, instances exist where the heuristic produces a tour longer than $r$ times the optimum, and even the unique worst possible tour.
  - On **incomplete graphs**, the greedy path may reach a dead end and fail to find a Hamiltonian cycle even when one exists.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class NearestNeighbourTsp
{
    public static (int[] Tour, double TotalCost) Solve(double[,] distances, int startVertex = 0)
    {
        int n = distances.GetLength(0);
        if (n == 0)
            return (Array.Empty<int>(), 0.0);

        bool[] visited = new bool[n];
        int[] tour = new int[n + 1];
        double totalCost = 0.0;

        int current = startVertex;
        visited[current] = true;
        tour[0] = current;

        for (int step = 1; step < n; step++)
        {
            int next = -1;
            double bestDist = double.PositiveInfinity;

            for (int candidate = 0; candidate < n; candidate++)
            {
                if (!visited[candidate] && distances[current, candidate] < bestDist)
                {
                    bestDist = distances[current, candidate];
                    next = candidate;
                }
            }

            if (next == -1)
                throw new InvalidOperationException("Graph has no feasible tour from the selected start vertex.");

            visited[next] = true;
            tour[step] = next;
            totalCost += bestDist;
            current = next;
        }

        double returnCost = distances[current, startVertex];
        if (double.IsPositiveInfinity(returnCost))
            throw new InvalidOperationException("No closing edge back to the start vertex.");

        tour[n] = startVertex;
        totalCost += returnCost;
        return (tour, totalCost);
    }

    public static (int[] BestTour, double BestCost) SolveMultiStart(double[,] distances)
    {
        int n = distances.GetLength(0);
        int[] bestTour = Array.Empty<int>();
        double bestCost = double.PositiveInfinity;

        for (int start = 0; start < n; start++)
        {
            var (tour, cost) = Solve(distances, start);
            if (cost < bestCost)
            {
                bestCost = cost;
                bestTour = tour;
            }
        }

        return (bestTour, bestCost);
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})

---
title: "Branch and bound"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An exact state-space search paradigm for discrete and combinatorial optimization that prunes subproblems using lower and upper objective bounds."
tags: ["Algorithms", "Optimization"]
keywords: ["Branch and bound", "Combinatorial optimization", "Integer programming", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/branch-and-bound.png"
    alt: "Branch and bound algorithm thumbnail"
---

**Branch and bound (B&B)** is an algorithm design paradigm for finding exact global optima of discrete, combinatorial, and mathematical optimization problems (introduced by Ailsa Land and Alison Doig in 1960). It systematically explores a rooted tree of candidate solution subsets while using **bounding functions** to prune subtrees that cannot improve on the best feasible solution found so far.

## Core Mechanism

{{< algo-sim algo="branch-and-bound" family="optimization" gif="../../algorithms/gifs/branch-and-bound.gif" alt="Step-by-step visualization of Branch and bound" >}}

Given a minimization problem $\min_{x \in S} f(x)$ over a feasible set $S$ (maximization is equivalent via minimizing $-f(x)$), a branch-and-bound algorithm maintains a global **incumbent** upper bound $B = f(x_{\text{best}})$ (initialized to $+\infty$ or a heuristic solution's cost) and relies on three operations on any subproblem node $I$ representing a subset $S_I \subseteq S$:

1. **Branch ($\text{branch}(I)$):** Partition $S_I$ into two or more smaller subproblems $I_1, I_2, \dots, I_k$ whose union covers $S_I$.
2. **Bound ($\text{bound}(I)$):** Compute an optimistic lower bound $L(I) \le f(x)$ for all $x \in S_I$ (for example, via linear programming relaxation or a greedy fractional relaxation).
3. **Prune:** Discard node $I$ immediately if:
   - **Pruned by bound:** $L(I) \ge B$ (no solution in $S_I$ can beat the incumbent).
   - **Pruned by infeasibility:** $S_I = \emptyset$.
   - **Pruned by optimality:** $I$ yields a single feasible solution $x$ with $f(x) < B$, in which case update $B \leftarrow f(x)$ and $x_{\text{best}} \leftarrow x$.

## Search Strategies

The order in which active nodes are expanded determines memory usage and time to first incumbent:

| Strategy | Data Structure | Characteristics |
| --- | --- | --- |
| **Depth-first (DFS)** | Stack (LIFO) | Low memory $O(\text{depth})$; quickly reaches leaves to tighten $B$ |
| **Best-first** | Min-heap ordered by $L(I)$ | Expands the most promising bound first; minimizes node expansions for a given $B$, at $O(\text{frontier})$ memory cost |
| **Breadth-first (BFS)** | Queue (FIFO) | Explores level by level; rarely used due to exponential memory growth |

## Complexity & Trade-offs

- **Worst-case time:** Still exponential ($O(\lvert S \rvert)$) if the bounding function is loose and fails to prune; tight relaxations (e.g., LP relaxation with cutting planes in branch-and-cut) dramatically shrink the search tree in practice.
- **Exactness vs. $\varepsilon$-optimality:** Stopping when $B - \min_I L(I) \le \varepsilon$ provides a provably $\varepsilon$-optimal solution with much faster termination on large NP-hard instances (such as TSP, 0/1 Knapsack, and Mixed-Integer Linear Programming).

## C# Implementation (0/1 Knapsack via Best-First Branch and Bound)

```csharp
using System;
using System.Collections.Generic;

public static class BranchAndBoundKnapsack
{
    public readonly record struct Item(int Weight, int Value);

    private sealed record Node(int Level, int Profit, int Weight, double UpperBound, bool[] Taken);

    private static double ComputeUpperBound(Item[] items, int capacity, int level, int profit, int weight)
    {
        if (weight >= capacity) return 0;

        double bound = profit;
        int totalWeight = weight;
        int n = items.Length;

        for (int i = level; i < n; i++)
        {
            if (totalWeight + items[i].Weight <= capacity)
            {
                totalWeight += items[i].Weight;
                bound += items[i].Value;
            }
            else
            {
                int remaining = capacity - totalWeight;
                bound += items[i].Value * ((double)remaining / items[i].Weight);
                break;
            }
        }
        return bound;
    }

    public static (int MaxValue, bool[] Selected) Solve(Item[] rawItems, int capacity)
    {
        int n = rawItems.Length;
        // Sort by value-to-weight ratio descending for tightest fractional upper bounds
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Array.Sort(order, (a, b) =>
            ((double)rawItems[b].Value / rawItems[b].Weight)
            .CompareTo((double)rawItems[a].Value / rawItems[a].Weight));

        Item[] items = new Item[n];
        for (int i = 0; i < n; i++) items[i] = rawItems[order[i]];

        // Max-heap by UpperBound (negate priority for PriorityQueue min-heap)
        var pq = new PriorityQueue<Node, double>();
        double rootBound = ComputeUpperBound(items, capacity, 0, 0, 0);
        pq.Enqueue(new Node(0, 0, 0, rootBound, new bool[n]), -rootBound);

        int bestValue = 0;
        bool[] bestTaken = new bool[n];

        while (pq.Count > 0)
        {
            Node current = pq.Dequeue();
            if (current.UpperBound <= bestValue || current.Level == n)
                continue;

            Item item = items[current.Level];

            // Branch 1: Include item
            if (current.Weight + item.Weight <= capacity)
            {
                int nextProfit = current.Profit + item.Value;
                int nextWeight = current.Weight + item.Weight;
                bool[] nextTaken = (bool[])current.Taken.Clone();
                nextTaken[order[current.Level]] = true;

                if (nextProfit > bestValue)
                {
                    bestValue = nextProfit;
                    bestTaken = nextTaken;
                }

                double bound = ComputeUpperBound(items, capacity, current.Level + 1, nextProfit, nextWeight);
                if (bound > bestValue)
                {
                    pq.Enqueue(new Node(current.Level + 1, nextProfit, nextWeight, bound, nextTaken), -bound);
                }
            }

            // Branch 2: Exclude item
            double excludeBound = ComputeUpperBound(items, capacity, current.Level + 1, current.Profit, current.Weight);
            if (excludeBound > bestValue)
            {
                pq.Enqueue(new Node(current.Level + 1, current.Profit, current.Weight, excludeBound, current.Taken), -excludeBound);
            }
        }

        return (bestValue, bestTaken);
    }

    public static void Main()
    {
        Item[] items = { new(2, 40), new(3, 50), new(5, 100), new(1, 20) };
        var (maxVal, selected) = Solve(items, 5);
        Console.WriteLine($"Max value: {maxVal}, Selected: [{string.Join(", ", selected)}]");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})

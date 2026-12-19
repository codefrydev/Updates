---
title: "God's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A theoretical or practical algorithm that solves a combinatorial puzzle in the minimum possible number of moves from any valid configuration."
tags: ["Algorithms", "Optimization"]
keywords: ["God's algorithm", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/gods-algorithm.png"
    alt: "God's algorithm algorithm thumbnail"
---

**God's algorithm** is a concept from combinatorial game and puzzle theory—originally coined in the context of the Rubik's Cube—referring to any algorithm that, given an arbitrary starting configuration of a puzzle, produces a **shortest possible sequence of moves** to reach a solved state. The maximum length of an optimal solution over all solvable configurations is called **God's number** (the diameter of the puzzle's state graph from the goal).

## Formal Definition

{{< algo-sim algo="gods-algorithm" family="optimization" gif="../../algorithms/gifs/gods-algorithm.gif" alt="Step-by-step visualization of God's algorithm" >}}

A finite deterministic puzzle can be modeled as a directed (or undirected) **state-space graph** $G = (V, E)$:
- **Vertices $V$:** All reachable configurations of the puzzle.
- **Edges $E$:** Valid transitions $(u, v)$ induced by a single legal move.
- **Goal set $T \subset V$:** Solved configurations.

Given an initial state $s \in V$, God's algorithm returns a shortest path $s = v_0 \to v_1 \to \dots \to v_k \in T$, minimizing $k = \text{dist}(s, T)$. **God's number** is:

$$D = \max_{s \in V_{\text{solvable}}} \text{dist}(s, T)$$

Equivalently, a single-step oracle that always returns the *first* move of an optimal solution suffices: repeatedly querying it from the current state traces out an optimal path.

## Practicality and Algorithmic Approaches

A naive lookup table storing the optimal move for every state $s \in V$ is theoretically a God's algorithm, but for non-trivial puzzles $\lvert V \rvert$ is astronomical. Practical implementations rely on heuristic graph search:

- **Breadth-First Search (BFS):** Guarantees optimal solutions for small state spaces ($O(\lvert V \rvert + \lvert E \rvert)$ memory and time).
- **Iterative Deepening A\* (IDA\*):** Explores the state space in depth-first order with an **admissible heuristic** $h(s) \le \text{dist}(s, T)$ (often built from **pattern databases**), using $O(d)$ memory while still guaranteeing optimality.
- **Bidirectional Search:** Searches simultaneously from the start state $s$ and the goal $T$, reducing the effective search depth by half.

## Notable Examples

| Puzzle / Game | State Space Size | Optimal Worst-Case (God's Number) | Status |
| --- | --- | --- | --- |
| Tower of Hanoi ($n$ disks) | $3^n$ | $2^n - 1$ moves | Closed-form optimal algorithm known |
| 15-Puzzle | $16! / 2 \approx 1.05 \times 10^{13}$ | $80$ single-tile moves | Solved optimally via IDA\* + pattern databases (NP-hard for general $n$) |
| $3 \times 3 \times 3$ Rubik's Cube | $\approx 4.33 \times 10^{19}$ | $20$ moves (half-turn metric) | Proven by Rokicki et al. (2010); Korf's IDA\* (1997) finds optimal solutions |
| Chess / Go | $\sim 10^{44}$ / $\sim 10^{170}$ | Unknown | Intractable for exact God's algorithm; solved heuristically |

## C# Implementation

Below is a complete implementation of **IDA\* (Iterative Deepening A\*)**—the standard practical realization of God's algorithm for sliding-tile puzzles—solving the **8-puzzle** using the admissible **Manhattan distance** heuristic.

```csharp
using System;
using System.Collections.Generic;

public static class EightPuzzleSolver
{
    // Goal state: 1 2 3 / 4 5 6 / 7 8 0 (0 = blank)
    private static readonly int[] Goal = { 1, 2, 3, 4, 5, 6, 7, 8, 0 };
    private static readonly (int dr, int dc, char move)[] Directions =
    {
        (-1, 0, 'U'), (1, 0, 'D'), (0, -1, 'L'), (0, 1, 'R')
    };

    public static string? SolveOptimal(int[] initialState)
    {
        int[] state = (int[])initialState.Clone();
        int blankIdx = Array.IndexOf(state, 0);
        int threshold = ManhattanDistance(state);
        var path = new List<char>();

        while (true)
        {
            int nextThreshold = Search(state, blankIdx, g: 0, threshold, prevMove: '\0', path);
            if (nextThreshold == -1)
                return new string(path.ToArray());
            if (nextThreshold == int.MaxValue)
                return null; // Unsolvable
            threshold = nextThreshold;
        }
    }

    private static int Search(int[] state, int blankIdx, int g, int threshold, char prevMove, List<char> path)
    {
        int h = ManhattanDistance(state);
        int f = g + h;
        if (f > threshold)
            return f;
        if (h == 0)
            return -1; // Found optimal solution

        int minExceeded = int.MaxValue;
        int r = blankIdx / 3;
        int c = blankIdx % 3;

        foreach (var (dr, dc, move) in Directions)
        {
            if (IsOpposite(move, prevMove))
                continue;

            int nr = r + dr;
            int nc = c + dc;
            if (nr < 0 || nr >= 3 || nc < 0 || nc >= 3)
                continue;

            int nextIdx = nr * 3 + nc;
            (state[blankIdx], state[nextIdx]) = (state[nextIdx], state[blankIdx]);
            path.Add(move);

            int result = Search(state, nextIdx, g + 1, threshold, move, path);
            if (result == -1)
                return -1;
            if (result < minExceeded)
                minExceeded = result;

            path.RemoveAt(path.Count - 1);
            (state[blankIdx], state[nextIdx]) = (state[nextIdx], state[blankIdx]);
        }

        return minExceeded;
    }

    private static int ManhattanDistance(int[] state)
    {
        int dist = 0;
        for (int i = 0; i < 9; i++)
        {
            int tile = state[i];
            if (tile == 0) continue;
            int targetIdx = tile - 1;
            dist += Math.Abs(i / 3 - targetIdx / 3) + Math.Abs(i % 3 - targetIdx % 3);
        }
        return dist;
    }

    private static bool IsOpposite(char a, char b) =>
        (a == 'U' && b == 'D') || (a == 'D' && b == 'U') ||
        (a == 'L' && b == 'R') || (a == 'R' && b == 'L');

    public static void Main()
    {
        int[] start = { 8, 6, 7, 2, 5, 4, 3, 0, 1 }; // Known 31-move (God's number for 8-puzzle) instance
        string? solution = SolveOptimal(start);
        Console.WriteLine($"Optimal moves ({solution?.Length}): {solution}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})

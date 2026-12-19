---
title: "British Museum algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A conceptual search technique that finds a solution by systematically enumerating all possibilities from smallest to largest, equivalent to breadth-first exhaustive search."
tags: ["Algorithms", "Optimization"]
keywords: ["British Museum algorithm", "Exhaustive search", "Breadth-first search", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/british-museum-algorithm.png"
    alt: "British Museum algorithm algorithm thumbnail"
---

The **British Museum algorithm** is a conceptual problem-solving approach that finds a solution by systematically generating and testing every possible candidate in order of increasing size (or depth) until a valid solution is found.

The name originates from a 1950s analogy (attributed to Allen Newell, J. C. Shaw, and Herbert Simon): just as monkeys at typewriters would eventually produce every book in the British Museum, a blind enumerator testing all strings or proof trees from shortest to longest will eventually find any existing solution.

## How It Works

{{< algo-sim algo="british-museum-algorithm" family="optimization" gif="../../algorithms/gifs/british-museum-algorithm.gif" alt="Step-by-step visualization of British Museum algorithm" >}}

In formal search terms, the British Museum algorithm is **uninformed breadth-first (or iterative-deepening) exhaustive search** over a countable state space ordered by solution size $k = 0, 1, 2, \dots$:

1. Enumerate all candidate structures of size $k$ (e.g., all bitstrings of length $k$, all trees of $k$ nodes, or all paths of $k$ edges).
2. Test each candidate against the goal predicate $\text{valid}(c)$.
3. Return the first candidate that satisfies $\text{valid}(c)$; otherwise increment $k$ and repeat.

Because it explores all candidates of size $k$ before any candidate of size $k+1$, it is **complete** (guaranteed to find a solution if one exists, even in an infinite search space) and **optimal** with respect to candidate size/depth.

## Complexity & Trade-offs

| Property | Bound | Notes |
| --- | --- | --- |
| Time complexity | $O(b^d)$ | Exponential in solution depth $d$ and branching factor $b$ |
| Space complexity | $O(b^d)$ (BFS) or $O(d)$ (iterative deepening) | Iterative deepening preserves completeness with linear space |
| Completeness | Yes | Guaranteed to find a finite solution if one exists |

**Practical role:** The British Museum algorithm is almost never used directly on real-world problems because of combinatorial explosion. Instead, it serves as a **theoretical baseline** for completeness and optimality, and as the conceptual foundation for informed search (A*), branch-and-bound, and heuristic pruning.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class BritishMuseumSearch
{
    /// <summary>
    /// Searches a countable space of strings over an alphabet in increasing length order
    /// (breadth-first) until a target predicate is satisfied.
    /// </summary>
    public static string? FindSmallest(char[] alphabet, Func<string, bool> isGoal, int maxLength = 8)
    {
        var queue = new Queue<string>();
        queue.Enqueue(string.Empty);

        while (queue.Count > 0)
        {
            string candidate = queue.Dequeue();
            if (isGoal(candidate))
                return candidate;

            if (candidate.Length < maxLength)
            {
                foreach (char ch in alphabet)
                {
                    queue.Enqueue(candidate + ch);
                }
            }
        }

        return null;
    }

    public static void Main()
    {
        char[] alphabet = { 'a', 'b', 'c' };
        string? match = FindSmallest(alphabet, s => s.Length == 3 && s.StartsWith("ba") && s.EndsWith("c"));
        Console.WriteLine($"First matching candidate: {match}"); // bac
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})

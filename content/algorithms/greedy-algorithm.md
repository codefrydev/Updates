---
title: "Greedy algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Greedy choice property and optimal substructure: when greedy algorithms are optimal, classic examples, and C# Interval Scheduling."
tags: ["Algorithms", "Foundations", "Greedy"]
keywords: ["Greedy algorithm", "Interval scheduling", "Optimal substructure", "C#"]
cover:
    image: "algorithms/covers/greedy-algorithm.png"
    alt: "Greedy algorithm algorithm thumbnail"
---

A **greedy algorithm** builds a solution step by step, always making the choice that looks best at the current moment without reconsidering previous choices.

## When Greedy Is Optimal

{{< algo-sim algo="greedy-algorithm" family="numerical" gif="../../algorithms/gifs/greedy-algorithm.gif" alt="Step-by-step visualization of Greedy algorithm" >}}

A greedy strategy yields a global optimum when the problem exhibits both:

1. **Greedy-choice property**: A globally optimal solution can be reached by making locally optimal choices.
2. **Optimal substructure**: An optimal solution contains optimal solutions to its subproblems.

Classic optimal greedy algorithms include **Dijkstra's algorithm**, **Prim's / Kruskal's MST**, **Huffman coding**, **Fractional Knapsack**, and **Activity / Interval Scheduling**. (For problems lacking the greedy-choice property—such as **0/1 Knapsack**—use **Dynamic programming** instead.)

## C# Implementation (Activity / Interval Scheduling)

Selecting the maximum number of non-overlapping intervals by greedily picking the interval with the earliest finish time ($O(n \log n)$):

```csharp
using System;
using System.Collections.Generic;

public static class IntervalScheduler
{
    public sealed record Interval(int Start, int End);

    public static List<Interval> SelectMaxNonOverlapping(IReadOnlyList<Interval> intervals)
    {
        var sorted = new List<Interval>(intervals);
        sorted.Sort((a, b) => a.End.CompareTo(b.End));

        var selected = new List<Interval>();
        int lastEnd = int.MinValue;

        foreach (var interval in sorted)
        {
            if (interval.Start >= lastEnd)
            {
                selected.Add(interval);
                lastEnd = interval.End;
            }
        }

        return selected;
    }
}
```

## Related Guide

- [Algorithm Design & Foundations]({{< relref "paradigms-and-foundations" >}})

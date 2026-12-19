---
title: "Dynamic programming"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Solving optimization problems with overlapping subproblems and optimal substructure: memoization vs. tabulation and C# 0/1 Knapsack."
tags: ["Algorithms", "Foundations", "Optimization"]
keywords: ["Dynamic programming", "Memoization", "Tabulation", "Knapsack", "C#"]
cover:
    image: "algorithms/covers/dynamic-programming.png"
    alt: "Dynamic programming algorithm thumbnail"
---

**Dynamic programming (DP)** (Richard Bellman, 1950s) solves complex optimization and counting problems by breaking them into simpler subproblems and storing each subproblem's solution so it is computed only once.

## When Dynamic Programming Applies

{{< algo-sim algo="dynamic-programming" family="optimization" gif="../../algorithms/gifs/dynamic-programming.gif" alt="Step-by-step visualization of Dynamic programming" >}}

1. **Optimal substructure**: An optimal solution can be constructed from optimal solutions to its subproblems.
2. **Overlapping subproblems**: A naive recursive solution solves the exact same subproblems repeatedly.

## Top-Down vs. Bottom-Up

| Approach | Style | Pros / Cons |
| --- | --- | --- |
| **Top-Down (Memoization)** | Recursion + cache (`Dictionary` / array) | Computes only reachable states; uses call stack |
| **Bottom-Up (Tabulation)** | Iterative table filling in topological order | No recursion overhead; easy to optimize space (e.g., 1D rolling array) |

## C# Implementation (0/1 Knapsack & Longest Increasing Subsequence)

```csharp
using System;

public static class DynamicProgrammingExamples
{
    /// <summary>0/1 Knapsack in O(n * capacity) time and O(capacity) space.</summary>
    public static int Knapsack01(int[] weights, int[] values, int capacity)
    {
        int[] dp = new int[capacity + 1];

        for (int i = 0; i < weights.Length; i++)
        {
            int w = weights[i];
            int v = values[i];

            // Iterate backwards so each item is used at most once
            for (int c = capacity; c >= w; c--)
                dp[c] = Math.Max(dp[c], dp[c - w] + v);
        }

        return dp[capacity];
    }

    /// <summary>Longest Increasing Subsequence length in O(n log n) time.</summary>
    public static int LongestIncreasingSubsequence(int[] nums)
    {
        var tails = new int[nums.Length];
        int size = 0;

        foreach (int x in nums)
        {
            int idx = Array.BinarySearch(tails, 0, size, x);
            if (idx < 0) idx = ~idx;
            tails[idx] = x;
            if (idx == size) size++;
        }

        return size;
    }
}
```

## Related Guide

- [Algorithm Design & Foundations]({{< relref "paradigms-and-foundations" >}})

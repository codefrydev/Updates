---
title: "Binary search algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "O(log n) search on sorted arrays: overflow-safe midpoint, lower/upper bound variants, and C# implementation."
tags: ["Algorithms", "Data Structures", "Searching"]
keywords: ["Binary search", "Lower bound", "Sorted array", "C#"]
cover:
    image: "algorithms/covers/binary-search-algorithm.png"
    alt: "Binary search algorithm algorithm thumbnail"
---

**Binary search** finds the position of a target value within a **sorted** array by repeatedly halving the search interval.

## How It Works

{{< algo-sim algo="binary-search-algorithm" family="search" gif="../../algorithms/gifs/binary-search-algorithm.gif" alt="Step-by-step visualization of Binary Search" >}}

Given a sorted array $A[0 \dots n-1]$ and target $T$:

1. Initialize `left = 0`, `right = n - 1`.
2. Compute the overflow-safe midpoint `mid = left + (right - left) / 2`.
3. Compare `A[mid]` with `T`:
   - If `A[mid] == T`, return `mid`.
   - If `A[mid] < T`, set `left = mid + 1`.
   - If `A[mid] > T`, set `right = mid - 1`.
4. If `left > right`, the target is not present.

## Complexity

| Metric | Bound |
| --- | --- |
| Worst-case / Average time | $O(\log n)$ |
| Best-case time | $O(1)$ |
| Auxiliary space | $O(1)$ (iterative) |

## C# Implementation (Exact Match & Lower Bound)

```csharp
using System;

public static class BinarySearchAlgorithm
{
    /// <summary>Returns the index of target in a sorted array, or -1 if not found.</summary>
    public static int Search<T>(ReadOnlySpan<T> sorted, T target) where T : IComparable<T>
    {
        int left = 0;
        int right = sorted.Length - 1;

        while (left <= right)
        {
            int mid = left + ((right - left) >> 1);
            int cmp = sorted[mid].CompareTo(target);

            if (cmp == 0) return mid;
            if (cmp < 0) left = mid + 1;
            else right = mid - 1;
        }

        return -1;
    }

    /// <summary>Returns the first index where sorted[i] >= target (lower bound).</summary>
    public static int LowerBound<T>(ReadOnlySpan<T> sorted, T target) where T : IComparable<T>
    {
        int left = 0;
        int right = sorted.Length;

        while (left < right)
        {
            int mid = left + ((right - left) >> 1);
            if (sorted[mid].CompareTo(target) < 0)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}
```

## Related Guide

- [Data Structures & Searching]({{< relref "searching-trees-and-data-structures" >}})

---
title: "Sorting algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Overview of comparison and non-comparison sorting algorithms, stability, complexity bounds, and C# sorting patterns."
tags: ["Algorithms", "Sorting", "Data Structures"]
keywords: ["Sorting algorithm", "Comparison sort", "Stability", "IComparable", "C#"]
cover:
    image: "algorithms/covers/sorting-algorithm.png"
    alt: "Sorting algorithm algorithm thumbnail"
---

A **sorting algorithm** rearranges elements of a sequence into a defined order (typically ascending numerical or lexicographical order). Efficient sorting is a building block for binary search, deduplication, range queries, and database sort-merge joins.

## Key Properties

{{< algo-sim algo="sorting-algorithm" family="sorting" gif="../../algorithms/gifs/sorting-algorithm.gif" alt="Step-by-step visualization of Sorting algorithm" >}}

- **Stability**: A sort is *stable* if equal keys preserve their original relative order (critical for multi-key sorting).
- **In-place**: Uses $O(1)$ or $O(\log n)$ auxiliary memory rather than allocating an $O(n)$ copy.
- **Adaptive**: Runs faster on nearly sorted input (e.g., Insertion sort, Timsort).
- **Comparison lower bound**: Any comparison-based sort requires at least $\Omega(n \log n)$ comparisons in the worst case. Non-comparison sorts (**Counting sort**, **Radix sort**, **Bucket sort**) bypass this by exploiting integer or fixed-width keys.

## Common Sorting Algorithms

| Algorithm | Average | Worst | Space | Stable |
| --- | --- | --- | --- | --- |
| **Quicksort** | $O(n \log n)$ | $O(n^2)$ | $O(\log n)$ | No |
| **Merge sort** | $O(n \log n)$ | $O(n \log n)$ | $O(n)$ | Yes |
| **Heapsort** | $O(n \log n)$ | $O(n \log n)$ | $O(1)$ | No |
| **Timsort** | $O(n \log n)$ | $O(n \log n)$ | $O(n)$ | Yes |
| **Insertion sort** | $O(n^2)$ | $O(n^2)$ | $O(1)$ | Yes |
| **Radix sort** | $O(nk)$ | $O(nk)$ | $O(n + k)$ | Yes |

## C# Sorting Patterns

In .NET, `Array.Sort` and `List<T>.Sort` use **Introsort** (unstable, $O(n \log n)$ worst-case), while LINQ's `OrderBy` uses a **stable** merge/quicksort hybrid:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public static class SortingPatterns
{
    public sealed record Item(string Name, int Priority);

    public static void Demonstrate()
    {
        int[] numbers = { 5, 2, 9, 1, 5, 6 };

        // In-place Introsort (fast, unstable)
        Array.Sort(numbers);

        // In-place Span<T> sort with custom comparison (descending)
        numbers.AsSpan().Sort((a, b) => b.CompareTo(a));

        // Stable multi-key sort with LINQ
        var items = new List<Item>
        {
            new("Task A", 2),
            new("Task B", 1),
            new("Task C", 2)
        };

        var ordered = items
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.Name, StringComparer.Ordinal)
            .ToList();
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

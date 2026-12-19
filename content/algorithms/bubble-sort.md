---
title: "Bubble sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Simple comparison sort that repeatedly swaps adjacent out-of-order elements, with early-exit optimization and C# Span<T> implementation."
tags: ["Algorithms", "Sorting"]
keywords: ["Bubble sort", "Sorting", "Stable sort", "C#"]
cover:
    image: "algorithms/covers/bubble-sort.png"
    alt: "Bubble sort algorithm thumbnail"
---

**Bubble sort** is a simple, stable, in-place comparison sort that repeatedly steps through a sequence, compares adjacent pairs, and swaps them if they are out of order—causing larger values to "bubble" to the end on each pass.

{{< algo-sim algo="bubble-sort" family="sorting" gif="../../algorithms/gifs/bubble-sort.gif" alt="Step-by-step visualization of Bubble Sort" >}}

## Complexity

| Case | Time Complexity | Space | Stable |
| --- | --- | --- | --- |
| Best (already sorted, with early exit) | $O(n)$ | $O(1)$ | Yes |
| Average / Worst | $O(n^2)$ | $O(1)$ | Yes |

Because of its $O(n^2)$ average-case swap count, Bubble sort is rarely used in production (where **Insertion sort** is preferred for small arrays and **Introsort** / **Merge sort** for larger inputs).

## C# Implementation (Early-Exit Optimization)

```csharp
using System;

public static class BubbleSortAlgorithm
{
    public static void Sort<T>(Span<T> span) where T : IComparable<T>
    {
        int n = span.Length;
        for (int pass = 0; pass < n - 1; pass++)
        {
            bool swapped = false;
            int limit = n - 1 - pass;

            for (int i = 0; i < limit; i++)
            {
                if (span[i].CompareTo(span[i + 1]) > 0)
                {
                    (span[i], span[i + 1]) = (span[i + 1], span[i]);
                    swapped = true;
                }
            }

            if (!swapped)
                break; // Array is already sorted
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

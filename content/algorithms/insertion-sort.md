---
title: "Insertion sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Adaptive, stable O(n^2) in-place sorting algorithm ideal for small or nearly sorted arrays, with C# Span<T> implementation."
tags: ["Algorithms", "Sorting"]
keywords: ["Insertion sort", "Adaptive sort", "Stable sort", "C#"]
cover:
    image: "algorithms/covers/insertion-sort.png"
    alt: "Insertion sort algorithm thumbnail"
---

**Insertion sort** builds the final sorted array one element at a time by taking each unsorted element and shifting larger already-sorted elements one position to the right until it reaches its sorted slot.

{{< algo-sim algo="insertion-sort" family="sorting" gif="../../algorithms/gifs/insertion-sort.gif" alt="Step-by-step visualization of Insertion Sort" >}}

## Why It Matters in Practice

Although its worst-case time is $O(n^2)$, Insertion sort is **fast on small or nearly sorted inputs** and is used as the base-case / run-building step inside **Timsort** and **Introsort** (`.NET`'s `Array.Sort` switches to insertion sort for subarrays of length $\le 16$).

## Complexity

| Case | Time Complexity | Space | Stable | Adaptive |
| --- | --- | --- | --- | --- |
| Best (already sorted) | $O(n)$ | $O(1)$ | Yes | Yes |
| Average / Worst | $O(n^2)$ | $O(1)$ | Yes | Yes |

## C# Implementation

```csharp
using System;

public static class InsertionSortAlgorithm
{
    public static void Sort<T>(Span<T> span) where T : IComparable<T>
    {
        for (int i = 1; i < span.Length; i++)
        {
            T key = span[i];
            int j = i - 1;

            while (j >= 0 && span[j].CompareTo(key) > 0)
            {
                span[j + 1] = span[j];
                j--;
            }

            span[j + 1] = key;
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

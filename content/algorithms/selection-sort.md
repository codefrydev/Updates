---
title: "Selection sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "In-place O(n^2) comparison sort performing at most n - 1 swaps, with C# Span<T> implementation."
tags: ["Algorithms", "Sorting"]
keywords: ["Selection sort", "In-place sort", "Minimal swaps", "C#"]
cover:
    image: "algorithms/covers/selection-sort.png"
    alt: "Selection sort algorithm thumbnail"
---

**Selection sort** divides the array into a sorted prefix and an unsorted suffix, repeatedly selecting the minimum element from the unsorted suffix and swapping it into place.

{{< algo-sim algo="selection-sort" family="sorting" gif="../../algorithms/gifs/selection-sort.gif" alt="Step-by-step visualization of Selection Sort" >}}

## Complexity

| Case | Comparisons | Swaps | Space | Stable |
| --- | --- | --- | --- | --- |
| Best / Average / Worst | $O(n^2)$ | $O(n)$ (at most $n - 1$) | $O(1)$ | No |

Its main advantage is minimizing writes ($O(n)$ swaps), which can matter when write operations are vastly more expensive than reads (e.g., certain flash/EEPROM memory or large records).

## C# Implementation

```csharp
using System;

public static class SelectionSortAlgorithm
{
    public static void Sort<T>(Span<T> span) where T : IComparable<T>
    {
        for (int i = 0; i < span.Length - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < span.Length; j++)
            {
                if (span[j].CompareTo(span[minIdx]) < 0)
                    minIdx = j;
            }

            if (minIdx != i)
                (span[i], span[minIdx]) = (span[minIdx], span[i]);
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

---
title: "Comb sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Comb sort improves on bubble sort by comparing elements separated by a shrinking gap (typically factor 1.3) to eliminate slow-moving small values early."
tags: ["Algorithms", "Sorting"]
keywords: ["Comb sort", "Diminishing increment sort", "Bubble sort", "Sorting", "In-place sort"]
cover:
    image: "algorithms/covers/comb-sort.png"
    alt: "Comb sort algorithm thumbnail"
---

**Comb sort** is an in-place comparison sorting algorithm that improves on bubble sort by comparing and swapping elements separated by a **diminishing gap** rather than only adjacent elements. It stands in the same relationship to bubble sort as **Shellsort** stands to insertion sort: large gaps allow out-of-place elements to jump long distances in a single swap.

## How It Works

{{< algo-sim algo="comb-sort" family="sorting" gif="../../algorithms/gifs/comb-sort.gif" alt="Step-by-step visualization of Comb sort" >}}

In standard bubble sort (`gap = 1`), large values near the front ("rabbits") move to the end in one pass, but small values near the end ("turtles") creep toward the front at only one position per pass.

Comb sort fixes this by starting with $\text{gap} = n$ and shrinking the gap each pass by a **shrink factor** $k$ (empirically $k = 1.3$):

1. Compute the next gap: $\text{gap} \leftarrow \max(1, \lfloor \text{gap} / 1.3 \rfloor)$.
   - An optional refinement (**Rule of 11**) sets $\text{gap} = 11$ whenever $\text{gap} \in \{9, 10\}$, ensuring the tail of the gap sequence is $(11, 8, 6, 4, 3, 2, 1)$ so turtles do not survive to the final `gap = 1` stage.
2. Perform one left-to-right pass comparing $A[i]$ and $A[i + \text{gap}]$ for $0 \le i < n - \text{gap}$, swapping whenever $A[i] > A[i + \text{gap}]$.
3. Repeat until $\text{gap} = 1$ **and** a full pass completes with no swaps.

Unlike Shellsort—which completely $h$-sorts the array at each gap using insertion sort—comb sort performs only a single sweep per gap until `gap = 1`.

## Complexity & Properties

| Case / Property | Value | Notes |
| --- | --- | --- |
| Best-case time | $O(n \log n)$ | Shrinks gap through $\approx \log_{1.3} n$ passes |
| Average-case time | $O(n^2 / 2^p)$ | Approaches $O(n \log n)$ in practice ($p$ = number of increments) |
| Worst-case time | $O(n^2)$ | Adversarial inputs can still force quadratic gap-1 work |
| Auxiliary space | $O(1)$ | In-place |
| Stability | Unstable | Long-distance swaps can reorder equal elements |

- **Strengths**: Trivial to implement (a few lines more than bubble sort) while dramatically faster than bubble sort on random data.
- **Weaknesses**: Not stable and lacks a strict $O(n \log n)$ worst-case guarantee; outperformed by quicksort, mergesort, and heapsort on large datasets.

## C# Implementation

```csharp
using System;

public static class CombSort
{
    private const double ShrinkFactor = 1.3;

    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array == null || array.Length <= 1)
            return;

        int n = array.Length;
        int gap = n;
        bool sorted = false;

        while (!sorted)
        {
            gap = (int)(gap / ShrinkFactor);
            if (gap <= 1)
            {
                gap = 1;
                sorted = true;
            }
            else if (gap == 9 || gap == 10)
            {
                gap = 11; // Rule of 11
            }

            for (int i = 0; i + gap < n; i++)
            {
                if (array[i].CompareTo(array[i + gap]) > 0)
                {
                    (array[i], array[i + gap]) = (array[i + gap], array[i]);
                    sorted = false;
                }
            }
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

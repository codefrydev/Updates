---
title: "Odd–even sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Odd–even sort (brick sort) is a comparison sorting algorithm that alternates between comparing odd–even and even–odd adjacent pairs, making it well-suited for parallel processor arrays."
tags: ["Algorithms", "Sorting"]
keywords: ["Odd–even sort", "Brick sort", "Parity sort", "Parallel sorting", "Algorithms"]
cover:
    image: "algorithms/covers/odd-even-sort.png"
    alt: "Odd–even sort algorithm thumbnail"
---

**Odd–even sort** (also known as **odd–even transposition sort**, **brick sort**, or **parity sort**) is a comparison-based sorting algorithm related to bubble sort. Originally designed for parallel processors with local nearest-neighbor interconnections, it alternates between two disjoint comparison phases until the array is sorted:

1. **Odd phase**: Compare and swap adjacent pairs at odd–even indices: $(1, 2), (3, 4), (5, 6), \dots$
2. **Even phase**: Compare and swap adjacent pairs at even–odd indices: $(0, 1), (2, 3), (4, 5), \dots$

Because all pairs within a single phase are disjoint, every comparison-swap in a phase can execute simultaneously in parallel.

## Complexity and Properties

{{< algo-sim algo="odd-even-sort" family="sorting" gif="../../algorithms/gifs/odd-even-sort.gif" alt="Step-by-step visualization of Odd–even sort" >}}

- **Time Complexity (Sequential)**:
  - Worst and average case: $O(n^2)$ comparisons and swaps.
  - Best case (already sorted): $O(n)$ (terminates after one odd and one even pass with no swaps).
- **Time Complexity (Parallel)**: $O(n)$ parallel steps on $n$ processors arranged in a linear array.
- **Space Complexity**: $O(1)$ auxiliary space (in-place).
- **Stability**: Stable—equal elements are never swapped, preserving their relative order.
- **Correctness**: Because the algorithm is data-oblivious (its comparison schedule does not depend on element values), Knuth's **0–1 sorting principle** applies. On any binary sequence of $0$s and $1$s of length $n$, each $1$ moves to its final position in at most $n$ phases, proving termination in at most $n$ passes.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class OddEvenSort
{
    public static void Sort<T>(IList<T> items, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        int n = items.Count;
        bool sorted = false;

        while (!sorted)
        {
            sorted = true;

            // Odd phase: compare (1, 2), (3, 4), ...
            for (int i = 1; i <= n - 2; i += 2)
            {
                if (comparer.Compare(items[i], items[i + 1]) > 0)
                {
                    (items[i], items[i + 1]) = (items[i + 1], items[i]);
                    sorted = false;
                }
            }

            // Even phase: compare (0, 1), (2, 3), ...
            for (int i = 0; i <= n - 2; i += 2)
            {
                if (comparer.Compare(items[i], items[i + 1]) > 0)
                {
                    (items[i], items[i + 1]) = (items[i + 1], items[i]);
                    sorted = false;
                }
            }
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

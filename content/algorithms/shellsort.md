---
title: "Shellsort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An in-place comparison sort that generalizes insertion sort by comparing and shifting elements separated by a decreasing sequence of gaps."
tags: ["Algorithms", "Sorting"]
keywords: ["Shellsort", "Algorithms", "Sorting", "Insertion sort", "Gap sequence"]
cover:
    image: "algorithms/covers/shellsort.png"
    alt: "Shellsort algorithm thumbnail"
---

**Shellsort** (also known as **Shell sort** or **Shell's method**) is an in-place comparison sorting algorithm published by Donald Shell in 1959. It generalizes insertion sort by allowing elements to move long distances in early passes: instead of only comparing adjacent elements, Shellsort $h$-sorts the array for a decreasing sequence of **gaps** $h_k > h_{k-1} > \dots > h_1 = 1$.

## How It Works

{{< algo-sim algo="shellsort" family="sorting" gif="../../algorithms/gifs/shellsort.gif" alt="Step-by-step visualization of Shellsort" >}}

An array is **$h$-sorted** if every interleaved subsequence starting at index $0, 1, \dots, h - 1$ with stride $h$ is individually sorted. Shellsort works by performing gapped insertion sort for each gap $h$ in a chosen decreasing sequence:

1. Start with a large gap $h$ (e.g., $h \approx n / 2$ or from an empirical sequence such as Ciura's).
2. For each index $i = h, h+1, \dots, n-1$, insert `array[i]` into its $h$-strided subsequence by shifting larger elements $h$ positions to the right.
3. Repeat with progressively smaller gaps.
4. Finish with $h = 1$, which is a standard insertion sort—now operating on a nearly sorted array where few shifts are needed.

A key property of $h$-sorting is that if an $h_1$-sorted array is subsequently $h_2$-sorted, it remains $h_1$-sorted. Thus each pass preserves the global order established by earlier passes.

## Gap Sequences and Complexity

Because Shellsort's running time depends heavily on the gap sequence, its exact average-case complexity for many practical sequences remains an open problem. Any sequence ending in $1$ guarantees correctness.

| Sequence | Formula ($k \ge 1$) | Worst-Case Time | Notes |
| :--- | :--- | :--- | :--- |
| **Shell (1959)** | $\lfloor N / 2^k \rfloor$ | $\Theta(N^2)$ | Degrades on powers of two when odd/even indices are interleaved |
| **Hibbard (1963)** | $2^k - 1$ | $\Theta(N^{3/2})$ | Conjectured $O(N^{5/4})$ average |
| **Knuth (1973)** | $(3^k - 1) / 2$ | $\Theta(N^{3/2})$ | Simple to compute; good for small/medium arrays |
| **Pratt (1971)** | $2^p 3^q$ ($p, q \ge 0$) | $\Theta(N \log^2 N)$ | Best known worst-case bound; requires $O(\log^2 N)$ passes |
| **Tokuda (1992)** | $\lceil (9 \cdot (9/4)^{k-1} - 4)/5 \rceil$ | Unknown | Ratio $\approx 2.25$; strong practical performance |
| **Ciura (2001)** | $1, 4, 10, 23, 57, 132, 301, 701, \dots$ | Unknown | Best known empirical average comparisons; extended by $\lfloor 2.25 h_{k-1} \rfloor$ |

### Properties

- **Space Complexity:** $O(1)$ auxiliary space (in-place, non-recursive).
- **Best-Case Time:** $O(N \log N)$ on already-sorted input (when the number of gaps is $O(\log N)$).
- **Stability:** **Not stable**—gapped shifts can move equal elements past one another.
- **Adaptivity:** **Adaptive**—runs significantly faster on partially sorted inputs.

## Trade-offs and Applications

Shellsort performs more comparisons and has a poorer cache-miss profile than quicksort on large arrays. However, it requires only a few lines of code, uses **zero call-stack space**, and has no $O(N^2)$ recursion-depth pitfall when paired with a good gap sequence. Consequently, it is used in:

- **Embedded C libraries** (e.g., uClibc's `qsort` implementation) where code size and stack memory are tightly constrained.
- **Hybrid sorters** (such as `bzip2`) as a fallback when quicksort's recursion depth exceeds a threshold.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class ShellSort
{
    private static readonly int[] CiuraGaps = { 1, 4, 10, 23, 57, 132, 301, 701 };

    public static void Sort<T>(T[] array, IComparer<T>? comparer = null)
    {
        if (array is null) throw new ArgumentNullException(nameof(array));
        if (array.Length <= 1) return;

        comparer ??= Comparer<T>.Default;
        List<int> gaps = BuildGapSequence(array.Length);

        // Iterate from largest gap down to 1
        for (int g = gaps.Count - 1; g >= 0; g--)
        {
            int gap = gaps[g];
            for (int i = gap; i < array.Length; i++)
            {
                T temp = array[i];
                int j = i;
                while (j >= gap && comparer.Compare(array[j - gap], temp) > 0)
                {
                    array[j] = array[j - gap];
                    j -= gap;
                }
                array[j] = temp;
            }
        }
    }

    private static List<int> BuildGapSequence(int length)
    {
        var gaps = new List<int>();
        foreach (int g in CiuraGaps)
        {
            if (g < length)
                gaps.Add(g);
        }

        // Extend Ciura's sequence using h_k = floor(2.25 * h_{k-1}) for large arrays
        int next = gaps.Count > 0 ? (int)(gaps[^1] * 2.25) : 1;
        while (next < length)
        {
            gaps.Add(next);
            next = (int)(next * 2.25);
        }

        if (gaps.Count == 0 || gaps[0] != 1)
            gaps.Insert(0, 1);

        return gaps;
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

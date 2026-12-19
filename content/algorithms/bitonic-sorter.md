---
title: "Bitonic sorter"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A data-oblivious parallel sorting network devised by Ken Batcher that recursively builds and merges bitonic sequences in O(log^2 n) parallel depth."
tags: ["Algorithms", "Sorting"]
keywords: ["Bitonic sorter", "Bitonic mergesort", "Sorting network", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/bitonic-sorter.png"
    alt: "Bitonic sorter algorithm thumbnail"
---

**Bitonic mergesort** (commonly called a **bitonic sorter**) is a parallel, data-oblivious sorting network devised by Ken Batcher in 1968. Because its sequence of compare-and-swap operations is fixed in advance and independent of the input values, it maps cleanly to SIMD hardware, GPUs, and FPGA/ASIC circuits.

A sequence $x_0, x_1, \dots, x_{n-1}$ is **bitonic** if it is either:
- a non-decreasing sequence followed by a non-increasing sequence, i.e., there exists an index $m$ such that $x_0 \le \dots \le x_m \ge \dots \ge x_{n-1}$, or
- a cyclic shift of such a sequence.

## How It Works

{{< algo-sim algo="bitonic-sorter" family="sorting" gif="../../algorithms/gifs/bitonic-sorter.gif" alt="Step-by-step visualization of Bitonic sorter" >}}

The standard formulation assumes the input length is a power of two, $n = 2^k$ (arbitrary lengths can be padded with sentinel values or handled via generalized half-cleaner splits).

1. **Bitonic Split (Recombination Layer):** Given a bitonic sequence of length $2m$, compare each element $a_i$ in the first half with $a_{i+m}$ in the second half ($0 \le i < m$), swapping if they are out of order relative to the target direction. By Batcher's theorem, this produces two bitonic sequences of length $m$, where every element in the first half is $\le$ (for ascending) every element in the second half.
2. **Bitonic Merge:** Recursively apply the bitonic split to both halves until subarrays reach length $1$. This sorts any bitonic sequence of length $n$ in $k = \log_2 n$ parallel stages.
3. **Bitonic Sort Network:** To sort an arbitrary sequence of length $n$, recursively sort the first half in ascending order and the second half in descending order. Concatenating an ascending sequence with a descending sequence forms a bitonic sequence, which is then sorted by a single bitonic merge.

## Complexity & Properties

| Property | Bound / Value | Notes |
| --- | --- | --- |
| Total work (comparators) | $\Theta(n \log^2 n)$ | $\frac{n}{4} \log_2 n (\log_2 n + 1)$ compare-and-swap operations |
| Parallel depth (span) | $\Theta(\log^2 n)$ | $\frac{1}{2} \log_2 n (\log_2 n + 1)$ synchronous stages |
| Auxiliary space | $O(1)$ iterative / $O(\log n)$ recursive | In-place |
| Data-oblivious | Yes | Fixed comparator network; resistant to timing side-channels |
| Stable | No | Non-adjacent swaps do not preserve relative order of equal keys |

**Trade-offs:** On a single CPU core, $\Theta(n \log^2 n)$ comparisons is slower than $O(n \log n)$ comparison sorts like quicksort or mergesort. On GPUs and hardware sorting networks, however, bitonic sort excels because every stage consists of independent compare-and-swap pairs with high memory locality and zero branch divergence.

## C# Implementation

```csharp
using System;

public static class BitonicSorter
{
    /// <summary>
    /// Sorts an array whose length is a power of two using iterative bitonic sort.
    /// </summary>
    public static void Sort<T>(T[] array, bool ascending = true) where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(array);
        int n = array.Length;
        if (n <= 1) return;
        if ((n & (n - 1)) != 0)
            throw new ArgumentException("Array length must be a power of two.", nameof(array));

        // k is the size of the bitonic sequence being merged (2, 4, 8, ..., n)
        for (int k = 2; k <= n; k <<= 1)
        {
            // j is the stride between compared elements (k/2, k/4, ..., 1)
            for (int j = k >> 1; j > 0; j >>= 1)
            {
                for (int i = 0; i < n; i++)
                {
                    int partner = i ^ j;
                    if (partner > i)
                    {
                        bool dir = ((i & k) == 0) == ascending;
                        int cmp = array[i].CompareTo(array[partner]);
                        if ((dir && cmp > 0) || (!dir && cmp < 0))
                        {
                            (array[i], array[partner]) = (array[partner], array[i]);
                        }
                    }
                }
            }
        }
    }

    public static void Main()
    {
        int[] data = { 10, 30, 11, 20, 4, 330, 21, 110 };
        Sort(data);
        Console.WriteLine(string.Join(", ", data)); // 4, 10, 11, 20, 21, 30, 110, 330
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

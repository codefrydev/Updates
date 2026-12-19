---
title: "Linear search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Sequential search over a list of elements until a target is found or all elements are checked, running in O(n) worst-case time."
tags: ["Algorithms", "Data Structures"]
keywords: ["Linear search", "Sequential search", "Sentinel search", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/linear-search.png"
    alt: "Linear search algorithm thumbnail"
---

**Linear search** (or **sequential search**) is the simplest search algorithm: it inspects each element of a list in order until a match for the target value $T$ is found or the end of the list is reached.

## Variants

{{< algo-sim algo="linear-search" family="search" gif="../../algorithms/gifs/linear-search.gif" alt="Step-by-step visualization of Linear search" >}}

1. **Standard linear search:** Checks both the loop bound ($i < n$) and the equality condition ($L[i] = T$) on every iteration.
2. **Sentinel linear search:** Places $T$ at the end of a mutable buffer ($L[n] = T$) so the loop only checks $L[i] = T$. Once the loop exits, a single check ($i < n$) determines whether $T$ was found in the original data. This halves the number of comparisons per iteration.
3. **Ordered linear search:** If $L$ is sorted ($L_0 \le L_1 \le \dots \le L_{n-1}$), the search can terminate early as soon as $L[i] \ge T$.

## Complexity Analysis

For a list of $n$ elements:

| Case | Comparisons | Big-O |
| :--- | :--- | :--- |
| Best case (first element) | $1$ | $O(1)$ |
| Worst case (absent or last) | $n$ | $O(n)$ |
| Average case (present once, uniform) | $\frac{n + 1}{2}$ | $O(n)$ |
| Space complexity | $O(1)$ | $O(1)$ |

If the target $T$ appears $k$ times in a uniformly random permutation, the expected number of comparisons is:

$$\begin{cases} n & \text{if } k = 0 \cr \dfrac{n + 1}{k + 1} & \text{if } 1 \le k \le n \end{cases}$$

### Non-Uniform Access Probabilities

When some items are queried far more frequently than others, placing hot items near the front reduces expected cost. Self-organizing list heuristics—such as **Move-to-Front (MTF)** (moving a found item to index $0$) or **Transpose** (swapping a found item with its predecessor)—adaptively approximate the optimal static ordering without knowing access probabilities in advance.

## When to Use Linear Search

- **Small arrays:** For small $n$ (typically $n \lesssim 64$–$100$), linear search often outperforms binary search due to branch predictability, sequential cache prefetching, and zero preprocessing cost.
- **Unsorted or single-use data:** Sorting ($O(n \log n)$) or building a hash table ($O(n)$) is only worthwhile when multiple queries will follow.

## C# Implementation

```csharp
using System;

public static class LinearSearchAlgorithms
{
    public static int Search<T>(ReadOnlySpan<T> items, T target)
        where T : IEquatable<T>
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].Equals(target))
                return i;
        }
        return -1;
    }

    // Sentinel variant: requires a buffer with one extra slot at items[length].
    public static int SentinelSearch<T>(Span<T> bufferWithExtraSlot, int length, T target)
        where T : IEquatable<T>
    {
        T saved = bufferWithExtraSlot[length];
        bufferWithExtraSlot[length] = target;

        int i = 0;
        while (!bufferWithExtraSlot[i].Equals(target))
            i++;

        bufferWithExtraSlot[length] = saved;
        return i < length ? i : -1;
    }

    // Early-exit variant for sorted spans.
    public static int OrderedSearch<T>(ReadOnlySpan<T> sortedItems, T target)
        where T : IComparable<T>
    {
        for (int i = 0; i < sortedItems.Length; i++)
        {
            int cmp = sortedItems[i].CompareTo(target);
            if (cmp == 0) return i;
            if (cmp > 0) return -1;
        }
        return -1;
    }
}

public static class Program
{
    public static void Main()
    {
        int[] data = { 14, 3, 27, 9, 42, 18 };
        Console.WriteLine($"Index of 42: {LinearSearchAlgorithms.Search<int>(data, 42)}");

        Span<int> buffer = new int[data.Length + 1];
        data.CopyTo(buffer);
        Console.WriteLine($"Sentinel index of 9: {LinearSearchAlgorithms.SentinelSearch(buffer, data.Length, 9)}");

        int[] sorted = { 3, 9, 14, 18, 27, 42 };
        Console.WriteLine($"Ordered search for 20: {LinearSearchAlgorithms.OrderedSearch<int>(sorted, 20)}");
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})

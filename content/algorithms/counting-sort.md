---
title: "Counting sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Counting sort is a stable, non-comparison integer sorting algorithm that runs in O(n + k) time using frequency counts and prefix sums."
tags: ["Algorithms", "Sorting"]
keywords: ["Counting sort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/counting-sort.png"
    alt: "Counting sort algorithm thumbnail"
---

**Counting sort** is an integer sorting algorithm invented by Harold H. Seward (1954). Given $n$ items with integer keys in a known range $[0, k]$ (or $[\min, \max]$ with span $k = \max - \min + 1$), it sorts the collection in $O(n + k)$ time by counting key frequencies and computing prefix sums to place each item directly into its final position.

Because it does not compare elements against each other, counting sort bypasses the $\Omega(n \log n)$ lower bound for comparison-based sorting.

## How Counting Sort Works

{{< algo-sim algo="counting-sort" family="sorting" gif="../../algorithms/gifs/counting-sort.gif" alt="Step-by-step visualization of Counting Sort" >}}

1. **Count Frequencies:** Allocate an integer array `count` of length $k + 1$ initialized to $0$. Scan the input and increment `count[key(item)]` for each item.
2. **Prefix Sums:** Replace each entry with its cumulative sum:
   $$\text{count}[j] \leftarrow \sum_{i=0}^{j} \text{count}[i]$$
   After this step, `count[j]` equals the 1-based ending position in the output array for items with key $j$.
3. **Stable Placement:** Iterate over the input array **in reverse order** (from $n - 1$ down to $0$). For each item with key $j$, decrement `count[j]` and write the item to `output[count[j]]`. Iterating backwards preserves the relative order of items with equal keys, guaranteeing **stability**.

## Complexity and Trade-offs

| Property | Value |
| :--- | :--- |
| **Time Complexity** | $O(n + k)$ (best, average, and worst case) |
| **Space Complexity** | $O(n + k)$ |
| **Stable** | Yes (when placing in reverse) |
| **In-place** | No (an in-place variant exists but is unstable) |

- **When to use:** Ideal when $k = O(n)$ (small key range relative to the number of items) or as the stable digit-sorting subroutine inside **radix sort**.
- **When to avoid:** Unsuitable when $k \gg n$ (e.g., sorting 1,000 arbitrary 64-bit integers), where allocating a `count` array of size $k$ wastes memory and time.

## C# Implementation

The following C# implementation supports both sorting raw integer arrays (including negative values via offset) and stably sorting generic objects by an integer key selector.

```csharp
using System;

public static class CountingSort
{
    /// <summary>
    /// Stably sorts items by an integer key selector in O(n + k) time.
    /// </summary>
    public static T[] SortByKey<T>(T[] items, Func<T, int> keySelector)
    {
        if (items.Length <= 1) return (T[])items.Clone();

        int min = int.MaxValue;
        int max = int.MinValue;
        var keys = new int[items.Length];

        for (int i = 0; i < items.Length; i++)
        {
            int k = keySelector(items[i]);
            keys[i] = k;
            if (k < min) min = k;
            if (k > max) max = k;
        }

        int range = max - min + 1;
        var count = new int[range];

        for (int i = 0; i < keys.Length; i++)
            count[keys[i] - min]++;

        for (int i = 1; i < range; i++)
            count[i] += count[i - 1];

        var output = new T[items.Length];
        for (int i = items.Length - 1; i >= 0; i--)
        {
            int bucket = keys[i] - min;
            output[--count[bucket]] = items[i];
        }

        return output;
    }

    /// <summary>
    /// Sorts an array of integers in-place in O(n + k) time.
    /// </summary>
    public static void SortInts(int[] values)
    {
        if (values.Length <= 1) return;

        int min = values[0], max = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < min) min = values[i];
            if (values[i] > max) max = values[i];
        }

        int range = max - min + 1;
        var count = new int[range];
        for (int i = 0; i < values.Length; i++)
            count[values[i] - min]++;

        int writeIdx = 0;
        for (int i = 0; i < range; i++)
        {
            int c = count[i];
            int val = i + min;
            while (c-- > 0)
                values[writeIdx++] = val;
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

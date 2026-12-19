---
title: "Quicksort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Divide-and-conquer in-place sorting via partitioning: Lomuto vs. Hoare partitioning, complexity, and C# implementation."
tags: ["Algorithms", "Sorting", "Divide and Conquer"]
keywords: ["Quicksort", "Sorting", "Partition", "Hoare", "C#"]
cover:
    image: "algorithms/covers/quicksort.png"
    alt: "Quicksort algorithm thumbnail"
---

**Quicksort** (Tony Hoare, 1959) is an efficient, in-place, divide-and-conquer comparison sort. Despite a worst-case bound of $O(n^2)$, its inner loop has excellent CPU cache locality, making it one of the fastest general-purpose sorting algorithms in practice.

## How It Works

{{< algo-sim algo="quicksort" family="sorting" gif="../../algorithms/gifs/quicksort.gif" alt="Step-by-step visualization of Quicksort" >}}

1. **Choose a pivot** element from the subarray (e.g., median-of-three or random pivot to avoid worst-case $O(n^2)$ on already-sorted input).
2. **Partition** the subarray so elements $\le \text{pivot}$ are on the left and elements $\ge \text{pivot}$ are on the right.
3. **Recurse** on the left and right partitions (switching to insertion sort for tiny subarrays, or bounding recursion depth as in **Introsort**).

## Complexity

| Case | Time Complexity | Space (Call Stack) |
| --- | --- | --- |
| Best / Average | $O(n \log n)$ | $O(\log n)$ |
| Worst (bad pivots) | $O(n^2)$ | $O(n)$ (or $O(\log n)$ with tail-call optimization) |

- **Stability**: Not stable in standard in-place form.
- **Practical note**: `.NET`'s `Array.Sort` uses **Introsort** (Quicksort + Heapsort fallback + Insertion sort).

## C# Implementation (Hoare Partition)

```csharp
using System;

public static class QuickSortAlgorithm
{
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array.Length <= 1) return;
        Sort(array, 0, array.Length - 1);
    }

    private static void Sort<T>(T[] array, int left, int right) where T : IComparable<T>
    {
        while (left < right)
        {
            int split = HoarePartition(array, left, right);

            // Recurse on smaller half first to keep stack depth O(log n)
            if (split - left < right - split)
            {
                Sort(array, left, split);
                left = split + 1;
            }
            else
            {
                Sort(array, split + 1, right);
                right = split;
            }
        }
    }

    private static int HoarePartition<T>(T[] array, int left, int right) where T : IComparable<T>
    {
        T pivot = array[left + (right - left) / 2];
        int i = left - 1;
        int j = right + 1;

        while (true)
        {
            do { i++; } while (array[i].CompareTo(pivot) < 0);
            do { j--; } while (array[j].CompareTo(pivot) > 0);

            if (i >= j) return j;
            (array[i], array[j]) = (array[j], array[i]);
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

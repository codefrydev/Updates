---
title: "Merge sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Stable O(n log n) divide-and-conquer sorting algorithm with predictable worst-case performance and C# implementation."
tags: ["Algorithms", "Sorting", "Divide and Conquer"]
keywords: ["Merge sort", "Stable sort", "Divide and conquer", "External sorting", "C#"]
cover:
    image: "algorithms/covers/merge-sort.png"
    alt: "Merge sort algorithm thumbnail"
---

**Merge sort** (John von Neumann, 1945) is a stable, divide-and-conquer comparison sort with a guaranteed $O(n \log n)$ worst-case time complexity.

## How It Works

{{< algo-sim algo="merge-sort" family="sorting" gif="../../algorithms/gifs/merge-sort.gif" alt="Step-by-step visualization of Merge Sort" >}}

1. **Divide**: Split the array of length $n$ into two halves of size $\lfloor n/2 \rfloor$ and $\lceil n/2 \rceil$.
2. **Conquer**: Recursively sort each half (base case: length $\le 1$).
3. **Combine (Merge)**: Merge the two sorted halves in linear time $O(n)$ by repeatedly taking the smaller front element (breaking ties in favor of the left half to preserve stability).

## Complexity

| Case | Time Complexity | Auxiliary Space | Stable |
| --- | --- | --- | --- |
| Best / Average / Worst | $O(n \log n)$ | $O(n)$ (arrays) / $O(\log n)$ (linked lists) | Yes |

Because it accesses data sequentially during merging, Merge sort is the foundation of **external sorting** (sorting datasets larger than RAM) and **Timsort**.

## C# Implementation

```csharp
using System;

public static class MergeSortAlgorithm
{
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array.Length <= 1) return;
        var buffer = new T[array.Length];
        Sort(array, buffer, 0, array.Length - 1);
    }

    private static void Sort<T>(T[] array, T[] buffer, int left, int right) where T : IComparable<T>
    {
        if (left >= right) return;

        int mid = left + (right - left) / 2;
        Sort(array, buffer, left, mid);
        Sort(array, buffer, mid + 1, right);
        Merge(array, buffer, left, mid, right);
    }

    private static void Merge<T>(T[] array, T[] buffer, int left, int mid, int right) where T : IComparable<T>
    {
        Array.Copy(array, left, buffer, left, right - left + 1);

        int i = left;
        int j = mid + 1;
        int k = left;

        while (i <= mid && j <= right)
        {
            if (buffer[i].CompareTo(buffer[j]) <= 0)
                array[k++] = buffer[i++];
            else
                array[k++] = buffer[j++];
        }

        while (i <= mid)
            array[k++] = buffer[i++];
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

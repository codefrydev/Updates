---
title: "Heapsort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "In-place O(n log n) comparison sort using a binary max-heap, with zero extra array allocation and C# Span<T> implementation."
tags: ["Algorithms", "Sorting", "Data Structures"]
keywords: ["Heapsort", "Binary heap", "In-place sort", "C#"]
cover:
    image: "algorithms/covers/heapsort.png"
    alt: "Heapsort algorithm thumbnail"
---

**Heapsort** (J. W. J. Williams, 1964) is an in-place comparison sort that builds a binary max-heap in $O(n)$ time and repeatedly extracts the maximum element to the end of the array.

{{< algo-sim algo="heapsort" family="sorting" gif="../../algorithms/gifs/heapsort.gif" alt="Step-by-step visualization of Heapsort" >}}

## Complexity

| Case | Time Complexity | Space | Stable |
| --- | --- | --- | --- |
| Best / Average / Worst | $O(n \log n)$ | $O(1)$ | No |

Because of its $O(n \log n)$ worst-case guarantee and $O(1)$ space, **Introsort** (`.NET Array.Sort`) falls back to Heapsort whenever Quicksort's recursion depth exceeds $2 \lfloor \log_2 n \rfloor$.

## C# Implementation

```csharp
using System;

public static class HeapSortAlgorithm
{
    public static void Sort<T>(Span<T> span) where T : IComparable<T>
    {
        int n = span.Length;

        // Build max-heap bottom-up in O(n)
        for (int i = n / 2 - 1; i >= 0; i--)
            SiftDown(span, i, n);

        // Extract max elements from heap one by one
        for (int end = n - 1; end > 0; end--)
        {
            (span[0], span[end]) = (span[end], span[0]);
            SiftDown(span, 0, end);
        }
    }

    private static void SiftDown<T>(Span<T> span, int root, int heapSize) where T : IComparable<T>
    {
        while (true)
        {
            int left = 2 * root + 1;
            if (left >= heapSize) break;

            int largest = root;
            if (span[left].CompareTo(span[largest]) > 0) largest = left;

            int right = left + 1;
            if (right < heapSize && span[right].CompareTo(span[largest]) > 0) largest = right;

            if (largest == root) break;

            (span[root], span[largest]) = (span[largest], span[root]);
            root = largest;
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

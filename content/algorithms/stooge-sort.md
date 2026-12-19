---
title: "Stooge sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Stooge sort is a recursive sorting algorithm with O(n^(log 3 / log 1.5)) ≈ O(n^2.7095) time complexity, primarily studied for pedagogical analysis."
tags: ["Algorithms", "Sorting"]
keywords: ["Stooge sort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/stooge-sort.png"
    alt: "Stooge sort algorithm thumbnail"
---

**Stooge sort** is a recursive, in-place comparison sorting algorithm named after *The Three Stooges*. It is notable for having a super-quadratic time complexity of $O(n^{\log_{1.5} 3}) \approx O(n^{2.7095})$, making it significantly slower than $O(n^2)$ algorithms such as insertion sort or bubble sort.

## Algorithm

{{< algo-sim algo="stooge-sort" family="sorting" gif="../../algorithms/gifs/stooge-sort.gif" alt="Step-by-step visualization of Stooge sort" >}}

Given a subarray $A[l \dots r]$ of length $n = r - l + 1$:

1. If $A[l] > A[r]$, swap $A[l]$ and $A[r]$.
2. If $n \ge 3$, let $t = \lfloor n / 3 \rfloor$ (so that the remaining $2/3$ subarrays have length $\lceil 2n / 3 \rceil$):
   - Recursively Stooge sort the initial $2/3$ of the subarray: $A[l \dots r - t]$.
   - Recursively Stooge sort the final $2/3$ of the subarray: $A[l + t \dots r]$.
   - Recursively Stooge sort the initial $2/3$ of the subarray again: $A[l \dots r - t]$.

Rounding the recursive subarray length **up** to $\lceil 2n / 3 \rceil$ (equivalently, setting the offset $t = \lfloor n / 3 \rfloor$) is essential. For example, when $n = 5$, $\lceil 2 \cdot 5 / 3 \rceil = 4$; using $\lfloor 2 \cdot 5 / 3 \rfloor = 3$ would fail to sort certain permutations.

## Complexity and Properties

| Metric | Bound |
| :--- | :--- |
| Best-case time | $\Theta(n^{\log_{1.5} 3})$ |
| Average-case time | $\Theta(n^{\log_{1.5} 3})$ |
| Worst-case time | $\Theta(n^{\log_{1.5} 3}) \approx \Theta(n^{2.7095})$ |
| Auxiliary space | $O(\log_{1.5} n) = O(\log n)$ (call stack) |
| Stable? | No |
| In-place? | Yes |

### Recurrence Analysis

Each call on size $n \ge 3$ performs $O(1)$ work and makes $3$ recursive calls on subarrays of size $\lceil 2n / 3 \rceil$:
$$T(n) = 3\,T\!\left(\left\lceil \frac{2n}{3} \right\rceil\right) + \Theta(1)$$
By the Master Theorem ($a = 3$, $b = 3/2$), $n^{\log_{3/2} 3} \approx n^{2.7095}$ dominates the $\Theta(1)$ work, giving $T(n) = \Theta(n^{\log_{1.5} 3})$.

## C# Implementation

```csharp
using System;

public static class StoogeSorter
{
    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array is null || array.Length <= 1)
            return;

        StoogeSort(array, 0, array.Length - 1);
    }

    private static void StoogeSort<T>(T[] array, int left, int right) where T : IComparable<T>
    {
        if (array[left].CompareTo(array[right]) > 0)
        {
            (array[left], array[right]) = (array[right], array[left]);
        }

        int length = right - left + 1;
        if (length >= 3)
        {
            int third = length / 3;
            StoogeSort(array, left, right - third);
            StoogeSort(array, left + third, right);
            StoogeSort(array, left, right - third);
        }
    }

    public static void Main()
    {
        int[] data = [29, 10, 14, 37, 13, 5, 22];
        Sort(data);
        Console.WriteLine(string.Join(", ", data));
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

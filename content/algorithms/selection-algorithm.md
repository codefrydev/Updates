---
title: "Selection algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Algorithms for finding the kth smallest element (kth order statistic) in an unordered collection in linear time."
tags: ["Algorithms", "Sorting"]
keywords: ["Selection algorithm", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/selection-algorithm.png"
    alt: "Selection algorithm algorithm thumbnail"
---

A **selection algorithm** finds the $k$-th smallest element (the **$k$-th order statistic**) in an unordered collection of $n$ comparable elements. Special cases include finding the minimum ($k = 0$), maximum ($k = n - 1$), and median ($k = \lfloor n / 2 \rfloor$).

While sorting the entire collection solves selection in $\Theta(n \log n)$ time, specialized partition-based algorithms solve it in **$O(n)$** time.

---

## Core Approaches

{{< algo-sim algo="selection-algorithm" family="sorting" gif="../../algorithms/gifs/selection-algorithm.gif" alt="Step-by-step visualization of Selection algorithm" >}}

### 1. Quickselect (Hoare, 1961)
Quickselect applies Quicksort's partitioning around a randomly chosen pivot $p$, splitting the array into elements $< p$ ($L$) and elements $\ge p$ ($R$), then recurses into **only one** side:
- If $k < \lvert L \rvert$, recurse on $L$.
- If $k = \lvert L \rvert$, the pivot is the answer.
- Otherwise, recurse on $R$ for index $k - \lvert L \rvert - 1$.

Because each step shrinks the problem by a constant fraction on average, Quickselect runs in **$O(n)$ expected time** and $O(1)$ auxiliary space, though a pathological pivot sequence yields $O(n^2)$ worst-case time.

### 2. Median of Medians (BFPRT, 1973)
To guarantee **$O(n)$ worst-case time** deterministically, Blum, Floyd, Pratt, Rivest, and Tarjan choose the pivot as follows:
1. Divide the $n$ elements into $\lceil n / 5 \rceil$ groups of $5$ elements (plus at most one remainder group).
2. Find the median of each group of $5$ in $O(1)$ time.
3. Recursively find the **median of those $\lceil n / 5 \rceil$ medians** and use it as the pivot.

This pivot is guaranteed to be larger than at least $\frac{3}{10}n - 6$ elements and smaller than at least $\frac{3}{10}n - 6$ elements, so the recursive partition step has size at most $\frac{7}{10}n + 6$. The total work satisfies:

$$T(n) \le T\!\left(\left\lceil \frac{n}{5} \right\rceil\right) + T\!\left(\frac{7n}{10} + 6\right) + O(n) = O(n)$$

because $\frac{1}{5} + \frac{7}{10} = \frac{9}{10} < 1$.

### 3. Introselect
Used in standard libraries (such as C++ `std::nth_element` and Rust `select_nth_unstable`), **Introselect** starts with Quickselect (or Floyd–Rivest sampling) for small constants and falls back to Median of Medians only if recursion depth exceeds $c \log n$, achieving both fast average speed and $O(n)$ worst-case time.

---

## Complexity & Comparison Lower Bounds

| Algorithm | Average Time | Worst-Case Time | Space | Notes |
| :--- | :--- | :--- | :--- | :--- |
| **Sort & Index** | $O(n \log n)$ | $O(n \log n)$ | $O(\log n)$–$O(n)$ | Simple; sorts entire array |
| **Heapselect** (size-$k$ max-heap) | $O(n \log k)$ | $O(n \log k)$ | $O(k)$ | Great for streaming / small $k$ |
| **Quickselect** (random pivot) | $O(n)$ | $O(n^2)$ | $O(1)$ iterative | Fastest in practice |
| **Median of Medians** | $O(n)$ | $O(n)$ | $O(\log n)$ | Deterministic linear worst-case |

In the comparison model:
- Finding the minimum requires exactly $n - 1$ comparisons.
- Finding the second smallest requires $n + \lceil \log_2 n \rceil - 2$ comparisons in the worst case.
- Finding the $k$-th smallest requires at least $n + \min(k, n - k) - O(1)$ comparisons on average (matched by the Floyd–Rivest algorithm).

---

## C# Implementation

Below are in-place implementations of **Quickselect** (0-based $k$) and deterministic **Median of Medians**.

```csharp
using System;
using System.Collections.Generic;

public static class SelectionAlgorithms
{
    /// <summary>
    /// Randomized Quickselect: returns the k-th smallest element (0-based) in O(n) expected time.
    /// Mutates the input span in-place.
    /// </summary>
    public static T Quickselect<T>(Span<T> data, int k, Random? rng = null)
        where T : IComparable<T>
    {
        if ((uint)k >= (uint)data.Length)
            throw new ArgumentOutOfRangeException(nameof(k));

        rng ??= Random.Shared;
        int left = 0, right = data.Length - 1;

        while (left < right)
        {
            int pivotIndex = rng.Next(left, right + 1);
            int finalPivot = Partition(data, left, right, pivotIndex);

            if (k == finalPivot)
                return data[k];
            if (k < finalPivot)
                right = finalPivot - 1;
            else
                left = finalPivot + 1;
        }

        return data[left];
    }

    /// <summary>
    /// Deterministic Median-of-Medians: returns the k-th smallest element (0-based)
    /// in guaranteed O(n) worst-case time.
    /// </summary>
    public static T MedianOfMedians<T>(Span<T> data, int k)
        where T : IComparable<T>
    {
        if ((uint)k >= (uint)data.Length)
            throw new ArgumentOutOfRangeException(nameof(k));

        return SelectDeterministic(data, 0, data.Length - 1, k);
    }

    private static T SelectDeterministic<T>(Span<T> data, int left, int right, int k)
        where T : IComparable<T>
    {
        while (left < right)
        {
            int n = right - left + 1;
            if (n <= 5)
            {
                InsertionSort(data.Slice(left, n));
                return data[left + k - left];
            }

            // Compute medians of groups of 5 and move them to the front of data[left..]
            int numMedians = 0;
            for (int i = left; i <= right; i += 5)
            {
                int groupLen = Math.Min(5, right - i + 1);
                InsertionSort(data.Slice(i, groupLen));
                int medianIdx = i + groupLen / 2;
                (data[left + numMedians], data[medianIdx]) = (data[medianIdx], data[left + numMedians]);
                numMedians++;
            }

            // Recursively find the median of the group medians
            int momTarget = left + numMedians / 2;
            SelectDeterministic(data, left, left + numMedians - 1, momTarget);

            int finalPivot = Partition(data, left, right, momTarget);
            if (k == finalPivot)
                return data[k];
            if (k < finalPivot)
                right = finalPivot - 1;
            else
                left = finalPivot + 1;
        }

        return data[left];
    }

    private static int Partition<T>(Span<T> data, int left, int right, int pivotIndex)
        where T : IComparable<T>
    {
        T pivotValue = data[pivotIndex];
        (data[pivotIndex], data[right]) = (data[right], data[pivotIndex]);

        int storeIndex = left;
        for (int i = left; i < right; i++)
        {
            if (data[i].CompareTo(pivotValue) < 0)
            {
                (data[storeIndex], data[i]) = (data[i], data[storeIndex]);
                storeIndex++;
            }
        }

        (data[right], data[storeIndex]) = (data[storeIndex], data[right]);
        return storeIndex;
    }

    private static void InsertionSort<T>(Span<T> slice) where T : IComparable<T>
    {
        for (int i = 1; i < slice.Length; i++)
        {
            T key = slice[i];
            int j = i - 1;
            while (j >= 0 && slice[j].CompareTo(key) > 0)
            {
                slice[j + 1] = slice[j];
                j--;
            }
            slice[j + 1] = key;
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

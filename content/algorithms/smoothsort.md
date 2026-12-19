---
title: "Smoothsort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Edsger Dijkstra's adaptive in-place comparison sort based on a forest of Leonardo heaps that runs in O(n) on presorted input and O(n log n) worst case."
tags: ["Algorithms", "Sorting"]
keywords: ["Smoothsort", "Algorithms", "Sorting", "Leonardo heap", "Adaptive sort"]
cover:
    image: "algorithms/covers/smoothsort.png"
    alt: "Smoothsort algorithm thumbnail"
---

**Smoothsort** is an in-place, comparison-based sorting algorithm invented by Edsger Dijkstra in 1981. Like heapsort, it organizes the array into an implicit priority queue and repeatedly extracts the maximum. Unlike heapsort—which always takes $\Theta(n \log n)$ time even on sorted input—smoothsort is **adaptive**: it runs in **$O(n)$ time** when the input is already sorted (or nearly sorted) while preserving an **$O(n \log n)$ worst-case bound** and **$O(1)$ auxiliary space**.

## Leonardo Heaps

{{< algo-sim algo="smoothsort" family="sorting" gif="../../algorithms/gifs/smoothsort.gif" alt="Step-by-step visualization of Smoothsort" >}}

Standard heapsort stores a binary tree in breadth-first order, placing the root at index $0$. Every extracted maximum must pass through index $0$ and be swapped to the end of the array, destroying any existing sorted order.

Smoothsort instead maps subtrees in **post-order**, placing each subtree's root at its **rightmost index**:

- Subtree sizes are **Leonardo numbers**, defined by:
  $$L(0) = L(1) = 1, \qquad L(k+2) = L(k+1) + L(k) + 1$$
  yielding $1, 1, 3, 5, 9, 15, 25, 41, \dots$
- Any array prefix of length $n$ decomposes uniquely into a greedy sequence of decreasing Leonardo trees (with at most the last two having equal order $1$ and $0$).
- Each Leonardo tree is a **max-heap**: every parent is $\ge$ its two children (at indices $r - 1$ for the right child of order $k-2$, and $r - 1 - L(k-2)$ for the left child of order $k-1$).
- Additionally, the **roots** of all trees in the forest are maintained in **non-decreasing order from left to right**, making the rightmost element the global maximum.

Because a sorted array already satisfies both the max-heap property and the sorted-roots property, smoothsort performs no swaps on sorted input.

## How the Algorithm Works

1. **Heap-Growing Phase (left to right):**
   Add elements one by one to the Leonardo forest:
   - If the two rightmost trees have consecutive orders $k+1$ and $k$, the new element becomes the root of a merged tree of order $k+2$.
   - Otherwise, the new element starts a new singleton tree of order $1$ (or $0$ if the current rightmost tree already has order $1$).
   - Restore the root-ordering and heap invariants using `Trinkle` (or `Sift` if the new node will later become an internal child rather than a final root).

2. **Heap-Shrinking Phase (right to left):**
   The rightmost element is already the global maximum in its final sorted position:
   - If it is a leaf (order $0$ or $1$), simply remove it from the forest.
   - If it is an internal node of order $k \ge 2$, removing it exposes its left child (order $k-1$) and right child (order $k-2$) as two new roots. Restore their sorted-root order via `SemiTrinkle` (which checks against the preceding root and invokes `Trinkle` if needed).

## Complexity and Trade-offs

| Metric | Smoothsort | Heapsort |
| :--- | :--- | :--- |
| **Best-Case Time** | $O(n)$ | $O(n \log n)$ |
| **Average / Worst-Case Time** | $O(n \log n)$ | $O(n \log n)$ |
| **Auxiliary Space** | $O(1)$ (a 64-bit bitmask handles $n < 3.4 \times 10^{13}$) | $O(1)$ |
| **Stable** | No | No |
| **Adaptive** | Yes | No |

In practice, smoothsort has higher constant factors and more complex indexing than standard heapsort or introsort, so it is rarely faster on random data. Its main real-world adoption has been in **musl libc's `qsort()`**, where $O(1)$ space, guaranteed $O(n \log n)$ worst case, and $O(n)$ best case are all desirable.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class SmoothSort
{
    // Precomputed Leonardo numbers L(0)..L(45) fit in signed 32-bit int;
    // L(45) = 2,298,056,119 (fits in uint) and L(44) = 1,420,278,311 (fits in int).
    private static readonly int[] Leo = BuildLeonardoNumbers();

    private static int[] BuildLeonardoNumbers()
    {
        var nums = new int[45];
        nums[0] = 1;
        nums[1] = 1;
        for (int i = 2; i < nums.Length; i++)
            nums[i] = nums[i - 1] + nums[i - 2] + 1;
        return nums;
    }

    public static void Sort<T>(T[] array, IComparer<T>? comparer = null)
    {
        if (array is null) throw new ArgumentNullException(nameof(array));
        int n = array.Length;
        if (n <= 1) return;

        comparer ??= Comparer<T>.Default;

        // Bitmask of active tree orders shifted by `orderShift`
        ulong mask = 1;
        int orderShift = 1;

        // Phase 1: Grow the Leonardo heap forest from left to right
        for (int head = 0; head < n - 1; head++)
        {
            if ((mask & 0b11UL) == 0b11UL)
            {
                // Merge two rightmost trees of orders k+1 and k into k+2
                mask >>= 2;
                mask |= 1UL;
                orderShift += 2;
            }
            else
            {
                if (orderShift == 1)
                {
                    mask <<= 1;
                    mask |= 1UL;
                    orderShift = 0;
                }
                else
                {
                    mask <<= orderShift - 1;
                    mask |= 1UL;
                    orderShift = 1;
                }
            }

            // If this node will be merged before the forest finishes growing,
            // only its internal heap property matters right now.
            bool isFinalRoot =
                (orderShift == 0 && head + 1 == n - 1) ||
                (orderShift == 1 && head + 1 == n - 1) ||
                ((mask & 0b11UL) != 0b11UL && head + Leo[Math.Max(0, orderShift - 1)] + 1 >= n);

            if (isFinalRoot)
                Trinkle(array, head, mask, orderShift, comparer, isTrusty: false);
            else
                Sift(array, head, orderShift, comparer);
        }

        Trinkle(array, n - 1, mask, orderShift, comparer, isTrusty: false);

        // Phase 2: Shrink the forest from right to left
        for (int head = n - 1; head > 0; head--)
        {
            if (orderShift <= 1)
            {
                // Detach a leaf tree of order 0 or 1
                do
                {
                    mask >>= 1;
                    orderShift++;
                }
                while (mask != 0 && (mask & 1UL) == 0);
            }
            else
            {
                // Expose left child (order k-1) and right child (order k-2)
                int rightChild = head - 1;
                int leftChild = rightChild - Leo[orderShift - 2];

                mask &= ~1UL;
                mask <<= 2;
                mask |= 0b11UL;
                orderShift -= 2;

                Trinkle(array, leftChild, mask >> 1, orderShift + 1, comparer, isTrusty: true);
                Trinkle(array, rightChild, mask, orderShift, comparer, isTrusty: true);
            }
        }
    }

    private static void Sift<T>(T[] arr, int root, int order, IComparer<T> cmp)
    {
        T value = arr[root];
        while (order > 1)
        {
            int right = root - 1;
            int left = right - Leo[order - 2];
            int maxChild;
            int nextOrder;

            if (cmp.Compare(arr[left], arr[right]) >= 0)
            {
                maxChild = left;
                nextOrder = order - 1;
            }
            else
            {
                maxChild = right;
                nextOrder = order - 2;
            }

            if (cmp.Compare(value, arr[maxChild]) >= 0)
                break;

            arr[root] = arr[maxChild];
            root = maxChild;
            order = nextOrder;
        }
        arr[root] = value;
    }

    private static void Trinkle<T>(
        T[] arr,
        int root,
        ulong mask,
        int order,
        IComparer<T> cmp,
        bool isTrusty)
    {
        T value = arr[root];
        while (mask != 1UL)
        {
            int stepRoot = root - Leo[order];
            if (cmp.Compare(arr[stepRoot], value) <= 0)
                break;

            if (!isTrusty && order > 1)
            {
                int right = root - 1;
                int left = right - Leo[order - 2];
                if (cmp.Compare(arr[right], arr[stepRoot]) >= 0 ||
                    cmp.Compare(arr[left], arr[stepRoot]) >= 0)
                {
                    break;
                }
            }

            arr[root] = arr[stepRoot];
            root = stepRoot;

            do
            {
                mask >>= 1;
                order++;
            }
            while ((mask & 1UL) == 0);

            isTrusty = false;
        }

        if (!isTrusty)
        {
            arr[root] = value;
            Sift(arr, root, order, cmp);
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

---
title: "Introsort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Introsort (introspective sort) is a hybrid sorting algorithm that combines Quicksort, Heapsort, and Insertion Sort to achieve fast average performance and an O(n log n) worst-case bound."
tags: ["Algorithms", "Sorting"]
keywords: ["Introsort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/introsort.png"
    alt: "Introsort algorithm thumbnail"
---

**Introsort** (introspective sort) is a hybrid comparison sorting algorithm invented by David Musser in 1997. It delivers the practical speed of Quicksort on typical inputs while eliminating Quicksort's $O(n^2)$ worst-case behavior by switching to Heapsort when recursion grows too deep.

## How It Works

{{< algo-sim algo="introsort" family="sorting" gif="../../algorithms/gifs/introsort.gif" alt="Step-by-step visualization of Introsort" >}}

Introsort combines three algorithms, each handling the regime where it is strongest:

1. **Small partitions ($n < 16$)**: Switches to **Insertion Sort**, which has minimal overhead and high cache locality on tiny slices.
2. **Normal partitions**: Runs **Quicksort** with median-of-three pivot selection, decrementing a depth budget `maxDepth` on each recursive call.
3. **Depth limit reached (`maxDepth == 0`)**: Switches to **Heapsort** on the current subarray. The initial depth budget is typically set to:
   $$\text{maxDepth} = 2 \lfloor \log_2 n \rfloor$$

Because Heapsort runs in $O(k \log k)$ worst-case time on a subarray of size $k$ and the Quicksort recursion depth never exceeds $2 \lfloor \log_2 n \rfloor$, the overall worst-case time complexity is guaranteed to be $O(n \log n)$.

## Properties and Complexity

| Property | Value |
| :--- | :--- |
| **Best-Case Time** | $O(n \log n)$ |
| **Average-Case Time** | $O(n \log n)$ |
| **Worst-Case Time** | $O(n \log n)$ |
| **Auxiliary Space** | $O(\log n)$ (recursion stack) |
| **In-Place** | Yes |
| **Stable** | No |

## Real-World Adoption

Introsort (and its modern descendants) is the backbone of many standard-library unstable sorts:

- **C++ STL (`std::sort`)**: GNU `libstdc++` and LLVM `libc++` use Introsort variants with $2 \lfloor \log_2 n \rfloor$ depth limits.
- **.NET (`Array.Sort`, `Span<T>.Sort`)**: Uses Introsort since .NET Framework 4.5.
- **Rust, Go, Boost (`pdqsort`)**: Pattern-defeating quicksort refines Introsort with branchless partitioning and adaptive linear-time detection for already-sorted or reversed inputs.

## C# Implementation

```csharp
using System;

public static class IntroSort
{
    private const int SizeThreshold = 16;

    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array is null) throw new ArgumentNullException(nameof(array));
        if (array.Length <= 1) return;

        int depthLimit = 2 * BitOperationsLog2(array.Length);
        SortInternal(array, 0, array.Length - 1, depthLimit);
    }

    private static void SortInternal<T>(T[] a, int left, int right, int depthLimit)
        where T : IComparable<T>
    {
        while (right > left)
        {
            int length = right - left + 1;
            if (length <= SizeThreshold)
            {
                InsertionSort(a, left, right);
                return;
            }

            if (depthLimit == 0)
            {
                HeapSort(a, left, right);
                return;
            }

            depthLimit--;
            int pivotIndex = PartitionMedianOfThree(a, left, right);

            // Recurse on the smaller side, loop on the larger side
            if (pivotIndex - left < right - pivotIndex)
            {
                SortInternal(a, left, pivotIndex - 1, depthLimit);
                left = pivotIndex + 1;
            }
            else
            {
                SortInternal(a, pivotIndex + 1, right, depthLimit);
                right = pivotIndex - 1;
            }
        }
    }

    private static int PartitionMedianOfThree<T>(T[] a, int left, int right)
        where T : IComparable<T>
    {
        int mid = left + ((right - left) >> 1);
        if (a[mid].CompareTo(a[left]) < 0) Swap(a, left, mid);
        if (a[right].CompareTo(a[left]) < 0) Swap(a, left, right);
        if (a[right].CompareTo(a[mid]) < 0) Swap(a, mid, right);

        Swap(a, mid, right);
        T pivot = a[right];

        int store = left;
        for (int i = left; i < right; i++)
        {
            if (a[i].CompareTo(pivot) <= 0)
            {
                Swap(a, store, i);
                store++;
            }
        }
        Swap(a, store, right);
        return store;
    }

    private static void InsertionSort<T>(T[] a, int left, int right)
        where T : IComparable<T>
    {
        for (int i = left + 1; i <= right; i++)
        {
            T key = a[i];
            int j = i - 1;
            while (j >= left && a[j].CompareTo(key) > 0)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
    }

    private static void HeapSort<T>(T[] a, int left, int right)
        where T : IComparable<T>
    {
        int n = right - left + 1;
        for (int i = n / 2 - 1; i >= 0; i--)
        {
            SiftDown(a, left, i, n);
        }
        for (int i = n - 1; i > 0; i--)
        {
            Swap(a, left, left + i);
            SiftDown(a, left, 0, i);
        }
    }

    private static void SiftDown<T>(T[] a, int offset, int root, int count)
        where T : IComparable<T>
    {
        while (true)
        {
            int leftChild = 2 * root + 1;
            if (leftChild >= count) break;

            int largest = leftChild;
            int rightChild = leftChild + 1;
            if (rightChild < count && a[offset + rightChild].CompareTo(a[offset + leftChild]) > 0)
            {
                largest = rightChild;
            }

            if (a[offset + root].CompareTo(a[offset + largest]) >= 0) break;

            Swap(a, offset + root, offset + largest);
            root = largest;
        }
    }

    private static int BitOperationsLog2(int n)
    {
        int log = 0;
        while ((n >>= 1) > 0) log++;
        return log;
    }

    private static void Swap<T>(T[] a, int i, int j)
    {
        (a[i], a[j]) = (a[j], a[i]);
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

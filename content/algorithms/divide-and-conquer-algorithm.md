---
title: "Divide-and-conquer algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An algorithm design paradigm that recursively decomposes a problem into smaller independent subproblems, solves them, and combines their results."
tags: ["Algorithms", "Foundations"]
keywords: ["Divide-and-conquer algorithm", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/divide-and-conquer-algorithm.png"
    alt: "Divide-and-conquer algorithm algorithm thumbnail"
---

**Divide and conquer** (D&C) is an algorithm design paradigm that solves a problem by recursively breaking it down into smaller subproblems of the same or related type until they reach a simple base case, solving those base cases directly, and combining the subproblem solutions to form the answer to the original problem.

Classic examples include merge sort, quicksort, binary search (often categorized as *decrease and conquer* when only one subproblem is recursed on), Karatsuba multiplication, Strassen's matrix multiplication, and the Cooley–Tukey Fast Fourier Transform (FFT).

## How It Works

{{< algo-sim algo="divide-and-conquer-algorithm" family="numerical" gif="../../algorithms/gifs/divide-and-conquer-algorithm.gif" alt="Step-by-step visualization of Divide-and-conquer algorithm" >}}

Every divide-and-conquer algorithm follows three steps:

1. **Divide**: Partition the input of size $n$ into $a \ge 1$ smaller subproblems, typically each of size $n / b$ (with $b > 1$).
2. **Conquer**: Solve each subproblem recursively. When $n$ falls below a threshold $n_0$, solve the base case directly without further recursion.
3. **Combine**: Merge the solutions of the subproblems into the solution for the original problem in $f(n)$ time.

## Complexity & the Master Theorem

The running time of a divide-and-conquer algorithm is modeled by a recurrence relation:

$$T(n) = a \, T\!\left(\frac{n}{b}\right) + f(n)$$

where $a \ge 1$ is the number of recursive subproblems, $b > 1$ is the factor by which input size shrinks, and $f(n)$ is the cost of dividing and combining. Let $c_{\text{crit}} = \log_b a$. Under the **Master Theorem**:

$$T(n) = \begin{cases} \Theta\!\left(n^{c_{\text{crit}}}\right) & \text{if } f(n) = O\!\left(n^{c_{\text{crit}} - \epsilon}\right) \text{ for some } \epsilon > 0 \cr \Theta\!\left(n^{c_{\text{crit}}} \log^{k+1} n\right) & \text{if } f(n) = \Theta\!\left(n^{c_{\text{crit}}} \log^k n\right) \text{ for } k \ge 0 \cr \Theta\!\left(f(n)\right) & \text{if } f(n) = \Omega\!\left(n^{c_{\text{crit}} + \epsilon}\right) \text{ and } a f(n/b) \le c f(n) \text{ for } c < 1 \end{cases}$$

| Algorithm | Subproblems ($a$) | Shrink Factor ($b$) | Combine Cost $f(n)$ | Time Complexity |
| :--- | :--- | :--- | :--- | :--- |
| Binary search | $1$ | $2$ | $O(1)$ | $O(\log n)$ |
| Merge sort | $2$ | $2$ | $O(n)$ | $O(n \log n)$ |
| Karatsuba multiplication | $3$ | $2$ | $O(n)$ | $O(n^{\log_2 3}) \approx O(n^{1.585})$ |
| Strassen matrix multiply | $7$ | $2$ | $O(n^2)$ | $O(n^{\log_2 7}) \approx O(n^{2.807})$ |
| Closest pair of points | $2$ | $2$ | $O(n)$ | $O(n \log n)$ |

## Key Properties & Trade-offs

- **Parallelism**: Independent subproblems can be executed concurrently across multiple cores or threads without shared-state synchronization during the conquer phase.
- **Cache Locality**: Once a subproblem fits in CPU cache, all deeper recursive calls operate entirely within fast cache memory (the *cache-oblivious* property).
- **Base-Case Coarsening**: Stopping recursion at a small threshold (e.g., $n \le 32$) and switching to an iterative algorithm like insertion sort eliminates function-call overhead on tiny inputs.
- **Stack Depth & Overlapping Subproblems**: Recursion depth is typically $O(\log n)$, though unbalanced splits (such as worst-case quicksort) can degrade to $O(n)$. When subproblems overlap repeatedly, memoization or bottom-up dynamic programming avoids redundant work.

## C# Implementation

The example below implements **Merge Sort** with a small-array insertion sort cutoff, illustrating the divide, conquer (with base-case coarsening), and combine phases.

```csharp
using System;

public static class DivideAndConquerSort
{
    private const int InsertionSortThreshold = 16;

    public static void MergeSort(int[] array)
    {
        if (array is null || array.Length <= 1)
        {
            return;
        }

        int[] buffer = new int[array.Length];
        MergeSortRange(array, buffer, 0, array.Length - 1);
    }

    private static void MergeSortRange(int[] array, int[] buffer, int left, int right)
    {
        // Base-case coarsening: avoid recursion overhead on small slices.
        if (right - left + 1 <= InsertionSortThreshold)
        {
            InsertionSort(array, left, right);
            return;
        }

        // Divide
        int mid = left + (right - left) / 2;

        // Conquer
        MergeSortRange(array, buffer, left, mid);
        MergeSortRange(array, buffer, mid + 1, right);

        // Short-circuit if already ordered
        if (array[mid] <= array[mid + 1])
        {
            return;
        }

        // Combine
        Merge(array, buffer, left, mid, right);
    }

    private static void Merge(int[] array, int[] buffer, int left, int mid, int right)
    {
        Array.Copy(array, left, buffer, left, right - left + 1);

        int i = left;
        int j = mid + 1;
        int k = left;

        while (i <= mid && j <= right)
        {
            array[k++] = buffer[i] <= buffer[j] ? buffer[i++] : buffer[j++];
        }

        while (i <= mid)
        {
            array[k++] = buffer[i++];
        }
    }

    private static void InsertionSort(int[] array, int left, int right)
    {
        for (int i = left + 1; i <= right; i++)
        {
            int key = array[i];
            int j = i - 1;
            while (j >= left && array[j] > key)
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = key;
        }
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})

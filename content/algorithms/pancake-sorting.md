---
title: "Pancake sorting"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Pancake sorting sorts a sequence using only prefix reversals, modeling the minimum number of spatula flips needed to order a stack of pancakes."
tags: ["Algorithms", "Sorting"]
keywords: ["Pancake sorting", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/pancake-sorting.png"
    alt: "Pancake sorting algorithm thumbnail"
---

Pancake sorting is the problem of sorting a sequence of distinct elements when the only allowed operation is a **prefix reversal** (`flip(k)`), which reverses the first $k$ elements of the array. Unlike comparison-based sorting where the goal is to minimize comparisons, pancake sorting seeks to minimize the number of flips.

The minimum number of flips required in the worst case to sort any permutation of length $n$ is called the **pancake number** $P_n$.

## How the Baseline Algorithm Works

{{< algo-sim algo="pancake-sorting" family="sorting" gif="../../algorithms/gifs/pancake-sorting.gif" alt="Step-by-step visualization of Pancake sorting" >}}

A simple $O(n^2)$-time, $(2n - 3)$-flip algorithm mirrors selection sort by placing the largest unsorted element into its final position one at a time:

1. For the current unsorted prefix of length $m$ (from $n$ down to $2$):
   - Find the index $i$ of the maximum element in `arr[0..m-1]`.
   - If $i = m - 1$, it is already in place; continue.
   - If $i > 0$, flip `arr[0..i]` to bring the maximum element to index $0$.
   - Flip `arr[0..m-1]` to move the maximum element to index $m - 1$.

Each iteration performs at most $2$ flips, and the final 2 elements require at most $1$ flip, yielding at most $2n - 3$ flips total.

## Complexity and Theoretical Bounds

| Metric | Bound |
| :--- | :--- |
| Baseline algorithm flips | $\le 2n - 3$ |
| Baseline algorithm time | $O(n^2)$ |
| Pancake number $P_n$ (known bounds) | $\frac{15}{14}n \le P_n \le \frac{18}{11}n$ |
| Exact optimal flip sequence | NP-hard (Bulteau, Fertin, Rusu, 2011) |

- **Burnt pancake problem**: Each element also carries a sign (burnt side up or down), and every flip negates the signs of the reversed prefix. The goal is to sort the array with all signs positive.
- **Pancake graphs**: The $n$-pancake graph $P_n$ is a Cayley graph whose vertices are the $n!$ permutations and whose edges correspond to prefix reversals. Its diameter equals the pancake number, making it a studied topology for parallel interconnection networks due to its sublogarithmic degree ($n - 1$) and small diameter.

## C# Implementation

```csharp
using System;

public static class PancakeSorter
{
    private static void Flip(int[] arr, int endInclusive)
    {
        int left = 0;
        int right = endInclusive;
        while (left < right)
        {
            (arr[left], arr[right]) = (arr[right], arr[left]);
            left++;
            right--;
        }
    }

    public static int Sort(int[] arr)
    {
        int flips = 0;

        for (int size = arr.Length; size > 1; size--)
        {
            int maxIndex = 0;
            for (int i = 1; i < size; i++)
            {
                if (arr[i] > arr[maxIndex])
                    maxIndex = i;
            }

            if (maxIndex == size - 1)
                continue;

            if (maxIndex > 0)
            {
                Flip(arr, maxIndex);
                flips++;
            }

            Flip(arr, size - 1);
            flips++;
        }

        return flips;
    }

    public static void Main()
    {
        int[] stack = { 3, 6, 1, 5, 2, 4 };
        int flips = Sort(stack);
        Console.WriteLine($"Sorted in {flips} flips: [{string.Join(", ", stack)}]");
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

---
title: "Stupid sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Stupid sort (commonly known as bogosort or permutation sort) is a generate-and-test sorting algorithm with O((n + 1)!) expected time, used for pedagogy."
tags: ["Algorithms", "Sorting"]
keywords: ["Stupid sort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/stupid-sort.png"
    alt: "Stupid sort algorithm thumbnail"
---

**Stupid sort** (more commonly known as **bogosort** or **permutation sort**) is an intentionally inefficient sorting algorithm based on the *generate-and-test* paradigm. It repeatedly generates permutations of its input until it finds one that is sorted. While useless for practical sorting, it is widely used in computer science education to illustrate randomized algorithms, probability, and asymptotic complexity bounds.

## How It Works

{{< algo-sim algo="stupid-sort" family="sorting" gif="../../algorithms/gifs/stupid-sort.gif" alt="Step-by-step visualization of Stupid sort" >}}

Two variants exist:
1. **Randomized Bogosort:** While the array is not sorted, apply a uniformly random permutation (such as the Fisher–Yates shuffle) and check whether the array is in non-decreasing order.
2. **Deterministic Permutation Sort:** Enumerate all permutations of the input in lexicographical or Steinhaus–Johnson–Trotter order until a sorted permutation is found.

## Probabilistic and Complexity Analysis

Suppose all $n$ elements are distinct. There are $n!$ possible permutations, of which only $1$ is sorted.

- **Success probability per shuffle:** $p = \frac{1}{n!}$.
- **Probability of sorting within $k$ shuffles:**
  $$P(\text{sorted within } k \text{ shuffles}) = 1 - \left(1 - \frac{1}{n!}\right)^k$$
- **Expected number of shuffles:** By the geometric distribution, the expected number of trials until the first success is $n!$.

| Case | Comparisons | Swaps / Shuffles | Time Complexity |
| :--- | :--- | :--- | :--- |
| Best case (already sorted) | $n - 1$ | $0$ | $\Theta(n)$ |
| Average case (distinct elements) | $\sim (e - 1)\,n!$ | $(n - 1)\,n!$ swaps | $\Theta((n + 1)!)$ |
| Worst case (randomized) | Unbounded | Unbounded | $\infty$ (terminates almost surely) |
| Auxiliary space | — | — | $O(1)$ |

Notice that the expected number of comparisons $(e - 1)n!$ is asymptotically smaller than the expected number of swaps $(n - 1)n!$ because an unsorted permutation is typically rejected after checking only a few leading elements, whereas each Fisher–Yates shuffle performs $\Theta(n)$ swaps.

## Related Esoteric Sorts

- **Bozosort:** Picks two elements at random, swaps them, and checks if the array is sorted; expected runtime is $O(n!)$.
- **Bogobogosort:** Recursively verifies prefixes by shuffling until the prefix matches a sorted copy, yielding super-exponential complexity.
- **Slowsort:** A multiply-and-surrender recursive sort with $O(n^{\log n / (2 + \varepsilon)})$ runtime.

## C# Implementation

```csharp
using System;

public static class StupidSorter
{
    public static void BogoSort<T>(T[] array, Random? rng = null) where T : IComparable<T>
    {
        if (array is null || array.Length <= 1)
            return;

        rng ??= Random.Shared;

        while (!IsSorted(array))
        {
            Shuffle(array, rng);
        }
    }

    private static bool IsSorted<T>(ReadOnlySpan<T> span) where T : IComparable<T>
    {
        for (int i = 1; i < span.Length; i++)
        {
            if (span[i - 1].CompareTo(span[i]) > 0)
                return false;
        }
        return true;
    }

    private static void Shuffle<T>(T[] array, Random rng)
    {
        // Fisher-Yates shuffle
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }

    public static void Main()
    {
        int[] small = [5, 2, 4, 1, 3];
        BogoSort(small, new Random(42));
        Console.WriteLine(string.Join(", ", small));
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

---
title: "Las Vegas algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A randomized algorithm that always produces a correct result (or reports failure), trading deterministic runtime for guaranteed correctness."
tags: ["Algorithms", "Foundations"]
keywords: ["Las Vegas algorithm", "Randomized algorithms", "ZPP", "Quicksort", "Algorithms"]
cover:
    image: "algorithms/covers/las-vegas-algorithm.png"
    alt: "Las Vegas algorithm algorithm thumbnail"
---

A **Las Vegas algorithm** is a randomized algorithm that never lies: whenever it returns a solution, that solution is guaranteed to be correct. Its randomness affects only its **running time** (or whether it terminates early with an explicit failure indicator), not the validity of its output.

Las Vegas algorithms were introduced by László Babai in 1979 as a counterpart to **Monte Carlo algorithms**.

## Las Vegas vs. Monte Carlo

{{< algo-sim algo="las-vegas-algorithm" family="numerical" gif="../../algorithms/gifs/las-vegas-algorithm.gif" alt="Step-by-step visualization of Las Vegas algorithm" >}}

| Property | Las Vegas Algorithm | Monte Carlo Algorithm |
| :--- | :--- | :--- |
| Output correctness | Always correct (if a solution is returned) | May be incorrect with small probability |
| Running time | Random variable (expected finite) | Deterministic / bounded |
| Complexity class (poly-time) | $\text{ZPP} = \text{RP} \cap \text{co-RP}$ | $\text{BPP}$ (two-sided) or $\text{RP}$ (one-sided) |

Any Las Vegas algorithm with expected runtime $T$ can be converted into a Monte Carlo algorithm by halting after $c \cdot T$ steps and returning a default answer; by Markov's inequality, the probability of exceeding $c \cdot T$ is at most $1/c$. Conversely, a Monte Carlo algorithm can be converted into a Las Vegas algorithm only if there is an efficient deterministic way to verify candidate solutions.

## Classic Examples

### 1. Randomized QuickSort

Choosing a pivot uniformly at random eliminates adversarial worst-case inputs:

- **Expected time:** $\Theta(n \log n)$ for any input array of size $n$.
- **Worst-case time:** $\Theta(n^2)$ if the random choices consistently pick extreme pivots, though this occurs with vanishingly small probability.
- **Correctness:** The output is always a valid sorted permutation of the input.

### 2. Randomized $N$-Queens

Standard backtracking explores invalid branches deterministically. A Las Vegas approach places queens row by row, choosing uniformly at random among the non-attacked columns in the current row. If a row has no valid columns, the attempt fails and restarts from row $0$. Because each valid placement is checked at every step, any completed board is guaranteed to be a valid solution, and restarts typically find a solution far faster than exhaustive backtracking for large $N$.

## Complexity Class $\text{ZPP}$

The class of decision problems solvable by a Las Vegas algorithm in expected polynomial time is **$\text{ZPP}$** (Zero-error Probabilistic Polynomial time). It equals:

$$\text{ZPP} = \text{RP} \cap \text{co-RP}$$

If a problem has both an $\text{RP}$ algorithm (never wrong on "no") and a $\text{co-RP}$ algorithm (never wrong on "yes"), alternating between them until one gives a definitive answer yields a Las Vegas algorithm with expected polynomial runtime.

## C# Implementation

Below are two canonical Las Vegas algorithms in C#: **Randomized QuickSort** and a **Randomized $N$-Queens** solver that restarts on dead ends.

```csharp
using System;
using System.Collections.Generic;

public static class LasVegasAlgorithms
{
    public static void RandomizedQuickSort<T>(T[] array, Random? rng = null)
        where T : IComparable<T>
    {
        rng ??= Random.Shared;
        QuickSort(array, 0, array.Length - 1, rng);
    }

    private static void QuickSort<T>(T[] arr, int left, int right, Random rng)
        where T : IComparable<T>
    {
        if (left >= right) return;

        int pivotIndex = rng.Next(left, right + 1);
        (arr[pivotIndex], arr[right]) = (arr[right], arr[pivotIndex]);
        T pivot = arr[right];

        int store = left;
        for (int i = left; i < right; i++)
        {
            if (arr[i].CompareTo(pivot) <= 0)
            {
                (arr[store], arr[i]) = (arr[i], arr[store]);
                store++;
            }
        }
        (arr[store], arr[right]) = (arr[right], arr[store]);

        QuickSort(arr, left, store - 1, rng);
        QuickSort(arr, store + 1, right, rng);
    }

    public static (int[] Columns, int Attempts) SolveNQueens(int n, Random? rng = null)
    {
        rng ??= Random.Shared;
        var cols = new int[n];
        var candidates = new List<int>(n);
        int attempts = 0;

        while (true)
        {
            attempts++;
            bool failed = false;

            for (int row = 0; row < n; row++)
            {
                candidates.Clear();
                for (int col = 0; col < n; col++)
                {
                    if (IsSafe(cols, row, col))
                        candidates.Add(col);
                }

                if (candidates.Count == 0)
                {
                    failed = true;
                    break;
                }

                cols[row] = candidates[rng.Next(candidates.Count)];
            }

            if (!failed)
                return (cols, attempts);
        }
    }

    private static bool IsSafe(int[] cols, int row, int col)
    {
        for (int r = 0; r < row; r++)
        {
            int c = cols[r];
            if (c == col || Math.Abs(c - col) == row - r)
                return false;
        }
        return true;
    }
}

public static class Program
{
    public static void Main()
    {
        int[] data = { 9, 3, 7, 1, 8, 2, 5, 4, 6 };
        LasVegasAlgorithms.RandomizedQuickSort(data);
        Console.WriteLine("Sorted: " + string.Join(", ", data));

        var (queens, attempts) = LasVegasAlgorithms.SolveNQueens(8);
        Console.WriteLine($"8-Queens solved in {attempts} attempt(s): [{string.Join(", ", queens)}]");
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})

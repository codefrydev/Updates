---
title: "Dichotomy"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A partition of a set into two mutually exclusive and jointly exhaustive subsets, forming the basis of binary search, bisection, and recursive classification."
tags: ["Algorithms", "Foundations"]
keywords: ["Dichotomy", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/dichotomy.png"
    alt: "Dichotomy algorithm thumbnail"
---

A **dichotomy** (or **bipartition**) is a partition of a set $A$ into two subsets $B$ and $\bar{B}$ such that every element belongs to *exactly one* of the two parts:

$$B \cup \bar{B} = A \quad \text{(jointly exhaustive)}, \qquad B \cap \bar{B} = \emptyset \quad \text{(mutually exclusive)}$$

In computer science and numerical analysis, dichotomy is the structural principle behind **binary search**, the **bisection method** for root finding, **divide-and-conquer** partitioning, and **decision trees**.

## Algorithmic Applications

{{< algo-sim algo="dichotomy" family="numerical" gif="../../algorithms/gifs/dichotomy.gif" alt="Step-by-step visualization of Dichotomy" >}}

- **Dichotomic Search (Binary Search)**: Given a sorted array of $n$ elements, comparing a target against the midpoint partitions the remaining search space into two disjoint halves, discarding one half per step in $O(\log n)$ time.
- **Bisection Method**: Given a continuous function $f$ on $[a, b]$ with $f(a) \cdot f(b) < 0$, evaluating $f(m)$ at $m = (a + b) / 2$ determines which half-interval preserves the sign change. Reaching tolerance $\varepsilon > 0$ requires:

$$k = \left\lceil \log_2 \left(\frac{b - a}{\varepsilon}\right) \right\rceil \text{ iterations}$$

- **Recursive Dichotomous Classification**: Splitting a dataset by a binary predicate $P(x)$ at each node yields a binary decision tree of depth $O(\log n)$ when balanced.
- **In-Place Partitioning**: Algorithms such as Quicksort partition an array into $\{x : x \le p\}$ and $\{x : x > p\}$ around a pivot $p$ in $O(n)$ time and $O(1)$ auxiliary space.

## Properties and Trade-offs

- **Guarantees**: Dichotomic elimination guarantees logarithmic convergence when the predicate is monotone (sorted arrays) or continuous with opposite endpoint signs (bisection).
- **Limitations**: Dichotomization—converting a continuous or multi-category variable into a binary variable—introduces discretization error and discards ordering or magnitude information inside each half.

## C# Implementation

The following example demonstrates two classic uses of dichotomy: in-place predicate partitioning of a sequence and continuous root finding via bisection.

```csharp
using System;

public static class DichotomyAlgorithms
{
    /// <summary>
    /// Partitions span into [elements matching predicate | elements not matching predicate]
    /// and returns the split index.
    /// </summary>
    public static int Partition<T>(Span<T> items, Predicate<T> predicate)
    {
        int left = 0;
        int right = items.Length - 1;

        while (left <= right)
        {
            while (left <= right && predicate(items[left])) left++;
            while (left <= right && !predicate(items[right])) right--;

            if (left < right)
            {
                (items[left], items[right]) = (items[right], items[left]);
                left++;
                right--;
            }
        }

        return left;
    }

    /// <summary>
    /// Finds a root of a continuous function f on [a, b] where f(a) and f(b) have opposite signs.
    /// </summary>
    public static double BisectionRoot(Func<double, double> f, double a, double b, double tolerance = 1e-9, int maxIterations = 100)
    {
        double fa = f(a);
        double fb = f(b);

        if (fa == 0.0) return a;
        if (fb == 0.0) return b;
        if (fa * fb > 0.0)
            throw new ArgumentException("f(a) and f(b) must have opposite signs.");

        for (int i = 0; i < maxIterations; i++)
        {
            double mid = a + (b - a) * 0.5;
            double fmid = f(mid);

            if (Math.Abs(fmid) <= tolerance || (b - a) * 0.5 <= tolerance)
                return mid;

            if (fa * fmid < 0.0)
            {
                b = mid;
                fb = fmid;
            }
            else
            {
                a = mid;
                fa = fmid;
            }
        }

        return a + (b - a) * 0.5;
    }

    public static void Main()
    {
        int[] numbers = { 7, 2, 9, 4, 1, 8, 3, 6 };
        int split = Partition(numbers.AsSpan(), x => x % 2 == 0);
        Console.WriteLine($"Evens: [{string.Join(", ", numbers[..split])}], Odds: [{string.Join(", ", numbers[split..])}]");

        double root = BisectionRoot(x => x * x - 2.0, 1.0, 2.0);
        Console.WriteLine($"sqrt(2) ≈ {root:F9}");
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})

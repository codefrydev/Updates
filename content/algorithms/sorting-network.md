---
title: "Sorting network"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A fixed, data-oblivious network of wires and two-element comparators that sorts a fixed number of inputs in parallel."
tags: ["Algorithms", "Sorting"]
keywords: ["Sorting network", "Algorithms", "Sorting", "Bitonic sort", "Zero-one principle"]
cover:
    image: "algorithms/covers/sorting-network.png"
    alt: "Sorting network algorithm thumbnail"
---

A **sorting network** is an abstract model of computation—and hardware circuit—built from $n$ horizontal **wires** and a fixed sequence of **comparators**. Each comparator connects two wires $(i, j)$ with $i < j$ and replaces their values $(x_i, x_j)$ with $(\min(x_i, x_j), \max(x_i, x_j))$.

Unlike general comparison sorts such as quicksort or mergesort, the sequence of comparisons in a sorting network is **data-oblivious**: it is completely fixed in advance and independent of the input values. This makes sorting networks ideal for parallel execution on GPUs, SIMD registers, FPGAs, and constant-time cryptographic implementations.

## Size, Depth, and Constructions

{{< algo-sim algo="sorting-network" family="sorting" gif="../../algorithms/gifs/sorting-network.gif" alt="Step-by-step visualization of Sorting network" >}}

Two metrics measure the efficiency of an $n$-wire sorting network:

- **Size:** Total number of comparators in the network.
- **Depth:** Number of parallel layers (the longest path of dependent comparators from input to output). Disjoint comparators on the same layer execute simultaneously.

| Construction | Depth | Size | Practicality |
| :--- | :--- | :--- | :--- |
| **Insertion / Bubble Network** | $2n - 3$ | $\frac{n(n-1)}{2}$ | Simple, high depth |
| **Batcher Odd–Even Mergesort** | $O(\log^2 n)$ | $O(n \log^2 n)$ | Widely used in hardware and GPUs |
| **Bitonic Sort** | $O(\log^2 n)$ | $O(n \log^2 n)$ | Regular structure, ideal for SIMD/GPU |
| **AKS Network** | $O(\log n)$ | $O(n \log n)$ | Asymptotically optimal, impractical constants |

For small fixed $n$, optimal networks are known: for example, $n = 4$ requires only **5 comparators** and **depth 3**, and $n = 8$ requires **19 comparators** and **depth 6**.

## The Zero-One Principle

Testing all $n!$ permutations to verify a sorting network quickly becomes intractable. The **zero-one principle** reduces verification from $n!$ permutations to $2^n$ binary inputs:

> **Theorem (Zero-One Principle):** If a comparator network correctly sorts every sequence of $0$s and $1$s of length $n$, then it correctly sorts every sequence of arbitrary comparable elements of length $n$.

*Proof sketch:* For any monotonically non-decreasing function $f$, every comparator satisfies $\min(f(x), f(y)) = f(\min(x, y))$ and $\max(f(x), f(y)) = f(\max(x, y))$. By induction over all layers, if a network maps $(a_1, \dots, a_n)$ to $(b_1, \dots, b_n)$, it maps $(f(a_1), \dots, f(a_n))$ to $(f(b_1), \dots, f(b_n))$. If some input had $a_i < a_j$ placed out of order in the output, applying the monotonic step function

$$
f(x) = \begin{cases} 1 & \text{if } x > a_i \cr 0 & \text{otherwise} \end{cases}
$$

would produce an unsorted $0$–$1$ output, contradicting the premise.

## C# Implementation

The following C# implementation provides a general comparator-network executor, an optimal 4-wire network, a Batcher **bitonic sorting network** for any power-of-two $n$, and a `VerifyWithZeroOnePrinciple` validator.

```csharp
using System;
using System.Collections.Generic;

public static class SortingNetwork
{
    public readonly record struct Comparator(int Low, int High);

    public static void Apply<T>(T[] values, IReadOnlyList<Comparator> network, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        for (int k = 0; k < network.Count; k++)
        {
            var (i, j) = (network[k].Low, network[k].High);
            if (comparer.Compare(values[i], values[j]) > 0)
                (values[i], values[j]) = (values[j], values[i]);
        }
    }

    /// <summary>
    /// Depth-3, 5-comparator optimal sorting network for 4 wires.
    /// </summary>
    public static Comparator[] BuildOptimal4() => new[]
    {
        new Comparator(0, 2), new Comparator(1, 3), // Layer 1
        new Comparator(0, 1), new Comparator(2, 3), // Layer 2
        new Comparator(1, 2)                        // Layer 3
    };

    /// <summary>
    /// Builds Batcher's bitonic sorting network for n = 2^k wires.
    /// </summary>
    public static List<Comparator> BuildBitonicNetwork(int n)
    {
        if (n <= 0 || (n & (n - 1)) != 0)
            throw new ArgumentException("n must be a power of two.", nameof(n));

        var comparators = new List<Comparator>();
        for (int k = 2; k <= n; k <<= 1)
        {
            for (int j = k >> 1; j > 0; j >>= 1)
            {
                for (int i = 0; i < n; i++)
                {
                    int partner = i ^ j;
                    if (partner > i)
                    {
                        bool ascending = (i & k) == 0;
                        comparators.Add(ascending
                            ? new Comparator(i, partner)
                            : new Comparator(partner, i));
                    }
                }
            }
        }
        return comparators;
    }

    /// <summary>
    /// Verifies correctness of an n-wire network using the 0-1 principle (2^n tests).
    /// </summary>
    public static bool VerifyWithZeroOnePrinciple(int n, IReadOnlyList<Comparator> network)
    {
        if (n < 0 || n > 20)
            throw new ArgumentOutOfRangeException(nameof(n), "n must be in [0, 20].");

        int totalMasks = 1 << n;
        int[] buffer = new int[n];

        for (int mask = 0; mask < totalMasks; mask++)
        {
            for (int i = 0; i < n; i++)
                buffer[i] = (mask >> i) & 1;

            Apply(buffer, network);

            for (int i = 1; i < n; i++)
            {
                if (buffer[i - 1] > buffer[i])
                    return false;
            }
        }
        return true;
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})

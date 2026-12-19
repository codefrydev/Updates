---
title: "Random permutation"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Uniformly distributed random ordering of a finite set, generated in linear time via the Fisher–Yates shuffle."
tags: ["Algorithms", "Data Structures"]
keywords: ["Random permutation", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/random-permutation.png"
    alt: "Random permutation algorithm thumbnail"
---

A **random permutation** is a random ordering of a finite set of $n$ elements in which every one of the $n!$ possible permutations occurs with equal probability $\frac{1}{n!}$. Random permutations are fundamental to randomized algorithms, Monte Carlo simulation, sampling without replacement, cryptography, and card shuffling.

## Fisher–Yates (Knuth) Shuffle

{{< algo-sim algo="random-permutation" family="numerical" gif="../../algorithms/gifs/random-permutation.gif" alt="Step-by-step visualization of Random permutation" >}}

The standard algorithm for generating a uniformly random permutation in-place is the **Fisher–Yates shuffle** (modernized by Durstenfeld and popularized by Knuth). Given a zero-indexed array $A$ of length $n$:

1. For $i$ from $n - 1$ down to $1$:
   - Choose an integer $j$ uniformly at random from $\{0, 1, \dots, i\}$.
   - Swap $A[i]$ and $A[j]$.

At step $i$, there are $i + 1$ remaining choices for $A[i]$, so the total number of equally likely execution paths is $n \cdot (n - 1) \cdots 2 \cdot 1 = n!$, matching the number of permutations. Each permutation is therefore produced with probability exactly $\frac{1}{n!}$.

### Common Pitfalls

- **Naive "sort by random key" or $n$ swaps over $[0, n)$:** Swapping $A[i]$ with a random index in $[0, n - 1]$ at every step produces $n^n$ outcomes. Because $n!$ does not divide $n^n$ for $n \ge 3$, some permutations become systematically more likely than others.
- **Modulo bias:** Computing `rand() % (i + 1)` when the PRNG range is not divisible by $i + 1$ skews smaller remainders. Production implementations use rejection sampling (such as .NET's `Random.Shared.Next(i + 1)` or `RandomNumberGenerator.GetInt32(i + 1)`).
- **PRNG state size:** A 32-bit seeded PRNG has at most $2^{32}$ internal states, which cannot represent all $52! \approx 2^{225.6}$ shuffles of a standard deck of cards. Cryptographic or large-state generators are required when full permutation space coverage matters.

## Statistical Properties

For a uniformly random permutation of $n$ elements:

- **Fixed points:** The expected number of elements remaining in their original position ($A[i] = i$) is $1$, regardless of $n$. As $n \to \infty$, the number of fixed points converges to a $\text{Poisson}(1)$ distribution.
- **Derangements:** The probability of having zero fixed points converges rapidly to $e^{-1} \approx 36.79\%$.
- **Cycles:** The expected number of disjoint cycles is the $n$-th harmonic number $H_n = \sum_{k=1}^n \frac{1}{k} \approx \ln n + \gamma$.

## Complexity

| Metric | Complexity | Notes |
| :--- | :--- | :--- |
| **Time** | $\Theta(n)$ | Single pass of $n - 1$ swaps |
| **Auxiliary space** | $O(1)$ | Operates in-place |

## C# Implementation

Below is an unbiased in-place Fisher–Yates shuffle in C#, along with **Sattolo's algorithm** (which restricts $j \in [0, i - 1]$ to generate a uniformly random *single-cycle* permutation):

```csharp
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

public static class RandomPermutation
{
    public static void FisherYatesShuffle<T>(IList<T> items, Random? rng = null)
    {
        rng ??= Random.Shared;
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1); // Unbiased in [0, i]
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    public static void CryptographicShuffle<T>(IList<T> items)
    {
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    public static void SattoloCycle<T>(IList<T> items, Random? rng = null)
    {
        rng ??= Random.Shared;
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i); // Strictly < i, guaranteeing a single n-cycle
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    public static void Main()
    {
        int[] deck = { 1, 2, 3, 4, 5, 6, 7, 8 };
        FisherYatesShuffle(deck);
        Console.WriteLine("Fisher-Yates: " + string.Join(", ", deck));

        SattoloCycle(deck);
        Console.WriteLine("Sattolo cycle: " + string.Join(", ", deck));
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})

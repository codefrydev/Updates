---
title: "Sieve of Eratosthenes"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Classic O(n log log n) prime-generation algorithm starting at p^2, with a BitArray C# implementation."
tags: ["Algorithms", "Numerical", "Number Theory"]
keywords: ["Sieve of Eratosthenes", "Prime numbers", "BitArray", "C#"]
cover:
    image: "algorithms/covers/sieve-of-eratosthenes.png"
    alt: "Sieve of Eratosthenes algorithm thumbnail"
---

The **Sieve of Eratosthenes** finds all prime numbers up to a given limit $n$ by iteratively marking multiples of each prime starting from $2$.

## Key Optimizations

{{< algo-sim algo="sieve-of-eratosthenes" family="numerical" gif="../../algorithms/gifs/sieve-of-eratosthenes.gif" alt="Step-by-step visualization of Sieve of Eratosthenes" >}}

1. **Start marking at $p^2$**: Any composite multiple $k \cdot p$ with $k < p$ already has a prime factor smaller than $p$ and was marked earlier.
2. **Stop outer loop at $\lfloor \sqrt{n} \rfloor$**: Every composite $\le n$ has at least one prime factor $\le \sqrt{n}$.

## Complexity

- **Time complexity**: $O(n \log \log n)$.
- **Space complexity**: $O(n)$ bits (using `BitArray` reduces memory by $8\times$ compared to `bool[]`).

## C# Implementation

```csharp
using System;
using System.Collections;
using System.Collections.Generic;

public static class SieveOfEratosthenes
{
    public static List<int> GetPrimesUpTo(int n)
    {
        var primes = new List<int>();
        if (n < 2) return primes;

        var isComposite = new BitArray(n + 1);
        int limit = (int)Math.Sqrt(n);

        for (int p = 2; p <= limit; p++)
        {
            if (isComposite[p]) continue;

            for (int multiple = p * p; multiple <= n; multiple += p)
                isComposite[multiple] = true;
        }

        for (int i = 2; i <= n; i++)
        {
            if (!isComposite[i])
                primes.Add(i);
        }

        return primes;
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})

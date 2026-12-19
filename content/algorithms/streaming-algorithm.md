---
title: "Streaming algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Streaming algorithms process massive sequential data streams in one or a few passes using sublinear memory, producing $(\\epsilon, \\delta)$-approximate summaries."
tags: ["Algorithms", "Foundations"]
keywords: ["Streaming algorithm", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/streaming-algorithm.png"
    alt: "Streaming algorithm algorithm thumbnail"
---

A **streaming algorithm** processes a sequence of data items arriving one at a time in one pass (or a small constant number of passes) using **sublinear memory**—typically $O(\operatorname{polylog}(n, m))$ space for a stream of length $n$ over a domain of size $m$. Because storing the full input is infeasible, streaming algorithms maintain compact probabilistic summaries (sketches) and return $(\varepsilon, \delta)$-approximations: estimates within relative error $\varepsilon$ with probability at least $1 - \delta$.

## Stream Models

{{< algo-sim algo="streaming-algorithm" family="numerical" gif="../../algorithms/gifs/streaming-algorithm.gif" alt="Step-by-step visualization of Streaming algorithm" >}}

- **Cash register model:** Updates are increments $\langle i, c \rangle$ with $c > 0$ to a frequency vector $\mathbf{a} = (a_1, \dots, a_m)$.
- **Turnstile model:** Updates $\langle i, c \rangle$ may be positive or negative (insertions and deletions). In the *strict turnstile* model, $a_i \ge 0$ holds at all times.
- **Sliding window model:** Queries are evaluated only over the most recent $W$ items in the stream.
- **Semi-streaming model (for graphs):** Allows $O(V \operatorname{polylog} V)$ space for graphs with $V$ vertices and $E$ edges, enabling connectivity and matching approximations when $E \gg V$.

## Core Streaming Problems and Sketches

### Frequency Moments ($F_k$)

For a frequency vector $\mathbf{a}$, the $k$-th frequency moment is defined as:
$$F_k(\mathbf{a}) = \sum_{i=1}^{m} a_i^k$$
- **$F_0$ (Distinct Elements):** Count of items with $a_i > 0$. Algorithms such as **Flajolet–Martin**, **HyperLogLog**, and **K-Minimum Values (KMV)** estimate $F_0$ using hash-based bit patterns or order statistics in $O(\varepsilon^{-2} + \log m)$ or $O(\log \log m)$ space.
- **$F_1$ (Total Count):** Exact sum $\sum a_i$, maintained with a single $O(\log n)$-bit counter (or $O(\log \log n)$ bits with Morris approximate counting).
- **$F_2$ (Second Moment / Self-Join Size):** Estimated in $O(\varepsilon^{-2} \log(1/\delta))$ words using the **AMS (Alon–Matias–Szegedy) sketch** with $4$-wise independent $\{-1, +1\}$ hash functions.

### Heavy Hitters (Frequent Elements)

Find all items $i$ with frequency $a_i > F_1 / k$. Notable sketches include:
- **Boyer–Moore Majority Vote:** Exact $O(1)$-space algorithm when $a_i > F_1 / 2$ (in two passes if verification is needed).
- **Misra–Gries Summary:** Deterministic $O(k)$-space counter table guaranteeing $a_i - F_1/k \le \hat{a}_i \le a_i$.
- **Count-Min Sketch:** Hash-based $O(\varepsilon^{-1} \log(1/\delta))$-space table supporting point queries and turnstile updates.

## Complexity and Trade-offs

| Problem | Sketch / Algorithm | Space | Update Time | Model |
| :--- | :--- | :--- | :--- | :--- |
| Distinct elements ($F_0$) | HyperLogLog | $O(\varepsilon^{-2} \log \log m)$ bits | $O(1)$ | Cash register |
| Second moment ($F_2$) | AMS Sketch | $O(\varepsilon^{-2} \log(1/\delta))$ words | $O(\varepsilon^{-2} \log(1/\delta))$ | Turnstile |
| Point frequency | Count-Min Sketch | $O(\varepsilon^{-1} \log(1/\delta))$ words | $O(\log(1/\delta))$ | Turnstile |
| Heavy hitters | Misra–Gries | $O(k)$ counters | $O(1)$ amortized | Cash register |

Lower bounds for streaming algorithms are typically proved via **communication complexity** (e.g., reductions from Index or Disjointness), showing that exact $F_0$ or $F_\infty$ requires $\Omega(\min(n, m))$ space.

## Applications

- **Networking:** Detecting elephant flows, counting distinct source IPs, and monitoring packet-size distributions at line rate.
- **Databases:** Estimating join sizes ($F_2$), distinct-value counts ($F_0$), and quantiles for query optimization.
- **Online Learning:** Single-pass stochastic gradient descent (SGD) and feature hashing over massive datasets.

## C# Implementation

The following C# implementation demonstrates two foundational streaming algorithms: a **Count-Min Sketch** for point-frequency estimation in turnstile streams, and a **K-Minimum Values (KMV)** sketch for estimating distinct elements ($F_0$).

```csharp
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

public sealed class CountMinSketch
{
    private readonly int _depth;
    private readonly int _width;
    private readonly long[,] _table;
    private readonly ulong[] _seeds;

    public CountMinSketch(int width, int depth)
    {
        _width = width;
        _depth = depth;
        _table = new long[depth, width];
        _seeds = new ulong[depth];

        for (int d = 0; d < depth; d++)
        {
            _seeds[d] = 0x9E3779B97F4A7C15UL * (ulong)(d + 1);
        }
    }

    private int Hash(string item, int row)
    {
        ulong h = _seeds[row];
        foreach (char c in item)
        {
            h ^= c;
            h *= 0xBF58476D1CE4E5B9UL;
            h ^= h >> 30;
        }
        return (int)(h % (ulong)_width);
    }

    public void Update(string item, long delta = 1)
    {
        for (int d = 0; d < _depth; d++)
        {
            _table[d, Hash(item, d)] += delta;
        }
    }

    public long EstimateFrequency(string item)
    {
        long min = long.MaxValue;
        for (int d = 0; d < _depth; d++)
        {
            min = Math.Min(min, _table[d, Hash(item, d)]);
        }
        return min;
    }
}

public sealed class KMinimumValuesSketch
{
    private readonly int _k;
    private readonly SortedSet<double> _smallest = new();

    public KMinimumValuesSketch(int k) => _k = k;

    private static double NormalizedHash(string item)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(item));
        ulong val = BitConverter.ToUInt64(hash, 0);
        return (val + 0.5) / (ulong.MaxValue + 1.0);
    }

    public void Add(string item)
    {
        double h = NormalizedHash(item);
        if (_smallest.Count < _k)
        {
            _smallest.Add(h);
        }
        else if (h < _smallest.Max && !_smallest.Contains(h))
        {
            _smallest.Remove(_smallest.Max);
            _smallest.Add(h);
        }
    }

    public double EstimateDistinctCount()
    {
        if (_smallest.Count < _k)
            return _smallest.Count;

        return (_k - 1) / _smallest.Max;
    }
}

public static class StreamingDemo
{
    public static void Main()
    {
        var cms = new CountMinSketch(width: 256, depth: 5);
        var kmv = new KMinimumValuesSketch(k: 64);

        string[] stream = ["alpha", "beta", "alpha", "gamma", "alpha", "delta", "beta", "epsilon"];
        foreach (string item in stream)
        {
            cms.Update(item);
            kmv.Add(item);
        }

        Console.WriteLine($"Estimated frequency of 'alpha': {cms.EstimateFrequency("alpha")}");
        Console.WriteLine($"Estimated distinct elements (actual 5): {kmv.EstimateDistinctCount():F1}");
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})

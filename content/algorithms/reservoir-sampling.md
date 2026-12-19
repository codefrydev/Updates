---
title: "Reservoir sampling"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Randomized single-pass algorithms for uniformly sampling k items without replacement from a stream of unknown size using O(k) memory."
tags: ["Algorithms", "Data Structures"]
keywords: ["Reservoir sampling", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/reservoir-sampling.png"
    alt: "Reservoir sampling algorithm thumbnail"
---

**Reservoir sampling** is a family of randomized online algorithms for selecting a simple random sample of $k$ items without replacement from a stream of unknown size $n$ in a single pass. Because the stream length $n$ is not known in advance—and is often too large to fit in memory—the algorithm maintains a fixed-size **reservoir** of $k$ elements such that, after any $i \ge k$ items have been seen, every $k$-element subset of those $i$ items is equally likely to be in the reservoir, each with probability $\binom{i}{k}^{-1}$.

---

## Algorithm R (Vitter / Waterman)

{{< algo-sim algo="reservoir-sampling" family="numerical" gif="../../algorithms/gifs/reservoir-sampling.gif" alt="Step-by-step visualization of Reservoir sampling" >}}

The simplest and most widely used method is **Algorithm R**, which processes every item in $O(1)$ time and $O(n)$ total time:

1. Store the first $k$ items $x_1, \dots, x_k$ directly in the reservoir $R[0 \dots k-1]$.
2. For each subsequent item $x_i$ ($i > k$, using $1$-based indexing):
   - Draw a uniform random integer $j \in \{1, 2, \dots, i\}$.
   - If $j \le k$, replace $R[j - 1] \leftarrow x_i$; otherwise discard $x_i$.

### Proof of Uniformity

By induction on the number of seen items $i \ge k$:
- **Base case ($i = k$):** All $k$ items are in the reservoir with probability $1 = \frac{k}{k}$.
- **Inductive step:** Assume each of the first $i$ items is in the reservoir with probability $\frac{k}{i}$. When item $x_{i+1}$ arrives, it is selected with probability $\frac{k}{i+1}$. An existing item in the reservoir is evicted if and only if $x_{i+1}$ is accepted *and* its specific slot is chosen, which happens with probability $\frac{k}{i+1} \cdot \frac{1}{k} = \frac{1}{i+1}$. Thus it survives with probability:

$$\frac{k}{i} \left(1 - \frac{1}{i+1}\right) = \frac{k}{i} \cdot \frac{i}{i+1} = \frac{k}{i+1}$$

Every item seen so far therefore has equal inclusion probability $\frac{k}{i+1}$.

---

## Algorithm L (Optimal Sublinear Skipping)

Algorithm R generates a random number for every element in the stream ($\Theta(n)$ RNG calls). **Algorithm L** (Kim-Hung Li, 1994) achieves the optimal expected running time of $O\!\left(k\left(1 + \log\frac{n}{k}\right)\right)$ by sampling the **skip distance** between accepted items from a geometric distribution:

1. Fill the reservoir with the first $k$ items and set threshold $W = \exp\!\left(\frac{\ln u}{k}\right)$ where $u \sim \text{Uniform}(0, 1)$.
2. Compute the number of items to skip:

$$S = \left\lfloor \frac{\ln u'}{\ln(1 - W)} \right\rfloor, \quad u' \sim \text{Uniform}(0, 1)$$

3. Advance the stream by $S + 1$ items. Replace a uniformly chosen slot in $R$ with the landed item, then tighten the threshold:

$$W \leftarrow W \cdot \exp\!\left(\frac{\ln u''}{k}\right), \quad u'' \sim \text{Uniform}(0, 1)$$

4. Repeat until the stream ends.

Algorithm L produces the exact same uniform distribution as Algorithm R while doing work proportional only to the number of reservoir replacements.

---

## Weighted Reservoir Sampling (Algorithm A-Res)

When each item $x_i$ carries a positive weight $w_i > 0$ and items should be sampled without replacement with probability proportional to their weights, **Algorithm A-Res** (Efraimidis and Spirakis) assigns each item a random key:

$$k_i = u_i^{1 / w_i}, \quad u_i \sim \text{Uniform}(0, 1)$$

or equivalently, for numerical stability, $\text{key}_i = -\frac{\ln u_i}{w_i}$ (selecting the $k$ **smallest** keys, or $-\frac{\ln u_i}{w_i}$ negated in a min-heap). Maintaining the top $k$ items in a min-heap of size $k$ runs in $O(n \log k)$ worst-case time and $O(k \log k \log(n/k))$ expected time.

---

## Complexity & Trade-offs

| Variant | Time Complexity | RNG Calls | Space | Use Case |
| :--- | :--- | :--- | :--- | :--- |
| **Algorithm R** | $O(n)$ | $n - k$ | $O(k)$ | Simple, unindexed streams |
| **Algorithm L** | $O(k(1 + \log(n/k)))$ expected | $O(k \log(n/k))$ | $O(k)$ | Large streams with fast seek/skip |
| **Algorithm A-Res** | $O(n \log k)$ worst-case | $n$ | $O(k)$ | Weighted streams |

---

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class ReservoirSampling
{
    /// <summary>
    /// Algorithm R: Uniformly samples k items without replacement in a single pass.
    /// Time: O(n), Space: O(k).
    /// </summary>
    public static List<T> SampleR<T>(IEnumerable<T> stream, int k, Random? rng = null)
    {
        if (k <= 0) throw new ArgumentOutOfRangeException(nameof(k));
        rng ??= Random.Shared;

        var reservoir = new List<T>(k);
        int i = 0;

        foreach (T item in stream)
        {
            if (i < k)
            {
                reservoir.Add(item);
            }
            else
            {
                int j = rng.Next(i + 1); // Uniform in [0, i]
                if (j < k)
                    reservoir[j] = item;
            }
            i++;
        }

        return reservoir;
    }

    /// <summary>
    /// Algorithm L: Optimal skip-based reservoir sampling for indexable/list streams.
    /// Expected time: O(k * (1 + log(n / k))), Space: O(k).
    /// </summary>
    public static List<T> SampleL<T>(IReadOnlyList<T> stream, int k, Random? rng = null)
    {
        if (k <= 0) throw new ArgumentOutOfRangeException(nameof(k));
        rng ??= Random.Shared;

        int n = stream.Count;
        if (n <= k) return new List<T>(stream);

        var reservoir = new List<T>(k);
        for (int i = 0; i < k; i++)
            reservoir.Add(stream[i]);

        double w = Math.Exp(Math.Log(NextOpenUnit(rng)) / k);
        int idx = k - 1;

        while (true)
        {
            int skip = (int)Math.Floor(Math.Log(NextOpenUnit(rng)) / Math.Log(1.0 - w));
            idx += skip + 1;
            if (idx >= n) break;

            reservoir[rng.Next(k)] = stream[idx];
            w *= Math.Exp(Math.Log(NextOpenUnit(rng)) / k);
        }

        return reservoir;
    }

    /// <summary>
    /// Algorithm A-Res: Weighted reservoir sampling without replacement.
    /// Time: O(n log k), Space: O(k).
    /// </summary>
    public static List<T> SampleWeighted<T>(
        IEnumerable<(T Item, double Weight)> stream,
        int k,
        Random? rng = null)
    {
        if (k <= 0) throw new ArgumentOutOfRangeException(nameof(k));
        rng ??= Random.Shared;

        // Min-heap ordered by key = u^(1/w); smallest key is at the root for eviction.
        var heap = new PriorityQueue<T, double>(k + 1);

        foreach (var (item, weight) in stream)
        {
            if (weight <= 0) continue;
            double key = Math.Pow(NextOpenUnit(rng), 1.0 / weight);

            if (heap.Count < k)
            {
                heap.Enqueue(item, key);
            }
            else if (heap.TryPeek(out _, out double minKey) && key > minKey)
            {
                heap.DequeueEnqueue(item, key);
            }
        }

        var result = new List<T>(heap.Count);
        while (heap.Count > 0)
            result.Add(heap.Dequeue());

        return result;
    }

    private static double NextOpenUnit(Random rng)
    {
        // Ensures value is strictly in (0, 1) to avoid log(0).
        double u;
        do { u = rng.NextDouble(); } while (u <= 0.0);
        return u;
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})

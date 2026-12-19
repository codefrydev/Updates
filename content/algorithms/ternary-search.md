---
title: "Ternary search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Ternary search finds the minimum or maximum of a unimodal function by repeatedly trisecting the search interval."
tags: ["Algorithms", "Data Structures"]
keywords: ["Ternary search", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/ternary-search.png"
    alt: "Ternary search algorithm thumbnail"
---

**Ternary search** is a divide-and-conquer optimization algorithm that finds the extremum (minimum or maximum) of a **unimodal function** on a closed interval $[l, r]$.

A function $f$ is unimodal on $[l, r]$ (for a maximum) if there exists a unique point $x^* \in [l, r]$ such that $f$ is strictly increasing on $[l, x^*]$ and strictly decreasing on $[x^*, r]$:

$$
\begin{cases}
f(a) < f(b) & \text{for all } l \le a < b \le x^* \cr
f(a) > f(b) & \text{for all } x^* \le a < b \le r
\end{cases}
$$

An analogous condition (with inequalities reversed) defines unimodality for a minimum.

## How It Works

{{< algo-sim algo="ternary-search" family="numerical" gif="../../algorithms/gifs/ternary-search.gif" alt="Step-by-step visualization of Ternary search" >}}

At each step, the current interval $[l, r]$ is partitioned into three equal parts using two interior probe points:

$$
m_1 = l + \frac{r - l}{3}, \qquad m_2 = r - \frac{r - l}{3}
$$

Evaluating $f(m_1)$ and $f(m_2)$ eliminates at least one-third of the interval (assuming we are searching for a maximum):

1. If $f(m_1) < f(m_2)$, the maximum cannot lie in $[l, m_1]$ because $f$ is still increasing at $m_1$. Update $l \leftarrow m_1$.
2. If $f(m_1) > f(m_2)$, the maximum cannot lie in $[m_2, r]$ because $f$ is already decreasing at $m_2$. Update $r \leftarrow m_2$.
3. If $f(m_1) = f(m_2)$, the maximum lies in $[m_1, m_2]$, so updating either $l \leftarrow m_1$ or $r \leftarrow m_2$ (or both) preserves the invariant.

For continuous domains, the loop terminates when $r - l < \varepsilon$ for a chosen tolerance $\varepsilon > 0$, or after a fixed number of iterations (e.g., 100 iterations reduces the interval by $(2/3)^{100} \approx 2.4 \times 10^{-18}$). For discrete integer domains, the loop stops when $r - l < 3$ and checks the remaining candidates directly.

## Complexity and Trade-Offs

| Metric | Complexity | Notes |
| --- | --- | --- |
| Time (discrete) | $\Theta(\log n)$ | $T(n) = T(2n/3) + O(1)$, $\approx 2 \log_{3/2} n$ evaluations |
| Time (continuous) | $\Theta(\log((r - l)/\varepsilon))$ | Two function evaluations per iteration |
| Space (iterative) | $O(1)$ | Constant auxiliary memory |

- **Comparison with golden-section search**: Ternary search evaluates $f$ twice per iteration, narrowing the interval by $2/3$ ($0.667$) per step ($\approx 1.71$ evaluations per bit of precision). **Golden-section search** reuses one interior point from the previous step, requiring only **one** new evaluation per iteration and narrowing by $1/\varphi \approx 0.618$.
- **Comparison with binary search on the derivative**: If $f$ is differentiable and $f'(x)$ is easy to compute, binary search on $f'(x) = 0$ halves the interval with one derivative evaluation per step. Ternary search requires no derivatives.
- **Discrete flat plateaus**: If $f$ is not strictly unimodal and contains flat regions where $f(m_1) = f(m_2)$ outside the extremum, ternary search can discard the wrong side.

## C# Implementation

```csharp
using System;

public static class TernarySearch
{
    /// <summary>
    /// Finds the x in [left, right] that maximizes a unimodal continuous function f.
    /// </summary>
    public static double FindMaxContinuous(
        Func<double, double> f,
        double left,
        double right,
        double epsilon = 1e-9)
    {
        while (right - left > epsilon)
        {
            double m1 = left + (right - left) / 3.0;
            double m2 = right - (right - left) / 3.0;

            if (f(m1) < f(m2))
                left = m1;
            else
                right = m2;
        }

        return (left + right) * 0.5;
    }

    /// <summary>
    /// Finds the index in [left, right] that minimizes a unimodal discrete function f.
    /// </summary>
    public static int FindMinDiscrete(Func<int, long> f, int left, int right)
    {
        while (right - left >= 3)
        {
            int m1 = left + (right - left) / 3;
            int m2 = right - (right - left) / 3;

            if (f(m1) > f(m2))
                left = m1;
            else
                right = m2;
        }

        int bestIdx = left;
        long bestVal = f(left);
        for (int i = left + 1; i <= right; i++)
        {
            long val = f(i);
            if (val < bestVal)
            {
                bestVal = val;
                bestIdx = i;
            }
        }

        return bestIdx;
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})

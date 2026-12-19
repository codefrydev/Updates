---
title: "Golden-section search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A derivative-free 1D optimization algorithm that narrows the bracket containing the extremum of a unimodal function by a constant golden-ratio factor at each step."
tags: ["Algorithms", "Optimization"]
keywords: ["Golden-section search", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/golden-section-search.png"
    alt: "Golden-section search algorithm thumbnail"
---

**Golden-section search** (discovered by Jack Kiefer in 1953) is a derivative-free line-search algorithm for finding the minimum (or maximum) of a **unimodal function** $f(x)$ over a closed interval $[a, b]$. It operates by successively shrinking the bracketing interval by a constant factor $\varphi - 1 \approx 0.618$ per function evaluation, reusing one interior evaluation from the previous step.

## Mathematical Idea

{{< algo-sim algo="golden-section-search" family="optimization" gif="../../algorithms/gifs/golden-section-search.gif" alt="Step-by-step visualization of Golden-section search" >}}

Unlike root-finding (where two points of opposite sign bracket a zero), bracketing a minimum requires **three** points $a < c < b$ such that $f(c) \le f(a)$ and $f(c) \le f(b)$.

To shrink $[a, b]$ while keeping a symmetric, scale-invariant layout:
- Let $\varphi = \frac{1 + \sqrt{5}}{2} \approx 1.618034$ be the **golden ratio**, and define the contraction ratio:
  $$r = \varphi - 1 = \frac{\sqrt{5} - 1}{2} = \frac{1}{\varphi} \approx 0.618034$$
- Place two interior probe points inside $[a, b]$:
  $$c = b - r(b - a), \qquad d = a + r(b - a)$$
  Note that $c - a = b - d = (1 - r)(b - a) = r^2(b - a)$.

At each iteration, compare $f(c)$ and $f(d)$:
- **If $f(c) < f(d)$:** The minimum lies in $[a, d]$. Set $b \leftarrow d$, $d \leftarrow c$, $f(d) \leftarrow f(c)$, and compute only one new point $c = b - r(b - a)$.
- **If $f(c) \ge f(d)$:** The minimum lies in $[c, b]$. Set $a \leftarrow c$, $c \leftarrow d$, $f(c) \leftarrow f(d)$, and compute only one new point $d = a + r(b - a)$.

Because $r^2 + r = 1$, the reused point automatically lands at the exact golden-section position in the new interval.

## Convergence and Complexity

- **Linear convergence:** Each iteration requires only **one** new function evaluation and shrinks the bracket width by $r \approx 0.618034$.
- **Iterations for tolerance $\varepsilon$:** Starting from width $L_0 = b_0 - a_0$, reaching $b - a \le \varepsilon$ takes:
  $$k \approx \left\lceil \frac{\ln(\varepsilon / L_0)}{\ln(r)} \right\rceil \approx 2.078 \ln\!\left(\frac{L_0}{\varepsilon}\right)$$
- **Precision limit:** Near a smooth minimum where $f'(x^*) = 0$, $f(x) \approx f(x^*) + \frac{1}{2}f''(x^*)(x - x^*)^2$. Due to floating-point rounding in $f$, $x$ cannot practically be resolved tighter than $\approx \sqrt{\epsilon_{\text{mach}}} \lvert x^* \rvert \approx 10^{-8} \lvert x^* \rvert$ in IEEE 754 `double` precision.

## Trade-offs and Comparison

| Method | Derivatives Needed | Evaluations / Step | Convergence Rate |
| --- | --- | --- | --- |
| Golden-section search | No | 1 | Linear ($0.618$) |
| Fibonacci search | No | 1 | Linear (optimal for fixed $N$ evals) |
| Brent's method | No | 1 | Superlinear (combines golden-section + parabolic interpolation) |
| Newton's method (1D) | $f', f''$ | 1 ($f', f''$) | Quadratic |

Golden-section search is slower than parabolic interpolation or Brent's method on smooth functions, but it is **unconditionally robust** for noisy, non-differentiable, or piecewise unimodal functions.

## C# Implementation

```csharp
using System;

public static class GoldenSectionSearch
{
    private static readonly double InvPhi = (Math.Sqrt(5.0) - 1.0) / 2.0; // ~0.6180339887

    public static (double xMin, double fMin) Minimize(
        Func<double, double> f,
        double a,
        double b,
        double tolerance = 1e-7,
        int maxIterations = 200)
    {
        double c = b - InvPhi * (b - a);
        double d = a + InvPhi * (b - a);
        double fc = f(c);
        double fd = f(d);

        for (int i = 0; i < maxIterations && (b - a) > tolerance; i++)
        {
            if (fc < fd)
            {
                b = d;
                d = c;
                fd = fc;
                c = b - InvPhi * (b - a);
                fc = f(c);
            }
            else
            {
                a = c;
                c = d;
                fc = fd;
                d = a + InvPhi * (b - a);
                fd = f(d);
            }
        }

        double xMid = 0.5 * (a + b);
        return (xMid, f(xMid));
    }

    public static void Main()
    {
        // Unimodal function f(x) = (x - 2)^2 + 1 on [0, 5]
        Func<double, double> f = x => (x - 2.0) * (x - 2.0) + 1.0;
        var (xMin, fMin) = Minimize(f, 0.0, 5.0, tolerance: 1e-8);

        Console.WriteLine($"Minimum at x = {xMin:F8}, f(x) = {fMin:F8}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})

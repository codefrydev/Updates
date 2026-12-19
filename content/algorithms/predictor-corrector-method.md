---
title: "Predictor–corrector method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Two-stage numerical integration algorithms for ordinary differential equations combining an explicit predictor with an implicit corrector."
tags: ["Algorithms", "Numerical"]
keywords: ["Predictor–corrector method", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/predictor-corrector-method.png"
    alt: "Predictor–corrector method algorithm thumbnail"
---

A **predictor–corrector method** is a two-stage numerical integration scheme for solving initial value problems of ordinary differential equations (ODEs):

$$y'(t) = f(t, y(t)), \qquad y(t_0) = y_0.$$

Instead of solving a nonlinear implicit equation at every step, the method pairs an **explicit predictor** (to extrapolate a provisional value $\tilde{y}_{i+1}$) with an **implicit corrector** (to refine that value using derivative information at the target time $t_{i+1}$).

## How It Works

{{< algo-sim algo="predictor-corrector-method" family="numerical" gif="../../algorithms/gifs/predictor-corrector-method.gif" alt="Step-by-step visualization of Predictor–corrector method" >}}

Given a step size $h = t_{i+1} - t_i$ and the current state $(t_i, y_i)$:

1. **Predict ($P$):** Compute an initial approximation $\tilde{y}_{i+1}$ using an explicit formula such as forward Euler or an explicit Adams–Bashforth multistep rule.
2. **Evaluate ($E$):** Evaluate the slope $f(t_{i+1}, \tilde{y}_{i+1})$ at the predicted point.
3. **Correct ($C$):** Substitute the predicted slope into an implicit quadrature rule (such as the trapezoidal rule or Adams–Moulton) to obtain the refined value $y_{i+1}$.
4. **Re-evaluate ($E$, optional):** Evaluate $f(t_{i+1}, y_{i+1})$ so it can be reused by the next step or by another corrector iteration.

### Heun's Method (Euler + Trapezoidal Rule)

The simplest predictor–corrector pair combines forward Euler as the predictor with the trapezoidal rule as the corrector:

$$\begin{aligned}
\tilde{y}_{i+1} &= y_i + h f(t_i, y_i) \cr
y_{i+1} &= y_i + \frac{h}{2}\bigl(f(t_i, y_i) + f(t_{i+1}, \tilde{y}_{i+1})\bigr).
\end{aligned}$$

This **PECE** (Predict–Evaluate–Correct–Evaluate) scheme achieves second-order global accuracy $O(h^2)$ while requiring only two function evaluations per step and no root-finding.

## Execution Modes

| Mode | Operations per Step | Function Evaluations | Characteristics |
| :--- | :--- | :--- | :--- |
| **PEC** | Predict, Evaluate, Correct | 1 | Fastest per step; smaller stability region |
| **PECE** | Predict, Evaluate, Correct, Evaluate | 2 | Standard balance of accuracy and stability |
| **$\text{P(EC)}^k\text{E}$** | $k$ corrector passes | $k + 1$ | Tighter convergence toward the implicit solution |

Iterating the corrector $k$ times reduces the discrepancy between $\tilde{y}_{i+1}$ and the true implicit solution, provided $h$ is small enough for fixed-point contraction ($h L < 1$, where $L$ is the Lipschitz constant of $f$ in $y$). For stiff systems, however, fixed-point iteration fails unless $h$ is tiny, and full Newton-based implicit solvers are preferred.

## Properties and Trade-offs

- **Accuracy:** Matching the order of predictor and corrector yields a method with the corrector's order of accuracy and a smaller error constant than an explicit method of the same order.
- **Error estimation:** The difference $\lvert y_{i+1} - \tilde{y}_{i+1} \rvert$ provides a free local truncation error estimate (Milne's device) for adaptive step-size control.
- **Higher-order multistep pairs:** Adams–Bashforth–Moulton pairs (e.g., 4th-order AB4/AM4) reuse prior derivative evaluations, achieving high order with only two new evaluations per step, at the cost of needing a Runge–Kutta startup phase.

## C# Implementation

The following implementation provides Heun's PECE predictor–corrector method and integrates $y' = -2 t y$ with $y(0) = 1$, whose exact solution is $y(t) = e^{-t^2}$.

```csharp
using System;
using System.Collections.Generic;

public static class PredictorCorrector
{
    public static List<(double t, double y)> SolveHeunPece(
        Func<double, double, double> f,
        double t0,
        double y0,
        double tEnd,
        double stepSize,
        int correctorPasses = 1)
    {
        if (stepSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stepSize), "Step size must be positive.");
        }

        if (correctorPasses < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(correctorPasses), "At least one corrector pass is required.");
        }

        var trajectory = new List<(double t, double y)> { (t0, y0) };
        double t = t0;
        double y = y0;
        double fCurrent = f(t, y);

        while (t < tEnd - 1e-12)
        {
            double h = Math.Min(stepSize, tEnd - t);
            double tNext = t + h;

            // Predict (explicit Euler)
            double yApprox = y + h * fCurrent;

            // Evaluate + Correct (trapezoidal rule)
            for (int k = 0; k < correctorPasses; k++)
            {
                double fNext = f(tNext, yApprox);
                yApprox = y + 0.5 * h * (fCurrent + fNext);
            }

            t = tNext;
            y = yApprox;
            fCurrent = f(t, y); // Final Evaluate for next step
            trajectory.Add((t, y));
        }

        return trajectory;
    }

    public static void Main()
    {
        var results = SolveHeunPece((t, y) => -2.0 * t * y, t0: 0.0, y0: 1.0, tEnd: 1.0, stepSize: 0.1);
        var (tFinal, yFinal) = results[^1];
        double exact = Math.Exp(-tFinal * tFinal);

        Console.WriteLine($"t = {tFinal:F2}, y_num = {yFinal:F8}, y_exact = {exact:F8}, error = {Math.Abs(yFinal - exact):E2}");
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})

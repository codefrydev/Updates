---
title: "CORDIC"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "CORDIC (Coordinate Rotation Digital Computer) computes trigonometric, hyperbolic, logarithmic, and vector-rotation functions using only shifts, additions, and a small lookup table."
tags: ["Algorithms", "Numerical"]
keywords: ["CORDIC", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/cordic.png"
    alt: "CORDIC algorithm thumbnail"
---

**CORDIC** (Coordinate Rotation Digital Computer), also known as Volder's algorithm (1956), is a shift-and-add iterative algorithm for evaluating trigonometric, hyperbolic, logarithmic, exponential, and square-root functions without hardware multiplication. Because each iteration requires only bit shifts, additions, subtractions, and a small precomputed angle table, CORDIC is widely used in FPGAs, ASICs, microcontrollers, and scientific calculators.

## Mathematical Derivation

{{< algo-sim algo="cordic" family="numerical" gif="../../algorithms/gifs/cordic.gif" alt="Step-by-step visualization of CORDIC" >}}

Rotating a 2D vector $(x_i, y_i)^T$ by an elementary angle $\sigma_i \gamma_i$ ($\sigma_i \in \{+1, -1\}$) gives:

$$
\begin{pmatrix} x_{i+1} \cr y_{i+1} \end{pmatrix} = \cos(\gamma_i) \begin{pmatrix} 1 & -\sigma_i \tan(\gamma_i) \cr \sigma_i \tan(\gamma_i) & 1 \end{pmatrix} \begin{pmatrix} x_i \cr y_i \end{pmatrix}
$$

By choosing the step angles such that $\tan(\gamma_i) = 2^{-i}$ (i.e., $\gamma_i = \arctan(2^{-i})$), multiplication by $\tan(\gamma_i)$ becomes a simple right bit-shift by $i$ bits:

$$
\begin{aligned}
x_{i+1} &= x_i - \sigma_i (y_i \gg i) \cr
y_{i+1} &= y_i + \sigma_i (x_i \gg i) \cr
z_{i+1} &= z_i - \sigma_i \arctan(2^{-i})
\end{aligned}
$$

The cosine factor $K_i = \cos(\arctan(2^{-i})) = (1 + 2^{-2i})^{-1/2}$ is independent of the sign $\sigma_i$ and can be factored out into a single constant gain:

$$
K = \lim_{n \to \infty} \prod_{i=0}^{n-1} \frac{1}{\sqrt{1 + 2^{-2i}}} \approx 0.607252935008881256
$$

Initializing $x_0 = K, y_0 = 0$ avoids any multiplication at the end.

## Modes of Operation

| Mode | Goal of $\sigma_i$ | Input $(x_0, y_0, z_0)$ | Output after $n$ iterations |
| :--- | :--- | :--- | :--- |
| **Rotation** | Drive $z_i \to 0$ ($\sigma_i = \operatorname{sign}(z_i)$) | $(K, 0, \theta)$ | $(\cos\theta, \sin\theta, 0)$ |
| **Vectoring** | Drive $y_i \to 0$ ($\sigma_i = -\operatorname{sign}(x_i y_i)$) | $(x, y, 0)$ | $(\frac{1}{K}\sqrt{x^2+y^2}, 0, \operatorname{atan2}(y, x))$ |

Because $\sum_{i=0}^{\infty} \arctan(2^{-i}) \approx 99.88^\circ$, standard circular CORDIC converges for angles in $[-99.88^\circ, +99.88^\circ]$; angles outside $[-\pi/2, \pi/2]$ are first reduced by a $\pm \pi/2$ quadrant swap.

Replacing $\tan(\gamma_i) = 2^{-i}$ with $\tanh(\gamma_i) = 2^{-i}$ (and repeating indices $i = 4, 13, 40, \dots$ for convergence) yields **hyperbolic CORDIC**, which computes $\sinh$, $\cosh$, $\exp$, $\ln$, and $\sqrt{\cdot}$.

## Complexity and Trade-offs

- **Convergence:** Linear convergence at 1 bit of precision per iteration ($n$ iterations yield $\approx n$ bits of accuracy).
- **Hardware Efficiency:** Ideal when area or gate count is constrained and no hardware multiplier exists.
- **Comparison with Polynomials:** On CPUs/DSPs with fast hardware multipliers, minimax polynomials or lookup-table interpolation are faster than CORDIC.

## C# Implementation

The following C# implementation demonstrates circular CORDIC in both **Rotation mode** ($\sin / \cos$) and **Vectoring mode** (polar magnitude and $\operatorname{atan2}$).

```csharp
using System;

public static class Cordic
{
    private const int Iterations = 40;
    private static readonly double[] AtanTable = BuildAtanTable(Iterations);
    private static readonly double GainK = ComputeGain(Iterations);

    private static double[] BuildAtanTable(int n)
    {
        var table = new double[n];
        double pow2 = 1.0;
        for (int i = 0; i < n; i++)
        {
            table[i] = Math.Atan(pow2);
            pow2 *= 0.5;
        }
        return table;
    }

    private static double ComputeGain(int n)
    {
        double k = 1.0;
        double pow2 = 1.0;
        for (int i = 0; i < n; i++)
        {
            k /= Math.Sqrt(1.0 + pow2 * pow2);
            pow2 *= 0.5;
        }
        return k;
    }

    /// <summary>
    /// Computes (cos(theta), sin(theta)) using CORDIC rotation mode.
    /// </summary>
    public static (double Cos, double Sin) SinCos(double theta)
    {
        // Normalize angle to [-pi, pi]
        theta = Math.IEEERemainder(theta, 2.0 * Math.PI);

        // Quadrant pre-rotation into [-pi/2, pi/2]
        double x = GainK;
        double y = 0.0;
        if (theta > Math.PI / 2.0)
        {
            theta -= Math.PI;
            x = -GainK;
        }
        else if (theta < -Math.PI / 2.0)
        {
            theta += Math.PI;
            x = -GainK;
        }

        double z = theta;
        double factor = 1.0;
        for (int i = 0; i < Iterations; i++)
        {
            double sigma = z >= 0.0 ? 1.0 : -1.0;
            double nextX = x - sigma * y * factor;
            double nextY = y + sigma * x * factor;
            x = nextX;
            y = nextY;
            z -= sigma * AtanTable[i];
            factor *= 0.5;
        }

        return (x, y);
    }

    /// <summary>
    /// Converts Cartesian (x, y) to polar (magnitude, angle) using CORDIC vectoring mode.
    /// </summary>
    public static (double Magnitude, double Angle) ToPolar(double x, double y)
    {
        if (x == 0.0 && y == 0.0) return (0.0, 0.0);

        double z = 0.0;
        if (x < 0.0)
        {
            if (y >= 0.0)
            {
                (x, y) = (y, -x);
                z = Math.PI / 2.0;
            }
            else
            {
                (x, y) = (-y, x);
                z = -Math.PI / 2.0;
            }
        }

        double factor = 1.0;
        for (int i = 0; i < Iterations; i++)
        {
            double sigma = y >= 0.0 ? -1.0 : 1.0;
            double nextX = x - sigma * y * factor;
            double nextY = y + sigma * x * factor;
            x = nextX;
            y = nextY;
            z -= sigma * AtanTable[i];
            factor *= 0.5;
        }

        return (x * GainK, z);
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})

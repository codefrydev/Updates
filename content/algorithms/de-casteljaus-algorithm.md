---
title: "De Casteljau's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "De Casteljau's algorithm is a numerically stable recursive linear-interpolation method for evaluating and subdividing Bézier curves and Bernstein polynomials."
tags: ["Algorithms", "Numerical"]
keywords: ["De Casteljau's algorithm", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/de-casteljaus-algorithm.png"
    alt: "De Casteljau's algorithm algorithm thumbnail"
---

**De Casteljau's algorithm**, developed by Paul de Casteljau at Citroën in 1959, is a recursive method for evaluating polynomials in Bernstein form—most famously **Bézier curves**—at any parameter $t \in [0, 1]$. Unlike direct evaluation of the Bernstein polynomial sum, De Casteljau's algorithm relies solely on convex combinations (repeated linear interpolation), making it **numerically stable** and geometrically intuitive, while also splitting a Bézier curve into two sub-curves at $t$ as a natural byproduct.

## Mathematical Formulation

{{< algo-sim algo="de-casteljaus-algorithm" family="numerical" gif="../../algorithms/gifs/de-casteljaus-algorithm.gif" alt="Step-by-step visualization of De Casteljau's algorithm" >}}

A Bézier curve of degree $n$ with control points $P_0, P_1, \dots, P_n \in \mathbb{R}^d$ is defined by:

$$
B(t) = \sum_{i=0}^{n} P_i \binom{n}{i} (1 - t)^{n-i} t^i, \qquad t \in [0, 1]
$$

De Casteljau's algorithm computes $B(t)$ via the triangular recurrence:

$$
\begin{aligned}
P_i^{(0)} &= P_i, \qquad i = 0, \dots, n \cr
P_i^{(j)} &= (1 - t) P_i^{(j-1)} + t P_{i+1}^{(j-1)}, \qquad j = 1, \dots, n,\; i = 0, \dots, n - j
\end{aligned}
$$

The final apex point is the curve value:

$$
B(t) = P_0^{(n)}
$$

### Curve Subdivision

The two outer edges of the computation triangle directly give the control points for splitting $B$ at $t$ into two exact degree-$n$ Bézier sub-curves:

- **Left segment** on $[0, t]$: $P_0^{(0)}, P_0^{(1)}, \dots, P_0^{(n)}$
- **Right segment** on $[t, 1]$: $P_0^{(n)}, P_1^{(n-1)}, \dots, P_n^{(0)}$

For **rational Bézier curves** (NURBS segments with weights $w_i$), the algorithm is applied in homogeneous coordinates $(w_i x_i, w_i y_i, w_i z_i, w_i)$ and projected back by dividing by the interpolated weight.

## Complexity and Trade-offs

- **Time Complexity:** $O(d n^2)$ for $n + 1$ control points in $d$ dimensions, performing $\frac{n(n+1)}{2}$ linear interpolations.
- **Space Complexity:** $O(dn)$ when updating a single working array in-place (or $O(dn^2)$ if retaining the full triangle for subdivision).
- **Numerical Stability:** Because $1 - t \ge 0$ and $t \ge 0$ for $t \in [0, 1]$, every step is a convex combination with no catastrophic cancellation, unlike converting to power basis $a_0 + a_1 t + \dots + a_n t^n$ and using Horner's method.

## C# Implementation

The following C# implementation provides both $O(n)$ space point evaluation and full curve subdivision at parameter $t$.

```csharp
using System;

public static class DeCasteljau
{
    public readonly record struct Point2D(double X, double Y)
    {
        public static Point2D Lerp(Point2D a, Point2D b, double t) =>
            new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
    }

    /// <summary>
    /// Evaluates a Bézier curve at parameter t in O(n^2) time and O(n) space.
    /// </summary>
    public static Point2D Evaluate(ReadOnlySpan<Point2D> controlPoints, double t)
    {
        if (controlPoints.IsEmpty)
            throw new ArgumentException("At least one control point is required.", nameof(controlPoints));

        int n = controlPoints.Length;
        Point2D[] work = controlPoints.ToArray();

        for (int j = 1; j < n; j++)
        {
            for (int i = 0; i < n - j; i++)
                work[i] = Point2D.Lerp(work[i], work[i + 1], t);
        }

        return work[0];
    }

    /// <summary>
    /// Splits a Bézier curve at parameter t into left [0, t] and right [t, 1] control polygons.
    /// </summary>
    public static (Point2D[] Left, Point2D[] Right) Split(ReadOnlySpan<Point2D> controlPoints, double t)
    {
        if (controlPoints.IsEmpty)
            throw new ArgumentException("At least one control point is required.", nameof(controlPoints));

        int n = controlPoints.Length;
        var work = controlPoints.ToArray();
        var left = new Point2D[n];
        var right = new Point2D[n];

        left[0] = work[0];
        right[n - 1] = work[n - 1];

        for (int j = 1; j < n; j++)
        {
            for (int i = 0; i < n - j; i++)
                work[i] = Point2D.Lerp(work[i], work[i + 1], t);

            left[j] = work[0];
            right[n - 1 - j] = work[n - 1 - j];
        }

        return (left, right);
    }
}
```

## Applications

- **Vector Graphics and Fonts:** Rendering and adaptive flattening of quadratic/cubic Bézier splines in SVG, PostScript, and TrueType/OpenType outlines.
- **CAD / CAM:** Surface and curve intersection via recursive subdivision and convex-hull bounding-box pruning.
- **Animation and Robotics:** Smooth trajectory interpolation and motion-path splitting.

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})

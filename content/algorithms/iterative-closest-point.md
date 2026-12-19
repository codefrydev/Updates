---
title: "Iterative closest point"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Iterative Closest Point (ICP) is a point cloud registration algorithm that iteratively aligns a source point set to a reference point set."
tags: ["Algorithms", "Numerical"]
keywords: ["Iterative closest point", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/iterative-closest-point.png"
    alt: "Iterative closest point algorithm thumbnail"
---

**Iterative Closest Point (ICP)** is a geometric registration algorithm introduced independently by Besl and McKay (1992) and Chen and Medioni (1992). Given a fixed **target** (reference) point cloud $Q = \{q_1, \dots, q_M\}$ and a **source** point cloud $P = \{p_1, \dots, p_N\}$, ICP finds a rigid transformation $(R, t)$—a rotation $R \in SO(d)$ and translation $t \in \mathbb{R}^d$—that minimizes the alignment error:

$$E(R, t) = \sum_{i=1}^{N} \lVert R p_i + t - q_{\text{match}(i)} \rVert^2$$

## Algorithm Steps

{{< algo-sim algo="iterative-closest-point" family="numerical" gif="../../algorithms/gifs/iterative-closest-point.gif" alt="Step-by-step visualization of Iterative closest point" >}}

Starting from an initial pose estimate (often the identity transform):

1. **Correspondence Matching**: For each transformed source point $p_i$, find its nearest neighbor $q_{\text{match}(i)} \in Q$. In practice, a **k-d tree** accelerates this from $O(NM)$ to $O(N \log M)$ per iteration. Pairs exceeding a distance threshold can be rejected as outliers.
2. **Transformation Estimation**: Compute the optimal rigid $(R, t)$ that minimizes the mean squared error over the matched pairs:
   - Compute centroids $\bar{p} = \frac{1}{N}\sum p_i$ and $\bar{q} = \frac{1}{N}\sum q_{\text{match}(i)}$.
   - Center the points: $p'_i = p_i - \bar{p}$, $q'_i = q_{\text{match}(i)} - \bar{q}$.
   - In 3D, form the cross-covariance matrix $H = \sum p'_i (q'_i)^T$, take its SVD $H = U \Sigma V^T$, and set $R = V U^T$ (flipping the last column of $V$ if $\det(R) < 0$ to prevent reflection). In 2D, the optimal rotation angle has the closed form:
     $$\theta = \operatorname{atan2}\!\left(\sum (p'_{i,x} q'_{i,y} - p'_{i,y} q'_{i,x}), \; \sum (p'_{i,x} q'_{i,x} + p'_{i,y} q'_{i,y})\right)$$
   - Set $t = \bar{q} - R\bar{p}$.
3. **Update**: Apply $(R, t)$ to the source points.
4. **Convergence Check**: Repeat until the change in mean squared error $\Delta E$ falls below a tolerance $\varepsilon$ or a maximum iteration count is reached.

## Properties and Variants

- **Local convergence**: ICP monotonically decreases the objective function and converges to a local minimum, so it requires a reasonable initial alignment.
- **Point-to-plane ICP**: Minimizes distance along target surface normals rather than point-to-point Euclidean distance, converging much faster on smooth or planar surfaces (such as LiDAR scans of indoor environments).
- **Applications**: 3D surface reconstruction, LiDAR SLAM and robot localization, and medical image registration.

## C# Implementation

Below is a self-contained 2D rigid ICP implementation using exact closed-form Procrustes rotation and translation at each step:

```csharp
using System;
using System.Collections.Generic;

public readonly record struct Point2D(double X, double Y);

public sealed record IcpResult(double AngleRadians, Point2D Translation, double MeanSquaredError, int Iterations);

public static class IterativeClosestPoint2D
{
    public static IcpResult Align(
        IReadOnlyList<Point2D> source,
        IReadOnlyList<Point2D> target,
        int maxIterations = 50,
        double tolerance = 1e-7)
    {
        if (source.Count == 0 || target.Count == 0)
            throw new ArgumentException("Point clouds must be non-empty.");

        var current = new Point2D[source.Count];
        for (int i = 0; i < source.Count; i++) current[i] = source[i];

        double totalAngle = 0;
        double totalTx = 0;
        double totalTy = 0;
        double prevError = double.MaxValue;
        int iter = 0;

        for (; iter < maxIterations; iter++)
        {
            var matched = new Point2D[current.Length];
            double errorSum = 0;

            for (int i = 0; i < current.Length; i++)
            {
                Point2D best = target[0];
                double bestDistSq = DistSq(current[i], best);
                for (int j = 1; j < target.Count; j++)
                {
                    double d = DistSq(current[i], target[j]);
                    if (d < bestDistSq)
                    {
                        bestDistSq = d;
                        best = target[j];
                    }
                }
                matched[i] = best;
                errorSum += bestDistSq;
            }

            double mse = errorSum / current.Length;
            if (Math.Abs(prevError - mse) < tolerance)
            {
                prevError = mse;
                break;
            }
            prevError = mse;

            // Compute centroids
            double px = 0, py = 0, qx = 0, qy = 0;
            for (int i = 0; i < current.Length; i++)
            {
                px += current[i].X; py += current[i].Y;
                qx += matched[i].X; qy += matched[i].Y;
            }
            px /= current.Length; py /= current.Length;
            qx /= current.Length; qy /= current.Length;

            // Closed-form 2D rotation angle
            double num = 0, den = 0;
            for (int i = 0; i < current.Length; i++)
            {
                double cx = current[i].X - px;
                double cy = current[i].Y - py;
                double mx = matched[i].X - qx;
                double my = matched[i].Y - qy;
                num += cx * my - cy * mx;
                den += cx * mx + cy * my;
            }

            double dTheta = Math.Atan2(num, den);
            double cos = Math.Cos(dTheta);
            double sin = Math.Sin(dTheta);
            double dTx = qx - (cos * px - sin * py);
            double dTy = qy - (sin * px + cos * py);

            for (int i = 0; i < current.Length; i++)
            {
                double x = current[i].X;
                double y = current[i].Y;
                current[i] = new Point2D(cos * x - sin * y + dTx, sin * x + cos * y + dTy);
            }

            // Compose cumulative rigid transform
            double newTx = cos * totalTx - sin * totalTy + dTx;
            double newTy = sin * totalTx + cos * totalTy + dTy;
            totalTx = newTx;
            totalTy = newTy;
            totalAngle += dTheta;
        }

        return new IcpResult(totalAngle, new Point2D(totalTx, totalTy), prevError, iter);
    }

    private static double DistSq(Point2D a, Point2D b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;
        return dx * dx + dy * dy;
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})

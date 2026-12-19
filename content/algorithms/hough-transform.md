---
title: "Hough transform"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Hough transform detects lines, circles, and other parameterized shapes in noisy edge images by mapping edge pixels to votes in a discretized parameter space."
tags: ["Algorithms", "Numerical"]
keywords: ["Hough transform", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/hough-transform.png"
    alt: "Hough transform algorithm thumbnail"
---

The **Hough transform** is a feature-extraction technique in computer vision and digital image processing that detects imperfect, noisy, or partially occluded instances of parameterized shapes (most commonly straight lines and circles) through an explicit **voting procedure** in a discretized parameter space.

## Line Parametrization: Hesse Normal Form

{{< algo-sim algo="hough-transform" family="numerical" gif="../../algorithms/gifs/hough-transform.gif" alt="Step-by-step visualization of Hough transform" >}}

Representing a line in slope-intercept form $y = mx + b$ is unsuitable for numerical accumulators because vertical lines have unbounded slope ($m \to \infty$). Instead, the standard Hough transform (Duda & Hart, 1972) uses **Hesse normal form**:

$$\rho = x \cos\theta + y \sin\theta$$

where:
- $\rho \in [-D, D]$ is the signed perpendicular distance from the origin to the line (with $D = \sqrt{W^2 + H^2}$ for a $W \times H$ image),
- $\theta \in [0, \pi)$ is the angle between the $x$-axis and the line's normal vector.

### Point–Line Duality

- **Image space $\to$ Hough space**: A single edge pixel $(x_0, y_0)$ lies on infinitely many lines, tracing a sinusoidal curve $\rho(\theta) = x_0 \cos\theta + y_0 \sin\theta$ in the $(\rho, \theta)$ plane.
- **Collinearity $\to$ Concurrency**: If multiple edge pixels lie on the same straight line $(\rho^*, \theta^*)$, their sinusoids all intersect at $(\rho^*, \theta^*)$, creating a high-value peak in the accumulator matrix.

## Algorithm Steps

1. **Edge Detection**: Extract binary edge pixels (for example, via a Sobel or Canny edge detector).
2. **Quantize Parameter Space**: Partition $\theta \in [0, \pi)$ into $K_\theta$ bins and $\rho \in [-D, D]$ into $K_\rho$ bins, initializing a 2D accumulator array `acc[K_rho, K_theta]` to zero.
3. **Vote**: For every edge pixel $(x, y)$ and every angle bin $\theta_k$, compute $\rho = x \cos\theta_k + y \sin\theta_k$, map $\rho$ to its bin index $r$, and increment `acc[r, k]`.
4. **Peak Extraction**: Apply thresholding and **non-maximum suppression** (NMS) over local neighborhoods in `acc` to extract the $(\rho, \theta)$ parameters of the strongest lines.

## Extensions and Complexity

- **Gradient-Guided Voting**: Using the local intensity gradient angle $\phi(x, y)$ from the edge detector restricts voting to a narrow window around $\theta = \phi$, cutting runtime and reducing spurious votes.
- **Circle and Generalized Hough Transforms**: Circles $(x - a)^2 + (y - b)^2 = r^2$ require a 3D parameter space $(a, b, r)$. Arbitrary shapes use a lookup table of displacement vectors (the Generalized Hough Transform).
- **Complexity**: For $N$ edge pixels and $K_\theta$ angle bins, linear Hough detection runs in $O(N \cdot K_\theta)$ time and $O(K_\rho \cdot K_\theta)$ space. Extending to $m$ parameters scales memory and time exponentially as $O(A^{m-2})$ in the image dimension $A$.
- **Trade-offs**: Highly robust to broken edges, gaps, and partial occlusion, because each pixel votes independently (approximate naive Bayes positive-evidence accumulation). However, it does not directly recover line segment endpoints and degrades if bin sizes are too fine (votes split) or too coarse (distinct lines merge).

## C# Implementation

The following C# implementation performs the standard linear Hough transform on a 2D boolean edge map, using precomputed $\cos\theta$ and $\sin\theta$ tables and $3 \times 3$ non-maximum suppression to return detected lines:

```csharp
using System;
using System.Collections.Generic;

public readonly record struct HoughLine(double Rho, double ThetaRadians, int Votes);

public static class HoughTransform
{
    public static List<HoughLine> DetectLines(
        bool[,] edges,
        int thetaBins = 180,
        double rhoResolution = 1.0,
        int minVotes = 10)
    {
        int height = edges.GetLength(0);
        int width = edges.GetLength(1);
        double maxRho = Math.Sqrt((double)width * width + (double)height * height);
        int rhoBins = (int)Math.Ceiling((2.0 * maxRho) / rhoResolution) + 1;

        var cosTable = new double[thetaBins];
        var sinTable = new double[thetaBins];
        for (int t = 0; t < thetaBins; t++)
        {
            double theta = t * Math.PI / thetaBins;
            cosTable[t] = Math.Cos(theta);
            sinTable[t] = Math.Sin(theta);
        }

        var accumulator = new int[rhoBins, thetaBins];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (!edges[y, x]) continue;

                for (int t = 0; t < thetaBins; t++)
                {
                    double rho = x * cosTable[t] + y * sinTable[t];
                    int r = (int)Math.Round((rho + maxRho) / rhoResolution);
                    if ((uint)r < (uint)rhoBins)
                    {
                        accumulator[r, t]++;
                    }
                }
            }
        }

        // Extract local maxima with 3x3 non-maximum suppression
        var lines = new List<HoughLine>();
        for (int r = 0; r < rhoBins; r++)
        {
            for (int t = 0; t < thetaBins; t++)
            {
                int votes = accumulator[r, t];
                if (votes < minVotes) continue;

                if (IsLocalMaximum(accumulator, r, t, rhoBins, thetaBins, votes))
                {
                    double rho = r * rhoResolution - maxRho;
                    double theta = t * Math.PI / thetaBins;
                    lines.Add(new HoughLine(rho, theta, votes));
                }
            }
        }

        lines.Sort((a, b) => b.Votes.CompareTo(a.Votes));
        return lines;
    }

    private static bool IsLocalMaximum(
        int[,] acc,
        int r,
        int t,
        int rhoBins,
        int thetaBins,
        int value)
    {
        for (int dr = -1; dr <= 1; dr++)
        {
            int nr = r + dr;
            if (nr < 0 || nr >= rhoBins) continue;

            for (int dt = -1; dt <= 1; dt++)
            {
                if (dr == 0 && dt == 0) continue;
                int nt = (t + dt + thetaBins) % thetaBins; // wrap around theta
                if (acc[nr, nt] > value) return false;
            }
        }
        return true;
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})

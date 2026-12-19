---
title: "Ramer–Douglas–Peucker algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Recursive polyline decimation algorithm that simplifies a curve while bounding the maximum perpendicular deviation by epsilon."
tags: ["Algorithms", "Numerical"]
keywords: ["Ramer–Douglas–Peucker algorithm", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/ramer-douglas-peucker-algorithm.png"
    alt: "Ramer–Douglas–Peucker algorithm algorithm thumbnail"
---

The **Ramer–Douglas–Peucker (RDP) algorithm** (also known as the **Douglas–Peucker** or **iterative end-point fit** algorithm) decimates a polyline composed of line segments into a coarser polyline with fewer vertices, guaranteeing that every discarded vertex lies within a user-specified perpendicular distance $\varepsilon > 0$ of the simplified curve.

## How It Works

{{< algo-sim algo="ramer-douglas-peucker-algorithm" family="numerical" gif="../../algorithms/gifs/ramer-douglas-peucker-algorithm.gif" alt="Step-by-step visualization of Ramer–Douglas–Peucker algorithm" >}}

Given an ordered sequence of points $P_0, P_1, \dots, P_{n-1}$ and tolerance $\varepsilon > 0$:

1. **Base endpoints:** Keep the first point $P_0$ and last point $P_{n-1}$, forming the chord $\overline{P_0 P_{n-1}}$.
2. **Farthest point:** Find the intermediate point $P_k$ ($0 < k < n - 1$) with the maximum perpendicular distance $d_{\max}$ to the line segment $\overline{P_0 P_{n-1}}$:

$$d(P, \overline{AB}) = \frac{\lvert (B_x - A_x)(A_y - P_y) - (A_x - P_x)(B_y - A_y) \rvert}{\sqrt{(B_x - A_x)^2 + (B_y - A_y)^2}}$$

(or $\lVert P - A \rVert_2$ when $A = B$; in general, if the projection falls outside $\overline{AB}$, the segment distance is the distance to the nearest endpoint, though for chords of a polyline the perpendicular line distance is standard).
3. **Branch:**
   - If $d_{\max} \le \varepsilon$, discard all intermediate points and return $[P_0, P_{n-1}]$.
   - If $d_{\max} > \varepsilon$, keep $P_k$ and recursively simplify $[P_0, \dots, P_k]$ and $[P_k, \dots, P_{n-1}]$, concatenating the results without duplicating $P_k$.

## Complexity and Trade-offs

| Case | Time Complexity | Cause |
| :--- | :--- | :--- |
| **Best / Average** | $\Theta(n \log n)$ | Farthest point splits the polyline near the middle |
| **Worst case** | $O(n^2)$ | Farthest point is always adjacent to an endpoint ($k = 1$ or $n - 2$) |
| **Convex-hull optimization** | $O(n \log n)$ worst-case | Uses dynamic convex hulls to locate the farthest point in $O(\log n)$ |

- **Perceptual fidelity:** RDP preserves sharp corners and salient features better than uniform subsampling or Visvalingam–Whyatt for a given vertex count.
- **Self-intersections:** For large $\varepsilon$ on tightly winding curves, the simplified polyline can self-intersect; topology-preserving variants add intersection checks before discarding points.
- **Applications:** Cartographic generalization, GPS track compression, vector graphics simplification, and LiDAR scan segmentation (where it is often called *split-and-merge*).

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class RamerDouglasPeucker
{
    public readonly record struct Point2D(double X, double Y);

    public static List<Point2D> Simplify(IReadOnlyList<Point2D> points, double epsilon)
    {
        if (points.Count <= 2 || epsilon <= 0.0)
        {
            return new List<Point2D>(points);
        }

        var keep = new bool[points.Count];
        keep[0] = true;
        keep[points.Count - 1] = true;

        SimplifyRange(points, 0, points.Count - 1, epsilon, keep);

        var result = new List<Point2D>();
        for (int i = 0; i < points.Count; i++)
        {
            if (keep[i])
            {
                result.Add(points[i]);
            }
        }
        return result;
    }

    private static void SimplifyRange(
        IReadOnlyList<Point2D> points,
        int start,
        int end,
        double epsilon,
        bool[] keep)
    {
        if (end - start < 2)
        {
            return;
        }

        double maxDist = -1.0;
        int farthestIndex = -1;

        Point2D a = points[start];
        Point2D b = points[end];

        for (int i = start + 1; i < end; i++)
        {
            double dist = PerpendicularDistance(points[i], a, b);
            if (dist > maxDist)
            {
                maxDist = dist;
                farthestIndex = i;
            }
        }

        if (maxDist > epsilon && farthestIndex != -1)
        {
            keep[farthestIndex] = true;
            SimplifyRange(points, start, farthestIndex, epsilon, keep);
            SimplifyRange(points, farthestIndex, end, epsilon, keep);
        }
    }

    private static double PerpendicularDistance(Point2D p, Point2D a, Point2D b)
    {
        double dx = b.X - a.X;
        double dy = b.Y - a.Y;
        double lengthSq = dx * dx + dy * dy;

        if (lengthSq == 0.0)
        {
            double px = p.X - a.X;
            double py = p.Y - a.Y;
            return Math.Sqrt(px * px + py * py);
        }

        double cross = Math.Abs(dx * (a.Y - p.Y) - (a.X - p.X) * dy);
        return cross / Math.Sqrt(lengthSq);
    }

    public static void Main()
    {
        var polyline = new List<Point2D>
        {
            new(0, 0), new(1, 0.1), new(2, -0.1),
            new(3, 5.0), new(4, 6.0), new(5, 7.0),
            new(6, 8.1), new(7, 9.0)
        };

        var simplified = Simplify(polyline, epsilon: 1.0);
        Console.WriteLine($"Reduced {polyline.Count} -> {simplified.Count} points:");
        foreach (Point2D pt in simplified)
        {
            Console.WriteLine($"  ({pt.X}, {pt.Y})");
        }
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})

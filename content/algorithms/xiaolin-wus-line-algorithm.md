---
title: "Xiaolin Wu's line algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An antialiased line-drawing algorithm that plots pairs of pixels straddling the ideal line with intensities proportional to fractional coverage."
tags: ["Algorithms", "Numerical"]
keywords: ["Xiaolin Wu's line algorithm", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/xiaolin-wus-line-algorithm.png"
    alt: "Xiaolin Wu's line algorithm algorithm thumbnail"
---

**Xiaolin Wu's line algorithm** (1991) is an antialiased raster line-drawing algorithm. Whereas Bresenham's line algorithm selects a single nearest pixel per column (producing jagged "staircase" aliasing), Wu's algorithm draws **pairs of adjacent pixels** straddling the ideal line, weighting their intensities by their vertical (or horizontal) distance from the line. It also supports **non-integer endpoints**.

## How It Works

{{< algo-sim algo="xiaolin-wus-line-algorithm" family="numerical" gif="../../algorithms/gifs/xiaolin-wus-line-algorithm.gif" alt="Step-by-step visualization of Xiaolin Wu's line algorithm" >}}

Assume a shallow line where $\lvert \Delta y \rvert \le \lvert \Delta x \rvert$ and $x_0 < x_1$, with slope

$$m = \frac{y_1 - y_0}{x_1 - x_0} \in [-1, 1].$$

For each integer $x$ along the major axis, let $y = y_0 + m(x - x_0)$ be the exact floating-point coordinate on the line, and let $\operatorname{ipart}(y) = \lfloor y \rfloor$ and $\operatorname{fpart}(y) = y - \lfloor y \rfloor \in [0, 1)$.

The algorithm plots two pixels at column $x$:
- $(x, \operatorname{ipart}(y))$ with coverage intensity $1 - \operatorname{fpart}(y)$
- $(x, \operatorname{ipart}(y) + 1)$ with coverage intensity $\operatorname{fpart}(y)$

Because $(1 - \operatorname{fpart}(y)) + \operatorname{fpart}(y) = 1$, total luminance across the pair remains constant, eliminating both stair-stepping and brightness unevenness.

### Handling Endpoints and Steep Lines

1. **Steep lines ($\lvert \Delta y \rvert > \lvert \Delta x \rvert$):** Swap the roles of $x$ and $y$ so the major step is always along the longer axis, ensuring no gaps.
2. **Endpoints:** Fractional endpoints $(x_0, y_0)$ and $(x_1, y_1)$ are rounded to the nearest pixel center (`round(x)`), and their coverage is scaled by the horizontal sub-pixel overlap $\operatorname{rfpart}(x_0) = 1 - \operatorname{fpart}(x_0 + 0.5)$ at the start and $\operatorname{fpart}(x_1 + 0.5)$ at the end.

## Complexity and Trade-offs

| Metric | Value | Notes |
| :--- | :--- | :--- |
| Time Complexity | $O(\max(\lvert \Delta x \rvert, \lvert \Delta y \rvert))$ | Two pixel writes per step along the major axis |
| Space Complexity | $O(1)$ | Constant extra memory |
| Trade-off vs. Bresenham | ~2x pixel writes | Eliminates jagged edges; supports sub-pixel endpoints |

## C# Implementation

```csharp
using System;

public static class XiaolinWuLine
{
    /// <summary>
    /// Rasterizes an antialiased line from (x0, y0) to (x1, y1).
    /// The plot callback receives (x, y, coverage) with coverage in [0, 1].
    /// </summary>
    public static void Draw(
        double x0, double y0,
        double x1, double y1,
        Action<int, int, double> plot)
    {
        bool steep = Math.Abs(y1 - y0) > Math.Abs(x1 - x0);
        if (steep)
        {
            (x0, y0) = (y0, x0);
            (x1, y1) = (y1, x1);
        }

        if (x0 > x1)
        {
            (x0, x1) = (x1, x0);
            (y0, y1) = (y1, y0);
        }

        double dx = x1 - x0;
        double dy = y1 - y0;
        double gradient = dx == 0.0 ? 1.0 : dy / dx;

        void PlotOriented(int px, int py, double c)
        {
            if (steep)
                plot(py, px, c);
            else
                plot(px, py, c);
        }

        // First endpoint
        double xEnd = Math.Round(x0);
        double yEnd = y0 + gradient * (xEnd - x0);
        double xGap = RfPart(x0 + 0.5);
        int xpxl1 = (int)xEnd;
        int ypxl1 = IPart(yEnd);

        PlotOriented(xpxl1, ypxl1, RfPart(yEnd) * xGap);
        PlotOriented(xpxl1, ypxl1 + 1, FPart(yEnd) * xGap);
        double intery = yEnd + gradient;

        // Second endpoint
        xEnd = Math.Round(x1);
        yEnd = y1 + gradient * (xEnd - x1);
        xGap = FPart(x1 + 0.5);
        int xpxl2 = (int)xEnd;
        int ypxl2 = IPart(yEnd);

        PlotOriented(xpxl2, ypxl2, RfPart(yEnd) * xGap);
        PlotOriented(xpxl2, ypxl2 + 1, FPart(yEnd) * xGap);

        // Main loop
        for (int x = xpxl1 + 1; x < xpxl2; x++)
        {
            int yInt = IPart(intery);
            PlotOriented(x, yInt, RfPart(intery));
            PlotOriented(x, yInt + 1, FPart(intery));
            intery += gradient;
        }
    }

    private static int IPart(double x) => (int)Math.Floor(x);
    private static double FPart(double x) => x - Math.Floor(x);
    private static double RfPart(double x) => 1.0 - FPart(x);
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})

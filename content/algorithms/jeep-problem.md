---
title: "Jeep problem"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The jeep problem (desert crossing problem) asks how far a vehicle with limited tank capacity can travel into a desert by establishing intermediate fuel dumps."
tags: ["Algorithms", "Foundations"]
keywords: ["Jeep problem", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/jeep-problem.png"
    alt: "Jeep problem algorithm thumbnail"
---

The **jeep problem** (also known as the **desert crossing** or **exploration problem**) is a classic optimization puzzle: a jeep with a tank capacity of $1$ unit of fuel—consuming $1$ unit of fuel per unit of distance—starts at a base with $n$ units of fuel. The jeep may deposit or collect fuel at intermediate dumps anywhere along the route, provided its load never exceeds $1$ unit.

The problem has two standard variants:

1. **Exploring the desert**: The jeep must return to the base at the end of every trip.
2. **Crossing the desert**: The jeep must return to the base after every trip except the final one-way trip, when it travels as far as possible before running dry.

## Optimal Strategy and Closed-Form Distances

{{< algo-sim algo="jeep-problem" family="numerical" gif="../../algorithms/gifs/jeep-problem.gif" alt="Step-by-step visualization of Jeep problem" >}}

### Exploring the Desert

With $n$ units of fuel ($n \in \mathbb{Z}^+$), the jeep makes $n$ trips, establishing $n - 1$ fuel dumps. On trip $k$ ($1 \le k \le n - 1$), it advances $\frac{1}{2(n - k + 1)}$ units past the previous dump, deposits fuel for future outbound and return legs, and returns. On the final trip, it reaches a maximum one-way distance of:

$$\text{explore}(n) = \frac{1}{2} H_n = \frac{1}{2} \sum_{k=1}^{n} \frac{1}{k} = \frac{1}{2} + \frac{1}{4} + \frac{1}{6} + \dots + \frac{1}{2n}$$

where $H_n$ is the $n$-th harmonic number.

### Crossing the Desert

Because the final trip does not require a return leg, each dump needs one fewer return reserve. On trip $k$, the jeep advances $\frac{1}{2(n - k) + 1}$ units past the previous dump. The maximum one-way distance is:

$$\text{cross}(n) = \sum_{k=1}^{n} \frac{1}{2k - 1} = H_{2n - 1} - \frac{1}{2} H_{n - 1} = 1 + \frac{1}{3} + \frac{1}{5} + \dots + \frac{1}{2n - 1}$$

### Continuous Fuel Quantities

For any real fuel amount $n > 0$ (not necessarily an integer), integrating over the remaining fuel $f$ yields the exact optimal distance:

$$\text{explore}(n) = \int_0^n \frac{df}{2\lceil n - f \rceil}, \qquad \text{cross}(n) = \int_0^n \frac{df}{2\lceil n - f \rceil - 1}$$

Letting $\{n\} = n - \lfloor n \rfloor$ (or $1$ when $n$ is an integer), the first segment uses the fractional/top-most unit, and each subsequent segment advances by a full integer step.

## Key Properties

- **Unbounded reach**: Because the harmonic series $\sum \frac{1}{k}$ diverges, any distance $D$ is theoretically reachable with enough fuel at the base.
- **Exponential fuel cost**: Since $H_n \approx \ln n + \gamma$, the required fuel grows exponentially with distance: $n \sim e^{2D}$ for exploration and $n \sim \frac{1}{2}e^{2D}$ for crossing.

## C# Implementation

The following implementation computes the exact maximum distance and fuel-dump leg distances for any continuous fuel amount $n > 0$ in both variants:

```csharp
using System;
using System.Collections.Generic;

public enum JeepMode
{
    Explore,
    Cross
}

public sealed record JeepLeg(double StepDistance, double CumulativeDistance, int TripsRemaining);

public static class JeepProblemSolver
{
    public static (double MaxDistance, IReadOnlyList<JeepLeg> Legs) Solve(double totalFuel, JeepMode mode)
    {
        if (totalFuel <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalFuel), "Fuel must be positive.");

        var legs = new List<JeepLeg>();
        double remainingFuel = totalFuel;
        double totalDistance = 0.0;

        while (remainingFuel > 1e-12)
        {
            int k = (int)Math.Ceiling(remainingFuel);
            double fuelInSegment = remainingFuel - (k - 1);
            double denominator = mode == JeepMode.Explore ? 2.0 * k : 2.0 * k - 1.0;

            double step = fuelInSegment / denominator;
            totalDistance += step;
            legs.Add(new JeepLeg(step, totalDistance, k));

            remainingFuel = k - 1;
        }

        return (totalDistance, legs);
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})

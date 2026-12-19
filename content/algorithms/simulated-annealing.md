---
title: "Simulated annealing"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Probabilistic metaheuristic for global optimization: Metropolis acceptance criterion, cooling schedules, and C# implementation."
tags: ["Algorithms", "Optimization", "AI"]
keywords: ["Simulated annealing", "Metropolis", "Cooling schedule", "Optimization", "C#"]
cover:
    image: "algorithms/covers/simulated-annealing.png"
    alt: "Simulated annealing algorithm thumbnail"
---

**Simulated annealing** (Kirkpatrick, Gelatt, Vecchi, 1983) is a probabilistic metaheuristic for global optimization inspired by metallurgical annealing. Unlike pure hill-climbing, it occasionally accepts worse solutions to escape local minima, with acceptance probability decreasing as a "temperature" parameter $T$ cools.

## Metropolis Acceptance Criterion

{{< algo-sim algo="simulated-annealing" family="optimization" gif="../../algorithms/gifs/simulated-annealing.gif" alt="Step-by-step visualization of Simulated annealing" >}}

When moving from state $s$ with energy (cost) $E(s)$ to a neighbor $s'$ with cost $E(s')$, let $\Delta E = E(s') - E(s)$:

$$
P(\text{accept } s') = \begin{cases}
1, & \Delta E \le 0 \cr
\exp\!\left(-\dfrac{\Delta E}{T}\right), & \Delta E > 0
\end{cases}
$$

Common cooling schedules reduce $T$ geometrically ($T_{k+1} = \alpha T_k$ with $\alpha \in [0.85, 0.999]$).

## C# Implementation

```csharp
using System;

public static class SimulatedAnnealingOptimizer
{
    public static TState Minimize<TState>(
        TState initial,
        Func<TState, double> cost,
        Func<TState, Random, TState> neighbor,
        double initialTemp = 1000.0,
        double minTemp = 1e-4,
        double coolingRate = 0.995,
        int seed = 42)
    {
        var rng = new Random(seed);
        TState current = initial;
        double currentCost = cost(current);

        TState best = current;
        double bestCost = currentCost;

        for (double temp = initialTemp; temp > minTemp; temp *= coolingRate)
        {
            TState next = neighbor(current, rng);
            double nextCost = cost(next);
            double delta = nextCost - currentCost;

            if (delta <= 0 || rng.NextDouble() < Math.Exp(-delta / temp))
            {
                current = next;
                currentCost = nextCost;

                if (currentCost < bestCost)
                {
                    best = current;
                    bestCost = currentCost;
                }
            }
        }

        return best;
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
